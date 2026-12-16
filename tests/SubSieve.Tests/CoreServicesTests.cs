using Xunit;
using subs_check.win.gui;

namespace SubSieve.Tests
{
    public class CronAndLogTests
    {
        [Theory]
        [InlineData("0 3 * * *", true)]
        [InlineData("*/5 * * * *", true)]
        [InlineData("55 23 * * 1", true)]
        [InlineData("0 3 * *", false)]
        [InlineData("60 3 * * *", false)]   // 分钟越界
        [InlineData("0 24 * * *", false)]   // 小时越界
        [InlineData("", false)]
        public void CronIsValid(string cron, bool expected)
        {
            Assert.Equal(expected, CronExpressionService.IsValid(cron));
        }

        [Fact]
        public void CronDescription_NotEmptyForValid()
        {
            string desc = CronExpressionService.GetDescription("0 3 * * *");
            Assert.False(string.IsNullOrWhiteSpace(desc));
        }

        [Theory]
        [InlineData("\x1b[2mhello\x1b[0m", "hello")]
        [InlineData("\x1b[92mgreen\x1b[0m text", "green text")]
        [InlineData("plain text", "plain text")]
        [InlineData("", "")]
        public void RemoveAnsiEscapeCodes(string input, string expected)
        {
            Assert.Equal(expected, LogTextService.RemoveAnsiEscapeCodes(input));
        }
    }
}
