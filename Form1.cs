using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net.Http;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace subs_check.win.gui
{
    public partial class Form1: Form
    {
        //string 版本号;
        string 标题;
        private Process subsCheckProcess = null;
        string nodeInfo;//进度
        private Icon originalNotifyIcon; // 保存原始图标
        private ToolStripMenuItem startMenuItem;
        private ToolStripMenuItem stopMenuItem;
        string githubProxyURL = "";
        // 远程订阅清单（sub-urls-remote），由内核每轮自动拉取合并
        private List<string> remoteSubUrls = new List<string>();
        int run = 0;
        string 当前subsCheck版本号 = "未知版本";
        string 当前GUI版本号 = "未知版本";
        string 最新GUI版本号 = "未知版本";
        private string nextCheckTime = null;// 用于存储下次检查时间
        // P4-1：不再以硬编码弱 key 初始化；实际 key 由 ResolveApiKey 在读取配置/保存时决定
        string WebUIapiKey = "";
        int downloading = 0;
        private bool isExiting = false;
        private bool exitCleanupStarted = false;
        private const string ShowWindowEventName = "SubSieve/ShowWindow";
        public Form1()
        {
            InitializeComponent();
            ApplyP3Layout();
            if (trayIcon.Icon == null) trayIcon.Icon = SystemIcons.Application;
            originalNotifyIcon = trayIcon.Icon;

            ApplyParameterHints();
            // 设置通知图标的上下文菜单
            SetupNotifyIconContextMenu();
        }

        private void SetupNotifyIconContextMenu()
        {
            // 创建上下文菜单
            ContextMenuStrip contextMenu = new ContextMenuStrip();

            // 创建"启动内核"菜单项
            startMenuItem = new ToolStripMenuItem("启动");
            startMenuItem.Click += (sender, e) =>
            {
                if (btnKernelStartStop.Text == "启动内核")
                {
                    button1_Click(sender, e);
                }
            };

            // 创建"停止内核"菜单项
            stopMenuItem = new ToolStripMenuItem("停止");
            stopMenuItem.Click += (sender, e) =>
            {
                if (btnKernelStartStop.Text == "停止内核")
                {
                    button1_Click(sender, e);
                }
            };
            stopMenuItem.Enabled = false; // 初始状态下禁用

            // 创建"退出"菜单项
            ToolStripMenuItem exitMenuItem = new ToolStripMenuItem("退出");
            exitMenuItem.Click += (sender, e) =>
            {
                try
                {
                    if (IsHandleCreated)
                        BeginInvoke(new Action(async () => await ExitApplicationAsync()));
                    else
                        Environment.Exit(0);
                }
                catch
                {
                    Environment.Exit(0);
                }
            };

            // 将菜单项添加到上下文菜单
            contextMenu.Items.Add(startMenuItem);
            contextMenu.Items.Add(stopMenuItem);
            contextMenu.Items.Add(new ToolStripSeparator()); // 分隔线
            contextMenu.Items.Add(exitMenuItem);

            // 将上下文菜单分配给通知图标
            trayIcon.ContextMenuStrip = contextMenu;

            // 确保通知图标可见
            trayIcon.Visible = true;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            // 句柄已创建、DPI 已确定，但窗体尚未显示：按当前 DPI 等比缩放整个界面，
            // 使控件尺寸与 Point 字体的 GDI 物理放大同步，避免 4K 高缩放下文字溢出/重叠。
            ApplyDpiScaling();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (isExiting)
            {
                base.OnFormClosing(e);
                return;
            }
            if (exitCleanupStarted)
            {
                e.Cancel = true;
                return;
            }

            // 只有程序化 Application.Exit 才直接放行；其余关闭（点右上角 X、任务栏关闭、外部 WM_CLOSE 等）都询问
            if (e.CloseReason == CloseReason.ApplicationExitCall)
            {
                base.OnFormClosing(e);
                return;
            }

            // 取消本次关闭，先询问用户：退出 / 最小化到托盘后台运行 / 取消
            e.Cancel = true;
            CloseAction action = CloseConfirmDialog.Ask(this);
            if (action == CloseAction.Exit)
            {
                BeginInvoke(new Action(async () => await ExitApplicationAsync()));
            }
            else if (action == CloseAction.MinimizeToTray)
            {
                隐藏窗口();
            }
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            StartShowWindowSignalListener();
        }

        /// <summary>
        /// 监听第二个实例发来的“显示窗口”信号（单实例模式下再次双击程序时恢复已运行窗口）。
        /// </summary>
        private void StartShowWindowSignalListener()
        {
            var listener = new System.Threading.Thread(() =>
            {
                try
                {
                    using (var showEvent = new System.Threading.EventWaitHandle(
                        false, System.Threading.EventResetMode.AutoReset, ShowWindowEventName))
                    {
                        while (true)
                        {
                            showEvent.WaitOne();
                            if (IsDisposed) break;
                            try
                            {
                                if (IsHandleCreated)
                                    BeginInvoke(new Action(恢复窗口));
                            }
                            catch (ObjectDisposedException) { break; }
                            catch (InvalidOperationException) { break; }
                        }
                    }
                }
                catch
                {
                    // 监听失败不影响主流程
                }
            })
            { IsBackground = true, Name = "SubSieve-ShowWindowListener" };
            listener.Start();
        }

        /// <summary>
        /// 完整退出：停止内核与 Sub-Store 子进程、移除托盘图标并真正关闭进程。
        /// </summary>
        private async Task ExitApplicationAsync()
        {
            if (exitCleanupStarted) return;
            exitCleanupStarted = true;
            isExiting = true;
            try
            {
                Log("正在退出程序...");
                if (tmrStatusPoll != null) tmrStatusPoll.Enabled = false;
                if (subsCheckProcess != null && !subsCheckProcess.HasExited)
                {
                    StopSubsCheckProcess();
                }
                await KillNodeProcessAsync();
                // 兜底：清理可能残留的 subs-check.exe（同一目录）
                try
                {
                    string exeDir = Path.GetDirectoryName(Application.ExecutablePath);
                    string kernelExe = Path.Combine(exeDir, "subs-check.exe");
                    foreach (Process p in Process.GetProcessesByName("subs-check"))
                    {
                        try
                        {
                            string path = p.MainModule?.FileName;
                            if (!string.IsNullOrEmpty(path) && path.Equals(kernelExe, StringComparison.OrdinalIgnoreCase))
                            {
                                p.Kill();
                                p.WaitForExit(3000);
                            }
                        }
                        catch { /* 忽略单个进程访问异常 */ }
                    }
                }
                catch { }
            }
            catch (Exception ex)
            {
                Log($"退出清理时出错: {ex.Message}", true);
            }
            finally
            {
                try
                {
                    trayIcon.Visible = false;
                    trayIcon.Dispose();
                }
                catch { }
                // isExiting 已为 true，本次 Close 不再被拦截；Form 关闭后 Application.Run 正常返回并释放互斥体
                if (IsHandleCreated) BeginInvoke(new Action(Close));
                else Close();
            }
        }

        private async void timer1_Tick(object sender, EventArgs e)//初始化
        {
            tmrInit.Enabled = false;
            // 检查并创建config文件夹
            string executablePath = System.IO.Path.GetDirectoryName(System.Windows.Forms.Application.ExecutablePath);
            string configFolderPath = System.IO.Path.Combine(executablePath, "config");
            if (!System.IO.Directory.Exists(configFolderPath))
            {
                // 文件不存在，可以给用户反馈
                string 免责声明 = "SubSieve 项目仅供教育、研究和安全测试目的而设计和开发。本项目旨在为安全研究人员、学术界人士及技术爱好者提供一个探索和实践网络通信技术的工具。\r\n在下载和使用本项目代码时，使用者必须严格遵守其所适用的法律和规定。使用者有责任确保其行为符合所在地区的法律框架、规章制度及其他相关规定。\r\n\r\n使用条款\r\n\r\n教育与研究用途：本软件仅可用于网络技术和编程领域的学习、研究和安全测试。\r\n禁止非法使用：严禁将 SubSieve 用于任何非法活动或违反使用者所在地区法律法规的行为。\r\n使用时限：基于学习和研究目的，建议用户在完成研究或学习后，或在安装后的24小时内，删除本软件及所有相关文件。\r\n免责声明：SubSieve 的创建者和贡献者不对因使用或滥用本软件而导致的任何损害或法律问题负责。\r\n用户责任：用户对使用本软件的方式以及由此产生的任何后果完全负责。\r\n无技术支持：本软件的创建者不提供任何技术支持或使用协助。\r\n知情同意：使用 SubSieve 即表示您已阅读并理解本免责声明，并同意受其条款的约束。\r\n\r\n请记住：本软件的主要目的是促进学习、研究和安全测试。创作者不支持或认可任何其他用途。使用者应当在合法和负责任的前提下使用本工具。\r\n\r\n同意以上条款请点击\"是 / Yes\"，否则程序将退出。";

                // 显示带有 "同意" 和 "拒绝" 选项的对话框
                DialogResult result = MessageBox.Show(免责声明, "SubSieve 免责声明", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                // 如果用户点击 "拒绝" (对应于 No 按钮)
                if (result == DialogResult.No)
                {
                    // 退出程序
                    Environment.Exit(0); // 立即退出程序
                }
                System.IO.Directory.CreateDirectory(configFolderPath);
            }

            // 单文件发布下 Assembly.Location 为空字符串（IL3000），改用可执行文件路径
            FileVersionInfo myFileVersionInfo = FileVersionInfo.GetVersionInfo(System.Windows.Forms.Application.ExecutablePath);
            当前GUI版本号 = "v" + myFileVersionInfo.FileVersion;
            最新GUI版本号 = 当前GUI版本号;
            标题 = "SubSieve " + 当前GUI版本号;
            this.Text = 标题;// + " TG:CMLiussss BY:CM喂饭 干货满满";
            cboSaveMethod.Text = "本地";
            cboOutputFormat.Text = "通用订阅";
            ReadConfig();

            if (CheckCommandLineParameter("-auto"))
            {
                Log("检测到开机启动，准备执行任务...");
                button1_Click(this, EventArgs.Empty);
                this.Hide();
                trayIcon.Visible = true;
            } else await CheckGitHubVersionAsync();
        }

        private async Task CheckGitHubVersionAsync()
        {
            try
            {
                // 首先检查是否有网络连接
                if (!IsNetworkAvailable())
                {
                    return; // 静默返回，不显示错误
                }

                var result = await 获取版本号("https://api.github.com/repos/LatteGuy80/SubSieve/releases/latest");
                if (result.Item1 != "未知版本") 
                {
                    string latestVersion = result.Item1;
                    if (SemanticVersion.IsNewer(latestVersion, 当前GUI版本号))
                    {
                        最新GUI版本号 = latestVersion;
                        标题 = "SubSieve " + 当前GUI版本号 + $"  发现新版本: {最新GUI版本号} 请及时更新！";
                        this.Text = 标题;
                    }
                }
            }
            catch
            {
                // 静默处理任何其他异常
                return;
            }
        }

        // 添加检查网络连接的辅助方法
        private bool IsNetworkAvailable()
        {
            try
            {
                return NetworkInterface.GetIsNetworkAvailable();
            }
            catch
            {
                return false; // 如果无法检查网络状态，假设网络不可用
            }
        }

        private async void ReadConfig()//读取配置文件
        {
            chkAutoStart.CheckedChanged -= checkBox5_CheckedChanged;// 临时移除事件处理器，防止触发事件
            try
            {
                string executablePath = Path.GetDirectoryName(System.Windows.Forms.Application.ExecutablePath);
                string configFilePath = Path.Combine(executablePath, "config", "config.yaml");

                // GUI 自用状态：优先从独立文件读取，兼容旧 config.yaml 中的历史字段
                GuiSettings guiSettings = GuiSettingsStore.Load(executablePath);

                if (File.Exists(configFilePath))
                {
                    // 读取YAML文件内容
                    string yamlContent = File.ReadAllText(configFilePath);

                    // 使用YamlDotNet解析YAML
                    var deserializer = new YamlDotNet.Serialization.Deserializer();
                    var config = deserializer.Deserialize<Dictionary<string, object>>(yamlContent);

                    // 使用新函数获取整数值并设置UI控件
                    int? concurrentValue = 读取config整数(config, "concurrent");
                    if (concurrentValue.HasValue) numConcurrency.Value = concurrentValue.Value;

                    int? checkIntervalValue = 读取config整数(config, "check-interval");
                    if (checkIntervalValue.HasValue) numIntervalMinutes.Value = checkIntervalValue.Value;

                    int? timeoutValue = 读取config整数(config, "timeout");
                    if (timeoutValue.HasValue) numTimeoutMs.Value = timeoutValue.Value;

                    int? minspeedValue = 读取config整数(config, "min-speed");
                    if (minspeedValue.HasValue) numMinSpeedKb.Value = minspeedValue.Value;

                    int? downloadtimeoutValue = 读取config整数(config, "download-timeout");
                    if (downloadtimeoutValue.HasValue) numSpeedSeconds.Value = downloadtimeoutValue.Value;

                    string speedTestUrl = 读取config字符串(config, "speed-test-url");
                    if (speedTestUrl != null) cboSpeedTestUrl.Text = speedTestUrl;

                    string savemethod = 读取config字符串(config, "save-method");
                    if (savemethod != null)
                    {
                        if (savemethod == "local") cboSaveMethod.Text = "本地";
                        else cboSaveMethod.Text = savemethod;
                    }

                    string listenport = 读取config字符串(config, "listen-port");
                    if (listenport != null)
                    {
                        // 查找最后一个冒号的位置
                        int colonIndex = listenport.LastIndexOf(':');
                        if (colonIndex >= 0 && colonIndex < listenport.Length - 1)
                        {
                            // 提取冒号后面的部分作为端口号
                            string portStr = listenport.Substring(colonIndex + 1);
                            if (decimal.TryParse(portStr, out decimal port))
                            {
                                numWebUiPort.Value = port;
                            }
                        }
                    }

                    /*
                    int? substoreport = 读取config整数(config, "sub-store-port");
                    if (substoreport.HasValue) numSubStorePort.Value = substoreport.Value;
                    */

                    // P5-4：Sub-Store 启停由 sub-store-port 是否为空判定（空=不启动）
                    string substoreport = 读取config字符串(config, "sub-store-port");
                    bool subStoreOn = false;
                    if (!string.IsNullOrEmpty(substoreport))
                    {
                        int colonIndex = substoreport.LastIndexOf(':');
                        if (colonIndex >= 0 && colonIndex < substoreport.Length - 1)
                        {
                            string portStr = substoreport.Substring(colonIndex + 1);
                            if (decimal.TryParse(portStr, out decimal port))
                            {
                                numSubStorePort.Value = port;
                                subStoreOn = true;
                            }
                        }
                    }
                    if (chkSubStoreEnable != null) chkSubStoreEnable.Checked = subStoreOn;

                    if (txtSubStorePath != null)
                    {
                        string ssPath = 读取config字符串(config, "sub-store-path");
                        if (ssPath != null) txtSubStorePath.Text = ssPath;
                        string ssSync = 读取config字符串(config, "sub-store-sync-cron");
                        if (ssSync != null) txtSubStoreSyncCron.Text = ssSync;
                        string ssProduce = 读取config字符串(config, "sub-store-produce-cron");
                        if (ssProduce != null) txtSubStoreProduceCron.Text = ssProduce;
                        string ssPush = 读取config字符串(config, "sub-store-push-service");
                        if (ssPush != null) txtSubStorePushService.Text = ssPush;
                    }

                    // P5-3：通知渠道（Apprise）回显
                    if (txtAppriseServer != null)
                    {
                        string appriseServer = 读取config字符串(config, "apprise-api-server");
                        if (appriseServer != null) txtAppriseServer.Text = appriseServer;
                        string notifyTitle = 读取config字符串(config, "notify-title");
                        if (notifyTitle != null) txtNotifyTitle.Text = notifyTitle;
                        List<string> recipients = 读取config列表(config, "recipient-url");
                        if (recipients != null) txtRecipients.Lines = recipients.ToArray();
                    }

                    string githubproxy = 读取config字符串(config, "github-proxy");
                    cboGitHubProxy.Text = NormalizeGithubProxyHost(githubproxy);

                    const string githubRawPrefix = "https://raw.githubusercontent.com/";

                    // 处理URLs，检查是否包含GitHub raw链接
                    // 注意：订阅源回显必须先于任何网络下载完成，否则 ProcessComboBox5Selection
                    // 卡住/抛异常时会把整个 ReadConfig 中断，导致订阅框留白（表现为“订阅源是空的”）。
                    List<string> subUrls = 读取config列表(config, "sub-urls");
                    if (subUrls != null && subUrls.Count > 0)
                    {
                        // 创建一个新的过滤后的列表
                        var filteredUrls = new List<string>();

                        for (int i = 0; i < subUrls.Count; i++)
                        {
                            // 排除本地URL
                            string localUrlPattern = $"http://127.0.0.1:{numWebUiPort.Value}/all.yaml";
                            if (!subUrls[i].Equals(localUrlPattern, StringComparison.OrdinalIgnoreCase))
                            {
                                // 处理GitHub raw链接
                                int index = subUrls[i].IndexOf(githubRawPrefix);
                                if (index > 0) // 如果找到且不在字符串开头
                                {
                                    // 只保留从githubRawPrefix开始的部分
                                    filteredUrls.Add(subUrls[i].Substring(index));
                                }
                                else
                                {
                                    // 如果不是GitHub链接，直接添加
                                    filteredUrls.Add(subUrls[i]);
                                }
                            }
                        }

                        // 将过滤后的列表中的每个URL放在单独的行上
                        txtSubscriptionUrls.Text = string.Join(Environment.NewLine, filteredUrls);
                    }

                    // 远程订阅清单回显
                    List<string> remoteList = 读取config列表(config, "sub-urls-remote");
                    remoteSubUrls = remoteList != null
                        ? SubscriptionService.ParseRemoteList(SubscriptionService.ToText(remoteList))
                        : new List<string>();

                    // 覆写配置回显放在订阅源之后，且用独立 try 隔离：
                    // 其中的网络下载即使卡住/抛异常，也不再中断订阅框及其余配置字段的读取。
                    try
                    {
                        string mihomoOverwriteUrl = 读取config字符串(config, "mihomo-overwrite-url");
                        // 修复：原代码在 null 判断前就调用 IndexOf，缺字段时抛 NRE 中断整个 ReadConfig
                        int mihomoOverwriteUrlIndex = mihomoOverwriteUrl != null
                            ? mihomoOverwriteUrl.IndexOf(githubRawPrefix) : -1;
                        if (mihomoOverwriteUrl != null)
                        {
                            if (mihomoOverwriteUrl.Contains("http://127.0.0"))
                            {
                                if (mihomoOverwriteUrl.EndsWith("bdg.yaml", StringComparison.OrdinalIgnoreCase))
                                {
                                    cboClashOverride.Text = "[内置]布丁狗的订阅转换";
                                    await ProcessComboBox5Selection();
                                }
                                else if (mihomoOverwriteUrl.EndsWith("ACL4SSR_Online_Full.yaml", StringComparison.OrdinalIgnoreCase))
                                {
                                    cboClashOverride.Text = "[内置]ACL4SSR_Online_Full";
                                    await ProcessComboBox5Selection();
                                }
                            }
                            else if (mihomoOverwriteUrlIndex > 0) cboClashOverride.Text = mihomoOverwriteUrl.Substring(mihomoOverwriteUrlIndex);
                            else cboClashOverride.Text = mihomoOverwriteUrl;
                        }
                    }
                    catch (Exception exMihomo)
                    {
                        Log($"覆写配置回显失败（不影响订阅源加载）: {exMihomo.Message}", true);
                    }

                    string renamenode = 读取config字符串(config, "rename-node");
                    if (renamenode != null && renamenode == "true") chkIpQuery.Checked = true;
                    else chkIpQuery.Checked = false;

                    string mediacheck = 读取config字符串(config, "media-check");
                    if (mediacheck != null && mediacheck == "true") chkMediaCheck.Checked = true;
                    else chkMediaCheck.Checked = false;

                    // P5-1 高阶检测项回显：config 未配置则留空（表示沿用内核默认）
                    var nodeTypes = 读取config列表(config, "node-type");
                    if (txtNodeTypes != null) txtNodeTypes.Text = nodeTypes != null ? string.Join(", ", nodeTypes) : string.Empty;

                    var platforms = 读取config列表(config, "platforms");
                    if (txtPlatforms != null) txtPlatforms.Text = platforms != null ? string.Join(", ", platforms) : string.Empty;

                    var filters = 读取config列表(config, "filter");
                    if (txtFilterRegex != null) txtFilterRegex.Text = filters != null ? string.Join(Environment.NewLine, filters) : string.Empty;

                    int? keepDays = 读取config整数(config, "keep-days");
                    if (numKeepDays != null)
                    {
                        int kd = keepDays.HasValue && keepDays.Value >= 0 && keepDays.Value <= numKeepDays.Maximum
                            ? keepDays.Value : 0;
                        numKeepDays.Value = kd;
                    }

                    string githubgistid = 读取config字符串(config, "github-gist-id");
                    if (githubgistid != null) txtGistId.Text = githubgistid;
                    string githubtoken = 读取config字符串(config, "github-token");
                    if (githubtoken != null) txtGithubToken.Text = githubtoken;

                    string githubapimirror = 读取config字符串(config, "github-api-mirror");
                    if (githubapimirror != null) txtGistApiMirror.Text = githubapimirror;

                    string workerurl = 读取config字符串(config, "worker-url");
                    if (workerurl != null) txtWorkerUrl.Text = workerurl;
                    string workertoken = 读取config字符串(config, "worker-token");
                    if (workertoken != null) txtWorkerToken.Text = workertoken;

                    string webdavusername = 读取config字符串(config, "webdav-username");
                    if (webdavusername != null) txtWebDavUsername.Text = webdavusername;
                    string webdavpassword = 读取config字符串(config, "webdav-password");
                    if (webdavpassword != null) txtWebDavPassword.Text = webdavpassword;
                    string webdavurl = 读取config字符串(config, "webdav-url");
                    if (webdavurl != null) txtWebDavUrl.Text = webdavurl;

                    // P5-2：S3/MinIO 保存参数回显
                    if (txtS3Endpoint != null)
                    {
                        string s3Endpoint = 读取config字符串(config, "s3-endpoint");
                        if (s3Endpoint != null) txtS3Endpoint.Text = s3Endpoint;
                        string s3AccessId = 读取config字符串(config, "s3-access-id");
                        if (s3AccessId != null) txtS3AccessId.Text = s3AccessId;
                        string s3SecretKey = 读取config字符串(config, "s3-secret-key");
                        if (s3SecretKey != null) txtS3SecretKey.Text = s3SecretKey;
                        string s3Bucket = 读取config字符串(config, "s3-bucket");
                        if (s3Bucket != null) txtS3Bucket.Text = s3Bucket;
                        string s3Lookup = 读取config字符串(config, "s3-bucket-lookup");
                        if (s3Lookup != null) cboS3BucketLookup.Text = s3Lookup;
                        string s3UseSsl = 读取config字符串(config, "s3-use-ssl");
                        chkS3UseSsl.Checked = s3UseSsl != null && s3UseSsl == "true";
                    }

                    string subscheckversion = 读取config字符串(config, "subscheck-version");
                    if (subscheckversion != null)
                    {
                        当前subsCheck版本号 = subscheckversion;
                    }
                    else if (!string.IsNullOrEmpty(guiSettings.SubscheckVersion) &&
                             guiSettings.SubscheckVersion != "未知版本")
                    {
                        当前subsCheck版本号 = guiSettings.SubscheckVersion;
                    }
                    else
                    {
                        // 兜底：读取随发布包内置的内核版本标记文件（kernel-version.txt）。
                        // 打包时写入内核真实版本，用户解压后首次打开即可看到，无需等内核启动。
                        try
                        {
                            string kvPath = Path.Combine(
                                Path.GetDirectoryName(Application.ExecutablePath), "kernel-version.txt");
                            if (File.Exists(kvPath))
                            {
                                string kv = File.ReadAllText(kvPath).Trim();
                                if (kv.Length > 0 && kv.Length <= 64) 当前subsCheck版本号 = kv;
                            }
                        }
                        catch { /* 版本标记读取失败不影响主流程 */ }
                    }
                    // 读到版本后立即刷新状态栏/右上角显示，避免停留在"未知版本"
                    UpdateP3Status("idle", string.Empty, "—", "0", "—");

                    int? successlimit = 读取config整数(config, "success-limit");
                    if (successlimit.HasValue)
                    {
                        if (successlimit.Value == 0)
                        {
                            chkKeepCount.Checked = false;
                            numKeepCount.Enabled = false;
                        }
                        else
                        {
                            chkKeepCount.Checked = true;
                            numKeepCount.Enabled = true;
                            numKeepCount.Value = successlimit.Value;
                        }
                    }

                    string enablewebui = 读取config字符串(config, "enable-web-ui");
                    if (enablewebui != null && enablewebui == "true") chkEnableApiKey.Checked = true;
                    else chkEnableApiKey.Checked = false;

                    string apikey = 读取config字符串(config, "api-key");
                    if (apikey != null)
                    {
                        // P4-1：确保 API 轮询使用的 key 与 config.yaml 一致。
                        // 旧代码从未在此赋值，WebUIapiKey 长期停留在默认弱 key，可能导致 WebUI 轮询 401。
                        WebUIapiKey = apikey;

                        // 识别"GUI 自动生成/旧弱 key"：新随机 key 用 DPAPI 解密副本比对，
                        // 旧配置则匹配计算机名 MD5 或硬编码默认值（平滑过渡）。
                        string decryptedGuiKey = SecurityServices.Unprotect(guiSettings.ApiKeyProtected);
                        bool guiManaged = !string.IsNullOrEmpty(decryptedGuiKey)
                            && string.Equals(apikey, decryptedGuiKey, StringComparison.Ordinal);
                        bool legacyWeak = SecurityServices.IsWeakKey(apikey, GetComputerNameMD5());

                        if (guiManaged || legacyWeak)
                        {
                            chkEnableApiKey.Checked = false;
                            string oldapikey = 读取config字符串(config, "old-api-key");
                            if (oldapikey == null && !string.IsNullOrEmpty(guiSettings.OldApiKey))
                            {
                                oldapikey = guiSettings.OldApiKey;
                            }
                            if (oldapikey != null)
                            {
                                txtApiKey.Text = oldapikey;
                            }
                            else
                            {
                                txtApiKey.PasswordChar = '\0';
                                txtApiKey.Text = "请输入密钥";
                                txtApiKey.ForeColor = Color.Gray;
                            }
                        }
                        else
                        {
                            // 用户显式设置的 key，按原样回显
                            txtApiKey.Text = apikey;
                        }
                    }

                    string cronexpression = 读取config字符串(config, "cron-expression");
                    if (cronexpression != null)
                    {
                        txtCron.Text = cronexpression;
                        string cronDescription = GetCronExpressionDescription(txtCron.Text);
                        txtCron.Location = new Point(9, 48);
                        txtCron.Visible = true;
                        lblIntervalMinutes.Visible = false;
                        numIntervalMinutes.Visible = false;
                    }

                    string guiauto = 读取config字符串(config, "gui-auto");
                    if (guiauto != null)
                    {
                        chkAutoStart.Checked = guiauto == "true";
                    }
                    else
                    {
                        chkAutoStart.Checked = guiSettings.GuiAuto;
                    }
                }
                else
                {
                    cboGitHubProxy.Text = "自动选择";
                    cboClashOverride.Text = "[内置]布丁狗的订阅转换";
                    chkAutoStart.Checked = guiSettings.GuiAuto;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"读取配置文件时发生错误: {ex.Message}", "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            chkAutoStart.CheckedChanged += checkBox5_CheckedChanged;// 重新绑定事件处理器
        }

        /// <summary>
        /// 把 config 中的 github-proxy（完整 URL）或下拉框内容统一规范为主机名；无效值返回空串。
        /// </summary>
        private static string NormalizeGithubProxyHost(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return string.Empty;
            string v = value.Trim();
            if (string.Equals(v, "自动选择", StringComparison.OrdinalIgnoreCase)) return string.Empty;
            if (v.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || v.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                if (Uri.TryCreate(v, UriKind.Absolute, out Uri uri) && !string.IsNullOrWhiteSpace(uri.Host))
                    return uri.Host;
                return string.Empty;
            }
            return v.Trim('/');
        }

        private int? 读取config整数(Dictionary<string, object> config, string fieldName)
        {
            // 检查是否存在指定字段且不为null
            if (config.ContainsKey(fieldName) && config[fieldName] != null)
            {
                int value;
                if (int.TryParse(config[fieldName].ToString(), out value))
                    return value;
            }
            return null;
        }

        private string 读取config字符串(Dictionary<string, object> config, string fieldName)
        {
            // 检查是否存在指定字段且不为null
            if (config.ContainsKey(fieldName) && config[fieldName] != null)
            {
                return config[fieldName].ToString();
            }
            return null;
        }

        private List<string> 读取config列表(Dictionary<string, object> config, string fieldName)
        {
            // 检查是否存在指定字段且不为null
            if (config.ContainsKey(fieldName) && config[fieldName] != null)
            {
                // 兼容 YamlDotNet 反序列化出的多种序列类型：List<object> / List<string> / string[] / ArrayList
                var listItems = config[fieldName] as System.Collections.IEnumerable;
                if (listItems != null && !(config[fieldName] is string))
                {
                    var result = new List<string>();
                    foreach (var item in listItems)
                    {
                        string s = item?.ToString();
                        if (!string.IsNullOrWhiteSpace(s)) result.Add(s);
                    }
                    return result;
                }
            }
            return null;
        }

        /// <summary>
        /// P5-1：把逗号/分号/换行分隔的输入解析为列表（用于 node-type / platforms）。
        /// </summary>
        private static List<string> ParseTokenList(string text)
        {
            var result = new List<string>();
            if (string.IsNullOrWhiteSpace(text)) return result;
            string[] parts = text.Split(new[] { ',', ';', '，', '；', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string part in parts)
            {
                string token = part.Trim();
                if (token.Length > 0 && !result.Contains(token)) result.Add(token);
            }
            return result;
        }

        /// <summary>
        /// P5-1：按行解析（用于 filter 正则，正则本身可能含逗号，不能按逗号切）。
        /// </summary>
        private static List<string> ParseLineList(string text)
        {
            var result = new List<string>();
            if (string.IsNullOrWhiteSpace(text)) return result;
            string[] parts = text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string part in parts)
            {
                string token = part.Trim();
                if (token.Length > 0 && !result.Contains(token)) result.Add(token);
            }
            return result;
        }

        private async Task SaveConfig(bool githubProxyCheck = true)//保存配置文件
        {
            try
            {
                string executablePath = Path.GetDirectoryName(System.Windows.Forms.Application.ExecutablePath);
                string configFilePath = Path.Combine(executablePath, "config", "config.yaml");

                // P4-1：读取已有 GUI 自用状态，用于沿用已加密的 API Key（避免每次保存都换 key）
                GuiSettings guiSettingsFromDisk = GuiSettingsStore.Load(executablePath);

                // 创建配置字典
                var config = new Dictionary<string, object>();

                // 从UI控件获取值并添加到字典中
                // 测活并发：千兆宽带下可以提高到 64，快速筛完大量节点（只发几 KB 请求）。
                config["concurrent"] = (int)numConcurrency.Value;
                // 测速并发固定为 8，与测活并发解耦：
                // 未写该字段时内核会回退到 concurrent，多路同时下载测速文件会互相抢带宽，
                // 导致测出的速度明显偏低。8 路足够且读数准确，不随测活并发放大。
                config["speed-concurrent"] = 8;
                config["check-interval"] = (int)numIntervalMinutes.Value;
                if (txtCron.Visible) config["cron-expression"] = txtCron.Text;
                config["timeout"] = (int)numTimeoutMs.Value;
                config["min-speed"] = (int)numMinSpeedKb.Value;
                config["download-timeout"] = (int)numSpeedSeconds.Value;

                if (!string.IsNullOrEmpty(cboSpeedTestUrl.Text)) config["speed-test-url"] = cboSpeedTestUrl.Text;

                // 保存save-method，将"本地"转换为"local"
                config["save-method"] = cboSaveMethod.Text == "本地" ? "local" : cboSaveMethod.Text;

                // 保存gist参数
                config["github-gist-id"] = txtGistId.Text;
                config["github-token"] = txtGithubToken.Text;

                config["github-api-mirror"] = txtGistApiMirror.Text;

                // 保存r2参数
                config["worker-url"] = txtWorkerUrl.Text;
                config["worker-token"] = txtWorkerToken.Text;

                // 保存webdav参数
                config["webdav-username"] = txtWebDavUsername.Text;
                config["webdav-password"] = txtWebDavPassword.Text;
                config["webdav-url"] = txtWebDavUrl.Text;

                // P5-2：S3/MinIO 参数（非空才写，留空沿用内核默认，避免空串覆盖）
                if (txtS3Endpoint != null)
                {
                    if (!string.IsNullOrWhiteSpace(txtS3Endpoint.Text)) config["s3-endpoint"] = txtS3Endpoint.Text.Trim();
                    if (!string.IsNullOrWhiteSpace(txtS3AccessId.Text)) config["s3-access-id"] = txtS3AccessId.Text.Trim();
                    if (!string.IsNullOrWhiteSpace(txtS3SecretKey.Text)) config["s3-secret-key"] = txtS3SecretKey.Text.Trim();
                    if (!string.IsNullOrWhiteSpace(txtS3Bucket.Text)) config["s3-bucket"] = txtS3Bucket.Text.Trim();
                    config["s3-use-ssl"] = chkS3UseSsl.Checked;
                    if (cboS3BucketLookup.Text != null && cboS3BucketLookup.Text.Length > 0)
                        config["s3-bucket-lookup"] = cboS3BucketLookup.Text.Trim();
                }

                // 保存enable-web-ui
                config["enable-web-ui"] = true;

                // 保存listen-port
                string oldApiKeyForGui = null;
                if (chkEnableApiKey.Checked) 
                {
                    // 外网模式：使用用户输入的 key；为空或弱 key 时生成强随机 key
                    string userKey = txtApiKey.Text;
                    WebUIapiKey = string.IsNullOrWhiteSpace(userKey)
                        ? SecurityServices.GenerateApiKey()
                        : userKey;
                    config["listen-port"] = $@":{numWebUiPort.Value}";
                }
                else
                {
                    // 本地模式（P4-1）：不再用可预测的计算机名 MD5。
                    // 优先沿用 DPAPI 解密出的自用 key（保证重启稳定），否则生成新的强随机 key。
                    string existingKey = SecurityServices.Unprotect(guiSettingsFromDisk.ApiKeyProtected);
                    WebUIapiKey = string.IsNullOrEmpty(existingKey)
                        ? SecurityServices.GenerateApiKey()
                        : existingKey;
                    config["listen-port"] = $@"127.0.0.1:{numWebUiPort.Value}";
                    if (txtApiKey.Text != "请输入密钥") oldApiKeyForGui = txtApiKey.Text;
                }
                config["api-key"] = WebUIapiKey;

                // P5-4：Sub-Store 启停与端口（关闭时写空串 → 内核不启动 sub-store）
                config["sub-store-port"] = (chkSubStoreEnable != null && chkSubStoreEnable.Checked)
                    ? $@":{numSubStorePort.Value}" : "";
                if (txtSubStorePath != null && !string.IsNullOrWhiteSpace(txtSubStorePath.Text))
                    config["sub-store-path"] = txtSubStorePath.Text.Trim();
                if (txtSubStoreSyncCron != null && !string.IsNullOrWhiteSpace(txtSubStoreSyncCron.Text))
                    config["sub-store-sync-cron"] = txtSubStoreSyncCron.Text.Trim();
                if (txtSubStoreProduceCron != null && !string.IsNullOrWhiteSpace(txtSubStoreProduceCron.Text))
                    config["sub-store-produce-cron"] = txtSubStoreProduceCron.Text.Trim();
                if (txtSubStorePushService != null && !string.IsNullOrWhiteSpace(txtSubStorePushService.Text))
                    config["sub-store-push-service"] = txtSubStorePushService.Text.Trim();

                // P5-3：通知渠道（Apprise），非空才写
                if (txtAppriseServer != null)
                {
                    if (!string.IsNullOrWhiteSpace(txtAppriseServer.Text)) config["apprise-api-server"] = txtAppriseServer.Text.Trim();
                    if (!string.IsNullOrWhiteSpace(txtNotifyTitle.Text)) config["notify-title"] = txtNotifyTitle.Text.Trim();
                    // recipient-url 逐行解析（渠道 URL 可能含逗号，按行切分）
                    List<string> recipients = new List<string>();
                    foreach (string line in txtRecipients.Lines)
                    {
                        string r = line.Trim();
                        if (r.Length > 0 && !r.StartsWith("#", StringComparison.Ordinal) && !recipients.Contains(r))
                            recipients.Add(r);
                    }
                    if (recipients.Count > 0) config["recipient-url"] = recipients;
                }

                string githubRawPrefix = "https://raw.githubusercontent.com/";
                bool autoSelectGithubProxy = string.Equals(cboGitHubProxy.Text, "自动选择", StringComparison.OrdinalIgnoreCase);

                if (githubProxyCheck && autoSelectGithubProxy)
                {
                    // 创建不包含"自动选择"的代理列表
                    List<string> proxyItems = new List<string>();
                    for (int j = 0; j < cboGitHubProxy.Items.Count; j++)
                    {
                        string proxyItem = cboGitHubProxy.Items[j].ToString();
                        if (proxyItem != "自动选择")
                            proxyItems.Add(proxyItem);
                    }

                    // 随机打乱列表顺序
                    Random random = new Random();
                    proxyItems = proxyItems.OrderBy(x => random.Next()).ToList();

                    // 异步检测可用代理
                    githubProxyURL = await DetectGitHubProxyAsync(proxyItems);
                }
                else if (!autoSelectGithubProxy && !string.IsNullOrWhiteSpace(cboGitHubProxy.Text))
                {
                    // 修复：以前未做空值/非法值校验，cbo 为空时会写出 "https:///" 破坏 github-proxy
                    string proxyHost = NormalizeGithubProxyHost(cboGitHubProxy.Text);
                    githubProxyURL = string.IsNullOrEmpty(proxyHost) ? "" : $"https://{proxyHost}/";
                }
                else
                {
                    githubProxyURL = "";
                }
                config["github-proxy"] = githubProxyURL;

                // 保存sub-urls列表
                List<string> subUrls = new List<string>();
                string allyamlFilePath = System.IO.Path.Combine(executablePath, "output", "all.yaml");
                if (System.IO.File.Exists(allyamlFilePath))
                {
                    subUrls.Add($"http://127.0.0.1:{numWebUiPort.Value}/all.yaml");
                    Log("已加载上次测试结果。");
                }

                if (!string.IsNullOrEmpty(txtSubscriptionUrls.Text))
                {
                    subUrls.AddRange(txtSubscriptionUrls.Text.Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries).ToList());
                    // 处理URLs
                    for (int i = 0; i < subUrls.Count; i++)
                    {
                        if (subUrls[i].StartsWith(githubRawPrefix) && !string.IsNullOrEmpty(githubProxyURL))
                        {
                            // 替换为代理 URL 格式
                            //subUrls[i] = githubProxyURL + githubRawPrefix + subUrls[i].Substring(githubRawPrefix.Length);
                            // 使用subs-check内置github-proxy参数
                            subUrls[i] = githubRawPrefix + subUrls[i].Substring(githubRawPrefix.Length);
                        }
                    }
                }

                config["sub-urls"] = subUrls;

                // 远程订阅清单：内核每轮自动拉取并合并去重（复用 resolveSubUrls）
                config["sub-urls-remote"] = remoteSubUrls;

                // 处理配置文件下载与配置
                if (cboClashOverride.Text.Contains("[内置]"))
                {
                    // 确定文件名和下载URL
                    string fileName;
                    string downloadFilePath;
                    string downloadUrl;
                    string displayName;

                    if (cboClashOverride.Text.Contains("[内置]布丁狗"))
                    {
                        fileName = "bdg.yaml";
                        displayName = "[内置]布丁狗的订阅转换";
                        downloadUrl = "https://raw.githubusercontent.com/cmliu/ACL4SSR/main/yaml/bdg.yaml";
                    }
                    else // [内置]ACL4SSR
                    {
                        fileName = "ACL4SSR_Online_Full.yaml";
                        displayName = "[内置]ACL4SSR_Online_Full";
                        downloadUrl = "https://raw.githubusercontent.com/beck-8/override-hub/main/yaml/ACL4SSR_Online_Full.yaml";
                    }

                    // 确保output文件夹存在
                    string outputFolderPath = Path.Combine(executablePath, "output");
                    if (!Directory.Exists(outputFolderPath))
                    {
                        Directory.CreateDirectory(outputFolderPath);
                    }

                    // 确定文件完整路径
                    downloadFilePath = Path.Combine(outputFolderPath, fileName);
                    if (!File.Exists(downloadFilePath)) await ProcessComboBox5Selection();

                    // 检查文件是否存在
                    if (!File.Exists(downloadFilePath))
                    {
                        Log($"{displayName} 覆写配置文件 未找到，将使用在线版本。");
                        config["mihomo-overwrite-url"] = githubProxyURL + downloadUrl;
                    }
                    else
                    {
                        Log($"{displayName} 覆写配置文件 加载成功。");
                        config["mihomo-overwrite-url"] = $"http://127.0.0.1:{numWebUiPort.Value}/{fileName}";
                    }
                }
                else if (cboClashOverride.Text.StartsWith(githubRawPrefix)) config["mihomo-overwrite-url"] = githubProxyURL + cboClashOverride.Text;
                else config["mihomo-overwrite-url"] = cboClashOverride.Text != "" ? cboClashOverride.Text : $"http://127.0.0.1:{numWebUiPort.Value}/ACL4SSR_Online_Full.yaml";
                
                config["rename-node"] = chkIpQuery.Checked;//以节点IP查询位置重命名节点
                config["media-check"] = chkMediaCheck.Checked;//是否开启流媒体检测
                config["print-progress"] = false;//是否显示进度
                config["sub-urls-retry"] = 3;//重试次数(获取订阅失败后重试次数)

                // P5-1 高阶检测项：留空则不写入，沿用内核默认值 / more.yaml 中的自定义值
                if (txtNodeTypes != null)
                {
                    var nodeTypes = ParseTokenList(txtNodeTypes.Text);
                    if (nodeTypes.Count > 0) config["node-type"] = nodeTypes;
                }
                if (txtPlatforms != null)
                {
                    var platforms = ParseTokenList(txtPlatforms.Text);
                    if (platforms.Count > 0) config["platforms"] = platforms;
                }
                if (txtFilterRegex != null)
                {
                    var filters = ParseLineList(txtFilterRegex.Text);
                    if (filters.Count > 0) config["filter"] = filters;
                }
                if (numKeepDays != null && numKeepDays.Value > 0)
                {
                    config["keep-days"] = (int)numKeepDays.Value;
                }

                //保存几个成功的节点，为0代表不限制 
                if (chkKeepCount.Checked) config["success-limit"] = (int)numKeepCount.Value;
                else config["success-limit"] = 0;

                // 使用YamlDotNet序列化配置
                var serializer = new YamlDotNet.Serialization.SerializerBuilder()
                    .WithIndentedSequences()  // 使序列化结果更易读
                    .Build();

                string yamlContent = serializer.Serialize(config);

                // 确保配置目录存在
                string configDirPath = Path.GetDirectoryName(configFilePath);
                if (!Directory.Exists(configDirPath))
                    Directory.CreateDirectory(configDirPath);

                string moreYamlPath = Path.Combine(configDirPath, "more.yaml");
                if (File.Exists(moreYamlPath))
                {
                    // 读取more.yaml的内容
                    string moreYamlContent = File.ReadAllText(moreYamlPath);

                    // 确保more.yaml内容以换行开始
                    if (!moreYamlContent.StartsWith("\n") && !moreYamlContent.StartsWith("\r\n"))
                    {
                        yamlContent += "\n"; // 添加换行符作为分隔
                    }

                    // 将more.yaml的内容追加到要写入的config.yaml内容后
                    yamlContent += moreYamlContent;

                    Log($"已将补充参数配置 more.yaml 内容追加到配置文件");
                }
                // 写入YAML文件（带备份与失败回滚，避免损坏存量配置）
                bool configWritten = ConfigFileGuard.WriteWithBackup(configFilePath, yamlContent);
                if (!configWritten)
                {
                    Log("配置文件写入失败，已从备份恢复，原配置未受影响。", true);
                    MessageBox.Show("配置文件写入失败，已尝试从备份恢复。请检查磁盘空间或文件权限。", "写入失败",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // GUI 自用状态写入独立文件（内核不识别这些字段，避免配置漂移）
                var guiSettings = new GuiSettings
                {
                    SubscheckVersion = 当前subsCheck版本号,
                    GuiAuto = chkAutoStart.Checked,
                    OldApiKey = oldApiKeyForGui,
                    // P4-1：GUI 侧只保存 DPAPI 密文；明文在 config.yaml 供内核读取
                    ApiKeyProtected = SecurityServices.Protect(WebUIapiKey)
                };
                GuiSettingsStore.Save(executablePath, guiSettings);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"保存配置文件时发生错误: {ex.Message}", "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (btnAdvancedToggle.Text == "高级设置∧")
            {
                btnAdvancedToggle.Text = "高级设置∨";
                grpNodeOptions.Visible = false;
            }
            else
            {
                btnAdvancedToggle.Text = "高级设置∧";
                grpNodeOptions.Visible = true;
            }
            判断保存类型();
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            btnKernelStartStop.Enabled = false;
            if (btnKernelStartStop.Text == "启动内核") 
            {
                if (chkEnableApiKey.Checked && txtApiKey.Text == "请输入密钥")
                {
                    MessageBox.Show("您已启用WebUI，请设置WebUI API密钥！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                run = 1;
                if (btnCopySubscription.Enabled==false)
                {
                    string executablePath = Path.GetDirectoryName(Application.ExecutablePath);
                    string allyamlFilePath = Path.Combine(executablePath, "output", "all.yaml");
                    btnCopySubscription.Enabled = File.Exists(allyamlFilePath);
                }

                numConcurrency.Enabled = false;
                numIntervalMinutes.Enabled = false;
                txtCron.Enabled = false;
                numTimeoutMs.Enabled = false;
                numMinSpeedKb.Enabled = false;
                numSpeedSeconds.Enabled = false;
                numWebUiPort.Enabled = false;
                numSubStorePort.Enabled = false;
                cboSaveMethod.Enabled = false;
                txtSubscriptionUrls.Enabled = false;
                SetP3ControlsEnabled(false);
                if (chkEnableApiKey.Checked) btnOpenWebUi.Enabled = true;
                btnKernelStartStop.Text = "停止内核";
                //tmrDaily.Enabled = true;
                // 清空 rtbLog
                rtbLog.Clear();
                await KillNodeProcessAsync();
                await SaveConfig();

                if (run == 1) 
                {
                    // 更新菜单项的启用状态
                    startMenuItem.Enabled = false;
                    stopMenuItem.Enabled = true;

                    // 清空 rtbLog
                    //rtbLog.Clear();

                    trayIcon.Text = "SubSieve: 已就绪";

                    // 启动 subs-check.exe 程序
                    StartSubsCheckProcess();
                }
            }
            else
            {
                run = 0;
                Log("任务停止");
                SetP3Progress(0);
                grpLog.Text = "实时日志";
                trayIcon.Text = "SubSieve: 未运行";
                // 停止 subs-check.exe 程序
                StopSubsCheckProcess();
                // 结束 Sub-Store
                await KillNodeProcessAsync();
                if (chkEnableApiKey.Checked) ReadConfig();
                btnCopySubscription.Enabled = false;
                numConcurrency.Enabled = true;
                numIntervalMinutes.Enabled = true;
                txtCron.Enabled = true;
                numTimeoutMs.Enabled = true;
                numMinSpeedKb.Enabled = true;
                numSpeedSeconds.Enabled = true;
                numWebUiPort.Enabled = true;
                numSubStorePort.Enabled = true;
                cboSaveMethod.Enabled = true;
                txtSubscriptionUrls.Enabled = true;
                SetP3ControlsEnabled(true);
                btnOpenWebUi.Enabled = false;
                btnKernelStartStop.Text = "启动内核";
                //tmrDaily.Enabled = false;
                // 更新菜单项的启用状态
                startMenuItem.Enabled = true;
                stopMenuItem.Enabled = false;
            }
            if (downloading == 0) btnKernelStartStop.Enabled = true;
        }

        private async Task DownloadSubsCheckEXE()
        {
            btnKernelStartStop.Enabled = false;
            downloading = 1;
            try
            {
                Log("正在检查网络连接...");

                // 首先检查是否有网络连接
                if (!IsNetworkAvailable())
                {
                    Log("网络连接不可用，无法下载核心文件。", true);
                    MessageBox.Show("缺少 subs-check.exe 核心文件。\n\n您可以前往 https://github.com/beck-8/subs-check/releases 自行下载！",
                        "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var result = await 获取版本号("https://api.github.com/repos/beck-8/subs-check/releases/latest", true);
                if (result.Item1 != "未知版本") 
                {
                    // 创建不使用系统代理的 HttpClientHandler
                    HttpClientHandler handler = new HttpClientHandler
                    {
                        UseProxy = false,
                        Proxy = null
                    };

                    // 使用自定义 handler 创建 HttpClient
                    using (HttpClient client = new HttpClient(handler)) 
                    {
                        try
                        {
                            string latestVersion = result.Item1;
                            JArray assets = result.Item2;
                            Log($"subs-check.exe 最新版本为: {latestVersion} ");

                            // 根据当前系统架构动态匹配内核包（不再写死 i386）
                            string archiveName;
                            try
                            {
                                archiveName = KernelPackageResolver.GetArchiveFileName();
                            }
                            catch (PlatformNotSupportedException ex)
                            {
                                Log(ex.Message, true);
                                MessageBox.Show(ex.Message, "不支持的系统", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }

                            string downloadUrl = null;
                            string checksumUrl = null;
                            Log($"当前系统架构匹配的内核包: {archiveName}");

                            foreach (var asset in assets)
                            {
                                string assetName = asset["name"] != null ? asset["name"].ToString() : string.Empty;
                                if (string.Equals(assetName, archiveName, StringComparison.OrdinalIgnoreCase))
                                {
                                    downloadUrl = asset["browser_download_url"].ToString();
                                }
                                else if (assetName.IndexOf("checksums.txt", StringComparison.OrdinalIgnoreCase) >= 0)
                                {
                                    checksumUrl = asset["browser_download_url"].ToString();
                                }
                            }

                            if (downloadUrl != null)
                            {
                                string 代理下载链接 = githubProxyURL + downloadUrl;
                                string 原生下载链接 = 代理下载链接;
                                // 计算"https://"在下载链接中出现的次数
                                int httpsCount = 0;
                                int lastIndex = -1;
                                int currentIndex = 0;

                                // 查找所有"https://"出现的位置
                                while ((currentIndex = 代理下载链接.IndexOf("https://", currentIndex)) != -1)
                                {
                                    httpsCount++;
                                    lastIndex = currentIndex;
                                    currentIndex += 8; // "https://".Length = 8
                                }

                                // 如果"https://"出现2次或以上，提取最后一个"https://"之后的内容
                                if (httpsCount >= 2 && lastIndex != -1)
                                {
                                    原生下载链接 = 代理下载链接.Substring(lastIndex);
                                }

                                string executablePath = Path.GetDirectoryName(Application.ExecutablePath);

                                // 创建下载请求 - 优化的多级尝试下载逻辑
                                Log("开始下载文件...");
                                bool downloadSuccess = false;
                                string zipFilePath = Path.Combine(executablePath, archiveName);
                                string failureReason = "";

                                // 如果文件已存在，先删除
                                if (File.Exists(zipFilePath)) File.Delete(zipFilePath);

                                // 第一次尝试：使用代理下载链接 + 当前HttpClient(不使用系统代理)
                                try
                                {
                                    Log($"[尝试1/4] 使用代理下载链接：{代理下载链接}");
                                    downloadSuccess = await DownloadFileAsync(client, 代理下载链接, zipFilePath);
                                }
                                catch (Exception ex)
                                {
                                    Log($"[尝试1/4] 失败: {ex.Message}", true);
                                    failureReason = ex.Message;
                                }

                                // 如果第一次尝试失败，且代理链接与原生链接不同，使用原生下载链接尝试
                                if (!downloadSuccess && 代理下载链接 != 原生下载链接)
                                {
                                    try
                                    {
                                        Log($"[尝试2/4] 使用原生下载链接：{原生下载链接}");
                                        downloadSuccess = await DownloadFileAsync(client, 原生下载链接, zipFilePath);
                                    }
                                    catch (Exception ex)
                                    {
                                        Log($"[尝试2/4] 失败: {ex.Message}", true);
                                        failureReason = ex.Message;
                                    }
                                }

                                // 如果前面的尝试都失败，创建使用系统代理的HttpClient再次尝试
                                if (!downloadSuccess)
                                {
                                    try
                                    {
                                        Log("[尝试3/4] 使用系统代理 + 代理下载链接");
                                        using (HttpClient proxyClient = new HttpClient())
                                        {
                                            proxyClient.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win32; x86) AppleWebKit/537.36 (KHTML, like Gecko) SubSieve/1.0.0");
                                            proxyClient.Timeout = TimeSpan.FromSeconds(30);

                                            downloadSuccess = await DownloadFileAsync(proxyClient, 代理下载链接, zipFilePath);
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        Log($"[尝试3/4] 失败: {ex.Message}", true);
                                        failureReason = ex.Message;
                                    }

                                    // 最后一次尝试：使用系统代理 + 原生链接（如果不同）
                                    if (!downloadSuccess && 代理下载链接 != 原生下载链接)
                                    {
                                        try
                                        {
                                            Log("[尝试4/4] 使用系统代理 + 原生下载链接");
                                            using (HttpClient proxyClient = new HttpClient())
                                            {
                                                proxyClient.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win32; x86) AppleWebKit/537.36 (KHTML, like Gecko) SubSieve/1.0.0");
                                                proxyClient.Timeout = TimeSpan.FromSeconds(30);

                                                downloadSuccess = await DownloadFileAsync(proxyClient, 原生下载链接, zipFilePath);
                                            }
                                        }
                                        catch (Exception ex)
                                        {
                                            Log($"[尝试4/4] 失败: {ex.Message}", true);
                                            failureReason = ex.Message;
                                        }
                                    }
                                }

                                if (downloadSuccess)
                                {
                                    // SHA-256 完整性校验：拉取官方 checksums.txt 并比对。
                                    // 拉不到校验文件 -> 警告后放行（兼容性降级）；
                                    // 校验值不匹配 -> 视为损坏/被篡改，拒绝解压。
                                    bool checksumOk = false;
                                    if (!string.IsNullOrEmpty(checksumUrl))
                                    {
                                        try
                                        {
                                            Log("正在获取官方校验文件 checksums.txt ...");
                                            string checksumText = await client.GetStringAsync(checksumUrl);
                                            string expectedHash = ChecksumHelper.ParseHash(checksumText, archiveName);
                                            if (string.IsNullOrEmpty(expectedHash))
                                            {
                                                Log("校验文件中未找到对应条目，跳过校验。", true);
                                                checksumOk = true;
                                            }
                                            else if (ChecksumHelper.Matches(zipFilePath, expectedHash))
                                            {
                                                Log("SHA-256 校验通过。");
                                                checksumOk = true;
                                            }
                                            else
                                            {
                                                Log("SHA-256 校验失败：文件与官方校验值不符，已拒绝安装。", true);
                                                MessageBox.Show("内核压缩包 SHA-256 校验失败，可能是下载损坏或文件被篡改，已取消安装。\n请更换网络或 GitHub 代理后重试。",
                                                    "校验失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                            }
                                        }
                                        catch (Exception ex)
                                        {
                                            Log($"获取校验文件失败（{ex.Message}），跳过校验继续安装。", true);
                                            checksumOk = true;
                                        }
                                    }
                                    else
                                    {
                                        Log("未找到校验文件，跳过 SHA-256 校验。", true);
                                        checksumOk = true;
                                    }

                                    if (checksumOk)
                                    {
                                        Log("下载完成，正在解压文件...");
                                        bool extracted = ExtractSubsCheckExe(zipFilePath, executablePath);
                                        if (extracted)
                                        {
                                            当前subsCheck版本号 = latestVersion;
                                            Log($"subs-check.exe {当前subsCheck版本号} 已就绪！");
                                            await SaveConfig(false);
                                        }
                                    }
                                }
                                else
                                {
                                    // 所有尝试都失败
                                    Log($"所有下载尝试均失败，最后错误: {failureReason}", true);
                                    MessageBox.Show($"下载 subs-check.exe 失败，请检查网络连接后重试。\n\n可尝试更换 Github Proxy 后，点击「检查更新」>「更新内核」。\n或前往 https://github.com/beck-8/subs-check/releases 自行下载！",
                                        "下载失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    SetP3Progress(0);
                                }
                            }
                            else
                            {
                                Log($"无法找到适用于当前架构（{archiveName}）的下载链接。", true);
                                MessageBox.Show($"未能找到适用于当前系统的 subs-check.exe 内核包（{archiveName}）。\n\n可尝试更换 Github Proxy 后，点击「检查更新」>「更新内核」。\n或前往 https://github.com/beck-8/subs-check/releases 自行下载！",
                                    "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                        }
                        catch (Exception ex)
                        {
                            Log($"下载过程中出错: {ex.Message}", true);
                            MessageBox.Show($"下载 subs-check.exe 时出错: {ex.Message}\n\n可尝试更换 Github Proxy 后，点击「检查更新」>「更新内核」。\n或前往 https://github.com/beck-8/subs-check/releases 自行下载！",
                                "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }               
            }
            catch (Exception ex)
            {
                Log($"初始化下载过程出错: {ex.Message}", true);
                MessageBox.Show($"下载准备过程出错: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            btnKernelStartStop.Enabled = true;
            downloading = 0;
        }

        /// <summary>
        /// 从压缩包中提取 subs-check.exe（单一解压入口，避免重复解压）。
        /// 采用临时文件 + 原子替换，降低半写入导致内核损坏的风险。
        /// </summary>
        private bool ExtractSubsCheckExe(string zipFilePath, string executablePath)
        {
            try
            {
                using (System.IO.Compression.ZipArchive archive = System.IO.Compression.ZipFile.OpenRead(zipFilePath))
                {
                    System.IO.Compression.ZipArchiveEntry exeEntry = archive.Entries.FirstOrDefault(
                        entry => string.Equals(entry.Name, KernelPackageResolver.ExeEntryName, StringComparison.OrdinalIgnoreCase));

                    if (exeEntry == null)
                    {
                        Log("无法在压缩包中找到 subs-check.exe 文件。", true);
                        return false;
                    }

                    string exeFilePath = Path.Combine(executablePath, KernelPackageResolver.ExeEntryName);
                    string tempPath = exeFilePath + ".tmp";

                    if (File.Exists(tempPath))
                    {
                        File.Delete(tempPath);
                    }

                    exeEntry.ExtractToFile(tempPath);

                    if (File.Exists(exeFilePath))
                    {
                        File.Delete(exeFilePath);
                    }
                    File.Move(tempPath, exeFilePath);

                    return true;
                }
            }
            catch (Exception ex)
            {
                Log($"解压内核文件失败: {ex.Message}", true);
                return false;
            }
        }

        /// <summary>
        /// 获取最新版本号和对应的下载链接
        /// </summary>
        /// <param name="版本号URL">API请求URL</param>
        /// <param name="是否输出log">是否在日志中输出信息</param>
        /// <returns>包含最新版本号和下载链接的元组</returns>
        private async Task<(string LatestVersion, JArray assets)> 获取版本号(string 版本号URL, bool 是否输出log = false)
        {
            string latestVersion = "未知版本";
            JArray assets = null;

            // 创建不使用系统代理的 HttpClientHandler
            HttpClientHandler handler = new HttpClientHandler
            {
                UseProxy = false,
                Proxy = null
            };

            // 使用自定义 handler 创建 HttpClient
            using (HttpClient client = new HttpClient(handler))
            {
                client.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win32; x86) AppleWebKit/537.36 (KHTML, like Gecko) SubSieve/1.0.0");
                client.Timeout = TimeSpan.FromSeconds(30); // 增加超时时间以适应下载需求

                if (是否输出log) Log("正在获取最新版本 subs-check.exe 内核下载地址...");
                string url = 版本号URL;
                string 备用url = 版本号URL.Replace("api.github.com", "api.github.cmliussss.net");

                HttpResponseMessage response = null;
                string responseBody = null;
                JObject json = null;

                // 先尝试主URL
                try
                {
                    response = await client.GetAsync(url);

                    // 如果主URL请求成功返回有效数据
                    if (response.IsSuccessStatusCode)
                    {
                        responseBody = await response.Content.ReadAsStringAsync();
                        json = JObject.Parse(responseBody);
                        if (是否输出log) Log("成功从主API获取版本信息");
                    }
                    // 如果主URL请求不成功但没有抛出异常
                    else
                    {
                        if (是否输出log) Log($"主API请求失败 HTTP {(int)response.StatusCode}，尝试备用API...");
                        response = await client.GetAsync(备用url);

                        if (response.IsSuccessStatusCode)
                        {
                            responseBody = await response.Content.ReadAsStringAsync();
                            json = JObject.Parse(responseBody);
                            if (是否输出log) Log("成功从备用API获取版本信息");
                        }
                        else
                        {
                            if (是否输出log) Log($"备用API也请求失败: HTTP {(int)response.StatusCode}", true);
                            return (latestVersion, assets); // 两个URL都失败，提前退出
                        }
                    }
                }
                // 捕获网络请求异常（如连接超时、无法解析域名等）
                catch (HttpRequestException ex)
                {
                    if (是否输出log) Log($"主API请求出错: {ex.Message}，尝试备用API...");
                    try
                    {
                        response = await client.GetAsync(备用url);
                        if (response.IsSuccessStatusCode)
                        {
                            responseBody = await response.Content.ReadAsStringAsync();
                            json = JObject.Parse(responseBody);
                            if (是否输出log) Log("成功从备用API获取版本信息");
                        }
                        else
                        {
                            if (是否输出log) Log($"备用API也请求失败: HTTP {(int)response.StatusCode}", true);
                            return (latestVersion, assets); // 备用URL也失败，提前退出
                        }
                    }
                    catch (Exception backupEx)
                    {
                        if (是否输出log) Log($"备用API请求也出错: {backupEx.Message}", true);
                        return (latestVersion, assets); // 连备用URL也异常，提前退出
                    }
                }
                // 捕获JSON解析异常
                catch (Newtonsoft.Json.JsonException ex)
                {
                    if (是否输出log) Log($"解析JSON数据出错: {ex.Message}", true);
                    try
                    {
                        response = await client.GetAsync(备用url);
                        if (response.IsSuccessStatusCode)
                        {
                            responseBody = await response.Content.ReadAsStringAsync();
                            json = JObject.Parse(responseBody);
                            if (是否输出log) Log("成功从备用API获取版本信息");
                        }
                    }
                    catch (Exception backupEx)
                    {
                        if (是否输出log) Log($"备用API请求也出错: {backupEx.Message}", true);
                        return (latestVersion, assets); // 连备用URL也有问题，提前退出
                    }
                }
                // 捕获其他所有异常
                catch (Exception ex)
                {
                    if (是否输出log) Log($"获取版本信息时出现未预期的错误: {ex.Message}", true);
                    try
                    {
                        response = await client.GetAsync(备用url);
                        if (response.IsSuccessStatusCode)
                        {
                            responseBody = await response.Content.ReadAsStringAsync();
                            json = JObject.Parse(responseBody);
                            if (是否输出log) Log("成功从备用URL获取版本信息");
                        }
                    }
                    catch (Exception backupEx)
                    {
                        if (是否输出log) Log($"备用API请求也出错: {backupEx.Message}", true);
                        return (latestVersion, assets); // 连备用URL也有问题，提前退出
                    }
                }

                // 如果成功获取了JSON数据，继续处理
                if (json != null)
                {
                    latestVersion = json["tag_name"].ToString();
                    assets = (JArray)json["assets"];
                }
            }

            return (latestVersion, assets);
        }


        private async void StartSubsCheckProcess()
        {
            try
            {
                // 重置进度条
                SetP3Progress(0);
                grpLog.Text = "实时日志";
                using (MemoryStream ms = new MemoryStream(Properties.Resources.going))
                {
                    trayIcon.Icon = new Icon(ms);
                }

                // 获取当前应用程序目录
                string executablePath = Path.GetDirectoryName(System.Windows.Forms.Application.ExecutablePath);
                string subsCheckPath = Path.Combine(executablePath, "subs-check.exe");

                // 检查是否有其他subs-check.exe进程正在运行，并强制结束它们
                try
                {
                    Process[] processes = Process.GetProcessesByName("subs-check");
                    if (processes.Length > 0)
                    {
                        Log("发现正在运行的subs-check.exe进程，正在强制结束...");
                        foreach (Process process in processes)
                        {
                            // 确保不是当前应用程序的进程
                            if (process != subsCheckProcess)
                            {
                                try
                                {
                                    process.Kill();
                                    process.WaitForExit();
                                    Log($"成功结束subs-check.exe进程(ID: {process.Id})");
                                }
                                catch (Exception ex)
                                {
                                    Log($"结束subs-check.exe进程时出错(ID: {process.Id}): {ex.Message}", true);
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Log($"检查运行中的subs-check.exe进程时出错: {ex.Message}", true);
                }

                // 检查文件是否存在
                if (!File.Exists(subsCheckPath))
                {
                    Log("没有找到 subs-check.exe 文件。", true);
                    await DownloadSubsCheckEXE(); // 使用异步等待
                }

                // 创建进程启动信息
                ProcessStartInfo startInfo = new ProcessStartInfo
                {
                    FileName = subsCheckPath,
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true,
                    WorkingDirectory = executablePath,
                    StandardOutputEncoding = Encoding.UTF8,
                    StandardErrorEncoding = Encoding.UTF8
                };

                // 创建进程
                subsCheckProcess = new Process { StartInfo = startInfo };

                // 设置输出和错误数据接收事件处理
                subsCheckProcess.OutputDataReceived += SubsCheckProcess_OutputDataReceived;
                subsCheckProcess.ErrorDataReceived += SubsCheckProcess_OutputDataReceived;

                // 启动进程
                subsCheckProcess.Start();

                // 开始异步读取输出
                subsCheckProcess.BeginOutputReadLine();
                subsCheckProcess.BeginErrorReadLine();

                // 设置进程退出事件处理
                subsCheckProcess.EnableRaisingEvents = true;
                subsCheckProcess.Exited += SubsCheckProcess_Exited;

                Log($"subs-check.exe {当前subsCheck版本号} 已启动...");
                tmrStatusPoll.Enabled = true;
            }
            catch (Exception ex)
            {
                Log($"启动 subs-check.exe 时出错: {ex.Message}", true);
                btnKernelStartStop.Text = "启动内核";
            }
        }


        private void StopSubsCheckProcess()
        {
            tmrStatusPoll.Enabled = false;
            if (subsCheckProcess != null && !subsCheckProcess.HasExited)
            {
                try
                {
                    // P4-3：先尝试优雅关闭（CloseMainWindow 发 WM_CLOSE），超时后再强杀兜底。
                    // subs-check 是控制台程序通常无主窗口，CloseMainWindow 会返回 false 直接走兜底，
                    // 但保留规范路径，未来内核提供窗口或退出接口时可直接受益。
                    bool graceful = false;
                    try
                    {
                        subsCheckProcess.Refresh();
                        graceful = subsCheckProcess.CloseMainWindow();
                        if (graceful)
                        {
                            graceful = subsCheckProcess.WaitForExit(3000);
                        }
                    }
                    catch (InvalidOperationException)
                    {
                        // 进程在判断期间已退出，视为已停止
                        graceful = true;
                    }

                    if (!graceful && !subsCheckProcess.HasExited)
                    {
                        Log("优雅关闭未生效，超时后强制结束 subs-check.exe", true);
                        subsCheckProcess.Kill();
                        subsCheckProcess.WaitForExit();
                    }
                    Log("subs-check.exe 已停止");
                    trayIcon.Icon = originalNotifyIcon;
                    btnCheckPause.Enabled = false;
                    btnCheckPause.Text = "未启动";
                }
                catch (Exception ex)
                {
                    Log($"停止 subs-check.exe 时出错: {ex.Message}", true);
                }
                finally
                {
                    subsCheckProcess.Dispose();
                    subsCheckProcess = null;
                }
            }
        }
        
        private void SubsCheckProcess_OutputDataReceived(object sender, DataReceivedEventArgs e)
        {
            if (!string.IsNullOrEmpty(e.Data))
            {
                // P4-4：此事件在后台线程触发；窗体关闭/句柄释放后 BeginInvoke 会抛异常，先做保护
                if (!IsHandleCreated || IsDisposed) return;
                BeginInvoke(new Action(() =>
                {
                    // 回调排队到 UI 线程时窗体可能已关闭，再判断一次（线程切换窗口期）
                    if (IsDisposed || !IsHandleCreated) return;
                    // 过滤ANSI转义序列
                    string cleanText = RemoveAnsiEscapeCodes(e.Data);

                    // 从内核启动日志中解析真实版本（首行形如：... INF 当前版本: 1.6.6-910c90d）
                    // 配置文件不一定含 subscheck-version 字段，这里以内核自报版本为准并刷新界面。
                    const string versionMarker = "当前版本:";
                    int vIndex = cleanText.IndexOf(versionMarker, StringComparison.Ordinal);
                    if (vIndex >= 0)
                    {
                        string parsed = cleanText.Substring(vIndex + versionMarker.Length).Trim();
                        // 只取版本号主体，去掉后面可能跟随的空格与多余文本
                        int end = parsed.IndexOfAny(new[] { ' ', '\t', '\r', '\n' });
                        if (end > 0) parsed = parsed.Substring(0, end);
                        if (parsed.Length > 0 && parsed.Length <= 64)
                        {
                            当前subsCheck版本号 = parsed;
                            if (p3StatusVersion != null) p3StatusVersion.Text = "内核 " + parsed;
                            if (p3HeaderStatus != null)
                            {
                                // 保留 " · " 之后的状态文本（空闲/检测中/获取失败）
                                string old = p3HeaderStatus.Text;
                                string suffix = "空闲";
                                int dot = old.IndexOf(" · ", StringComparison.Ordinal);
                                if (dot >= 0 && dot + 3 <= old.Length) suffix = old.Substring(dot + 3);
                                p3HeaderStatus.Text = "内核版本 " + parsed + " · " + suffix;
                            }
                        }
                    }

                    // 检查是否包含"下次检查时间"信息
                    if (cleanText.Contains("下次检查时间:"))
                    {
                        if (btnCopySubscription.Enabled == false)
                        {
                            string executablePath = System.IO.Path.GetDirectoryName(System.Windows.Forms.Application.ExecutablePath);
                            string outputFolderPath = System.IO.Path.Combine(executablePath, "output");
                            if (System.IO.Directory.Exists(outputFolderPath))
                            {
                                string allyamlFilePath = System.IO.Path.Combine(outputFolderPath, "all.yaml");
                                if (System.IO.File.Exists(allyamlFilePath)) btnCopySubscription.Enabled = true;
                            }
                        }
                        // 提取完整的下次检查时间信息
                        int startIndex = cleanText.IndexOf("下次检查时间:");
                        nextCheckTime = cleanText.Substring(startIndex);
                    }

                    if (!cleanText.StartsWith("[GIN]"))
                    {
                        AppendKernelLog(cleanText);
                    }

                    /*
                    // 检查是否是进度信息行
                    if (cleanText.StartsWith("进度: ["))
                    {
                        // 解析百分比
                        int percentIndex = cleanText.IndexOf('%');
                        if (percentIndex > 0)
                        {
                            // 查找百分比前面的数字部分
                            int startIndex = cleanText.LastIndexOfAny(new char[] { ' ', '>' }, percentIndex) + 1;
                            string percentText = cleanText.Substring(startIndex, percentIndex - startIndex);

                            if (double.TryParse(percentText, out double percentValue))
                            {
                                // 更新进度条，将百分比值（0-100）设置给进度条
                                SetP3Progress((int)Math.Round(percentValue));
                            }
                        }

                        // 解析节点信息部分（例如：(12/6167) 可用: 0）
                        int infoStartIndex = cleanText.IndexOf('(');
                        if (infoStartIndex > 0)
                        {
                            string fullNodeInfo = cleanText.Substring(infoStartIndex);

                            // 提取最重要的信息：节点数量和可用数量
                            int endIndex = fullNodeInfo.IndexOf("2025-"); // 查找日期部分开始位置
                            if (endIndex > 0)
                            {
                                nodeInfo = fullNodeInfo.Substring(0, endIndex).Trim();
                            }
                            else
                            {
                                // 如果找不到日期部分，则取前30个字符
                                nodeInfo = fullNodeInfo.Length > 30 ? fullNodeInfo.Substring(0, 30) + "..." : fullNodeInfo;
                            }

                            grpLog.Text = "实时日志 " + nodeInfo;

                            // 确保通知图标文本不超过63个字符
                            string notifyText = "SubSieve: " + nodeInfo;
                            if (notifyText.Length > 63)
                            {
                                notifyText = notifyText.Substring(0, 60) + "...";
                            }
                            trayIcon.Text = notifyText;
                        }

                        // 更新lastProgressLine，但不向richTextBox添加文本
                        lastProgressLine = cleanText;
                    }
                    else
                    {
                        // 如果不是进度行，则添加到日志中
                        rtbLog.AppendText(cleanText + "\r\n");
                        // 滚动到最底部
                        rtbLog.SelectionStart = rtbLog.Text.Length;
                        rtbLog.ScrollToCaret();
                    }
                    */
                }));
            }
        }


        // 过滤ANSI转义序列（逻辑见 CoreServices.LogTextService）
        private string RemoveAnsiEscapeCodes(string input)
        {
            return LogTextService.RemoveAnsiEscapeCodes(input);
        }

        private void SubsCheckProcess_Exited(object sender, EventArgs e)
        {
            // P4-4：进程退出事件来自后台线程，窗体关闭后 BeginInvoke 会抛异常
            if (!IsHandleCreated || IsDisposed) return;
            BeginInvoke(new Action(() =>
            {
                if (IsDisposed || !IsHandleCreated) return;
                Log("subs-check.exe 已退出");
                btnKernelStartStop.Text = "启动内核";

                // 更新菜单项的启用状态
                startMenuItem.Enabled = true;
                stopMenuItem.Enabled = false;

                // 重新启用控件
                numConcurrency.Enabled = true;
                numIntervalMinutes.Enabled = true;
                numTimeoutMs.Enabled = true;
                numMinSpeedKb.Enabled = true;
                numSpeedSeconds.Enabled = true;
                numWebUiPort.Enabled = true;
                txtSubscriptionUrls.Enabled = true;
                SetP3ControlsEnabled(true);
            }));
        }

        /// <summary>
        /// 获取本地局域网IP地址，如果有多个则让用户选择
        /// </summary>
        /// <returns>用户选择的IP地址，如果未选择则返回127.0.0.1</returns>
        private string GetLocalLANIP()
        {
            try
            {
                // 获取所有网卡的IP地址
                List<string> lanIPs = new List<string>();

                // 获取所有网络接口
                foreach (System.Net.NetworkInformation.NetworkInterface ni in System.Net.NetworkInformation.NetworkInterface.GetAllNetworkInterfaces())
                {
                    // 排除loopback、虚拟网卡和非活动网卡
                    if (ni.NetworkInterfaceType != System.Net.NetworkInformation.NetworkInterfaceType.Loopback &&
                        ni.OperationalStatus == System.Net.NetworkInformation.OperationalStatus.Up)
                    {
                        // 获取该网卡的所有IP地址
                        foreach (System.Net.NetworkInformation.UnicastIPAddressInformation ip in ni.GetIPProperties().UnicastAddresses)
                        {
                            // 只添加IPv4地址且不是回环地址
                            if (ip.Address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork &&
                                !System.Net.IPAddress.IsLoopback(ip.Address))
                            {
                                lanIPs.Add(ip.Address.ToString());
                            }
                        }
                    }
                }

                // 如果没有找到任何IP地址，返回本地回环地址
                if (lanIPs.Count == 0)
                {
                    return "127.0.0.1";
                }
                // 如果只找到一个IP地址，直接返回
                else if (lanIPs.Count == 1)
                {
                    return lanIPs[0];
                }
                // 如果有多个IP地址，让用户选择
                else
                {
                    // 创建选择窗口
                    Form selectForm = new Form();
                    selectForm.Text = "选择局域网IP地址";
                    selectForm.StartPosition = FormStartPosition.CenterParent;
                    /*
                    selectForm.Width = 520;  // 保持宽度
                    selectForm.Height = 320; // 增加高度以容纳额外的警告标签
                    selectForm.FormBorderStyle = FormBorderStyle.FixedDialog;
                    */
                    selectForm.AutoSize = true;  // 启用自动大小调整
                    selectForm.AutoSizeMode = AutoSizeMode.GrowAndShrink;  // 根据内容调整大小
                    selectForm.FormBorderStyle = FormBorderStyle.FixedSingle;  // 使用固定但可调整的边框
                    selectForm.ShowIcon = false;
                    selectForm.MaximizeBox = false;
                    selectForm.MinimizeBox = false;

                    // 添加说明标签
                    Label label = new Label();
                    label.Text = "发现多个局域网IP地址：\n\n" +
                                 "· 仅在本机访问：直接点击【取消】，将使用127.0.0.1\n\n" +
                                 "· 局域网内其他设备访问：请在下面列表中选择一个正确的局域网IP";
                    label.Location = new Point(15, 10);
                    label.AutoSize = true;
                    label.MaximumSize = new Size(380, 0); // 设置最大宽度，允许自动换行
                    selectForm.Controls.Add(label);

                    // 计算标签高度以正确放置列表框
                    int labelHeight = label.Height + 20;

                    // 添加IP地址列表框
                    ListBox listBox = new ListBox();
                    listBox.Location = new Point(15, labelHeight);
                    listBox.Width = 380;
                    listBox.Height = 130; // 保持列表框高度
                    foreach (string ip in lanIPs)
                    {
                        listBox.Items.Add(ip);
                    }
                    // 查找非".1"结尾的IP地址，如果所有IP都以".1"结尾，则使用第一个IP
                    int selectedIndex = 0;
                    for (int i = 0; i < lanIPs.Count; i++)
                    {
                        if (!lanIPs[i].EndsWith(".1"))
                        {
                            selectedIndex = i;
                            break;
                        }
                    }

                    // 设置选中的索引
                    listBox.SelectedIndex = selectedIndex;
                    selectForm.Controls.Add(listBox);

                    // 添加警告标签（放在列表框下方）
                    Label warningLabel = new Label();
                    warningLabel.Text = "注意：选择错误的IP会导致局域网内其他设备无法访问。\n\n　　　推荐您可以先尝试使用非“.1”结尾的IP！";
                    warningLabel.Location = new Point(15, labelHeight + listBox.Height + 10);
                    warningLabel.AutoSize = true;
                    warningLabel.ForeColor = Color.Red; // 警告文本使用红色
                    selectForm.Controls.Add(warningLabel);

                    // 计算按钮位置（居中排布）
                    int buttonY = labelHeight + listBox.Height + warningLabel.Height + 20;
                    int buttonTotalWidth = 75 * 2 + 15; // 两个按钮的宽度加间距
                    int buttonStartX = (selectForm.ClientSize.Width - buttonTotalWidth) / 2;

                    // 添加确定按钮
                    Button okButton = new Button();
                    okButton.Text = "确定";
                    okButton.DialogResult = DialogResult.OK;
                    okButton.Location = new Point(buttonStartX, buttonY);
                    okButton.Width = 75;
                    selectForm.Controls.Add(okButton);
                    selectForm.AcceptButton = okButton;

                    // 添加取消按钮
                    Button cancelButton = new Button();
                    cancelButton.Text = "取消";
                    cancelButton.DialogResult = DialogResult.Cancel;
                    cancelButton.Location = new Point(buttonStartX + 90, buttonY);
                    cancelButton.Width = 75;
                    selectForm.Controls.Add(cancelButton);
                    selectForm.CancelButton = cancelButton;

                    // 显示选择窗口
                    if (selectForm.ShowDialog() == DialogResult.OK)
                    {
                        return listBox.SelectedItem.ToString();
                    }
                    else
                    {
                        return "127.0.0.1"; // 如果用户取消，返回本地回环地址
                    }
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show($"获取局域网IP地址时出错: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return "127.0.0.1";
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                // 订阅地址必须匹配客户端所能解析的格式（与原项目 SubsCheck-Win-GUI 一致）：
                // - v2rayN / Clash Meta 等：只认节点分享链接（V2Ray/base64/URI），
                //   必须用 Sub-Store 产出的 base64.txt（WebUI 静态路由 /base64.txt）。
                //   all.yaml 是 Clash YAML，v2rayN 会“获取成功但导入失败”。
                // - Clash 客户端：用 mihomo.yaml（带分流规则的完整配置）。
                // 两种格式都走 WebUI 端口（默认 8199）的静态路由，稳定且不依赖 Sub-Store 对外端口。
                bool isClash = cboOutputFormat.Text == "Clash";
                // 外部访问用局域网 IP，本机访问用 127.0.0.1
                string host = chkEnableApiKey.Checked ? GetLocalLANIP() : "127.0.0.1";
                string file = isClash ? "mihomo.yaml" : "base64.txt";
                string url = $"http://{host}:{numWebUiPort.Value}/{file}";

                // 将URL复制到剪贴板
                Clipboard.SetText(url);
                btnCopySubscription.Text = "复制成功";
                tmrCopyReset.Enabled = true;
                Log($"订阅地址已复制：{url}（{(isClash ? "Clash mihomo.yaml" : "V2Ray base64.txt")}，兼容 v2rayN）");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"复制到剪贴板时出错：{ex.Message}", "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            btnCopySubscription.Text = "复制订阅";
        }

        private void comboBox3_Leave(object sender, EventArgs e)
        {
            // 检查是否有内容
            if (string.IsNullOrWhiteSpace(cboGitHubProxy.Text)) 
            {
                cboGitHubProxy.Text = "自动选择";
                return;
            }

            string input = cboGitHubProxy.Text.Trim();

            // 检查是否存在 "://" 协议部分
            int protocolIndex = input.IndexOf("://");
            if (protocolIndex >= 0)
            {
                // 保留 "://" 之后的内容
                input = input.Substring(protocolIndex + 3);
            }

            // 检查是否存在 "/" 路径部分
            int pathIndex = input.IndexOf('/');
            if (pathIndex >= 0)
            {
                // 只保留 "/" 之前的域名部分
                input = input.Substring(0, pathIndex);
            }

            // 更新 cboGitHubProxy 的文本
            cboGitHubProxy.Text = input;
        }

        private void 判断保存类型()
        {
            // P3：不再依赖 btnAdvancedToggle.Text 作为隐式开关，只按保存方式决定显示哪个参数面板
            string method = (cboSaveMethod.Text ?? "").Trim();
            grpGist.Visible = method.Equals("gist", StringComparison.OrdinalIgnoreCase);
            grpR2.Visible = method.Equals("r2", StringComparison.OrdinalIgnoreCase);
            grpWebDav.Visible = method.Equals("webdav", StringComparison.OrdinalIgnoreCase);
            if (p3S3Card != null) p3S3Card.Visible = method.Equals("s3", StringComparison.OrdinalIgnoreCase);
        }

        private void comboBox1_TextChanged(object sender, EventArgs e)
        {
            判断保存类型();
        }

        private void textBox3_Enter(object sender, EventArgs e)
        {
            txtGithubToken.PasswordChar = '\0';
            txtWorkerToken.PasswordChar = '\0';
            txtWebDavPassword.PasswordChar = '\0';
        }

        private void textBox3_Leave(object sender, EventArgs e)
        {
            txtGithubToken.PasswordChar = '*';
            txtWorkerToken.PasswordChar = '*';
            txtWebDavPassword.PasswordChar = '*';
        }

        private void textBox10_Enter(object sender, EventArgs e)
        {
            txtApiKey.PasswordChar = '\0';
            if (txtApiKey.Text == "请输入密钥")
            {
                txtApiKey.Text = "";
                txtApiKey.ForeColor = Color.Black;
            }
        }

        private void textBox10_Leave(object sender, EventArgs e)
        {
            
            if (txtApiKey.Text == "")
            {
                txtApiKey.PasswordChar = '\0';
                txtApiKey.Text = "请输入密钥";
                txtApiKey.ForeColor = Color.Gray;
            }
            else
            {
                txtApiKey.ForeColor = Color.Black;
                txtApiKey.PasswordChar = '*';
            }
        }

        private void textBox7_Leave(object sender, EventArgs e)
        {
            // 检查是否有内容
            if (string.IsNullOrWhiteSpace(txtWorkerUrl.Text))
                return;

            string input = txtWorkerUrl.Text.Trim();

            try
            {
                // 尝试解析为 URI
                Uri uri = new Uri(input);

                // 构建基础 URL (scheme + authority)
                string baseUrl = $"{uri.Scheme}://{uri.Authority}";

                // 更新 txtWorkerUrl 的文本为基础 URL
                txtWorkerUrl.Text = baseUrl;
            }
            catch (UriFormatException)
            {
                // 如果输入的不是有效 URI，尝试使用简单的字符串处理
                // 查找双斜杠后的第一个斜杠
                int schemeIndex = input.IndexOf("://");
                if (schemeIndex >= 0)
                {
                    int pathStartIndex = input.IndexOf('/', schemeIndex + 3);
                    if (pathStartIndex >= 0)
                    {
                        // 截取到路径开始之前
                        txtWorkerUrl.Text = input.Substring(0, pathStartIndex);
                    }
                }
            }
        }

        private void Log(string message, bool isError = false)
        {
            string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            string logType = isError ? "ERR" : "INF";
            if (logView != null)
                logView.Append($"{timestamp} {logType} {message}", isError ? P3LogLevel.Error : P3LogLevel.Info);
            else
                rtbLog.AppendText($"{timestamp} {logType} {message}\r\n");
        }

        private void 恢复窗口()
        {
            // 首先显示窗体
            this.Show();

            // 强制停止当前布局逻辑
            this.SuspendLayout();

            // 恢复窗口状态
            this.WindowState = FormWindowState.Normal;

            // 强制重新布局
            this.ResumeLayout(true); // 参数true表示立即执行布局

            // 调用刷新布局的方法
            this.PerformLayout();

            // 处理WindowsForms消息队列中的所有挂起消息
            Application.DoEvents();

            // 激活窗口（使其获得焦点）
            this.Activate();
        }

        private void 隐藏窗口()
        {
            // 隐藏窗体（从任务栏消失）
            this.Hide();

            // 确保通知图标可见（图标为空时用系统图标兜底，避免托盘无图标可点）
            if (trayIcon.Icon == null) trayIcon.Icon = SystemIcons.Application;
            trayIcon.Visible = true;

            // 可选：显示气泡提示
            trayIcon.ShowBalloonTip(1500, "SubSieve", "程序仍在后台运行，点击托盘图标可恢复窗口。", ToolTipIcon.Info);
        }

        private void notifyIcon1_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                // 检查窗口是否可见
                if (this.Visible)
                {
                    // 如果窗口当前可见，则隐藏窗口
                    隐藏窗口();
                }
                else
                {
                    // 如果窗口当前不可见，则恢复窗口
                    恢复窗口();
                }
            }
        }

        // 创建专用方法用于异步检测GitHub代理
        private async Task<string> DetectGitHubProxyAsync(List<string> proxyItems)
        {
            bool proxyFound = false;
            string detectedProxyURL = "";

            Log("检测可用 GitHub 代理...");

            // 遍历随机排序后的代理列表
            foreach (string proxyItem in proxyItems)
            {
                string checkUrl = $"https://{proxyItem}/https://raw.githubusercontent.com/LatteGuy80/SubSieve/main/README.md";
                Log($"正在测试 GitHub 代理: {proxyItem}");
                rtbLog.Refresh();

                try
                {
                    using (HttpClient client = new HttpClient())
                    {
                        client.Timeout = TimeSpan.FromSeconds(5); // 设置5秒超时
                                                                  // 添加User-Agent头，避免被拒绝访问
                        client.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win32; x86) AppleWebKit/537.36 (KHTML, like Gecko) SubSieve/1.0.0");

                        // 使用异步方式
                        HttpResponseMessage response = await client.GetAsync(checkUrl);
                        if (response.IsSuccessStatusCode)
                        {
                            // 找到可用代理
                            detectedProxyURL = $"https://{proxyItem}/";
                            Log($"找到可用 GitHub 代理: {proxyItem}");
                            proxyFound = true;
                            break;
                        }
                    }
                }
                catch (Exception ex)
                {
                    // 记录错误但继续尝试下一个
                    Log($"代理 {proxyItem} 测试失败: {ex.Message}", true);
                    rtbLog.Refresh();
                }
            }

            // 如果没有找到可用的代理
            if (!proxyFound)
            {
                Log("未找到可用的 GitHub 代理，请在高级设置中手动设置。", true);
                MessageBox.Show("未找到可用的 GitHub 代理。\n\n请打开高级设置手动填入一个可用的Github Proxy，或检查您的网络连接。",
                    "代理检测失败",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }

            return detectedProxyURL;
        }

        private async void btnUpdateKernel_Click(object sender, EventArgs e)
        {
            try
            {
                btnUpdateKernel.Enabled = false;
                btnKernelStartStop.Enabled = false;
                // 清空日志
                if (logView != null) logView.Clear(); else rtbLog.Clear();
                Log("开始检查和下载最新版本的 subs-check.exe...");

                // 获取当前应用程序目录
                string executablePath = Path.GetDirectoryName(System.Windows.Forms.Application.ExecutablePath);
                string subsCheckPath = Path.Combine(executablePath, "subs-check.exe");

                // 检查文件是否存在
                if (File.Exists(subsCheckPath))
                {
                    Log($"发现 subs-check.exe，正在删除...");

                    try
                    {
                        // 首先检查是否有进程正在运行
                        Process[] processes = Process.GetProcessesByName("subs-check");
                        if (processes.Length > 0)
                        {
                            Log("发现正在运行的 subs-check.exe 进程，正在强制结束...");
                            foreach (Process process in processes)
                            {
                                try
                                {
                                    process.Kill();
                                    process.WaitForExit();
                                    Log($"成功结束 subs-check.exe 进程(ID: {process.Id})");
                                }
                                catch (Exception ex)
                                {
                                    Log($"结束进程时出错(ID: {process.Id}): {ex.Message}", true);
                                }
                            }
                        }

                        // 删除文件
                        File.Delete(subsCheckPath);
                        Log("成功删除旧版本 subs-check.exe");
                    }
                    catch (Exception ex)
                    {
                        Log($"删除 subs-check.exe 时出错: {ex.Message}", true);
                        MessageBox.Show($"无法删除现有的 subs-check.exe 文件: {ex.Message}\n\n请手动删除后重试，或者检查文件是否被其他程序占用。", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        btnUpdateKernel.Enabled = true;
                        return;
                    }
                }
                else
                {
                    Log("未找到现有的 subs-check.exe 文件，将直接下载最新版本");
                }

                // 检测可用的 GitHub 代理
                if (!string.IsNullOrEmpty(cboGitHubProxy.Text) && cboGitHubProxy.Text == "自动选择")
                {
                    // 创建不包含"自动选择"的代理列表
                    List<string> proxyItems = new List<string>();
                    for (int j = 0; j < cboGitHubProxy.Items.Count; j++)
                    {
                        string proxyItem = cboGitHubProxy.Items[j].ToString();
                        if (proxyItem != "自动选择")
                            proxyItems.Add(proxyItem);
                    }

                    // 随机打乱列表顺序
                    Random random = new Random();
                    proxyItems = proxyItems.OrderBy(x => random.Next()).ToList();

                    // 异步检测可用代理
                    githubProxyURL = await DetectGitHubProxyAsync(proxyItems);

                    // 如果未能找到可用代理，提示用户
                    if (string.IsNullOrEmpty(githubProxyURL))
                    {
                        Log("未能找到可用的 GitHub 代理，下载可能会失败", true);
                    }
                }
                else if (!string.IsNullOrEmpty(cboGitHubProxy.Text))
                {
                    githubProxyURL = $"https://{cboGitHubProxy.Text}/";
                    Log($"使用指定的 GitHub 代理: {cboGitHubProxy.Text}");
                }
                else
                {
                    Log("未设置 GitHub 代理，将尝试直接下载", true);
                }

                // 下载最新版本的 subs-check.exe
                await DownloadSubsCheckEXE();

                // 完成
                Log("内核更新完成！");
            }
            catch (Exception ex)
            {
                Log($"操作过程中出错: {ex.Message}", true);
                MessageBox.Show($"处理过程中出现错误: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnUpdateKernel.Enabled = true;
                btnKernelStartStop.Enabled = true;
            }
        }

        private decimal 订阅端口;
        private decimal SubStore端口;
        private void numericUpDown6_ValueChanged(object sender, EventArgs e)
        {
            // 检查numSubStorePort是否存在并且与numWebUiPort的值相等
            if (numWebUiPort.Value == numSubStorePort.Value)
            {
                // 显示警告消息
                MessageBox.Show("订阅端口 和 Sub-Store端口 不能相同！",
                               "端口冲突",
                               MessageBoxButtons.OK,
                               MessageBoxIcon.Warning);

                // 将numWebUiPort的值恢复为更改前的值
                numWebUiPort.Value = 订阅端口;
                numSubStorePort.Value = SubStore端口;
            }
            else
            {
                // 保存当前值作为下次比较的基准
                订阅端口 = numWebUiPort.Value;
                SubStore端口 = numSubStorePort.Value;
            }
        }

        /// <summary>
        /// 异步检测并强制终止所有程序目录下的output\node.exe进程
        /// </summary>
        private async Task KillNodeProcessAsync()
        {
            try
            {
                Log("检查 node.exe 进程状态...");

                // 获取当前应用程序的执行目录
                string executablePath = Path.GetDirectoryName(Application.ExecutablePath);
                string nodeExePath = Path.Combine(executablePath, "output", "node.exe");

                // 获取所有node.exe进程
                Process[] nodeProcesses = Process.GetProcessesByName("node");

                if (nodeProcesses.Length == 0)
                {
                    Log("未发现运行中的 node.exe 进程");
                    return;
                }

                Log($"发现 {nodeProcesses.Length} 个 node.exe 进程，开始检查并终止匹配路径的进程...");

                int terminatedCount = 0;

                foreach (Process process in nodeProcesses)
                {
                    try
                    {
                        // 使用Task.Run将可能耗时的操作放在后台线程执行
                        string processPath = await Task.Run(() => {
                            try
                            {
                                return process.MainModule?.FileName;
                            }
                            catch (Exception)
                            {
                                return null;
                            }
                        });

                        // 检查是否匹配我们要查找的node.exe路径
                        if (!string.IsNullOrEmpty(processPath) &&
                            processPath.Equals(nodeExePath, StringComparison.OrdinalIgnoreCase))
                        {
                            // 找到匹配的进程，终止它
                            Log($"发现匹配路径的 node.exe 进程(ID: {process.Id})，正在强制结束...");

                            await Task.Run(() => {
                                process.Kill();
                                process.WaitForExit();
                            });

                            Log($"成功结束 node.exe 进程(ID: {process.Id})");
                            terminatedCount++;
                        }
                    }
                    catch (Exception ex)
                    {
                        // 访问进程信息时可能会因为权限问题抛出异常
                        Log($"访问或终止进程(ID: {process.Id})时出错: {ex.Message}", true);
                    }
                }

                if (terminatedCount > 0)
                {
                    Log($"总共终止了 {terminatedCount} 个匹配路径的 node.exe 进程");
                }
                else
                {
                    Log("未发现需要终止的 node.exe 进程");
                }
            }
            catch (Exception ex)
            {
                Log($"检查或终止 node.exe 进程时出错: {ex.Message}", true);
            }
        }

        private async void textBox1_DoubleClick(object sender, EventArgs e)
        {
            if (txtSubscriptionUrls.Enabled)
            {
                // 创建EditURLs窗口的实例
                EditURLs editURLsForm = new EditURLs();

                // 传递当前txtSubscriptionUrls的内容到EditURLs窗口
                editURLsForm.UrlContent = txtSubscriptionUrls.Text + "\n";
                editURLsForm.githubProxys = cboGitHubProxy.Items;
                editURLsForm.githubProxy = cboGitHubProxy.Text;
                // 传递远程订阅清单
                editURLsForm.RemoteUrls = new List<string>(remoteSubUrls);
                // 显示对话框并等待结果
                DialogResult result = editURLsForm.ShowDialog();

                // 如果用户点击了"保存并关闭"按钮（返回DialogResult.OK）
                if (result == DialogResult.OK)
                {
                    // 获取编辑后的内容，按行拆分，过滤空行
                    string[] lines = editURLsForm.UrlContent.Split(
                        new[] { "\r\n", "\r", "\n" },
                        StringSplitOptions.RemoveEmptyEntries);

                    // 去除每行首尾的空白字符
                    for (int i = 0; i < lines.Length; i++)
                    {
                        lines[i] = lines[i].Trim();
                    }

                    // 再次过滤掉空行
                    lines = lines.Where(line => !string.IsNullOrWhiteSpace(line)).ToArray();

                    // 将处理后的内容更新到Form1的txtSubscriptionUrls
                    txtSubscriptionUrls.Text = string.Join(Environment.NewLine, lines);

                    // 读回远程订阅清单
                    remoteSubUrls = editURLsForm.RemoteUrls != null
                        ? SubscriptionService.ParseRemoteList(SubscriptionService.ToText(editURLsForm.RemoteUrls))
                        : new List<string>();

                    await SaveConfig(false);
                    Log($"已保存订阅地址列表（本地 {lines.Length} 条，远程清单 {remoteSubUrls.Count} 条）。");
                }
            }

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (chkIpQuery.Checked == false) chkMediaCheck.Checked = false;
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (chkMediaCheck.Checked == true) chkIpQuery.Checked = true;
        }

        private async void timer3_Tick(object sender, EventArgs e)
        {
            if (btnKernelStartStop.Text == "停止内核") 
            {
                Log("subs-check.exe 运行时满24小时，自动重启清理内存占用。");
                // 停止 subs-check.exe 程序
                StopSubsCheckProcess();
                // 结束 Sub-Store
                await KillNodeProcessAsync();
                // 重新启动 subs-check.exe 程序
                StartSubsCheckProcess();
                numConcurrency.Enabled = false;
                numIntervalMinutes.Enabled = false;
                numTimeoutMs.Enabled = false;
                numMinSpeedKb.Enabled = false;
                numSpeedSeconds.Enabled = false;
                numWebUiPort.Enabled = false;
                numSubStorePort.Enabled = false;
                cboSaveMethod.Enabled = false;
                txtSubscriptionUrls.Enabled = false;
                SetP3ControlsEnabled(false);
                btnKernelStartStop.Text = "停止内核";
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            // 创建 CheckUpdates 窗口实例
            CheckUpdates checkUpdatesForm = new CheckUpdates();

            // 传递必要的数据和状态
            checkUpdatesForm.githubProxys = cboGitHubProxy.Items;
            checkUpdatesForm.githubProxy = cboGitHubProxy.Text;

            checkUpdatesForm.当前subsCheck版本号 = 当前subsCheck版本号;
            checkUpdatesForm.当前GUI版本号 = 当前GUI版本号;
            checkUpdatesForm.最新GUI版本号 = 最新GUI版本号;

            // 为 CheckUpdates 的 btnAdvancedToggle 添加点击事件处理程序
            checkUpdatesForm.FormClosed += (s, args) => {
                // 移除事件处理，避免内存泄漏
                if (checkUpdatesForm.DialogResult == DialogResult.OK)
                {
                    // 如果返回OK结果，表示按钮被点击并需要更新内核
                    btnUpdateKernel_Click(this, EventArgs.Empty);
                }
            };

            // 设置 btnAdvancedToggle 点击后关闭窗口并返回 DialogResult.OK
            // 这需要在 CheckUpdates.cs 中修改 button2_Click 方法

            // 显示 CheckUpdates 窗口
            checkUpdatesForm.ShowDialog();
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            if (chkKeepCount.Checked) numKeepCount.Enabled = true;
            else numKeepCount.Enabled = false;
        }

        private async void comboBox5_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboClashOverride.Text.Contains("[内置]")) await ProcessComboBox5Selection(true);
        }

        private async Task ProcessComboBox5Selection(bool 汇报Log = false)
        {
            // 确定文件名和下载URL
            string fileName;
            string downloadFilePath;
            string downloadUrl;
            string displayName;
            string executablePath = Path.GetDirectoryName(System.Windows.Forms.Application.ExecutablePath);
            if (cboClashOverride.Text.Contains("[内置]布丁狗"))
            {
                fileName = "bdg.yaml";
                displayName = "[内置]布丁狗的订阅转换";
                downloadUrl = "https://raw.githubusercontent.com/cmliu/ACL4SSR/main/yaml/bdg.yaml";
            }
            else // [内置]ACL4SSR
            {
                fileName = "ACL4SSR_Online_Full.yaml";
                displayName = "[内置]ACL4SSR_Online_Full";
                downloadUrl = "https://raw.githubusercontent.com/beck-8/override-hub/main/yaml/ACL4SSR_Online_Full.yaml";
            }

            // 确保output文件夹存在
            string outputFolderPath = Path.Combine(executablePath, "output");
            if (!Directory.Exists(outputFolderPath))
            {
                Directory.CreateDirectory(outputFolderPath);
            }

            // 确定文件完整路径
            downloadFilePath = Path.Combine(outputFolderPath, fileName);

            // 检查文件是否存在
            if (!File.Exists(downloadFilePath))
            {
                Log($"{displayName} 覆写配置文件 未找到，正在下载...");

                // 重置进度条
                SetP3Progress(0);

                // 添加GitHub代理前缀如果有
                string fullDownloadUrl = githubProxyURL + downloadUrl;

                try
                {
                    // 创建不使用系统代理的HttpClientHandler
                    using (HttpClientHandler handler = new HttpClientHandler { UseProxy = false, Proxy = null })
                    using (HttpClient client = new HttpClient(handler))
                    {
                        client.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win32; x86) AppleWebKit/537.36 (KHTML, like Gecko) SubSieve/1.0.0");
                        client.Timeout = TimeSpan.FromSeconds(15); // 设置15秒超时

                        // 先获取文件大小
                        HttpResponseMessage headResponse = await client.SendAsync(new HttpRequestMessage(HttpMethod.Head, fullDownloadUrl));
                        long totalBytes = headResponse.Content.Headers.ContentLength ?? 0;

                        // 如果无法获取文件大小，显示不确定进度
                        if (totalBytes == 0)
                        {
                            Console.WriteLine($"无法获取 {displayName} 文件大小，将显示不确定进度");
                        }

                        // 创建下载请求并获取响应流
                        using (var response = await client.GetAsync(fullDownloadUrl, HttpCompletionOption.ResponseHeadersRead))
                        {
                            if (response.IsSuccessStatusCode)
                            {
                                using (var contentStream = await response.Content.ReadAsStreamAsync())
                                using (var fileStream = new FileStream(downloadFilePath, FileMode.Create, FileAccess.Write, FileShare.None, 8192, true))
                                {
                                    byte[] buffer = new byte[8192];
                                    long totalBytesRead = 0;
                                    int bytesRead;

                                    while ((bytesRead = await contentStream.ReadAsync(buffer, 0, buffer.Length)) > 0)
                                    {
                                        await fileStream.WriteAsync(buffer, 0, bytesRead);
                                        totalBytesRead += bytesRead;

                                        // 更新进度条
                                        if (totalBytes > 0)
                                        {
                                            int progressPercentage = (int)((totalBytesRead * 100) / totalBytes);
                                            // 确保进度值在有效范围内 (0-100)
                                            progressPercentage = Math.Min(100, Math.Max(0, progressPercentage));
                                            SetP3Progress(progressPercentage);
                                        }
                                    }

                                    // 确保进度条显示100%
                                    SetP3Progress(100);
                                }

                                Log($"{displayName} 覆写配置文件 下载成功");
                            }
                            else
                            {
                                Log($"{displayName} 覆写配置文件 下载失败: HTTP {(int)response.StatusCode} {response.ReasonPhrase}", true);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Log($"{displayName} 覆写配置文件 下载失败: {ex.Message}", true);
                    // 出错时重置进度条
                    SetP3Progress(0);
                }
            }
            else
            {
                if (汇报Log) Log($"{displayName} 覆写配置文件 已就绪。");
            }
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            if (numConcurrency.Value > 128)
            {
                string warningMessage =
                    "⚠️ 高并发风险提醒 ⚠️\n\n" +
                    "您设置的并发数值过高，可能导致：\n\n" +
                    "• 运营商判定为异常流量并限制网络\n" +
                    "• 路由器性能压力过大\n" +
                    "• 测速结果不准确\n\n" +
                    "并发数设置建议：\n" +
                    "• 宽带峰值/50Mbps：一般对网络无影响\n" +
                    "• 宽带峰值/25Mbps：可能会影响同网络下载任务\n" +
                    "• 宽带峰值/10Mbps：可能会影响同网络下其他设备的上网体验\n";

                Log(warningMessage);
            }
        }

        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {
            if(chkEnableApiKey.Checked) txtApiKey.Enabled = true;
            else txtApiKey.Enabled = false;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            string 本地IP = GetLocalLANIP();
            try
            {
                // 构造URL
                string url = $"http://{本地IP}:{numWebUiPort.Value}/admin";

                // 使用系统默认浏览器打开URL
                System.Diagnostics.Process.Start(url);

                Log($"正在浏览器中打开内核配置管理: {url}");
            }
            catch (Exception ex)
            {
                Log($"打开浏览器失败: {ex.Message}", true);
                MessageBox.Show($"打开浏览器时出错: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 获取API状态信息并返回包含6个元素的字符串数组
        /// </summary>
        /// <returns>
        /// 包含6个元素的字符串数组：
        /// [0] - 状态类型 ("checking"/"idle"/"error")
        /// [1] - 状态图标类别 ("primary"/"success"/"danger")
        /// [2] - 状态文本 ("正在检测中..."/"空闲"/"获取状态失败")
        /// [3] - 节点总数 (proxyCount或"N/A")
        /// [4] - 进度百分比 (progress或"N/A")
        /// [5] - 可用节点数量 (available或"N/A")
        /// </returns>
        private async Task<string[]> GetApiStatusAsync()
        {
            string[] resultArray = new string[6];
            string baseUrl = $"http://127.0.0.1:{numWebUiPort.Value}";

            try
            {
                using (HttpClient client = new HttpClient())
                {
                    // 设置基础URL
                    client.BaseAddress = new Uri(baseUrl);

                    // 添加API密钥请求头
                    client.DefaultRequestHeaders.Add("X-API-Key", WebUIapiKey);

                    // 设置超时时间
                    client.Timeout = TimeSpan.FromSeconds(5);

                    // 发送请求
                    HttpResponseMessage response = await client.GetAsync("/api/status");

                    // 检查响应状态
                    if (response.IsSuccessStatusCode)
                    {
                        // 读取响应内容
                        string content = await response.Content.ReadAsStringAsync();

                        // 解析JSON
                        JObject data = JObject.Parse(content);

                        if (data["checking"] != null && data["checking"].Value<bool>())
                        {
                            // 正在检测状态
                            resultArray[0] = "checking";
                            resultArray[1] = "primary";
                            resultArray[2] = "正在检测中...";

                            // 提取节点数据
                            resultArray[3] = data["proxyCount"]?.ToString() ?? "0";
                            resultArray[4] = data["progress"]?.ToString() ?? "0";
                            resultArray[5] = data["available"]?.ToString() ?? "0";
                        }
                        else
                        {
                            // 空闲状态
                            resultArray[0] = "idle";
                            resultArray[1] = "success";
                            resultArray[2] = "空闲";

                            // 空闲时相关数据设为N/A
                            resultArray[3] = "N/A";
                            resultArray[4] = "N/A";
                            resultArray[5] = "N/A";
                        }
                    }
                    else
                    {
                        // 请求失败，例如未授权
                        resultArray[0] = "error";
                        resultArray[1] = "danger";
                        resultArray[2] = $"API请求失败: {(int)response.StatusCode}";
                        resultArray[3] = "N/A";
                        resultArray[4] = "N/A";
                        resultArray[5] = "N/A";
                    }
                }
            }
            catch (Exception ex)
            {
                // 发生异常
                resultArray[0] = "error";
                resultArray[1] = "danger";
                resultArray[2] = $"获取状态失败: {ex.Message}";
                resultArray[3] = "N/A";
                resultArray[4] = "N/A";
                resultArray[5] = "N/A";

                // 可选：记录错误到日志
                Log($"获取API状态失败: {ex.Message}", true);
            }

            return resultArray;
        }

        private async void timer4_Tick(object sender, EventArgs e)
        {
            //if (!btnCheckPause.Enabled) btnCheckPause.Enabled = true;
            string[] subscheck状态 = await GetApiStatusAsync();
            string 状态类型 = subscheck状态[0];
            string 状态图标类别 = subscheck状态[1];
            string 状态文本 = subscheck状态[2];
            string 节点总数 = subscheck状态[3];
            string 进度百分比 = subscheck状态[4];
            string 可用节点数量 = subscheck状态[5];
            // 更新状态文本

            if (状态类型 == "checking")
            {
                btnCheckPause.Text = "暂停检查";
                nodeInfo = $"({进度百分比}/{节点总数}) 可用: {可用节点数量}";
                int nodeTotal = int.Parse(节点总数);
                if (nodeTotal > 0) {
                    int 进度条百分比 = int.Parse(进度百分比) * 100 / nodeTotal;
                    SetP3Progress(进度条百分比);
                    if (!btnCheckPause.Enabled) btnCheckPause.Enabled = true;
                }
                
                // 确保通知图标文本不超过63个字符
                string notifyText = "SubSieve: " + nodeInfo;
                if (notifyText.Length > 63)
                {
                    notifyText = notifyText.Substring(0, 60) + "...";
                }
                trayIcon.Text = notifyText;
                txtSubscriptionUrls.Enabled = false;
            }
            else if (状态类型 == "idle")
            {
                btnCheckPause.Text = "立即检查";
                SetP3Progress(100);
                nodeInfo = $"等待{nextCheckTime}";
                trayIcon.Text = "SubSieve: 已就绪\n" + nextCheckTime; ;
                txtSubscriptionUrls.Enabled = true;
            }
            else if (状态类型 == "error")
            {
                btnCheckPause.Text = "状态未知";
                nodeInfo = 状态文本;
            }
            grpLog.Text = $"实时日志 {nodeInfo}";
            UpdateP3Status(状态类型, 状态文本, 节点总数, 进度百分比, 可用节点数量);
        }

        private async void button7_Click(object sender, EventArgs e)
        {
            btnCheckPause.Enabled = false;
            tmrStatusPoll.Enabled = false;

            try
            {
                bool isSuccess;

                if (btnCheckPause.Text == "立即检查")
                {
                    isSuccess = await SendApiRequestAsync("/api/trigger-check", "节点检查");
                    if (isSuccess)
                    {
                        btnCheckPause.Text = "暂停检查";
                        txtSubscriptionUrls.Enabled = false; // 检查开始后禁用订阅编辑
                    }
                }
                else // "暂停检查"
                {
                    isSuccess = await SendApiRequestAsync("/api/force-close", "强制关闭");
                }

                // 如果请求失败，更新按钮状态为未知
                if (!isSuccess) btnCheckPause.Text = "状态未知";
            }
            finally
            {
                // 无论成功失败都重新启用定时器和按钮
                tmrStatusPoll.Enabled = true;
                tmrStatusPoll.Start();
                //btnCheckPause.Enabled = true;
            }
        }

        /// <summary>
        /// 发送API请求到SubsCheck服务
        /// </summary>
        /// <param name="endpoint">API端点路径</param>
        /// <param name="operationName">操作名称(用于日志)</param>
        /// <returns>操作是否成功</returns>
        private async Task<bool> SendApiRequestAsync(string endpoint, string operationName)
        {
            try
            {
                // 获取API基础地址和API密钥
                string baseUrl = $"http://127.0.0.1:{numWebUiPort.Value}";

                using (HttpClient client = new HttpClient())
                {
                    client.BaseAddress = new Uri(baseUrl);
                    client.DefaultRequestHeaders.Add("X-API-Key", WebUIapiKey);
                    client.Timeout = TimeSpan.FromSeconds(10);

                    // 发送POST请求
                    HttpResponseMessage response = await client.PostAsync(endpoint, new StringContent(""));

                    // 检查响应状态
                    if (response.IsSuccessStatusCode)
                    {
                        Log($"成功{operationName}");
                        return true;
                    }
                    else
                    {
                        string errorContent = await response.Content.ReadAsStringAsync();
                        Log($"{operationName}失败: HTTP {(int)response.StatusCode} {response.ReasonPhrase}\n{errorContent}", true);
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                Log($"{operationName}时发生错误: {ex.Message}", true);
                return false;
            }
        }

        private void textBox11_Leave(object sender, EventArgs e)
        {
            if (IsValidCronExpression(txtCron.Text))
            {
                // 计算并显示cron表达式的说明
                string cronDescription = GetCronExpressionDescription(txtCron.Text);
                // 可以用工具提示或者消息框显示，这里使用消息框
                //MessageBox.Show(cronDescription, "Cron表达式说明", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Log($"Cron表达式说明 {cronDescription}");
            }
            else
            {
                MessageBox.Show("请输入有效的cron表达式，例如：*/30 * * * *", "无效的cron表达式",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCron.Focus();
                txtCron.Text = "0 */2 * * *"; // 恢复默认值
            }
        }

        /// <summary>
        /// 验证输入文本是否是合法的cron表达式
        /// </summary>
        /// <returns>如果是合法的cron表达式，则返回true；否则返回false</returns>
        private bool IsValidCronExpression(string cron表达式)
        {
            return CronExpressionService.IsValid(cron表达式);
        }

        /// <summary>
        /// 验证cron表达式中的单个字段是否合法
        /// </summary>
        /// <param name="field">字段值</param>
        /// <param name="min">最小允许值</param>
        /// <param name="max">最大允许值</param>
        /// <returns>如果字段合法，则返回true；否则返回false</returns>
        private bool IsValidCronField(string field, int min, int max)
        {
            return CronExpressionService.IsValidField(field, min, max);
        }

        /// <summary>
        /// 获取cron表达式的友好文本说明
        /// </summary>
        /// <param name="cron表达式">要解析的cron表达式</param>
        /// <returns>返回cron表达式的执行时间说明</returns>
        private string GetCronExpressionDescription(string cron表达式)
        {
            return CronExpressionService.GetDescription(cron表达式);
        }

        /// <summary>
        /// 解析cron表达式的单个部分
        /// </summary>
        private string ParseCronPart(string part, string unit, int min, int max, bool isWeekday = false)
        {
            return CronExpressionService.ParsePart(part, unit, min, max, isWeekday);
        }

        private void 切换cron表达式(object sender, EventArgs e)
        {
            if (txtCron.Visible)
            {
                txtCron.Visible = false;
                lblIntervalMinutes.Visible = true;
                numIntervalMinutes.Visible = true;
                Log("下次检查时间间隔 使用分钟倒计时");
            }
            else
            {
                txtCron.Location = new Point(9, 48);
                txtCron.Visible = true;
                lblIntervalMinutes.Visible = false;
                numIntervalMinutes.Visible = false;
                Log("下次检查时间间隔 使用cron表达式");
            }
        }

        /// <summary>
        /// 获取计算机名的MD5哈希值
        /// </summary>
        /// <returns>返回计算机名的MD5哈希字符串(32位小写)</returns>
        private string GetComputerNameMD5()
        {
            try
            {
                // 获取计算机名
                string computerName = System.Environment.MachineName;

                // 引入必要的命名空间
                using (System.Security.Cryptography.MD5 md5 = System.Security.Cryptography.MD5.Create())
                {
                    // 将计算机名转换为字节数组
                    byte[] inputBytes = System.Text.Encoding.UTF8.GetBytes(computerName);

                    // 计算MD5哈希值
                    byte[] hashBytes = md5.ComputeHash(inputBytes);

                    // 将字节数组转换为十六进制字符串
                    StringBuilder sb = new StringBuilder();
                    for (int i = 0; i < hashBytes.Length; i++)
                    {
                        sb.Append(hashBytes[i].ToString("x2"));
                    }

                    return sb.ToString();
                }
            }
            catch (Exception ex)
            {
                Log($"计算计算机名MD5时出错: {ex.Message}", true);
                return "CMLiussss";
            }
        }

        // 添加辅助下载方法
        async Task<bool> DownloadFileAsync(HttpClient httpClient, string url, string filePath)
        {
            try
            {
                // 获取文件大小
                HttpResponseMessage headResponse = await httpClient.SendAsync(new HttpRequestMessage(HttpMethod.Head, url));
                headResponse.EnsureSuccessStatusCode(); // 确保请求成功
                long totalBytes = headResponse.Content.Headers.ContentLength ?? 0;

                // 下载文件
                using (var response = await httpClient.GetAsync(url, HttpCompletionOption.ResponseHeadersRead))
                {
                    response.EnsureSuccessStatusCode(); // 确保请求成功

                    using (var contentStream = await response.Content.ReadAsStreamAsync())
                    using (var fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None, 8192, true))
                    {
                        byte[] buffer = new byte[8192];
                        long totalBytesRead = 0;
                        int bytesRead;

                        while ((bytesRead = await contentStream.ReadAsync(buffer, 0, buffer.Length)) > 0)
                        {
                            await fileStream.WriteAsync(buffer, 0, bytesRead);
                            totalBytesRead += bytesRead;

                            // 更新进度条
                            if (totalBytes > 0)
                            {
                                int progressPercentage = (int)((totalBytesRead * 100) / totalBytes);
                                progressPercentage = Math.Min(100, Math.Max(0, progressPercentage));
                                SetP3Progress(progressPercentage);
                            }
                        }
                    }
                }

                return true; // 下载成功
            }
            catch
            {
                throw; // 重新抛出异常，让调用者处理
            }
        }

        private static about aboutWindow = null;
        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // 检查窗口是否已经打开
            if (aboutWindow != null && !aboutWindow.IsDisposed)
            {
                // 窗口已经存在，激活它
                aboutWindow.Activate();
                return;
            }

            // 需要创建新窗口
            this.BeginInvoke(new Action(() =>
            {
                // 创建about窗口实例
                aboutWindow = new about();

                // 传递版本号信息
                aboutWindow.GuiVersion = 当前GUI版本号;
                aboutWindow.CoreVersion = 当前subsCheck版本号;

                // 添加窗口关闭时的处理，清除静态引用
                aboutWindow.FormClosed += (s, args) => aboutWindow = null;

                // 非模态显示窗口
                aboutWindow.Show(this);

                // 设置TopMost确保窗口显示在最前面
                aboutWindow.TopMost = true;
            }));
        }

        private void button8_Click(object sender, EventArgs e)
        {
            try
            {
                // 创建MoreYAML窗口实例
                MoreYAML moreYamlWindow = new MoreYAML();

                // 显示为模态对话框，这会阻塞主线程直到窗口关闭
                DialogResult result = moreYamlWindow.ShowDialog(this);

                // 如果需要，可以处理对话框的返回结果
                if (result == DialogResult.OK)
                {
                    // 用户点击了"确定"或某种完成操作的按钮
                    Log("补充参数配置已成功保存到 more.yaml 文件！设置已应用");
                }
            }
            catch (Exception ex)
            {
                Log($"打开MoreYAML窗口时出错: {ex.Message}", true);
                MessageBox.Show($"打开MoreYAML窗口时出错: {ex.Message}", "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void checkBox5_CheckedChanged(object sender, EventArgs e)
        {
            chkAutoStart.Enabled = false;
            try
            {
                // 获取当前应用程序的可执行文件路径
                string appPath = Application.ExecutablePath;
                // 获取应用程序名称（不包含扩展名）
                string appName = Path.GetFileNameWithoutExtension(appPath);
                // 获取启动文件夹的路径
                string startupFolderPath = Environment.GetFolderPath(Environment.SpecialFolder.Startup);
                // 快捷方式文件的完整路径
                string shortcutPath = Path.Combine(startupFolderPath, $"{appName}.lnk");

                if (chkAutoStart.Checked)
                {
                    // 检查启动文件夹中是否已存在该快捷方式
                    if (File.Exists(shortcutPath))
                    {
                        Log("开机启动项已存在，无需重复创建");
                    }
                    else
                    {
                        // 创建快捷方式
                        CreateShortcut(appPath, shortcutPath, "-auto");
                        Log("已成功创建开机启动项，下次电脑启动时将自动运行程序");
                    }
                }
                else
                {
                    // 删除启动项
                    if (File.Exists(shortcutPath))
                    {
                        File.Delete(shortcutPath);
                        Log("已移除开机启动项，下次开机将不会自动启动");
                    }
                }
            }
            catch (Exception ex)
            {
                Log($"设置开机启动项时出错: {ex.Message}", true);
                MessageBox.Show($"设置开机启动项失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);

                // 恢复CheckBox状态，避免UI状态与实际状态不一致
                chkAutoStart.CheckedChanged -= checkBox5_CheckedChanged;
                chkAutoStart.Checked = !chkAutoStart.Checked;
                chkAutoStart.CheckedChanged += checkBox5_CheckedChanged;
            }
            chkAutoStart.Enabled = true;
            await SaveConfig(false);
        }

        /// <summary>
        /// 创建指向指定路径应用程序的快捷方式
        /// </summary>
        /// <param name="targetPath">目标应用程序的完整路径</param>
        /// <param name="shortcutPath">要创建的快捷方式的完整路径</param>
        /// <param name="arguments">可选的启动参数</param>
        private void CreateShortcut(string targetPath, string shortcutPath, string arguments = "")
        {
            // 使用COM接口创建快捷方式
            Type t = Type.GetTypeFromProgID("WScript.Shell");
            dynamic shell = Activator.CreateInstance(t);
            var shortcut = shell.CreateShortcut(shortcutPath);

            shortcut.TargetPath = targetPath;
            if (!string.IsNullOrEmpty(arguments))
                shortcut.Arguments = arguments; // 设置启动参数

            shortcut.WorkingDirectory = Path.GetDirectoryName(targetPath);
            shortcut.WindowStyle = 7; // 最小化启动: 7, 正常启动: 1, 最大化启动: 3
            shortcut.Description = "SubSieve 自启动快捷方式";
            shortcut.IconLocation = targetPath + ",0"; // 使用应用程序自身的图标

            // 保存快捷方式
            shortcut.Save();

            // 释放COM对象
            System.Runtime.InteropServices.Marshal.FinalReleaseComObject(shortcut);
            System.Runtime.InteropServices.Marshal.FinalReleaseComObject(shell);
        }

        /// <summary>
        /// 检查启动参数中是否包含指定的参数
        /// </summary>
        /// <param name="parameterName">要检查的参数名称，例如"-autoup"</param>
        /// <returns>如果存在指定参数，则返回true；否则返回false</returns>
        private bool CheckCommandLineParameter(string parameterName)
        {
            // 获取命令行参数数组
            string[] args = Environment.GetCommandLineArgs();

            // 遍历所有参数，检查是否有匹配的参数
            foreach (string arg in args)
            {
                // 不区分大小写比较
                if (string.Equals(arg, parameterName, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        private void richTextBox1_DoubleClick(object sender, EventArgs e)
        {
            // 检查是否有日志内容
            if (rtbLog.TextLength > 0)
            {
                // 显示确认对话框，询问用户是否要清空日志
                DialogResult result = MessageBox.Show(
                    "是否要清空当前日志？",
                    "清空日志确认",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2); // 默认选择"否"按钮

                if (result == DialogResult.Yes)
                {
                    // 清空rtbLog内容
                    rtbLog.Clear();
                    // 记录一条清空日志的操作信息
                    Log("日志已清空");
                }
            }
        }

        private void numericUpDown4_ValueChanged(object sender, EventArgs e)
        {
            if (numMinSpeedKb.Value > 4096)
            {
                string warningMessage =
                    "⚠️ 测速下限设置提醒 ⚠️\n\n" +
                    "您设置的测速下限值过高，可能导致：\n\n" +
                    "• 可用节点数量显著减少\n" +
                    "• 部分低速但稳定的节点被过滤\n" +
                    "测速下限设置建议：\n" +
                    "• 日常浏览：512-1024 KB/s\n" +
                    "• 视频观看：1024-2048 KB/s\n" +
                    "• 大文件下载：根据实际需求设置\n";

                Log(warningMessage);
            }
        }

        private void numericUpDown3_ValueChanged(object sender, EventArgs e)
        {
            if (numTimeoutMs.Value < 5000)
            {
                string warningMessage =
                    "⚠️ 超时时间设置提醒 ⚠️\n\n" +
                    "该超时时间并非延迟时间，除非您的网络极其优秀，否则超时时间过低会导致无可用节点。\n\n" +
                    "• 超时时间是真连接测试的最大等待时间\n" +
                    "• 设置过低会导致大部分节点连接失败\n" +
                    "• 推荐设置不低于5000ms\n\n" +
                    "建议超时时间设置：\n" +
                    "• 普通网络环境：5000± ms\n" +
                    "• 极好网络环境：3000± ms\n";

                Log(warningMessage);
            }

        }
    }
}
