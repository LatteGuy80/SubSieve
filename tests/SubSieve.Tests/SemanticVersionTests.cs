using Xunit;
using subs_check.win.gui;

namespace SubSieve.Tests
{
    public class SemanticVersionTests
    {
        [Theory]
        [InlineData("v1.6.10", "v1.6.9", true)]
        [InlineData("1.6.6", "1.6.5", true)]
        [InlineData("v2.0.0", "1.9.9", true)]
        [InlineData("1.7", "1.6.9", true)]          // 缺失段补 0：1.7.0 > 1.6.9
        [InlineData("v1.6.6-beta", "v1.6.5", true)] // 忽略预发布后缀
        [InlineData("1.6.6", "1.6.6", false)]
        [InlineData("1.6.5", "1.6.6", false)]
        [InlineData("未知版本", "1.6.6", false)]      // 解析失败不报新版本
        [InlineData("", "1.6.6", false)]
        public void IsNewer_BehavesCorrectly(string candidate, string current, bool expected)
        {
            Assert.Equal(expected, SemanticVersion.IsNewer(candidate, current));
        }

        [Theory]
        [InlineData("v1.6.6", true)]
        [InlineData("1.6.6", true)]
        [InlineData("1.6", true)]
        [InlineData("1.6.6-beta", true)]
        [InlineData("1.6.6+build", true)]
        [InlineData("abc", false)]
        [InlineData("1.2.3.4.5", false)]
        public void TryParse_HandlesFormats(string text, bool expected)
        {
            SemanticVersion v;
            Assert.Equal(expected, SemanticVersion.TryParse(text, out v));
        }
    }
}
