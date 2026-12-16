using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace subs_check.win.gui
{
    internal enum P3LogLevel
    {
        Info,
        Warning,
        Error
    }

    internal sealed class LogEntry
    {
        public string Text { get; set; }
        public P3LogLevel Level { get; set; }
    }

    /// <summary>
    /// P3 日志服务：线程安全追加、级别着色、搜索过滤、行数上限与导出。
    /// </summary>
    internal sealed class LogViewService
    {
        private const int MaxEntries = 5000;
        private readonly RichTextBox _view;
        private readonly List<LogEntry> _entries = new List<LogEntry>();
        private string _search = string.Empty;
        private P3LogLevel? _levelFilter;

        public bool AutoScroll { get; set; } = true;

        public LogViewService(RichTextBox view)
        {
            _view = view;
        }

        public void Append(string text, P3LogLevel level = P3LogLevel.Info)
        {
            if (string.IsNullOrWhiteSpace(text)) return;
            LogEntry entry = new LogEntry
            {
                Text = text.TrimEnd('\r', '\n'),
                Level = level
            };
            lock (_entries)
            {
                _entries.Add(entry);
                if (_entries.Count > MaxEntries)
                    _entries.RemoveRange(0, _entries.Count - MaxEntries);
            }
            InvokeOnView(() => AppendToView(entry, true));
        }

        public void SetFilter(string search, P3LogLevel? level)
        {
            _search = search ?? string.Empty;
            _levelFilter = level;
            InvokeOnView(RenderAll);
        }

        public void Clear()
        {
            lock (_entries) _entries.Clear();
            InvokeOnView(() => _view.Clear());
        }

        public void Export(string path)
        {
            List<LogEntry> snapshot;
            lock (_entries) snapshot = _entries.Where(Matches).ToList();
            File.WriteAllLines(path, snapshot.Select(e => e.Text), Encoding.UTF8);
        }

        private bool Matches(LogEntry entry)
        {
            if (_levelFilter.HasValue && entry.Level != _levelFilter.Value) return false;
            if (string.IsNullOrWhiteSpace(_search)) return true;
            return entry.Text.IndexOf(_search, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private void InvokeOnView(Action action)
        {
            if (_view == null) return;
            if (_view.InvokeRequired)
            {
                if (!_view.IsHandleCreated || _view.IsDisposed) return;
                try { _view.BeginInvoke(action); }
                catch (ObjectDisposedException) { }
                catch (InvalidOperationException) { }
            }
            else
            {
                if (!_view.IsDisposed) action();
            }
        }

        private void AppendToView(LogEntry entry, bool respectFilter)
        {
            if (_view.IsDisposed) return;
            if (respectFilter && !Matches(entry)) return;
            _view.SelectionStart = _view.TextLength;
            _view.SelectionColor = ColorFor(entry.Level);
            _view.AppendText(entry.Text + "\n");
            _view.SelectionColor = _view.ForeColor;
            TrimView();
            if (AutoScroll)
            {
                _view.SelectionStart = _view.TextLength;
                _view.ScrollToCaret();
            }
        }

        private void RenderAll()
        {
            if (_view.IsDisposed) return;
            _view.Clear();
            List<LogEntry> snapshot;
            lock (_entries) snapshot = _entries.ToList();
            foreach (LogEntry entry in snapshot)
                if (Matches(entry)) AppendToView(entry, false);
        }

        private void TrimView()
        {
            int lineCount = _view.Lines.Length;
            if (lineCount <= MaxEntries + 50) return;
            int remove = lineCount - MaxEntries;
            int index = 0;
            for (int i = 0; i < remove; i++)
            {
                int next = _view.Text.IndexOf('\n', index);
                if (next < 0) break;
                index = next + 1;
            }
            if (index > 0)
            {
                _view.Select(0, index);
                _view.SelectedText = string.Empty;
            }
        }

        private static Color ColorFor(P3LogLevel level)
        {
            switch (level)
            {
                case P3LogLevel.Error: return Color.FromArgb(0xC0, 0x39, 0x2B);
                case P3LogLevel.Warning: return Color.FromArgb(0xB0, 0x78, 0x00);
                default: return SystemColors.WindowText;
            }
        }
    }
}
