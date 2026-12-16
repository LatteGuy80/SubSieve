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
            ClientSize = new Size(420, 178);
            BackColor = SystemColors.Control;
            Font = new Font("Microsoft YaHei UI", 9F);

            var title = new Label
            {
                Text = "退出程序，还是最小化到系统托盘继续运行？",
                Location = new Point(20, 18),
                AutoSize = true,
                Font = new Font(Font, FontStyle.Bold)
            };
            Controls.Add(title);

            var desc = new Label
            {
                Text = "退出程序：同时停止正在运行的内核并完全退出。\r\n最小化到托盘：程序在后台继续运行，\r\n可从右键托盘图标或双击再次打开的窗口恢复。",
                Location = new Point(20, 48),
                Size = new Size(380, 58),
                ForeColor = SystemColors.GrayText
            };
            Controls.Add(desc);

            var btnExit = new Button
            {
                Text = "退出程序",
                Location = new Point(20, 122),
                Size = new Size(112, 32)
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
                Location = new Point(144, 122),
                Size = new Size(128, 32)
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
                Location = new Point(284, 122),
                Size = new Size(116, 32)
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
