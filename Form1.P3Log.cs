using System;
using System.Windows.Forms;

namespace subs_check.win.gui
{
    public partial class Form1
    {
        private LogViewService logView;

        private void InitLogView()
        {
            logView = new LogViewService(rtbLog);
            if (p3LogSearch != null) p3LogSearch.TextChanged += LogFilterChanged;
            if (p3LogLevelFilter != null) p3LogLevelFilter.SelectedIndexChanged += LogFilterChanged;
            if (p3LogClear != null) p3LogClear.Click += LogClear_Click;
            if (p3LogExport != null) p3LogExport.Click += LogExport_Click;
        }

        private void LogFilterChanged(object sender, EventArgs e)
        {
            if (logView == null || p3LogSearch == null || p3LogLevelFilter == null) return;
            logView.SetFilter(p3LogSearch.Text, CurrentLogLevelFilter());
        }

        private P3LogLevel? CurrentLogLevelFilter()
        {
            if (p3LogLevelFilter == null) return null;
            switch (p3LogLevelFilter.SelectedIndex)
            {
                case 1: return P3LogLevel.Info;
                case 2: return P3LogLevel.Warning;
                case 3: return P3LogLevel.Error;
                default: return null;
            }
        }

        private void LogClear_Click(object sender, EventArgs e)
        {
            logView?.Clear();
        }

        private void LogExport_Click(object sender, EventArgs e)
        {
            if (logView == null) return;
            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "日志文件 (*.txt)|*.txt|所有文件 (*.*)|*.*";
                dialog.FileName = "subsieve-log-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".txt";
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    try
                    {
                        logView.Export(dialog.FileName);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("导出日志失败：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private static P3LogLevel DetectLogLevel(string text)
        {
            if (string.IsNullOrEmpty(text)) return P3LogLevel.Info;
            if (text.IndexOf("ERR", StringComparison.OrdinalIgnoreCase) >= 0 ||
                text.IndexOf("错误", StringComparison.Ordinal) >= 0 ||
                text.IndexOf("失败", StringComparison.Ordinal) >= 0)
                return P3LogLevel.Error;
            if (text.IndexOf("WARN", StringComparison.OrdinalIgnoreCase) >= 0 ||
                text.IndexOf("警告", StringComparison.Ordinal) >= 0 ||
                text.IndexOf("超时", StringComparison.Ordinal) >= 0)
                return P3LogLevel.Warning;
            return P3LogLevel.Info;
        }

        private void AppendKernelLog(string cleanText)
        {
            if (logView != null)
                logView.Append(cleanText, DetectLogLevel(cleanText));
            else
                rtbLog.AppendText(cleanText + "\r\n");
        }
    }
}
