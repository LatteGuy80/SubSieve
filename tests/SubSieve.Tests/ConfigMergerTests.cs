using System.Collections.Generic;
using Xunit;
using subs_check.win.gui;

namespace SubSieve.Tests
{
    public class ConfigMergerTests
    {
        [Fact]
        public void DeepMerge_OverlayScalarsWin()
        {
            var baseConfig = new Dictionary<string, object>
            {
                { "concurrent", 8 },
                { "save-method", "local" }
            };
            var overlay = new Dictionary<string, object>
            {
                { "concurrent", 16 }
            };

            var result = ConfigMerger.DeepMerge(baseConfig, overlay);

            Assert.Equal(16, result["concurrent"]);
            Assert.Equal("local", result["save-method"]); // base 保留
            Assert.Equal(8, baseConfig["concurrent"]);     // 入参未被修改
        }

        [Fact]
        public void DeepMerge_NestedMapsRecursive()
        {
            var baseConfig = new Dictionary<string, object>
            {
                { "dns", new Dictionary<string, object> { { "a", 1 }, { "b", 2 } } }
            };
            var overlay = new Dictionary<string, object>
            {
                { "dns", new Dictionary<string, object> { { "b", 99 }, { "c", 3 } } }
            };

            var result = ConfigMerger.DeepMerge(baseConfig, overlay);
            var dns = (Dictionary<string, object>)result["dns"];

            Assert.Equal(1, dns["a"]);
            Assert.Equal(99, dns["b"]);
            Assert.Equal(3, dns["c"]);
        }

        [Fact]
        public void DeepMergeText_OverlayOverridesBase()
        {
            string baseYaml = "concurrent: 8\nsave-method: local\n";
            string overlayYaml = "concurrent: 12\n";

            var result = ConfigMerger.DeepMergeText(baseYaml, overlayYaml);

            Assert.Equal("12", result["concurrent"].ToString());
            Assert.Equal("local", result["save-method"].ToString());
        }

        [Fact]
        public void DeepMerge_NullOverlayReturnsBaseClone()
        {
            var baseConfig = new Dictionary<string, object> { { "x", 1 } };
            var result = ConfigMerger.DeepMerge(baseConfig, null);
            Assert.Equal(1, result["x"]);
            result["x"] = 2;
            Assert.Equal(1, baseConfig["x"]);
        }
    }
}
