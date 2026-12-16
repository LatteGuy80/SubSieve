using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace subs_check.win.gui
{
    /// <summary>
    /// P3 轻量视觉控件：自绘圆角面板，零第三方依赖。
    /// </summary>
    internal class RoundedPanel : Panel
    {
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int CornerRadius { get; set; } = 10;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color BorderColor { get; set; } = SystemColors.ControlLight;

        protected override void OnResize(EventArgs eventargs)
        {
            base.OnResize(eventargs);
            UpdateRegion();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath path = BuildPath(ClientRectangle))
            using (Pen pen = new Pen(BorderColor))
            using (SolidBrush brush = new SolidBrush(BackColor))
            {
                e.Graphics.FillPath(brush, path);
                e.Graphics.DrawPath(pen, path);
            }
        }

        private GraphicsPath BuildPath(Rectangle rect)
        {
            int r = Math.Max(1, Math.Min(CornerRadius, Math.Min(rect.Width, rect.Height) / 2));
            GraphicsPath path = new GraphicsPath();
            path.AddArc(rect.X, rect.Y, r, r, 180, 90);
            path.AddArc(rect.Right - r, rect.Y, r, r, 270, 90);
            path.AddArc(rect.Right - r, rect.Bottom - r, r, r, 0, 90);
            path.AddArc(rect.X, rect.Bottom - r, r, r, 90, 90);
            path.CloseFigure();
            return path;
        }

        private void UpdateRegion()
        {
            if (Width <= 0 || Height <= 0) return;
            using (GraphicsPath path = BuildPath(ClientRectangle))
            {
                Region = new Region(path);
            }
        }
    }

    /// <summary>
    /// P3 统一字体与配色，全部取自系统主题色，不硬编码。
    /// </summary>
    internal static class P3Theme
    {
        public static readonly Font UiFont = new Font("Microsoft YaHei UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 134);
        public static readonly Font TitleFont = new Font("Microsoft YaHei UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 134);
        public static readonly Font MonoFont = new Font("Consolas", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);

        public static Color FormBack = SystemColors.Control;
        public static Color CardBack = SystemColors.Window;
        public static Color Border = SystemColors.ControlLight;
        public static Color Accent = SystemColors.Highlight;
        public static Color AccentText = SystemColors.HighlightText;
        public static Color Muted = SystemColors.GrayText;
        public static Color Text = SystemColors.ControlText;
    }
}
