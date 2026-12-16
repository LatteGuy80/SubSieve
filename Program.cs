using System;
using System.Threading;
using System.Windows.Forms;

namespace subs_check.win.gui
{
    static class Program
    {
        // 定义一个全局唯一的标识符，使用项目名称作为互斥体的名称
        private static string appMutexName = "cmliu/SubsCheck-Win-GUI";
        private static string showWindowEventName = "cmliu/SubsCheck-Win-GUI-Show";
        private static Mutex mutex;

        /// <summary>
        /// 应用程序的主入口点。
        /// </summary>
        [STAThread]
        static void Main()
        {
            // 尝试创建一个命名互斥体，如果已存在，则获取它
            bool createdNew;
            mutex = new Mutex(true, appMutexName, out createdNew);

            if (!createdNew)
            {
                // 已有实例在运行：通知它把窗口显示出来（无论它在后台还是托盘），而不是弹“已在运行”错误
                bool signaled = false;
                try
                {
                    using (var showEvent = EventWaitHandle.OpenExisting(showWindowEventName))
                    {
                        signaled = showEvent.Set();
                    }
                }
                catch
                {
                    // 信号未能发出（旧实例未监听等）
                }

                if (!signaled)
                {
                    MessageBox.Show("应用程序已经在运行中，请查看系统托盘图标恢复窗口。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                return;
            }

            // 提前创建“显示窗口”信号，避免第二实例在监听线程启动前无法通知
            using (var showEvent = new EventWaitHandle(false, EventResetMode.AutoReset, showWindowEventName))
            {
                try
                {
                    // .NET 10 高 DPI 感知（PerMonitorV2）——顺带完成 P3-2
                    Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);
                    Application.EnableVisualStyles();
                    Application.SetCompatibleTextRenderingDefault(false);
                    Application.Run(new Form1());
                }
                finally
                {
                    // 确保释放互斥体
                    try { mutex.ReleaseMutex(); } catch { }
                }
            }
        }
    }
}
