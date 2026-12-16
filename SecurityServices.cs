using System;
using System.Security.Cryptography;
using System.Text;

namespace subs_check.win.gui
{
    /// <summary>
    /// P4-1 安全服务：强随机 API Key 生成 + DPAPI 加密存储。
    ///
    /// 内核契约约束（关键）：subs-check 内核从 config.yaml 明文读取 api-key，
    /// 因此写入 config.yaml 的必须是明文。本服务的加密副本仅用于 GUI 自用
    /// （gui-settings.json），避免 GUI 侧以明文保存同一密钥；两者值相同，
    /// 但落盘位置不同——config.yaml 是内核必需，gui-settings.json 是 GUI 私有。
    ///
    /// DPAPI 作用域 CurrentUser：密文仅能在同一 Windows 用户下解密，
    /// 换用户/换机器会解密失败，此时按"无有效自用 key"处理并重新生成。
    /// 目标框架 .NET Framework 4.7.2，ProtectedData 在 System.Security.dll。
    /// </summary>
    internal static class SecurityServices
    {
        /// <summary>旧版硬编码默认 key，仅用于识别历史配置，不再作为新 key 使用。</summary>
        public const string LegacyDefaultKey = "CMLiussss";

        /// <summary>
        /// 生成强随机 API Key：24 字节密码学随机数转 Base64URL（32 字符，无 +/=）。
        /// 比旧的"计算机名 MD5"（可预测）安全性显著提升。
        /// </summary>
        public static string GenerateApiKey()
        {
            byte[] bytes = new byte[24];
            RandomNumberGenerator.Fill(bytes);
            return Convert.ToBase64String(bytes)
                .TrimEnd('=')
                .Replace('+', '-')
                .Replace('/', '_');
        }

        /// <summary>用 DPAPI（当前用户作用域）加密字符串，返回 Base64 密文。</summary>
        public static string Protect(string plainText)
        {
            if (string.IsNullOrEmpty(plainText))
            {
                return plainText;
            }
            byte[] plain = Encoding.UTF8.GetBytes(plainText);
            byte[] cipher = ProtectedData.Protect(
                plain,
                GetEntropy(),
                DataProtectionScope.CurrentUser);
            return Convert.ToBase64String(cipher);
        }

        /// <summary>DPAPI 解密；失败（换用户/换机器/密文损坏）返回 null，由调用方降级。</summary>
        public static string Unprotect(string cipherText)
        {
            if (string.IsNullOrEmpty(cipherText))
            {
                return null;
            }
            try
            {
                byte[] cipher = Convert.FromBase64String(cipherText);
                byte[] plain = ProtectedData.Unprotect(
                    cipher,
                    GetEntropy(),
                    DataProtectionScope.CurrentUser);
                return Encoding.UTF8.GetString(plain);
            }
            catch
            {
                // 解密失败不阻断主流程：按"无有效自用 key"处理
                return null;
            }
        }

        /// <summary>
        /// 判断给定 key 是否为旧版可预测 key（硬编码默认值或计算机名 MD5）。
        /// 命中时 GUI 应生成新 key 替换，而非继续沿用不安全的默认值。
        /// </summary>
        public static bool IsWeakKey(string key, string computerNameMd5)
        {
            if (string.IsNullOrEmpty(key))
            {
                return true;
            }
            return string.Equals(key, LegacyDefaultKey, StringComparison.Ordinal)
                || (!string.IsNullOrEmpty(computerNameMd5)
                    && string.Equals(key, computerNameMd5, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// 应用固定附加熵，降低同机其他程序误解密的概率（非机密，仅区分用途）。
        /// </summary>
        private static byte[] GetEntropy()
        {
            return Encoding.UTF8.GetBytes("SubSieve.GUI.ApiKey.v1");
        }
    }
}
