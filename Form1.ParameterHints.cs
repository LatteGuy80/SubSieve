using System.Windows.Forms;

namespace subs_check.win.gui
{
    /// <summary>
    /// 参数悬浮提示：把每个参数的含义、推荐值和理由集中维护。
    /// 针对"Windows + 联通千兆光纤 + v2rayN 本地订阅"场景做了默认值优化。
    /// 说明文字统一格式：第一句讲是什么，第二句讲推荐值，第三句讲为什么。
    /// </summary>
    public partial class Form1
    {
        private void ApplyParameterHints()
        {
            // 让提示显示更久，便于阅读多行说明
            toolTipMain.AutoPopDelay = 12000;
            toolTipMain.InitialDelay = 400;
            toolTipMain.ReshowDelay = 300;

            // ===== 基本参数 =====
            Hint(numConcurrency,
                "并发线程数：同时测试多少个节点的延迟（测活阶段）。\n" +
                "推荐 64（千兆宽带）。\n" +
                "测活只发一个几 KB 的请求，千兆带宽完全带得动，并发高一点能把上千个节点很快筛完；" +
                "注意这只是测活并发，真正的测速并发固定为 8，不受它影响。", lblConcurrency);

            Hint(numIntervalMinutes,
                "检查间隔（分钟）：后台运行时每隔多久自动测一轮。\n" +
                "推荐 120 分钟（2 小时）。\n" +
                "免费节点变动快，但跑一轮要几分钟、还耗流量，2 小时是速度与流量的平衡点。" +
                "双击此框可切换成 cron 表达式（更精确地指定几点执行）。", lblIntervalMinutes);

            Hint(numTimeoutMs,
                "超时时间（毫秒）：一个节点最多等多久才算连接成功。\n" +
                "推荐 4000（4 秒）。\n" +
                "免费节点质量参差，4 秒足够完成握手，又不至于为僵死节点白等太久；" +
                "调太低会误杀慢节点，调太高会拖慢整轮。", lblTimeoutMs);

            Hint(numMinSpeedKb,
                "测速下限（KB/s）：下载速度低于此值的节点直接丢弃。\n" +
                "推荐 512（约等于 4Mbps）。\n" +
                "512KB/s 已能流畅看 1080p，门槛放低可以多留可用节点；" +
                "调太高会让最终节点很少。0 表示不过滤。", lblMinSpeedKb);

            Hint(txtCron,
                "cron 表达式：按日历定时执行，比「间隔分钟」更精确。\n" +
                "推荐留空（用上面的 2 小时间隔即可）。\n" +
                "示例：0 */2 * * * 每2小时整点；0 0 * * * 每天0点；*/30 * * * * 每30分钟。" +
                "双击此框可切回「间隔分钟」模式。");

            Hint(cboOutputFormat,
                "订阅格式：复制给 v2rayN 用的订阅类型。\n" +
                "推荐「通用订阅」（base64，v2rayN 兼容性最好）。\n" +
                "「Clash」是带规则的 Mihomo/Clash 订阅，适合 Clash 系客户端；" +
                "v2rayN 直接导入建议用通用订阅。");

            Hint(chkAutoStart,
                "开机自启：Windows 启动时自动运行本程序。\n" +
                "推荐按需开启。\n" +
                "配合后台托盘运行，开机后自动开始定时测速，无需手动打开。");

            // ===== 节点与测速参数 =====
            Hint(chkIpQuery,
                "节点地址查询：用节点 IP 查归属地，给节点加上国家/速度标签。\n" +
                "推荐开启。\n" +
                "v2rayN 里能一眼看出节点地区和速度（如 美国|5.6MB/s），方便挑选；" +
                "代价是整体检查稍慢一点点。");

            Hint(chkMediaCheck,
                "流媒体检测：检测节点能否解锁 Netflix/OpenAI 等，并标注 IP 风控值。\n" +
                "推荐关闭（纯代理用途）。\n" +
                "检测会显著拖慢整轮并检查更多域名；只有你需要看流媒体或挑低风控 IP 时才开。" +
                "开启前需先打开「节点地址查询」。");

            Hint(chkKeepCount,
                "节点保存数目：限制最终保留的可用节点数量。\n" +
                "推荐不勾选（不限制，保留全部可用节点）。\n" +
                "节点越多，v2rayN 里可选余地越大；只有在节点过多想精简时才勾选。", numKeepCount);

            Hint(numSpeedSeconds,
                "测速时间（秒）：单个节点下载测速持续多久。\n" +
                "推荐 10 秒（上限）。\n" +
                "采样越久速度读数越准；10 秒配合内置测速文件足以测出真实带宽。", lblSpeedSeconds);

            Hint(cboSpeedTestUrl,
                "测速地址：下载测速用的文件链接。\n" +
                "推荐保持内置地址不变。\n" +
                "不要改成 Speedtest/Cloudflare 的链接，很多节点会屏蔽这些站点导致测速失败；" +
                "内置地址最稳妥。", lblSpeedTestUrl);

            Hint(cboClashOverride,
                "覆写规则：生成 Clash 订阅时附带的分流规则。\n" +
                "推荐保持内置 ACL4SSR。\n" +
                "只有用 Clash 格式且需要自定义分流时才改；用 v2rayN 通用订阅时此项不生效。", lblClashOverride);

            // ===== 订阅源 =====
            Hint(txtSubscriptionUrls,
                "节点池订阅地址：一行一个，支持链接 / Base64 / Clash 格式。\n" +
                "推荐 8~12 个实测可用的源。\n" +
                "源越多候选节点越丰富，但也拉得更慢；建议避免 10MB 以上的超大源。" +
                "已内置一组精选源，一般无需改动。", lblSubscriptionUrls);

            Hint(cboGitHubProxy,
                "GitHub 代理：给 raw.githubusercontent.com 的订阅链接加速。\n" +
                "推荐「自动选择」。\n" +
                "国内直连 GitHub raw 常不稳定，自动选择会探测可用镜像；" +
                "若你的网络直连顺畅，可留空。");

            // ===== 高级参数 =====
            Hint(numWebUiPort,
                "HTTP 服务端口：本机订阅接口的端口。\n" +
                "推荐 8199（保持默认）。\n" +
                "v2rayN 里订阅地址填 http://127.0.0.1:8199/all.yaml，" +
                "只绑定 127.0.0.1，外部无法访问，安全。改端口后需重启内核。", lblWebUiPort);

            Hint(numKeepDays,
                "历史保留天数：把最近 N 天测出的可用节点存快照，下轮复测。\n" +
                "推荐 0（关闭）。\n" +
                "开启能累积历史好节点，但会在 output/history 存文件；" +
                "日常够用的话保持关闭即可。");

            // ===== 存储 / 其他 =====
            Hint(cboSaveMethod,
                "保存方法：测速结果存到哪里。\n" +
                "推荐「本地」。\n" +
                "本地保存后 v2rayN 直接读 http://127.0.0.1:8199/all.yaml 即可；" +
                "gist/r2/webdav/s3 是上传到云端用的，一般不需要。", lblSaveMethod);

            if (chkSubStoreEnable != null)
                Hint(chkSubStoreEnable,
                    "Sub-Store：内置订阅转换/管理服务。\n" +
                    "推荐关闭（v2rayN 用户用不到）。\n" +
                    "它会额外起一个 node 服务占 8299 端口、生成额外文件；" +
                    "v2rayN 直接读本地订阅即可，关掉更省资源、退出也更干净。");

            Hint(numSubStorePort,
                "Sub-Store 端口：订阅转换服务监听端口。\n" +
                "推荐 8299（仅在启用 Sub-Store 时才有意义）。\n" +
                "切勿暴露到公网，否则可能被滥用。", lblSubStorePort);

            Hint(txtWorkerUrl,
                "Worker 地址：把测速结果推送到 Cloudflare Worker（R2 保存）。\n" +
                "推荐留空。\n" +
                "只在保存方法选 r2 时需要填写。");
            Hint(txtWorkerToken,
                "Worker 令牌：推送到 Worker 的鉴权 token。\n" +
                "推荐留空。\n" +
                "只在保存方法选 r2 时需要填写。");
            Hint(txtGistId,
                "Gist ID：保存结果到 GitHub Gist 用的 ID（不是用户名）。\n" +
                "推荐留空。\n" +
                "只在保存方法选 gist 时需要填写。");
            Hint(txtGithubToken,
                "GitHub Token：访问 Gist 的令牌。\n" +
                "推荐留空。\n" +
                "只在保存方法选 gist 时需要填写。");
        }

        /// <summary>给控件（以及可选的标签）设置同一条提示，标签和输入框悬停都能看到。</summary>
        private void Hint(Control control, string text, params Control[] extra)
        {
            if (control == null) return;
            toolTipMain.SetToolTip(control, text);
            if (extra != null)
                foreach (var c in extra)
                    if (c != null) toolTipMain.SetToolTip(c, text);
        }
    }
}
