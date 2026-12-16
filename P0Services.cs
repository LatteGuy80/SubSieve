using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace subs_check.win.gui
{
    /// <summary>
    /// P0 地基修复的独立服务集合。
    /// 与 UI 解耦，便于单独验证，也为 P2 的 Service 层拆分提供基础。
    /// 目标框架 .NET Framework 4.7.2，仅使用该版本可用的 API。
    /// </summary>

    /// <summary>
    /// 内核压缩包命名解析：按当前操作系统架构动态匹配 subs-check 官方 Release 资产。
    /// 内核 .goreleaser.yaml: amd64 -> x86_64, arm64 -> aarch64；Windows 无 i386 产物。
    /// </summary>
    internal static class KernelPackageResolver
    {
        public const string X64Archive = "subs-check_Windows_x86_64.zip";
        public const string Arm64Archive = "subs-check_Windows_aarch64.zip";
        public const string ExeEntryName = "subs-check.exe";

        /// <summary>
        /// 返回当前系统应下载的压缩包文件名。
        /// 32 位系统不再受支持（内核已无 i386 构建），抛出明确异常而非静默失败。
        /// </summary>
        public static string GetArchiveFileName()
        {
            if (!Environment.Is64BitOperatingSystem)
            {
                throw new PlatformNotSupportedException(
                    "subs-check 内核仅提供 64 位 Windows 版本（x86_64 / aarch64），当前 32 位系统无法运行。");
            }

            return RuntimeInformation.OSArchitecture == Architecture.Arm64
                ? Arm64Archive
                : X64Archive;
        }
    }

    /// <summary>
    /// 下载完整性校验：解析官方 checksums.txt（goreleaser 格式）并校验 SHA-256。
    /// </summary>
    internal static class ChecksumHelper
    {
        /// <summary>
        /// 从 checksums.txt 内容中找出指定文件名对应的 SHA-256 值。
        /// goreleaser 行格式为 "&lt;sha256&gt;  &lt;filename&gt;"（两个空格），二进制文件可能为 "*filename"。
        /// 找不到返回 null，由调用方决定降级策略。
        /// </summary>
        public static string ParseHash(string checksumContent, string fileName)
        {
            if (string.IsNullOrEmpty(checksumContent) || string.IsNullOrEmpty(fileName))
            {
                return null;
            }

            using (StringReader reader = new StringReader(checksumContent))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    line = line.Trim();
                    if (line.Length == 0)
                    {
                        continue;
                    }

                    int split = line.IndexOf("  ", StringComparison.Ordinal);
                    if (split <= 0)
                    {
                        continue;
                    }

                    string hash = line.Substring(0, split).Trim();
                    string name = line.Substring(split + 2).Trim();
                    if (name.StartsWith("*", StringComparison.Ordinal))
                    {
                        name = name.Substring(1);
                    }

                    if (string.Equals(Path.GetFileName(name), fileName, StringComparison.OrdinalIgnoreCase))
                    {
                        return hash;
                    }
                }
            }

            return null;
        }

        /// <summary>
        /// 计算文件的 SHA-256 十六进制字符串（小写）。
        /// </summary>
        public static string ComputeSha256(string filePath)
        {
            using (SHA256 sha = SHA256.Create())
            using (FileStream stream = File.OpenRead(filePath))
            {
                byte[] bytes = sha.ComputeHash(stream);
                StringBuilder builder = new StringBuilder(bytes.Length * 2);
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2", CultureInfo.InvariantCulture));
                }
                return builder.ToString();
            }
        }

        /// <summary>
        /// 校验文件 SHA-256 是否与期望值一致。期望值为空时返回 false（调用方据此降级）。
        /// </summary>
        public static bool Matches(string filePath, string expectedHash)
        {
            if (string.IsNullOrEmpty(expectedHash) || !File.Exists(filePath))
            {
                return false;
            }

            return string.Equals(
                ComputeSha256(filePath),
                expectedHash.Trim(),
                StringComparison.OrdinalIgnoreCase);
        }
    }

    /// <summary>
    /// GUI 自用状态存储：这些字段内核 config.go 不识别，从 config.yaml 迁出，
    /// 避免"写了却无效"的配置漂移。读取时兼容旧位置（config.yaml）实现平滑过渡。
    /// 注意：P0 阶段仅做隔离，加密（DPAPI）属于 P4 范围。
    /// </summary>
    internal class GuiSettings
    {
        public string SubscheckVersion { get; set; }
        public bool GuiAuto { get; set; }
        public string OldApiKey { get; set; }

        /// <summary>
        /// P4-1：GUI 自用 API Key 的 DPAPI 密文（CurrentUser 作用域）。
        /// 明文仍写入 config.yaml 供内核读取；此字段避免 GUI 侧以明文保存副本。
        /// </summary>
        public string ApiKeyProtected { get; set; }
    }

    internal static class GuiSettingsStore
    {
        public const string FileName = "gui-settings.json";

        public static string GetPath(string executablePath)
        {
            return Path.Combine(executablePath, FileName);
        }

        public static GuiSettings Load(string executablePath)
        {
            string path = GetPath(executablePath);
            try
            {
                if (!File.Exists(path))
                {
                    return new GuiSettings();
                }

                string json = File.ReadAllText(path);
                return Newtonsoft.Json.JsonConvert.DeserializeObject<GuiSettings>(json) ?? new GuiSettings();
            }
            catch
            {
                // 自用状态读取失败不应阻断主流程，返回空对象由调用方回退旧位置
                return new GuiSettings();
            }
        }

        public static void Save(string executablePath, GuiSettings settings)
        {
            if (settings == null)
            {
                return;
            }

            string path = GetPath(executablePath);
            string json = Newtonsoft.Json.JsonConvert.SerializeObject(settings, Newtonsoft.Json.Formatting.Indented);
            File.WriteAllText(path, json, new UTF8Encoding(false));
        }
    }

    /// <summary>
    /// 配置文件写入保护：写前备份为 config.yaml.bak，写入失败时回滚，避免损坏存量配置。
    /// </summary>
    internal static class ConfigFileGuard
    {
        public const string BackupSuffix = ".bak";

        /// <summary>
        /// 带备份的原子化写入。成功返回 true；任何异常都会尝试从备份恢复并返回 false。
        /// </summary>
        public static bool WriteWithBackup(string configFilePath, string content)
        {
            string backupPath = configFilePath + BackupSuffix;
            string tempPath = configFilePath + ".tmp";
            bool hadOriginal = File.Exists(configFilePath);

            try
            {
                string dir = Path.GetDirectoryName(configFilePath);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }

                // 写前备份现有配置
                if (hadOriginal)
                {
                    File.Copy(configFilePath, backupPath, true);
                }

                // 先写临时文件，再替换，降低半写入风险
                File.WriteAllText(tempPath, content, new UTF8Encoding(false));
                if (hadOriginal)
                {
                    File.Delete(configFilePath);
                }
                File.Move(tempPath, configFilePath);
                return true;
            }
            catch
            {
                // 清理临时文件
                try
                {
                    if (File.Exists(tempPath))
                    {
                        File.Delete(tempPath);
                    }
                }
                catch
                {
                    // 忽略清理失败
                }

                // 回滚：若备份存在且当前配置缺失，恢复之
                try
                {
                    if (File.Exists(backupPath) && !File.Exists(configFilePath))
                    {
                        File.Copy(backupPath, configFilePath, true);
                    }
                }
                catch
                {
                    // 忽略回滚失败
                }

                return false;
            }
        }
    }

    /// <summary>
    /// 订阅源服务（P1）：官方远程清单常量、时间占位符替换、清单规范化工具。
    /// 占位符规则严格对齐内核 utils/substore.go 的 timePlaceholderRe / formatTimePlaceholders。
    /// </summary>
    internal static class SubscriptionService
    {
        /// <summary>官方订阅源清单（beck-8/sub-urls「小而美.txt」）。</summary>
        public const string OfficialSourceUrl =
            "https://raw.githubusercontent.com/beck-8/sub-urls/refs/heads/main/%E5%B0%8F%E8%80%8C%E7%BE%8E.txt";

        public const string OfficialSourceName = "官方源 · 小而美 (beck-8/sub-urls)";

        // 对齐内核正则：\{(Ymd|Y_m_d|Y-m-d|Y|m|d)([+-]\d+)?\}
        private static readonly Regex TimePlaceholderRe =
            new Regex(@"\{(Ymd|Y_m_d|Y-m-d|Y|m|d)([+-]\d+)?\}", RegexOptions.Compiled);

        // Go 布局 -> .NET 格式串
        private static readonly Dictionary<string, string> DotNetFormats =
            new Dictionary<string, string>(StringComparer.Ordinal)
            {
                { "Y", "yyyy" },
                { "m", "MM" },
                { "d", "dd" },
                { "Ymd", "yyyyMMdd" },
                { "Y_m_d", "yyyy_MM_dd" },
                { "Y-m-d", "yyyy-MM-dd" }
            };

        /// <summary>
        /// 将 URL 中的时间占位符替换为当前日期（支持 ±N 天偏移）。
        /// 与内核 formatTimePlaceholders(url, time.Now()) 行为一致。
        /// </summary>
        public static string FormatTimePlaceholders(string url)
        {
            return FormatTimePlaceholders(url, DateTime.Now);
        }

        public static string FormatTimePlaceholders(string url, DateTime baseTime)
        {
            if (string.IsNullOrEmpty(url))
            {
                return url;
            }

            return TimePlaceholderRe.Replace(url, match =>
            {
                string token = match.Groups[1].Value;
                string offsetText = match.Groups[2].Value;
                int offset = 0;
                if (!string.IsNullOrEmpty(offsetText))
                {
                    int.TryParse(offsetText, out offset);
                }

                string format;
                if (!DotNetFormats.TryGetValue(token, out format))
                {
                    return match.Value;
                }

                return baseTime.AddDays(offset).ToString(format, CultureInfo.InvariantCulture);
            });
        }

        /// <summary>
        /// 从多行文本解析远程清单：去空行、去首尾空白、忽略 # 开头的注释行、去重（忽略大小写）。
        /// </summary>
        public static List<string> ParseRemoteList(string text)
        {
            var result = new List<string>();
            if (string.IsNullOrWhiteSpace(text))
            {
                return result;
            }

            string[] lines = text.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (string raw in lines)
            {
                string line = raw.Trim();
                if (line.Length == 0 || line.StartsWith("#", StringComparison.Ordinal))
                {
                    continue;
                }
                if (seen.Add(line))
                {
                    result.Add(line);
                }
            }
            return result;
        }

        /// <summary>把清单列表序列化为多行文本（一行一个 URL）。</summary>
        public static string ToText(IEnumerable<string> urls)
        {
            if (urls == null)
            {
                return string.Empty;
            }
            return string.Join(Environment.NewLine, urls);
        }
    }
}
