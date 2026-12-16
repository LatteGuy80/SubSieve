using System;
using System.IO;
using Xunit;
using subs_check.win.gui;

namespace SubSieve.Tests
{
    public class ChecksumHelperTests
    {
        private const string Hash = "2e45d5ccbbcd1dff07af252eebc43a24b7e84fd2f01c13bc5e730c5829247daf";

        [Fact]
        public void ParseHash_GoreleaserTwoSpaces()
        {
            string content = Hash + "  subs-check_Windows_x86_64.zip\n" +
                             "aabbcc  subs-check_Windows_arm64.zip\n";
            Assert.Equal(Hash, ChecksumHelper.ParseHash(content, "subs-check_Windows_x86_64.zip"));
        }

        [Fact]
        public void ParseHash_BinaryStarPrefix()
        {
            string content = Hash + "  *subs-check.exe\n";
            Assert.Equal(Hash, ChecksumHelper.ParseHash(content, "subs-check.exe"));
        }

        [Fact]
        public void ParseHash_NotFoundReturnsNull()
        {
            string content = Hash + "  other.zip\n";
            Assert.Null(ChecksumHelper.ParseHash(content, "missing.zip"));
        }

        [Fact]
        public void ComputeAndMatches_RoundTrip()
        {
            string path = Path.Combine(Path.GetTempPath(), "subsieve-test-" + Guid.NewGuid().ToString("N") + ".txt");
            try
            {
                File.WriteAllText(path, "hello checksum");
                string hash = ChecksumHelper.ComputeSha256(path);
                Assert.Equal(64, hash.Length);
                Assert.True(ChecksumHelper.Matches(path, hash));
                Assert.False(ChecksumHelper.Matches(path, new string('0', 64)));
            }
            finally
            {
                if (File.Exists(path)) File.Delete(path);
            }
        }
    }
}
