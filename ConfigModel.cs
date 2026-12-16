using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace subs_check.win.gui
{
    /// <summary>
    /// P2-3 强类型配置契约层。
    /// 以 subs-check 1.6.6 config/config.go 的 71 个 yaml 字段为唯一真源，提供：
    ///   1) ConfigSchema —— 字段白名单与类型，用于漂移检测（防止再写出内核不识别的字段）；
    ///   2) KernelConfig —— 强类型映射，供后续 SaveConfig/ReadConfig 渐进接入；
    ///   3) ConfigMerger —— more.yaml 真正的 YAML 节点深合并（替代字符串拼接）。
    /// 本文件为纯增量：不改动现有 Serializer/Deserializer 的行为，接入由 P2 后续小步完成。
    /// 目标框架 .NET Framework 4.7.2，仅使用该版本可用 API。
    /// </summary>

    /// <summary>内核配置值的语义类型（用于校验与 UI 映射）。</summary>
    internal enum ConfigValueKind
    {
        Bool,
        Int,
        Float,
        String,
        StringList,
        Nested
    }

    /// <summary>单个内核字段的契约定义。</summary>
    internal sealed class ConfigFieldDef
    {
        public string Key { get; private set; }
        public ConfigValueKind Kind { get; private set; }
        public string GoField { get; private set; }

        public ConfigFieldDef(string key, ConfigValueKind kind, string goField)
        {
            Key = key;
            Kind = kind;
            GoField = goField;
        }
    }

    /// <summary>
    /// 内核配置字段目录（config.go 67 个顶层 yaml tag + dns 4 个子字段，共 71）。
    /// 这是「GUI ↔ 内核」契约的可执行副本；内核升级时对照 config.go 更新此表即可发现漂移。
    /// </summary>
    internal static class ConfigSchema
    {
        private static readonly Dictionary<string, ConfigFieldDef> TopLevel =
            new Dictionary<string, ConfigFieldDef>(StringComparer.Ordinal)
            {
                { "print-progress",            F("print-progress", ConfigValueKind.Bool, "PrintProgress") },
                { "ipv6",                      F("ipv6", ConfigValueKind.Bool, "IPv6") },
                { "concurrent",                F("concurrent", ConfigValueKind.Int, "Concurrent") },
                { "speed-concurrent",          F("speed-concurrent", ConfigValueKind.Int, "SpeedConcurrent") },
                { "media-concurrent",          F("media-concurrent", ConfigValueKind.Int, "MediaConcurrent") },
                { "shuffle-test-order",        F("shuffle-test-order", ConfigValueKind.Bool, "ShuffleTestOrder") },
                { "check-interval",            F("check-interval", ConfigValueKind.Int, "CheckInterval") },
                { "cron-expression",           F("cron-expression", ConfigValueKind.String, "CronExpression") },
                { "alive-test-url",            F("alive-test-url", ConfigValueKind.String, "AliveTestUrl") },
                { "speed-test-url",            F("speed-test-url", ConfigValueKind.String, "SpeedTestUrl") },
                { "download-timeout",          F("download-timeout", ConfigValueKind.Int, "DownloadTimeout") },
                { "download-mb",               F("download-mb", ConfigValueKind.Int, "DownloadMB") },
                { "total-speed-limit",         F("total-speed-limit", ConfigValueKind.Int, "TotalSpeedLimit") },
                { "min-speed",                 F("min-speed", ConfigValueKind.Int, "MinSpeed") },
                { "timeout",                   F("timeout", ConfigValueKind.Int, "Timeout") },
                { "media-check-timeout",       F("media-check-timeout", ConfigValueKind.Int, "MediaCheckTimeout") },
                { "filter-regex",              F("filter-regex", ConfigValueKind.String, "FilterRegex") },
                { "save-method",               F("save-method", ConfigValueKind.String, "SaveMethod") },
                { "webdav-url",                F("webdav-url", ConfigValueKind.String, "WebDAVURL") },
                { "webdav-username",           F("webdav-username", ConfigValueKind.String, "WebDAVUsername") },
                { "webdav-password",           F("webdav-password", ConfigValueKind.String, "WebDAVPassword") },
                { "github-token",              F("github-token", ConfigValueKind.String, "GithubToken") },
                { "github-gist-id",            F("github-gist-id", ConfigValueKind.String, "GithubGistID") },
                { "github-api-mirror",         F("github-api-mirror", ConfigValueKind.String, "GithubAPIMirror") },
                { "worker-url",                F("worker-url", ConfigValueKind.String, "WorkerURL") },
                { "worker-token",              F("worker-token", ConfigValueKind.String, "WorkerToken") },
                { "s3-endpoint",               F("s3-endpoint", ConfigValueKind.String, "S3Endpoint") },
                { "s3-access-id",              F("s3-access-id", ConfigValueKind.String, "S3AccessID") },
                { "s3-secret-key",             F("s3-secret-key", ConfigValueKind.String, "S3SecretKey") },
                { "s3-bucket",                 F("s3-bucket", ConfigValueKind.String, "S3Bucket") },
                { "s3-use-ssl",                F("s3-use-ssl", ConfigValueKind.Bool, "S3UseSSL") },
                { "s3-bucket-lookup",          F("s3-bucket-lookup", ConfigValueKind.String, "S3BucketLookup") },
                { "sub-urls-retry",            F("sub-urls-retry", ConfigValueKind.Int, "SubUrlsReTry") },
                { "sub-urls-retry-interval",   F("sub-urls-retry-interval", ConfigValueKind.Int, "SubUrlsRetryInterval") },
                { "sub-urls-timeout",          F("sub-urls-timeout", ConfigValueKind.Int, "SubUrlsTimeout") },
                { "sub-urls-concurrent",       F("sub-urls-concurrent", ConfigValueKind.Int, "SubUrlsConcurrent") },
                { "sub-urls-get-ua",           F("sub-urls-get-ua", ConfigValueKind.String, "SubUrlsGetUA") },
                { "sub-urls-remote",           F("sub-urls-remote", ConfigValueKind.StringList, "SubUrlsRemote") },
                { "sub-urls",                  F("sub-urls", ConfigValueKind.StringList, "SubUrls") },
                { "success-rate",              F("success-rate", ConfigValueKind.Float, "SuccessRate") },
                { "mihomo-api-url",            F("mihomo-api-url", ConfigValueKind.String, "MihomoApiUrl") },
                { "mihomo-api-secret",         F("mihomo-api-secret", ConfigValueKind.String, "MihomoApiSecret") },
                { "listen-port",               F("listen-port", ConfigValueKind.String, "ListenPort") },
                { "rename-node",               F("rename-node", ConfigValueKind.Bool, "RenameNode") },
                { "output-dir",                F("output-dir", ConfigValueKind.String, "OutputDir") },
                { "apprise-api-server",        F("apprise-api-server", ConfigValueKind.String, "AppriseApiServer") },
                { "recipient-url",             F("recipient-url", ConfigValueKind.StringList, "RecipientUrl") },
                { "notify-title",              F("notify-title", ConfigValueKind.String, "NotifyTitle") },
                { "sub-store-port",            F("sub-store-port", ConfigValueKind.String, "SubStorePort") },
                { "sub-store-path",            F("sub-store-path", ConfigValueKind.String, "SubStorePath") },
                { "sub-store-sync-cron",       F("sub-store-sync-cron", ConfigValueKind.String, "SubStoreSyncCron") },
                { "sub-store-push-service",    F("sub-store-push-service", ConfigValueKind.String, "SubStorePushService") },
                { "sub-store-produce-cron",    F("sub-store-produce-cron", ConfigValueKind.String, "SubStoreProduceCron") },
                { "mihomo-overwrite-url",      F("mihomo-overwrite-url", ConfigValueKind.String, "MihomoOverwriteUrl") },
                { "media-check",               F("media-check", ConfigValueKind.Bool, "MediaCheck") },
                { "platforms",                 F("platforms", ConfigValueKind.StringList, "Platforms") },
                { "success-limit",             F("success-limit", ConfigValueKind.Int, "SuccessLimit") },
                { "node-prefix",               F("node-prefix", ConfigValueKind.String, "NodePrefix") },
                { "node-type",                 F("node-type", ConfigValueKind.StringList, "NodeType") },
                { "enable-web-ui",             F("enable-web-ui", ConfigValueKind.Bool, "EnableWebUI") },
                { "api-key",                   F("api-key", ConfigValueKind.String, "APIKey") },
                { "github-proxy",              F("github-proxy", ConfigValueKind.String, "GithubProxy") },
                { "proxy",                     F("proxy", ConfigValueKind.String, "Proxy") },
                { "callback-script",           F("callback-script", ConfigValueKind.String, "CallbackScript") },
                { "filter",                    F("filter", ConfigValueKind.StringList, "Filter") },
                { "keep-days",                 F("keep-days", ConfigValueKind.Int, "KeepDays") },
                { "dns",                       F("dns", ConfigValueKind.Nested, "DNS") }
            };

        /// <summary>dns 节点的子字段（嵌套）。</summary>
        private static readonly Dictionary<string, ConfigFieldDef> DnsChildren =
            new Dictionary<string, ConfigFieldDef>(StringComparer.Ordinal)
            {
                { "enable",                    F("enable", ConfigValueKind.Bool, "Enable") },
                { "nameserver",                F("nameserver", ConfigValueKind.StringList, "Nameserver") },
                { "proxy-server-nameserver",   F("proxy-server-nameserver", ConfigValueKind.StringList, "ProxyServerNameserver") },
                { "default-nameserver",        F("default-nameserver", ConfigValueKind.StringList, "DefaultNameserver") }
            };

        private static ConfigFieldDef F(string key, ConfigValueKind kind, string goField)
        {
            return new ConfigFieldDef(key, kind, goField);
        }

        /// <summary>顶级字段总数（67）。</summary>
        public static int TopLevelCount { get { return TopLevel.Count; } }

        /// <summary>含 dns 子字段在内的全部字段数（71）。</summary>
        public static int TotalCount { get { return TopLevel.Count + DnsChildren.Count; } }

        public static IEnumerable<string> AllKeys
        {
            get { return TopLevel.Keys.Concat(DnsChildren.Keys); }
        }

        public static bool IsTopLevelKey(string key)
        {
            return !string.IsNullOrEmpty(key) && TopLevel.ContainsKey(key);
        }

        public static bool IsDnsChildKey(string key)
        {
            return !string.IsNullOrEmpty(key) && DnsChildren.ContainsKey(key);
        }

        public static ConfigFieldDef Get(string key)
        {
            ConfigFieldDef def;
            if (TopLevel.TryGetValue(key ?? string.Empty, out def))
            {
                return def;
            }
            if (DnsChildren.TryGetValue(key ?? string.Empty, out def))
            {
                return def;
            }
            return null;
        }

        /// <summary>
        /// 找出 config 字典中内核不识别的字段（顶层）。
        /// 用于 P2 后续在 SaveConfig 写盘前做漂移检测：P0 修复的 5 个无效字段若回归会被立即发现。
        /// </summary>
        public static List<string> FindUnknownTopLevelKeys(IEnumerable<string> keys)
        {
            var result = new List<string>();
            if (keys == null)
            {
                return result;
            }
            foreach (string key in keys)
            {
                if (!string.IsNullOrEmpty(key) && !TopLevel.ContainsKey(key) && !result.Contains(key))
                {
                    result.Add(key);
                }
            }
            return result;
        }
    }

    /// <summary>内核 dns 节点的强类型映射。</summary>
    internal sealed class DnsConfigModel
    {
        public bool Enable { get; set; }
        public List<string> Nameserver { get; set; }
        public List<string> ProxyServerNameserver { get; set; }
        public List<string> DefaultNameserver { get; set; }
    }

    /// <summary>
    /// 内核配置的强类型映射（与 config.go 67 个顶层字段一一对应）。
    /// 当前作为契约文档与后续接入目标；Serializer 仍使用 Dictionary，避免一次性大改带来的编译风险。
    /// </summary>
    internal sealed class KernelConfig
    {
        public bool PrintProgress { get; set; }
        public bool IPv6 { get; set; }
        public int Concurrent { get; set; }
        public int SpeedConcurrent { get; set; }
        public int MediaConcurrent { get; set; }
        public bool ShuffleTestOrder { get; set; }
        public int CheckInterval { get; set; }
        public string CronExpression { get; set; }
        public string AliveTestUrl { get; set; }
        public string SpeedTestUrl { get; set; }
        public int DownloadTimeout { get; set; }
        public int DownloadMB { get; set; }
        public int TotalSpeedLimit { get; set; }
        public int MinSpeed { get; set; }
        public int Timeout { get; set; }
        public int MediaCheckTimeout { get; set; }
        public string FilterRegex { get; set; }
        public string SaveMethod { get; set; }
        public string WebDAVURL { get; set; }
        public string WebDAVUsername { get; set; }
        public string WebDAVPassword { get; set; }
        public string GithubToken { get; set; }
        public string GithubGistID { get; set; }
        public string GithubAPIMirror { get; set; }
        public string WorkerURL { get; set; }
        public string WorkerToken { get; set; }
        public string S3Endpoint { get; set; }
        public string S3AccessID { get; set; }
        public string S3SecretKey { get; set; }
        public string S3Bucket { get; set; }
        public bool S3UseSSL { get; set; }
        public string S3BucketLookup { get; set; }
        public int SubUrlsReTry { get; set; }
        public int SubUrlsRetryInterval { get; set; }
        public int SubUrlsTimeout { get; set; }
        public int SubUrlsConcurrent { get; set; }
        public string SubUrlsGetUA { get; set; }
        public List<string> SubUrlsRemote { get; set; }
        public List<string> SubUrls { get; set; }
        public float SuccessRate { get; set; }
        public string MihomoApiUrl { get; set; }
        public string MihomoApiSecret { get; set; }
        public string ListenPort { get; set; }
        public bool RenameNode { get; set; }
        public string OutputDir { get; set; }
        public string AppriseApiServer { get; set; }
        public List<string> RecipientUrl { get; set; }
        public string NotifyTitle { get; set; }
        public string SubStorePort { get; set; }
        public string SubStorePath { get; set; }
        public string SubStoreSyncCron { get; set; }
        public string SubStorePushService { get; set; }
        public string SubStoreProduceCron { get; set; }
        public string MihomoOverwriteUrl { get; set; }
        public bool MediaCheck { get; set; }
        public List<string> Platforms { get; set; }
        public int SuccessLimit { get; set; }
        public string NodePrefix { get; set; }
        public List<string> NodeType { get; set; }
        public bool EnableWebUI { get; set; }
        public string APIKey { get; set; }
        public string GithubProxy { get; set; }
        public string Proxy { get; set; }
        public string CallbackScript { get; set; }
        public List<string> Filter { get; set; }
        public int KeepDays { get; set; }
        public DnsConfigModel DNS { get; set; }

        public KernelConfig()
        {
            SubUrlsRemote = new List<string>();
            SubUrls = new List<string>();
            RecipientUrl = new List<string>();
            Platforms = new List<string>();
            NodeType = new List<string>();
            Filter = new List<string>();
            DNS = new DnsConfigModel
            {
                Nameserver = new List<string>(),
                ProxyServerNameserver = new List<string>(),
                DefaultNameserver = new List<string>()
            };
        }
    }

    /// <summary>
    /// YAML 节点深合并：用于 more.yaml 覆盖主配置，替代原来的字符串拼接。
    /// 行为：按 key 递归合并；同级标量/列表以 overlay 为准；overlay 的嵌套节点逐项并入 base。
    /// 输入为 YamlDotNet 反序列化得到的 Dictionary&lt;string, object&gt; / List&lt;object&gt; 树。
    /// </summary>
    internal static class ConfigMerger
    {
        /// <summary>把 overlay 深合并进 base，返回新字典（不修改入参）。</summary>
        public static Dictionary<string, object> DeepMerge(
            Dictionary<string, object> baseConfig,
            Dictionary<string, object> overlay)
        {
            var result = CloneTopLevel(baseConfig);
            if (overlay == null)
            {
                return result;
            }

            foreach (KeyValuePair<string, object> pair in overlay)
            {
                if (pair.Key == null)
                {
                    continue;
                }

                object existing;
                if (result.TryGetValue(pair.Key, out existing) &&
                    IsMap(existing) && IsMap(pair.Value))
                {
                    result[pair.Key] = DeepMerge(
                        AsMap(existing),
                        AsMap(pair.Value));
                }
                else
                {
                    // 标量、列表、null 以及新增 key 一律以 overlay 为准
                    result[pair.Key] = CloneValue(pair.Value);
                }
            }
            return result;
        }

        /// <summary>
        /// 便捷重载：接收 YAML 文本，用 YamlDotNet 解析两个文档后合并。
        /// 解析失败时抛出的异常由调用方捕获并给出友好提示。
        /// </summary>
        public static Dictionary<string, object> DeepMergeText(string baseYaml, string overlayYaml)
        {
            var deserializer = new YamlDotNet.Serialization.DeserializerBuilder()
                .Build();

            Dictionary<string, object> baseConfig = string.IsNullOrWhiteSpace(baseYaml)
                ? new Dictionary<string, object>()
                : deserializer.Deserialize<Dictionary<string, object>>(baseYaml) ?? new Dictionary<string, object>();

            Dictionary<string, object> overlay = string.IsNullOrWhiteSpace(overlayYaml)
                ? new Dictionary<string, object>()
                : deserializer.Deserialize<Dictionary<string, object>>(overlayYaml) ?? new Dictionary<string, object>();

            return DeepMerge(baseConfig, overlay);
        }

        private static Dictionary<string, object> CloneTopLevel(Dictionary<string, object> source)
        {
            var result = new Dictionary<string, object>(StringComparer.Ordinal);
            if (source == null)
            {
                return result;
            }
            foreach (KeyValuePair<string, object> pair in source)
            {
                if (pair.Key != null)
                {
                    result[pair.Key] = CloneValue(pair.Value);
                }
            }
            return result;
        }

        private static object CloneValue(object value)
        {
            if (value is Dictionary<string, object>)
            {
                return CloneTopLevel((Dictionary<string, object>)value);
            }
            if (value is Dictionary<object, object>)
            {
                return CloneTopLevel(AsMap(value));
            }
            // List / 标量直接复用引用：合并过程不修改它们；序列化时只读。
            return value;
        }

        private static bool IsMap(object value)
        {
            // YamlDotNet 对嵌套 map 可能给出 Dictionary<string, object> 或 Dictionary<object, object>
            return value is Dictionary<string, object> || value is Dictionary<object, object>;
        }

        private static Dictionary<string, object> AsMap(object value)
        {
            Dictionary<string, object> typed = value as Dictionary<string, object>;
            if (typed != null)
            {
                return typed;
            }

            Dictionary<object, object> loose = value as Dictionary<object, object>;
            if (loose == null)
            {
                return null;
            }

            var result = new Dictionary<string, object>(StringComparer.Ordinal);
            foreach (KeyValuePair<object, object> pair in loose)
            {
                if (pair.Key != null)
                {
                    result[Convert.ToString(pair.Key, CultureInfo.InvariantCulture)] = pair.Value;
                }
            }
            return result;
        }
    }
}
