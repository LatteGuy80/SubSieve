using System;

namespace subs_check.win.gui
{
    public partial class Form1
    {
        internal void SetP3Progress(int value)
        {
            int safe = Math.Max(0, Math.Min(100, value));
            if (pbLegacy != null) pbLegacy.Value = safe;
            if (p3Progress != null) p3Progress.Value = safe;
        }

        internal void UpdateP3Status(string statusType, string statusText, string nodeTotal, string progress, string available)
        {
            string type = statusType ?? string.Empty;
            string display;
            int percent = 0;

            if (type.Equals("checking", StringComparison.OrdinalIgnoreCase))
            {
                display = "检测中";
                int done, total;
                if (int.TryParse(progress, out done) && int.TryParse(nodeTotal, out total) && total > 0)
                    percent = Math.Max(0, Math.Min(100, done * 100 / total));
            }
            else if (type.Equals("idle", StringComparison.OrdinalIgnoreCase))
            {
                display = "空闲";
                percent = 100;
            }
            else if (type.Equals("error", StringComparison.OrdinalIgnoreCase))
            {
                display = "获取失败";
            }
            else
            {
                display = string.IsNullOrWhiteSpace(statusText) ? "未知" : statusText;
            }

            SetP3Progress(percent);

            string next = string.IsNullOrWhiteSpace(nextCheckTime) ? "—" : nextCheckTime;
            bool hasNodes = !string.IsNullOrWhiteSpace(nodeTotal) && nodeTotal != "N/A" &&
                            !string.IsNullOrWhiteSpace(available) && available != "N/A";
            string nodes = hasNodes ? available + "/" + nodeTotal : "—";
            string version = string.IsNullOrWhiteSpace(当前subsCheck版本号) ? "未知" : 当前subsCheck版本号;

            if (p3StatusText != null) p3StatusText.Text = "状态：" + display;
            if (p3StatusNext != null) p3StatusNext.Text = "下次检查：" + next;
            if (p3StatusNodes != null) p3StatusNodes.Text = "节点：" + nodes;
            if (p3StatusVersion != null) p3StatusVersion.Text = "内核 " + version;
            if (p3HeaderStatus != null) p3HeaderStatus.Text = "内核版本 " + version + " · " + display;

            if (p3StatusValue != null) p3StatusValue.Text = display;
            if (p3NextValue != null) p3NextValue.Text = next;
            if (p3NodesValue != null) p3NodesValue.Text = nodes;
        }
    }
}
