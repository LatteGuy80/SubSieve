using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace subs_check.win.gui
{
    public partial class CheckUpdates : Form
    {
        // 添加一个属性用于存储和传递文本内容
        // Hidden：明确告知 .NET 9+ WinForms 源码生成器这些传值属性不参与设计器序列化（WFO1000）
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string UrlContent { get; set; }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Windows.Forms.ComboBox.ObjectCollection githubProxys { get; set; }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string githubProxy { get; set; }
        string githubProxyURL;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string 当前subsCheck版本号 { get; set; }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string 当前GUI版本号 { get; set; }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string 最新GUI版本号 { get; set; }

        public CheckUpdates()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            timer1.Enabled = true;

            if (githubProxys != null)
            {
                comboBox1.Items.Clear();
                foreach (var item in githubProxys)
                {
                    comboBox1.Items.Add(item);
                }
            }
            if (!string.IsNullOrEmpty(githubProxy)) comboBox1.Text = githubProxy;
        }

        private async void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Enabled = false;
            label3.Text = 最新GUI版本号;
            label4.Text = 当前GUI版本号;

            label5.Text = 当前subsCheck版本号;

            if (comboBox1.Text == "自动选择")
            {
                // 创建不包含"自动选择"的代理列表
                List<string> proxyItems = new List<string>();
                for (int j = 0; j < comboBox1.Items.Count; j++)
                {
                    string proxyItem = comboBox1.Items[j].ToString();
                    if (proxyItem != "自动选择")
                        proxyItems.Add(proxyItem);
                }

                // 随机打乱列表顺序
                Random random = new Random();
                proxyItems = proxyItems.OrderBy(x => random.Next()).ToList();

                // 异步检测可用代理
                githubProxyURL = await DetectGitHubProxyAsync(proxyItems);
            }
            else
            {
                githubProxyURL = $"https://{comboBox1.Text}/";
            }

            if (SemanticVersion.IsNewer(最新GUI版本号, 当前GUI版本号))
            {
                // 自更新已内置于程序本身，不再依赖外部 Upgrade.exe
                button1.Text = "立即更新";
                button1.Enabled = true;
            }
            else
            {
                button1.Text = "已是最新版本";
                button1.Enabled = false;
            }

            using (HttpClient client = new HttpClient())
            {
                try
                {
                    client.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win32; x86) AppleWebKit/537.36 (KHTML, like Gecko) SubSieve/1.0.0");
                    client.Timeout = TimeSpan.FromSeconds(30); // 增加超时时间以适应下载需求

                    string url = "https://api.github.com/repos/beck-8/subs-check/releases/latest";
                    string 备用url = "https://api.github.cmliussss.net/repos/beck-8/subs-check/releases/latest";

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
                            Console.WriteLine("成功从主API获取版本信息");
                        }
                        // 如果主URL请求不成功但没有抛出异常
                        else
                        {
                            Console.WriteLine($"主API请求失败 HTTP {(int)response.StatusCode}，尝试备用API...");
                            response = await client.GetAsync(备用url);

                            if (response.IsSuccessStatusCode)
                            {
                                responseBody = await response.Content.ReadAsStringAsync();
                                json = JObject.Parse(responseBody);
                                Console.WriteLine("成功从备用API获取版本信息");
                            }
                            else
                            {
                                Console.WriteLine($"备用API也请求失败: HTTP {(int)response.StatusCode}", true);
                                return; // 两个URL都失败，提前退出
                            }
                        }
                    }
                    // 捕获网络请求异常（如连接超时、无法解析域名等）
                    catch (HttpRequestException ex)
                    {
                        Console.WriteLine($"主API请求出错: {ex.Message}，尝试备用API...");
                        try
                        {
                            response = await client.GetAsync(备用url);
                            if (response.IsSuccessStatusCode)
                            {
                                responseBody = await response.Content.ReadAsStringAsync();
                                json = JObject.Parse(responseBody);
                                Console.WriteLine("成功从备用API获取版本信息");
                            }
                            else
                            {
                                Console.WriteLine($"备用API也请求失败: HTTP {(int)response.StatusCode}", true);
                                return; // 备用URL也失败，提前退出
                            }
                        }
                        catch (Exception backupEx)
                        {
                            Console.WriteLine($"备用API请求也出错: {backupEx.Message}", true);
                            return; // 连备用URL也异常，提前退出
                        }
                    }
                    // 捕获JSON解析异常
                    catch (Newtonsoft.Json.JsonException ex)
                    {
                        Console.WriteLine($"解析JSON数据出错: {ex.Message}", true);
                        try
                        {
                            response = await client.GetAsync(备用url);
                            if (response.IsSuccessStatusCode)
                            {
                                responseBody = await response.Content.ReadAsStringAsync();
                                json = JObject.Parse(responseBody);
                                Console.WriteLine("成功从备用API获取版本信息");
                            }
                        }
                        catch (Exception backupEx)
                        {
                            Console.WriteLine($"备用API请求也出错: {backupEx.Message}", true);
                            return; // 连备用URL也有问题，提前退出
                        }
                    }
                    // 捕获其他所有异常
                    catch (Exception ex)
                    {
                        Console.WriteLine($"获取版本信息时出现未预期的错误: {ex.Message}", true);
                        try
                        {
                            response = await client.GetAsync(备用url);
                            if (response.IsSuccessStatusCode)
                            {
                                responseBody = await response.Content.ReadAsStringAsync();
                                json = JObject.Parse(responseBody);
                                Console.WriteLine("成功从备用URL获取版本信息");
                            }
                        }
                        catch (Exception backupEx)
                        {
                            //控制台打印错误
                            Console.WriteLine($"备用API请求也出错: {backupEx.Message}", true);
                            return; // 连备用URL也有问题，提前退出
                        }
                    }

                    // 如果成功获取了JSON数据，继续处理
                    if (json != null)
                    {
                        string latestVersion = json["tag_name"].ToString();
                        label6.Text = latestVersion;
                        if (SemanticVersion.IsNewer(latestVersion, 当前subsCheck版本号))
                        {
                            button2.Text = "立即更新";
                            button2.Enabled = true;
                        }
                        else
                        {
                            button2.Text = "已是最新版本";
                            button2.Enabled = false;
                        }
                    }

                }
                catch (Exception ex)
                {
                    MessageBox.Show($"下载 subs-check.exe 时出错: {ex.Message}\n\n请前往 https://github.com/beck-8/subs-check/releases 自行下载！",
                        "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // 创建专用方法用于异步检测GitHub代理
        private async Task<string> DetectGitHubProxyAsync(List<string> proxyItems)
        {
            string detectedProxyURL = "";

            // 遍历随机排序后的代理列表
            foreach (string proxyItem in proxyItems)
            {
                string checkUrl = $"https://{proxyItem}/https://raw.githubusercontent.com/LatteGuy80/SubSieve/main/README.md";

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
                            break;
                        }
                    }
                }
                catch (Exception ex)
                {
                    // 记录错误但继续尝试下一个
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
            return detectedProxyURL;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // 设置对话框结果为OK，表示用户点击了"立即更新"按钮
            this.DialogResult = DialogResult.OK;

            // 关闭窗口
            this.Close();
        }

        /// <summary>
        /// 自更新：下载新 exe 到临时文件，生成 cmd 脚本在程序退出后替换并重启。
        /// 完全内置，不依赖外部 Upgrade.exe / Upgrade.ini。
        /// </summary>
        private async void button1_Click(object sender, EventArgs e)
        {
            string deleteTarget = null; // 出错时清理的临时文件
            try
            {
                DialogResult result = MessageBox.Show(
                    $"发现新版本: {最新GUI版本号}（当前 {当前GUI版本号}）\n\n" +
                    "· 点击【确定】下载并安装更新\n" +
                    "· 程序会自动关闭，在后台完成替换后重新启动\n" +
                    "· 配置、订阅源与内核均保持不变\n\n" +
                    "是否立即更新？",
                    "发现新版本",
                    MessageBoxButtons.OKCancel,
                    MessageBoxIcon.Information);

                if (result != DialogResult.OK) return;

                string exePath = System.Windows.Forms.Application.ExecutablePath;
                string exeDir = System.IO.Path.GetDirectoryName(exePath);
                string exeName = System.IO.Path.GetFileName(exePath); // 通常是 SubSieve.exe
                string newExe = System.IO.Path.Combine(exeDir, exeName + ".new");
                string downloadURL = $"{githubProxyURL}https://github.com/LatteGuy80/SubSieve/releases/download/{最新GUI版本号}/SubSieve.exe";

                button1.Enabled = false;
                button1.Text = "正在下载更新...";
                deleteTarget = newExe;

                // 下载新 exe（流式写入临时文件）
                using (var handler = new System.Net.Http.HttpClientHandler { UseProxy = false, Proxy = null })
                using (var client = new System.Net.Http.HttpClient(handler))
                {
                    client.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win32; x86) AppleWebKit/537.36 (KHTML, like Gecko) SubSieve/1.0.0");
                    client.Timeout = TimeSpan.FromMinutes(5);
                    using (var response = await client.GetAsync(downloadURL, System.Net.Http.HttpCompletionOption.ResponseHeadersRead))
                    {
                        if (!response.IsSuccessStatusCode)
                            throw new Exception($"下载失败：HTTP {(int)response.StatusCode}");
                        using (var fs = new System.IO.FileStream(newExe, System.IO.FileMode.Create, System.IO.FileAccess.Write, System.IO.FileShare.None))
                        using (var httpStream = await response.Content.ReadAsStreamAsync())
                        {
                            await httpStream.CopyToAsync(fs);
                        }
                    }
                }

                // 校验：文件至少 1MB 且以 MZ 开头（PE 可执行文件）
                var fi = new System.IO.FileInfo(newExe);
                if (fi.Length < 1024 * 1024)
                    throw new Exception($"下载文件异常（仅 {fi.Length / 1024} KB），已取消更新。");
                using (var fsCheck = new System.IO.FileStream(newExe, System.IO.FileMode.Open, System.IO.FileAccess.Read))
                {
                    int b0 = fsCheck.ReadByte(), b1 = fsCheck.ReadByte();
                    if (b0 != 'M' || b1 != 'Z')
                        throw new Exception("下载内容不是有效的可执行程序，已取消更新。");
                }

                // 生成替换脚本：等主程序退出 → 备份 → 替换 → 重启 → 自删。
                // 用 %~dp0（脚本自身所在目录）而非硬编码路径，脚本内容为纯 ASCII，
                // 这样即使程序装在中文路径下也不会因 cmd 代码页导致路径乱码。
                // 等待策略用固定延时 + rename 重试（不依赖 tasklist|find，后者在部分系统 locale 下不可靠）。
                string scriptPath = System.IO.Path.Combine(exeDir, "_subsieve_upgrade.cmd");
                string script =
                    "@echo off\r\n" +
                    "setlocal EnableDelayedExpansion\r\n" +
                    "cd /d \"%~dp0\"\r\n" +
                    "ping -n 4 127.0.0.1 >NUL\r\n" +
                    $"if exist \"{exeName}.bak\" del /F /Q \"{exeName}.bak\" >NUL 2>&1\r\n" +
                    "set /a N=0\r\n" +
                    ":retry\r\n" +
                    $"rename \"{exeName}\" \"{exeName}.bak\" >NUL 2>&1\r\n" +
                    $"if not exist \"{exeName}\" goto replaced\r\n" +
                    "set /a N+=1\r\n" +
                    "if !N! GEQ 15 goto failed\r\n" +
                    "ping -n 2 127.0.0.1 >NUL\r\n" +
                    "goto retry\r\n" +
                    ":replaced\r\n" +
                    $"move /Y \"{exeName}.new\" \"{exeName}\" >NUL 2>&1\r\n" +
                    $"start \"\" \"%~dp0{exeName}\"\r\n" +
                    "goto done\r\n" +
                    ":failed\r\n" +
                    $"ren \"{exeName}.bak\" \"{exeName}\" >NUL 2>&1\r\n" +
                    ":done\r\n" +
                    "del /F /Q \"%~f0\" >NUL 2>&1\r\n";

                System.IO.File.WriteAllText(scriptPath, script, System.Text.Encoding.ASCII);

                // 启动脚本（隐藏窗口），随后退出主程序让脚本接管
                var psi = new System.Diagnostics.ProcessStartInfo("cmd.exe", $"/c start \"\" \"{scriptPath}\"")
                {
                    UseShellExecute = false,
                    CreateNoWindow = true
                };
                System.Diagnostics.Process.Start(psi);

                deleteTarget = null; // 临时文件将由脚本接管，不再清理
                System.Windows.Forms.Application.Exit();
            }
            catch (Exception ex)
            {
                if (deleteTarget != null)
                {
                    try { if (System.IO.File.Exists(deleteTarget)) System.IO.File.Delete(deleteTarget); } catch { }
                }
                button1.Enabled = true;
                button1.Text = "立即更新";
                MessageBox.Show(
                    $"更新失败：{ex.Message}\n\n请检查网络或 GitHub 代理设置，也可前往 Release 页面手动下载完整包。",
                    "更新失败",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
