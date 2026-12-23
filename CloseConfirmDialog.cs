using System;
using System.Drawing;
using System.Windows.Forms;

namespace subs_check.win.gui
{
    internal enum CloseAction
    {
        Exit,
        MinimizeToTray,
        Cancel
    }

    /// <summary>
    /// 点击窗口关闭按钮时弹出的三选一确认框：
    /// 退出程序 / 最小化到系统托盘后台运行 / 取消。
    /// </summary>
    internal sealed class CloseConfirmDialog : Form
    {
        public CloseAction SelectedAction { get; private set; } = CloseAction.Cancel;

        private CloseConfirmDialog()
        {
            Text = "关闭 SubSieve";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            // 与 Form1 一致：关闭隐式 AutoScale，由 OnLoad 中的 ApplyDpiScaling 按 DeviceDpi 统一缩放，
            // 否则高 DPI 下 Point 字体被 GDI 放大而固定坐标不变，文字会溢出/裁切。
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(480, 192);
            BackColor = P3Theme.FormBack;
            Font = P3Theme.UiFont;

            var title = new Label
            {
                Text = "退出程序，还是最小化到系统托盘继续运行？",
                Location = new Point(24, 20),
                Size = new Size(432, 28),
                AutoSize = false,
                Font = new Font(P3Theme.TitleFont, FontStyle.Bold),
                ForeColor = P3Theme.Text
            };
            Controls.Add(title);

            var desc = new Label
            {
                Text = "退出程序：同时停止正在运行的内核并完全退出。\r\n最小化到托盘：程序在后台继续运行，\r\n可从右键托盘图标或双击再次打开的窗口恢复。",
                Location = new Point(24, 56),
                Size = new Size(432, 64),
                AutoSize = false,
                ForeColor = P3Theme.Muted
            };
            Controls.Add(desc);

            var btnExit = new Button
            {
                Text = "退出程序",
                Location = new Point(104, 138),
                Size = new Size(112, 34)
            };
            btnExit.Click += (s, e) =>
            {
                SelectedAction = CloseAction.Exit;
                DialogResult = DialogResult.OK;
                Close();
            };

            var btnTray = new Button
            {
                Text = "最小化到托盘",
                Location = new Point(224, 138),
                Size = new Size(132, 34)
            };
            btnTray.Click += (s, e) =>
            {
                SelectedAction = CloseAction.MinimizeToTray;
                DialogResult = DialogResult.OK;
                Close();
            };

            var btnCancel = new Button
            {
                Text = "取消",
                Location = new Point(364, 138),
                Size = new Size(96, 34)
            };
            btnCancel.Click += (s, e) =>
            {
                SelectedAction = CloseAction.Cancel;
                DialogResult = DialogResult.Cancel;
                Close();
            };

            Controls.Add(btnExit);
            Controls.Add(btnTray);
            Controls.Add(btnCancel);
            CancelButton = btnCancel;
            AcceptButton = btnTray;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            ApplyDpiScaling();
        }

        /// <summary>
        /// 与主窗口 Form1.ApplyDpiScaling() 同一坐标系：控件用运行时绝对像素，
        /// Point 字体由 GDI 按 DeviceDpi 放大，因此加载时整体等比缩放一次。
        /// </summary>
        private void ApplyDpiScaling()
        {
            float scale = DeviceDpi / 96f;
            if (Math.Abs(scale - 1f) < 0.001f) return;

            SuspendLayout();
            Scale(new System.Drawing.SizeF(scale, scale));
            ResumeLayout(true);
            PerformLayout();
        }

        public static CloseAction Ask(IWin32Window owner)
        {
            using (var dialog = new CloseConfirmDialog())
            {
                dialog.ShowDialog(owner);
                return dialog.SelectedAction;
            }
        }
    }
}
