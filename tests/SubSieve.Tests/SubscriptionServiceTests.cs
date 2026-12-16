using System;
using System.Collections.Generic;
using Xunit;
using subs_check.win.gui;

namespace SubSieve.Tests
{
    public class SubscriptionServiceTests
    {
        [Fact]
        public void FormatTimePlaceholders_ReplacesTokens()
        {
            var baseTime = new DateTime(2026, 12, 16);
            Assert.Equal("https://x/20261216/sub.yaml",
                SubscriptionService.FormatTimePlaceholders("https://x/{Ymd}/sub.yaml", baseTime));
            Assert.Equal("https://x/2026-12-16/sub.yaml",
                SubscriptionService.FormatTimePlaceholders("https://x/{Y-m-d}/sub.yaml", baseTime));
            Assert.Equal("https://x/2026_12_16/sub.yaml",
                SubscriptionService.FormatTimePlaceholders("https://x/{Y_m_d}/sub.yaml", baseTime));
        }

        [Fact]
        public void FormatTimePlaceholders_SupportsDayOffset()
        {
            var baseTime = new DateTime(2026, 12, 16);
            Assert.Equal("https://x/20261215/sub", // -1 天 = 昨天
                SubscriptionService.FormatTimePlaceholders("https://x/{Ymd-1}/sub", baseTime));
            Assert.Equal("https://x/20261217/sub", // +1 天 = 明天
                SubscriptionService.FormatTimePlaceholders("https://x/{Ymd+1}/sub", baseTime));
        }

        [Fact]
        public void FormatTimePlaceholders_LeavesUnknownTokens()
        {
            var baseTime = new DateTime(2026, 12, 16);
            Assert.Equal("https://x/{Foo}/sub",
                SubscriptionService.FormatTimePlaceholders("https://x/{Foo}/sub", baseTime));
        }

        [Fact]
        public void ParseRemoteList_SkipsCommentsBlanksAndDuplicates()
        {
            string text = "# 注释\nhttps://a/sub\n\n  https://b/sub  \nhttps://a/sub\n#另一注释\nhttps://c/sub";
            List<string> result = SubscriptionService.ParseRemoteList(text);
            Assert.Equal(3, result.Count);
            Assert.Equal("https://a/sub", result[0]);
            Assert.Equal("https://b/sub", result[1]);
            Assert.Equal("https://c/sub", result[2]);
        }

        [Fact]
        public void ToText_RoundTripsWithParseRemoteList()
        {
            var urls = new List<string> { "https://a", "https://b", "https://c" };
            string text = SubscriptionService.ToText(urls);
            List<string> back = SubscriptionService.ParseRemoteList(text);
            Assert.Equal(urls, back);
        }
    }
}
