using System;
using System.Windows.Forms;

namespace subs_check.win.gui
{
    public partial class Form1
    {
        private LogViewService logView;

        private void InitLogView()
        {
            // 搜索栏（搜索/级别过滤/清空/导出）已按要求移除，日志区仅保留实时显示
            logView = new LogViewService(rtbLog);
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
