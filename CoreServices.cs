using System;
using System.Linq;

namespace subs_check.win.gui
{
    /// <summary>
    /// P2-2 从 Form1 抽出的纯逻辑服务：不访问任何 UI 控件，无副作用，可独立测试。
    /// 方法体与原 Form1 实现逐字等价，Form1 保留同名薄包装转发，故现有调用点无需改动。
    /// </summary>

    /// <summary>cron 表达式校验与中文描述生成（对应内核 cron-expression 配置）。</summary>
    internal static class CronExpressionService
    {
        /// <summary>校验 5 段式 cron（分 时 日 月 周）是否合法。</summary>
        public static bool IsValid(string cronExpressionText)
        {
            string cronExpression = cronExpressionText.Trim();

            // 如果是空字符串，则不是有效表达式
            if (string.IsNullOrWhiteSpace(cronExpression))
                return false;

            // 分割cron表达式为5个部分：分钟 小时 日期 月份 星期
            string[] parts = cronExpression.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            // cron表达式必须有5个部分
            if (parts.Length != 5)
                return false;

            try
            {
                // 验证每个部分
                // 分钟 (0-59)
                if (!IsValidField(parts[0], 0, 59))
                    return false;

                // 小时 (0-23)
                if (!IsValidField(parts[1], 0, 23))
                    return false;

                // 日期 (1-31)
                if (!IsValidField(parts[2], 1, 31))
                    return false;

                // 月份 (1-12)
                if (!IsValidField(parts[3], 1, 12))
                    return false;

                // 星期 (0-7，0和7都表示星期日)
                if (!IsValidField(parts[4], 0, 7))
                    return false;

                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>验证cron表达式中的单个字段是否合法。</summary>
        public static bool IsValidField(string field, int min, int max)
        {
            // 处理通配符 "*"
            if (field == "*")
                return true;

            // 处理步长 "*/n"
            if (field.StartsWith("*/"))
            {
                string stepStr = field.Substring(2);
                if (int.TryParse(stepStr, out int step))
                    return step > 0 && step <= max;
                return false;
            }

            // 处理范围 "n-m"
            if (field.Contains("-"))
            {
                string[] range = field.Split('-');
                if (range.Length != 2)
                    return false;

                if (int.TryParse(range[0], out int start) && int.TryParse(range[1], out int end))
                    return start >= min && end <= max && start <= end;
                return false;
            }

            // 处理列表 "n,m,k"
            if (field.Contains(","))
            {
                string[] values = field.Split(',');
                foreach (string item in values)
                {
                    if (!int.TryParse(item, out int itemValue) || itemValue < min || itemValue > max)
                        return false;
                }
                return true;
            }

            // 处理单个数字
            if (int.TryParse(field, out int fieldValue))
                return fieldValue >= min && fieldValue <= max;

            return false;
        }

        /// <summary>获取cron表达式的友好文本说明。</summary>
        public static string GetDescription(string cronExpressionText)
        {
            try
            {
                string cronExpression = cronExpressionText.Trim();
                string[] parts = cronExpression.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                if (parts.Length != 5)
                    return "无效的cron表达式";

                // 分别解析每个部分
                string minuteDesc = ParsePart(parts[0], "分钟", 0, 59);
                string hourDesc = ParsePart(parts[1], "小时", 0, 23);
                string dayDesc = ParsePart(parts[2], "日", 1, 31);
                string monthDesc = ParsePart(parts[3], "月", 1, 12);
                string weekDesc = ParsePart(parts[4], "星期", 0, 7, true);

                // 组合最终说明
                string description = "执行时间: ";

                // 月份
                if (monthDesc != "每月")
                    description += monthDesc + "的";

                // 星期与日期的关系
                if (parts[2] == "*" && parts[4] != "*")
                    description += weekDesc + "的";
                else if (parts[2] != "*" && parts[4] == "*")
                    description += dayDesc;
                else if (parts[2] != "*" && parts[4] != "*")
                    description += $"{dayDesc}或{weekDesc}";
                else
                    description += "每天";

                // 时间（小时:分钟）
                description += $"{hourDesc}{minuteDesc}";

                return description;
            }
            catch
            {
                return "无法解析cron表达式";
            }
        }

        /// <summary>解析cron表达式的单个部分。</summary>
        public static string ParsePart(string part, string unit, int min, int max, bool isWeekday = false)
        {
            // 处理星号，表示每个时间单位
            if (part == "*")
            {
                return $"每{unit}";
            }

            // 处理步长 */n
            if (part.StartsWith("*/"))
            {
                int step = int.Parse(part.Substring(2));
                return $"每{step}{unit}";
            }

            // 处理范围 n-m
            if (part.Contains("-"))
            {
                string[] range = part.Split('-');
                int start = int.Parse(range[0]);
                int end = int.Parse(range[1]);

                if (isWeekday)
                {
                    string[] weekdays = { "星期日", "星期一", "星期二", "星期三", "星期四", "星期五", "星期六", "星期日" };
                    return $"从{weekdays[start]}到{weekdays[end]}";
                }

                return $"从{start}{unit}到{end}{unit}";
            }

            // 处理列表 n,m,k
            if (part.Contains(","))
            {
                string[] values = part.Split(',');
                if (isWeekday)
                {
                    string[] weekdays = { "星期日", "星期一", "星期二", "星期三", "星期四", "星期五", "星期六", "星期日" };
                    return string.Join("、", values.Select(v => weekdays[int.Parse(v)]));
                }
                return $"{string.Join("、", values)}{unit}";
            }

            // 处理单个数字
            int value = int.Parse(part);
            if (isWeekday)
            {
                string[] weekdays = { "星期日", "星期一", "星期二", "星期三", "星期四", "星期五", "星期六", "星期日" };
                return weekdays[value];
            }
            return $"{value}{unit}";
        }
    }

    /// <summary>日志文本处理：过滤内核输出中的 ANSI 转义序列。</summary>
    internal static class LogTextService
    {
        /// <summary>移除 "[2m"、"[0m"、"[92m" 等 ANSI 颜色/控制序列。</summary>
        public static string RemoveAnsiEscapeCodes(string input)
        {
            return System.Text.RegularExpressions.Regex.Replace(input, @"\x1B\[[0-9;]*[mGK]", string.Empty);
        }
    }

    /// <summary>
    /// P4-5 语义化版本比较：避免字符串直接比较导致 v1.6.10 &lt; v1.6.9 的误判。
    /// 支持可选的 v 前缀、1~4 段数字、缺失段补 0、忽略 "-beta" 等预发布后缀。
    /// 不依赖 NuGet.Versioning，保持零新增依赖。
    /// </summary>
    internal sealed class SemanticVersion : IComparable<SemanticVersion>
    {
        private readonly int[] _parts;

        public int Major { get { return _parts[0]; } }
        public int Minor { get { return _parts[1]; } }
        public int Patch { get { return _parts[2]; } }

        private SemanticVersion(int[] parts)
        {
            _parts = parts;
        }

        /// <summary>
        /// 尝试解析版本号。成功返回实例，失败（含 "未知版本"）返回 false。
        /// </summary>
        public static bool TryParse(string text, out SemanticVersion version)
        {
            version = null;
            if (string.IsNullOrWhiteSpace(text))
            {
                return false;
            }

            string value = text.Trim();
            if (value.StartsWith("v", StringComparison.OrdinalIgnoreCase))
            {
                value = value.Substring(1);
            }

            // 去掉预发布/构建元数据后缀（如 1.6.6-beta、1.6.6+build）
            int suffixAt = value.IndexOfAny(new[] { '-', '+' });
            if (suffixAt > 0)
            {
                value = value.Substring(0, suffixAt).TrimEnd('.');
            }

            if (value.Length == 0)
            {
                return false;
            }

            string[] segments = value.Split('.');
            if (segments.Length == 0 || segments.Length > 4)
            {
                return false;
            }

            var parts = new int[4];
            for (int i = 0; i < segments.Length; i++)
            {
                if (!int.TryParse(segments[i], out parts[i]) || parts[i] < 0)
                {
                    return false;
                }
            }
            version = new SemanticVersion(parts);
            return true;
        }

        public int CompareTo(SemanticVersion other)
        {
            if (other == null)
            {
                return 1;
            }
            for (int i = 0; i < 4; i++)
            {
                int cmp = _parts[i].CompareTo(other._parts[i]);
                if (cmp != 0)
                {
                    return cmp;
                }
            }
            return 0;
        }

        /// <summary>candidate 是否比 current 更新（解析失败时返回 false，即不报新版本）。</summary>
        public static bool IsNewer(string candidate, string current)
        {
            SemanticVersion a, b;
            if (!TryParse(candidate, out a) || !TryParse(current, out b))
            {
                return false;
            }
            return a.CompareTo(b) > 0;
        }
    }
}
