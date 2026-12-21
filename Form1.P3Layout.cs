using System;
using System.Drawing;
using System.Windows.Forms;

namespace subs_check.win.gui
{
    public partial class Form1
    {
        private TableLayoutPanel p3Root;
        private SplitContainer p3Split;
        private Panel p3Header;
        private Label p3HeaderStatus;
        private TabControl p3Tabs;
        private TabPage p3TabGeneral;
        private TabPage p3TabNodes;
        private TabPage p3TabSources;
        private TabPage p3TabStorage;
        private TabPage p3TabAdvanced;
        private TableLayoutPanel p3Cards;
        private RoundedPanel p3AdvancedPanel;
        // P5-1 高阶检测项：对应内核 node-type / platforms / filter / keep-days
        private TextBox txtNodeTypes;
        private TextBox txtPlatforms;
        private TextBox txtFilterRegex;
        private NumericUpDown numKeepDays;
        // P5-2 S3 保存方式：对应内核 s3-endpoint / s3-access-id / s3-secret-key / s3-bucket / s3-use-ssl / s3-bucket-lookup
        private RoundedPanel p3S3Card;
        private TextBox txtS3Endpoint;
        private TextBox txtS3AccessId;
        private TextBox txtS3SecretKey;
        private TextBox txtS3Bucket;
        private CheckBox chkS3UseSsl;
        private ComboBox cboS3BucketLookup;
        // P5-3 通知渠道（Apprise）：apprise-api-server / recipient-url / notify-title
        private RoundedPanel p3NotifyCard;
        private TextBox txtAppriseServer;
        private TextBox txtRecipients;
        private TextBox txtNotifyTitle;
        // P5-4 Sub-Store：sub-store-port/path/sync-cron/produce-cron/push-service
        private RoundedPanel p3SubStoreCard;
        private CheckBox chkSubStoreEnable;
        private TextBox txtSubStorePath;
        private TextBox txtSubStoreSyncCron;
        private TextBox txtSubStoreProduceCron;
        private TextBox txtSubStorePushService;
        private Panel p3LogHost;
        private StatusStrip p3Status;
        private ToolStripStatusLabel p3StatusText;
        private ToolStripProgressBar p3Progress;
        private ToolStripStatusLabel p3StatusNext;
        private ToolStripStatusLabel p3StatusNodes;
        private ToolStripStatusLabel p3StatusVersion;
        private Label p3StatusValue;
        private Label p3NextValue;
        private Label p3NodesValue;

        /// <summary>
        /// 高 DPI 统一缩放：界面用运行时绝对像素坐标搭建，而字体是 Point 单位（GDI 会按屏幕 DPI
        /// 放大渲染）。两者若不在同一坐标系，4K/高缩放屏幕上字体涨大而控件框不变，就会文字溢出、
        /// 控件重叠。这里关闭 WinForms 隐式 AutoScale 后，在窗体加载时按 DeviceDpi 对整个界面
        /// 等比缩放一次，使控件与 Point 字体的物理尺寸同步。
        /// </summary>
        private void ApplyDpiScaling()
        {
            float scale = DeviceDpi / 96f;
            if (Math.Abs(scale - 1f) < 0.001f) return; // 100% 缩放下无需处理

            Size min = MinimumSize;
            Size max = MaximumSize;
            SuspendLayout();
            Scale(new System.Drawing.SizeF(scale, scale));
            // Scale() 不会缩放 MinimumSize/MaximumSize，需手动同步，否则高 DPI 下窗口被旧下限卡住
            if (!min.IsEmpty)
                MinimumSize = new Size((int)Math.Round(min.Width * scale), (int)Math.Round(min.Height * scale));
            if (!max.IsEmpty)
                MaximumSize = new Size((int)Math.Round(max.Width * scale), (int)Math.Round(max.Height * scale));
            ResumeLayout(true);
            PerformLayout();
        }

        /// <summary>
        /// P3 布局骨架：在 InitializeComponent 之后调用，只搬运容器与控件，不改动事件绑定。
        /// </summary>
        private void ApplyP3Layout()
        {
            SuspendLayout();

            // 允许用户自由拖拽边框调整窗口大小（设计器里 AutoSize=true 会锁死尺寸，这里覆盖）
            AutoSize = false;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            MinimizeBox = true;
            MinimumSize = new Size(900, 620);
            ClientSize = new Size(980, 680);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = SystemColors.Control;
            Font = P3Theme.UiFont;
            Text = "SubSieve";

            Controls.Clear();

            p3Root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                BackColor = SystemColors.Control,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };
            p3Root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            p3Root.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            p3Root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            p3Root.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));

            BuildHeader();
            BuildTabs();
            BuildLogHost();
            BuildStatusStrip();
            BuildSplitHost();

            p3Root.Controls.Add(p3Header, 0, 0);
            p3Root.Controls.Add(p3Split, 0, 1);
            p3Root.Controls.Add(p3Status, 0, 2);
            Controls.Add(p3Root);

            ApplyFontRecursively(this);

            btnAdvancedToggle.Visible = false;
            btnAdvancedToggle.Text = "高级设置∨";
            grpNodeOptions.Visible = true;
            pbLegacy.Visible = false;
            判断保存类型();
            InitLogView();
            UpdateP3Status("idle", string.Empty, "—", "0", "—");

            ResumeLayout(true);
            PerformLayout();
        }

        private void BuildHeader()
        {
            p3Header = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = SystemColors.Control,
                Padding = new Padding(12, 12, 12, 12),
                Margin = Padding.Empty
            };

            PlaceHeaderButton(btnKernelStartStop, 12, "启动内核");
            PlaceHeaderButton(btnCheckPause, 108, "立即检查");
            PlaceHeaderButton(btnOpenWebUi, 204, "WebUI");
            PlaceHeaderButton(btnCopySubscription, 300, "复制订阅");
            btnCopySubscription.Text = "复制订阅";

            // 帮助按钮：打开 about 窗口（软件简介/版本/项目地址/开发者/内核信息/协议/免责声明）
            Button btnHelp = new Button { Name = "btnHelp", Text = "帮助" };
            PlaceHeaderButton(btnHelp, 396, "帮助"); // 内部已设置 Parent 并加入 p3Header
            // linkLabel1_LinkClicked 是 LinkLabel 事件处理器，这里用 lambda 适配 Button 的 EventHandler
            btnHelp.Click += (s, e) => linkLabel1_LinkClicked(s, null);

            p3HeaderStatus = new Label
            {
                Dock = DockStyle.Right,
                Width = 260,
                TextAlign = ContentAlignment.MiddleRight,
                ForeColor = SystemColors.GrayText,
                Font = P3Theme.UiFont,
                Text = "内核版本 — · 未运行"
            };
            p3Header.Controls.Add(p3HeaderStatus);
        }

        private void PlaceHeaderButton(Button button, int x, string text)
        {
            button.Parent = p3Header;
            button.Location = new Point(x, 12);
            button.Size = new Size(88, 30);
            button.Anchor = AnchorStyles.Left | AnchorStyles.Top;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderColor = SystemColors.ControlLight;
            button.FlatAppearance.BorderSize = 1;
            button.BackColor = SystemColors.Control;
            button.ForeColor = SystemColors.ControlText;
            button.Font = P3Theme.UiFont;
            if (!string.IsNullOrEmpty(text)) button.Text = text;
        }

        private void BuildTabs()
        {
            p3Tabs = new TabControl
            {
                Dock = DockStyle.Fill,
                Margin = Padding.Empty,
                Font = P3Theme.UiFont,
                Padding = new Point(10, 4)
            };

            p3TabGeneral = NewTab("常规");
            p3TabNodes = NewTab("节点与测速");
            p3TabSources = NewTab("订阅源");
            p3TabStorage = NewTab("保存与通知");
            p3TabAdvanced = NewTab("高级");

            p3Tabs.Controls.Add(p3TabGeneral);
            p3Tabs.Controls.Add(p3TabNodes);
            p3Tabs.Controls.Add(p3TabSources);
            p3Tabs.Controls.Add(p3TabStorage);
            p3Tabs.Controls.Add(p3TabAdvanced);

            BuildGeneralTab();
            BuildNodesTab();
            BuildSourcesTab();
            BuildStorageTab();
            BuildAdvancedTab();
        }

        private TabPage NewTab(string title)
        {
            return new TabPage
            {
                Text = title,
                AutoScroll = true,
                BackColor = SystemColors.Control,
                Padding = new Padding(12)
            };
        }

        private void BuildGeneralTab()
        {
            Reparent(grpBasic, p3TabGeneral);
            grpBasic.Text = "基本参数";
            grpBasic.Dock = DockStyle.Top;
            grpBasic.Height = 230;
            grpBasic.BackColor = SystemColors.Control;
            grpBasic.Padding = new Padding(10, 14, 10, 10);

            Place(lblConcurrency, 10, 24, 90, 18);
            Place(numConcurrency, 120, 20, 130, 21);
            Place(lblIntervalMinutes, 10, 54, 90, 18);
            Place(numIntervalMinutes, 120, 50, 130, 21);
            Place(lblTimeoutMs, 10, 84, 90, 18);
            Place(numTimeoutMs, 120, 80, 130, 21);
            Place(lblMinSpeedKb, 10, 114, 90, 18);
            Place(numMinSpeedKb, 120, 110, 130, 21);
            Place(txtCron, 10, 140, 250, 21);
            Place(cboOutputFormat, 120, 166, 130, 21);
            Place(chkAutoStart, 10, 194, 180, 18);

            Label formatLabel = new Label { Text = "订阅格式", Location = new Point(10, 169), AutoSize = true, Font = P3Theme.UiFont };
            grpBasic.Controls.Add(formatLabel);

            Reparent(cboSaveMethod, p3TabStorage);
            Reparent(txtSubscriptionUrls, p3TabSources);
            Reparent(lblSaveMethod, p3TabStorage);
            Reparent(lblSubscriptionUrls, p3TabSources);

            p3Cards = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 88,
                ColumnCount = 3,
                RowCount = 1,
                Margin = Padding.Empty,
                BackColor = SystemColors.Control
            };
            p3Cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            p3Cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            p3Cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
            p3Cards.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            p3StatusValue = AddCard(p3Cards, 0, "内核状态", "未运行");
            p3NextValue = AddCard(p3Cards, 1, "下次检查", "—");
            p3NodesValue = AddCard(p3Cards, 2, "节点（可用/总数）", "—");

            p3TabGeneral.Controls.Add(p3Cards);
        }

        private Label AddCard(TableLayoutPanel host, int column, string title, string value)
        {
            RoundedPanel card = new RoundedPanel
            {
                Dock = DockStyle.Fill,
                BackColor = SystemColors.Window,
                Margin = new Padding(0, 0, 10, 0),
                Padding = new Padding(12, 10, 12, 10)
            };
            Label titleLabel = new Label
            {
                Text = title,
                Dock = DockStyle.Top,
                AutoSize = false,
                Height = 20,
                ForeColor = SystemColors.GrayText,
                Font = P3Theme.UiFont
            };
            Label valueLabel = new Label
            {
                Text = value,
                Dock = DockStyle.Fill,
                AutoSize = false,
                Font = P3Theme.TitleFont,
                ForeColor = SystemColors.ControlText
            };
            card.Controls.Add(valueLabel);
            card.Controls.Add(titleLabel);
            host.Controls.Add(card, column, 0);
            return valueLabel;
        }

        private void BuildNodesTab()
        {
            Reparent(grpNodeOptions, p3TabNodes);
            grpNodeOptions.Text = "节点与测速参数";
            grpNodeOptions.Dock = DockStyle.Top;
            // 三行内容需要足够高度，否则 Clash 覆写行会被裁掉
            grpNodeOptions.Height = 132;
            grpNodeOptions.BackColor = SystemColors.Control;

            // 与常规页一致：用 Place() 重设坐标，避免沿用旧 Designer 坐标
            // 被 AutoScale 二次放大后右侧控件溢出被裁。
            // 容器可用宽约 948px（ClientSize 980 - TabPage/TabControl 内边距）。
            Place(chkIpQuery, 16, 26, 110, 18);
            Place(chkMediaCheck, 140, 26, 110, 18);

            Place(chkKeepCount, 16, 60, 120, 18);
            Place(numKeepCount, 140, 58, 62, 22);
            Place(lblSpeedSeconds, 214, 61, 96, 18);
            Place(numSpeedSeconds, 314, 58, 62, 22);
            Place(lblSpeedTestUrl, 388, 61, 72, 18);
            Place(cboSpeedTestUrl, 460, 58, 460, 22);

            Place(lblClashOverride, 16, 94, 160, 18);
            Place(cboClashOverride, 180, 91, 740, 22);

            // 长输入框随窗口宽度自适应，最大化/缩小时不越界
            cboSpeedTestUrl.Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right;
            cboClashOverride.Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right;
        }

        private void BuildSourcesTab()
        {
            Panel host = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 0, 0, 0), BackColor = SystemColors.Control };
            RoundedPanel card = new RoundedPanel
            {
                Dock = DockStyle.Fill,
                BackColor = SystemColors.Window,
                Padding = new Padding(12, 34, 12, 12)
            };
            Label hint = new Label
            {
                Text = "节点池订阅链接（双击可编辑；支持本地链接与远程清单）",
                Location = new Point(14, 10),
                AutoSize = true,
                ForeColor = SystemColors.GrayText,
                Font = P3Theme.UiFont
            };
            txtSubscriptionUrls.Parent = card;
            txtSubscriptionUrls.Dock = DockStyle.Fill;
            txtSubscriptionUrls.Multiline = true;
            txtSubscriptionUrls.ScrollBars = ScrollBars.Vertical;
            txtSubscriptionUrls.BorderStyle = BorderStyle.None;
            card.Controls.Add(txtSubscriptionUrls);
            card.Controls.Add(hint);
            if (lblSubscriptionUrls != null) lblSubscriptionUrls.Visible = false;
            host.Controls.Add(card);
            p3TabSources.Controls.Add(host);
        }

        private void BuildStorageTab()
        {
            RoundedPanel saveCard = new RoundedPanel
            {
                Dock = DockStyle.Top,
                Height = 58,
                BackColor = SystemColors.Window,
                Padding = new Padding(12, 14, 12, 12)
            };
            Label saveLabel = new Label
            {
                Text = "保存方式",
                Location = new Point(14, 18),
                AutoSize = true,
                Font = P3Theme.UiFont
            };
            cboSaveMethod.Parent = saveCard;
            cboSaveMethod.Location = new Point(100, 14);
            cboSaveMethod.Size = new Size(180, 21);
            saveCard.Controls.Add(cboSaveMethod);
            saveCard.Controls.Add(saveLabel);
            if (lblSaveMethod != null) lblSaveMethod.Visible = false;

            RoundedPanel apiCard = new RoundedPanel
            {
                Dock = DockStyle.Top,
                Height = 58,
                BackColor = SystemColors.Window,
                Padding = new Padding(12, 14, 12, 12)
            };
            chkEnableApiKey.Parent = apiCard;
            chkEnableApiKey.Location = new Point(14, 18);
            txtApiKey.Parent = apiCard;
            txtApiKey.Location = new Point(120, 14);
            txtApiKey.Size = new Size(260, 21);
            apiCard.Controls.Add(chkEnableApiKey);
            apiCard.Controls.Add(txtApiKey);

            Reparent(grpGist, p3TabStorage);
            Reparent(grpR2, p3TabStorage);
            Reparent(grpWebDav, p3TabStorage);
            grpGist.Dock = DockStyle.Top;
            grpR2.Dock = DockStyle.Top;
            grpWebDav.Dock = DockStyle.Top;
            grpGist.Height = 160;
            grpR2.Height = 160;
            grpWebDav.Height = 160;

            // P5-2：S3 / MinIO 保存参数卡片（运行时创建，跟随 save-method=s3 显示）
            BuildS3Card();
            p3TabStorage.Controls.Add(p3S3Card);

            p3TabStorage.Controls.Add(apiCard);
            p3TabStorage.Controls.Add(saveCard);
        }

        /// <summary>
        /// P5-2：S3/MinIO 保存参数卡片。6 个内核字段对应 s3-* 系列；默认隐藏，由 判断保存类型() 控制。
        /// </summary>
        private void BuildS3Card()
        {
            p3S3Card = new RoundedPanel
            {
                Dock = DockStyle.Top,
                Height = 236,
                BackColor = SystemColors.Window,
                Padding = new Padding(12, 12, 12, 12)
            };

            Label title = new Label
            {
                Text = "S3 / MinIO（save-method 选择 s3 时生效）",
                Location = new Point(14, 12),
                AutoSize = true,
                Font = P3Theme.TitleFont,
                ForeColor = P3Theme.Muted
            };
            p3S3Card.Controls.Add(title);

            // 两列布局：左列标签，右列输入，输入宽度自适应到卡片右侧
            AddS3Field("服务地址", 44, out txtS3Endpoint,
                "如 127.0.0.1:9000", 250);
            AddS3Field("Access ID", 78, out txtS3AccessId, "访问凭证 ID", 250);
            AddS3Field("Secret Key", 112, out txtS3SecretKey, "访问凭证密钥", 250);
            AddS3Field("Bucket", 146, out txtS3Bucket, "存储桶名称", 250);

            chkS3UseSsl = new CheckBox
            {
                Text = "使用 SSL (HTTPS)",
                Location = new Point(14, 180),
                AutoSize = true,
                Font = P3Theme.UiFont
            };
            p3S3Card.Controls.Add(chkS3UseSsl);

            Label lookupLabel = new Label
            {
                Text = "Bucket 寻址",
                Location = new Point(14, 208),
                AutoSize = true,
                Font = P3Theme.UiFont
            };
            cboS3BucketLookup = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = P3Theme.UiFont,
                Anchor = AnchorStyles.Left | AnchorStyles.Top
            };
            cboS3BucketLookup.Items.AddRange(new object[] { "auto", "path", "dns" });
            if (cboS3BucketLookup.Items.Count > 0) cboS3BucketLookup.SelectedIndex = 0;
            Place(cboS3BucketLookup, 110, 204, 160, 21);
            p3S3Card.Controls.Add(lookupLabel);
            p3S3Card.Controls.Add(cboS3BucketLookup);

            p3S3Card.Visible = false; // 由 判断保存类型() 控制
        }

        private void AddS3Field(string caption, int y, out TextBox input, string hint, int hintWidth)
        {
            Label cap = new Label
            {
                Text = caption,
                Location = new Point(14, y + 3),
                AutoSize = true,
                Font = P3Theme.UiFont
            };
            input = new TextBox { Font = P3Theme.UiFont, Anchor = AnchorStyles.Left | AnchorStyles.Top };
            Place(input, 110, y, 210, 21);
            Label help = new Label
            {
                Text = hint,
                Location = new Point(330, y + 3),
                Width = hintWidth,
                Font = P3Theme.UiFont,
                ForeColor = P3Theme.Muted
            };
            p3S3Card.Controls.Add(cap);
            p3S3Card.Controls.Add(input);
            p3S3Card.Controls.Add(help);
        }

        private void BuildAdvancedTab()
        {
            p3AdvancedPanel = new RoundedPanel
            {
                Dock = DockStyle.Top,
                Height = 392,
                BackColor = SystemColors.Window,
                Padding = new Padding(12, 12, 12, 12)
            };

            Label gitHubLabel = new Label { Text = "GitHub 代理", Location = new Point(14, 18), AutoSize = true, Font = P3Theme.UiFont };
            cboGitHubProxy.Parent = p3AdvancedPanel;
            Place(cboGitHubProxy, 120, 14, 260, 21);

            Label webUiLabel = new Label { Text = "WebUI 端口", Location = new Point(14, 50), AutoSize = true, Font = P3Theme.UiFont };
            numWebUiPort.Parent = p3AdvancedPanel;
            Place(numWebUiPort, 120, 46, 110, 21);

            // P5-4：numSubStorePort 已移入 Sub-Store 卡片（见本方法末尾）

            btnEditMoreYaml.Parent = p3AdvancedPanel;
            Place(btnEditMoreYaml, 14, 116, 110, 30);
            btnEditMoreYaml.Text = "补充参数";
            btnCheckUpdates.Parent = p3AdvancedPanel;
            Place(btnCheckUpdates, 136, 116, 110, 30);
            btnCheckUpdates.Text = "检查更新";
            btnUpdateKernel.Parent = p3AdvancedPanel;
            Place(btnUpdateKernel, 258, 116, 110, 30);
            btnUpdateKernel.Text = "更新内核";
            // 设计器里默认是隐藏的，搬到高级页后需显式放开
            btnUpdateKernel.Visible = true;

            if (lblGitHubProxy != null) lblGitHubProxy.Visible = false;
            if (lblWebUiPort != null) lblWebUiPort.Visible = false;
            if (lblSubStorePort != null) lblSubStorePort.Visible = false;

            p3AdvancedPanel.Controls.Add(gitHubLabel);
            p3AdvancedPanel.Controls.Add(webUiLabel);

            // P5-1：高阶检测项（留空＝沿用内核默认，不写入 config）
            Label rulesDivider = new Label
            {
                Text = "高阶检测项（留空表示使用内核默认）",
                Location = new Point(14, 156),
                AutoSize = true,
                Font = P3Theme.TitleFont,
                ForeColor = P3Theme.Muted
            };
            p3AdvancedPanel.Controls.Add(rulesDivider);

            AddAdvancedRuleRow("节点协议", "如 ss,vmess,vless；留空测全部",
                182, multiline: false, height: 23, hintWidth: 240);
            AddAdvancedRuleRow("流媒体平台", "如 openai,youtube,netflix",
                214, multiline: false, height: 23, hintWidth: 240);
            AddAdvancedRuleRow("节点名过滤", "每行一条正则；留空不过滤",
                246, multiline: true, height: 56, hintWidth: 240);
            AddAdvancedRuleRow("历史保留天数", "0=关闭；N=复用近 N 天可用节点",
                312, multiline: false, height: 23, hintWidth: 240, numeric: true);

            // P5-3 通知渠道 与 P5-4 Sub-Store（独立卡片，追加到高级页）
            BuildNotifyCard();
            BuildSubStoreCard();
            // 端口控件从主面板移入 Sub-Store 卡片，随启停开关联动
            numSubStorePort.Parent = p3SubStoreCard;
            Place(numSubStorePort, 110, 66, 110, 21);
            if (lblSubStorePort != null) lblSubStorePort.Visible = false;
            Label portLabel = new Label
            {
                Text = "端口",
                Location = new Point(14, 69),
                AutoSize = true,
                Font = P3Theme.UiFont
            };
            p3SubStoreCard.Controls.Add(portLabel);

            // Controls.Add 顺序决定 Dock 从上到下：后加的在上
            p3TabAdvanced.Controls.Add(p3SubStoreCard);
            p3TabAdvanced.Controls.Add(p3NotifyCard);
            p3TabAdvanced.Controls.Add(p3AdvancedPanel);
        }

        /// <summary>
        /// 高级页单行字段：左侧标签 + 输入控件 + 右侧灰色说明。统一字体与自适应宽度。
        /// </summary>
        private void AddAdvancedRuleRow(string caption, string hint,
            int y, bool multiline, int height, int hintWidth, bool numeric = false)
        {
            const int labelX = 14;
            const int inputX = 110;
            const int inputWidth = 210;
            const int hintX = 330;

            Label cap = new Label
            {
                Text = caption,
                Location = new Point(labelX, y + 3),
                AutoSize = true,
                Font = P3Theme.UiFont,
                ForeColor = P3Theme.Text
            };
            p3AdvancedPanel.Controls.Add(cap);

            Control field;
            if (numeric)
            {
                NumericUpDown num = new NumericUpDown
                {
                    Minimum = 0,
                    Maximum = 3650,
                    DecimalPlaces = 0,
                    ThousandsSeparator = false
                };
                numKeepDays = num;
                field = num;
            }
            else
            {
                TextBox tb = new TextBox { Multiline = multiline, WordWrap = false };
                if (multiline) tb.ScrollBars = ScrollBars.Vertical;
                if (caption == "节点协议") txtNodeTypes = tb;
                else if (caption == "流媒体平台") txtPlatforms = tb;
                else txtFilterRegex = tb;
                field = tb;
            }
            field.Font = P3Theme.UiFont;
            Place(field, inputX, y, inputWidth, height);
            field.Anchor = AnchorStyles.Left | AnchorStyles.Top;
            p3AdvancedPanel.Controls.Add(field);

            Label help = new Label
            {
                Text = hint,
                Location = new Point(hintX, y + (multiline ? 4 : 3)),
                Width = hintWidth,
                Font = P3Theme.UiFont,
                ForeColor = P3Theme.Muted
            };
            p3AdvancedPanel.Controls.Add(help);
        }

        /// <summary>
        /// P5-3：通知渠道（Apprise）卡片。一个 API server + 多行 recipient-url（每行一个渠道）
        /// + 自定义标题，覆盖 Apprise 支持的 100+ 渠道。
        /// </summary>
        private void BuildNotifyCard()
        {
            p3NotifyCard = new RoundedPanel
            {
                Dock = DockStyle.Top,
                Height = 168,
                BackColor = SystemColors.Window,
                Padding = new Padding(12, 12, 12, 12)
            };
            Label title = new Label
            {
                Text = "通知渠道（Apprise，留空表示不推送）",
                Location = new Point(14, 10),
                AutoSize = true,
                Font = P3Theme.TitleFont,
                ForeColor = P3Theme.Muted
            };
            p3NotifyCard.Controls.Add(title);

            Label serverCap = new Label
            {
                Text = "API 地址", Location = new Point(14, 40), AutoSize = true, Font = P3Theme.UiFont
            };
            txtAppriseServer = new TextBox { Font = P3Theme.UiFont, Anchor = AnchorStyles.Left | AnchorStyles.Top };
            Place(txtAppriseServer, 110, 36, 300, 21);
            Label serverHint = new Label
            {
                Text = "如 https://notify.example.com/notify", Location = new Point(420, 39),
                AutoSize = true, Font = P3Theme.UiFont, ForeColor = P3Theme.Muted
            };
            p3NotifyCard.Controls.Add(serverCap);
            p3NotifyCard.Controls.Add(txtAppriseServer);
            p3NotifyCard.Controls.Add(serverHint);

            Label recipientCap = new Label
            {
                Text = "通知目标", Location = new Point(14, 68), AutoSize = true, Font = P3Theme.UiFont
            };
            txtRecipients = new TextBox
            {
                Font = P3Theme.UiFont, Multiline = true, WordWrap = false,
                ScrollBars = ScrollBars.Vertical, Anchor = AnchorStyles.Left | AnchorStyles.Top
            };
            Place(txtRecipients, 110, 64, 300, 56);
            Label recipientHint = new Label
            {
                Text = "每行一个，如 tgram://token/chat_id、dingtalk://secret@key",
                Location = new Point(420, 68), Width = 260, Font = P3Theme.UiFont, ForeColor = P3Theme.Muted
            };
            p3NotifyCard.Controls.Add(recipientCap);
            p3NotifyCard.Controls.Add(txtRecipients);
            p3NotifyCard.Controls.Add(recipientHint);

            Label titleCap = new Label
            {
                Text = "通知标题", Location = new Point(14, 132), AutoSize = true, Font = P3Theme.UiFont
            };
            txtNotifyTitle = new TextBox { Font = P3Theme.UiFont, Anchor = AnchorStyles.Left | AnchorStyles.Top };
            Place(txtNotifyTitle, 110, 128, 300, 21);
            Label titleHint = new Label
            {
                Text = "留空用内核默认", Location = new Point(420, 131),
                AutoSize = true, Font = P3Theme.UiFont, ForeColor = P3Theme.Muted
            };
            p3NotifyCard.Controls.Add(titleCap);
            p3NotifyCard.Controls.Add(txtNotifyTitle);
            p3NotifyCard.Controls.Add(titleHint);
        }

        /// <summary>
        /// P5-4：Sub-Store 卡片。端口留空/关闭开关=不启动 Sub-Store；其余为同步/生成 cron 与推送服务。
        /// </summary>
        private void BuildSubStoreCard()
        {
            p3SubStoreCard = new RoundedPanel
            {
                Dock = DockStyle.Top,
                Height = 236,
                BackColor = SystemColors.Window,
                Padding = new Padding(12, 12, 12, 12)
            };
            Label title = new Label
            {
                Text = "Sub-Store（同步订阅到 Gist，需重启内核生效）",
                Location = new Point(14, 10), AutoSize = true,
                Font = P3Theme.TitleFont, ForeColor = P3Theme.Muted
            };
            p3SubStoreCard.Controls.Add(title);

            chkSubStoreEnable = new CheckBox
            {
                // 默认启用：与原项目 SubsCheck-Win-GUI 行为一致。
                // Sub-Store 负责生成 base64.txt（V2Ray 通用订阅），v2rayN 依赖它；
                // 关闭 Sub-Store 时只有 all.yaml（Clash YAML），v2rayN 无法导入。
                Text = "启用 Sub-Store", Checked = true, Location = new Point(14, 40), AutoSize = true, Font = P3Theme.UiFont
            };
            p3SubStoreCard.Controls.Add(chkSubStoreEnable);

            AddSubStoreField("访问路径", 96, out txtSubStorePath, "如 /sub，必须以 / 开头；留空关闭分享");
            AddSubStoreField("同步 Cron", 128, out txtSubStoreSyncCron, "如 55 23 * * *，每天同步配置到 Gist");
            AddSubStoreField("生成 Cron", 160, out txtSubStoreProduceCron, "如 0 */2 * * *，定时处理订阅");
            AddSubStoreField("推送服务", 192, out txtSubStorePushService, "Sub-Store 推送服务地址（含 token）");
        }

        private void AddSubStoreField(string caption, int y, out TextBox input, string hint)
        {
            Label cap = new Label
            {
                Text = caption, Location = new Point(14, y + 3), AutoSize = true,
                Font = P3Theme.UiFont, ForeColor = P3Theme.Text
            };
            p3SubStoreCard.Controls.Add(cap);
            input = new TextBox { Font = P3Theme.UiFont, Anchor = AnchorStyles.Left | AnchorStyles.Top };
            Place(input, 110, y, 300, 21);
            p3SubStoreCard.Controls.Add(input);
            Label help = new Label
            {
                Text = hint, Location = new Point(420, y + 3), Width = 280,
                Font = P3Theme.UiFont, ForeColor = P3Theme.Muted
            };
            p3SubStoreCard.Controls.Add(help);
        }

        private void BuildLogHost()
        {
            p3LogHost = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = SystemColors.Control,
                Margin = Padding.Empty,
                Padding = new Padding(0)
            };

            Reparent(grpLog, p3LogHost);
            grpLog.Dock = DockStyle.Fill;
            grpLog.Text = "实时日志";
            grpLog.Padding = new Padding(6, 24, 6, 6);
            grpLog.BackColor = SystemColors.Window;
            rtbLog.Parent = grpLog;
            rtbLog.Dock = DockStyle.Fill;
            rtbLog.BorderStyle = BorderStyle.None;
            rtbLog.Font = P3Theme.MonoFont;
            rtbLog.ReadOnly = true;
            if (lnkMoreYaml != null) lnkMoreYaml.Visible = false;

            // 搜索栏（搜索/级别过滤/清空/导出）已按要求移除，日志区直接填满 p3LogHost
            p3LogHost.Controls.Add(grpLog);
        }

        /// <summary>
        /// 上半区（页签）与下半区（实时日志）之间放一个可拖拽的水平分隔条，
        /// 用户可上下拖动调整日志窗口高度；比例变化时按百分比保持。
        /// </summary>
        private void BuildSplitHost()
        {
            p3Split = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Horizontal,
                SplitterWidth = 8,
                BackColor = SystemColors.Control,
                Margin = Padding.Empty,
                Panel1MinSize = 200,
                Panel2MinSize = 80
            };
            p3Tabs.Dock = DockStyle.Fill;
            p3LogHost.Dock = DockStyle.Fill;
            p3Split.Panel1.Controls.Add(p3Tabs);
            p3Split.Panel2.Controls.Add(p3LogHost);

            // 初始比例在首次布局完成后设置（此时 Height 才有效），只设置一次
            p3Split.Layout += P3Split_FirstLayout;
        }

        private void P3Split_FirstLayout(object sender, LayoutEventArgs e)
        {
            if (p3Split == null || p3Split.Height <= 0) return;
            p3Split.Layout -= P3Split_FirstLayout;
            // 水平分割：SplitterDistance 的合法上限 = Height - SplitterWidth - Panel2MinSize
            int max = p3Split.Height - p3Split.SplitterWidth - p3Split.Panel2MinSize;
            int min = p3Split.Panel1MinSize;
            if (max < min) max = min;
            int desired = (int)(p3Split.Height * 0.72);
            desired = Math.Max(min, Math.Min(desired, max));
            try { p3Split.SplitterDistance = desired; }
            catch (InvalidOperationException) { /* 布局尚未稳定，忽略；用户仍可手动拖动 */ }
        }

        private void BuildStatusStrip()
        {
            p3Status = new StatusStrip
            {
                Dock = DockStyle.Fill,
                // 状态栏铺满窗口底部会遮挡窗体自带的右下 resize 角。
                // 开启 SizingGrip：状态栏在右下角绘制斜纹拖拽角标，
                // 并把该区域的命中测试转成 HTBOTTOMRIGHT，从而可拖动整个窗口改变大小。
                SizingGrip = true,
                Font = P3Theme.UiFont,
                BackColor = SystemColors.Control,
                Margin = Padding.Empty
            };
            p3StatusText = new ToolStripStatusLabel("状态：未运行") { AutoSize = false, Width = 130 };
            p3Progress = new ToolStripProgressBar { Width = 120, Minimum = 0, Maximum = 100, Value = 0 };
            p3StatusNext = new ToolStripStatusLabel("下次检查：—") { Spring = true };
            p3StatusNodes = new ToolStripStatusLabel("节点：—") { AutoSize = false, Width = 120 };
            p3StatusVersion = new ToolStripStatusLabel("内核 —") { AutoSize = false, Width = 110 };
            p3Status.Items.Add(p3StatusText);
            p3Status.Items.Add(new ToolStripSeparator());
            p3Status.Items.Add(p3Progress);
            p3Status.Items.Add(new ToolStripSeparator());
            p3Status.Items.Add(p3StatusNext);
            p3Status.Items.Add(p3StatusNodes);
            p3Status.Items.Add(p3StatusVersion);
        }

        internal void SetP3ControlsEnabled(bool enabled)
        {
            grpNodeOptions.Enabled = enabled;
            grpGist.Enabled = enabled;
            grpR2.Enabled = enabled;
            grpWebDav.Enabled = enabled;
            if (p3AdvancedPanel != null) p3AdvancedPanel.Enabled = enabled;
            // 高阶字段随内核运行状态一起启用/禁用（面板Enabled会级联，这里显式列出便于维护）
            if (txtNodeTypes != null) txtNodeTypes.Enabled = enabled;
            if (txtPlatforms != null) txtPlatforms.Enabled = enabled;
            if (txtFilterRegex != null) txtFilterRegex.Enabled = enabled;
            if (numKeepDays != null) numKeepDays.Enabled = enabled;
            // P5-2 S3 字段
            if (p3S3Card != null) p3S3Card.Enabled = enabled;
            // P5-3 通知 / P5-4 Sub-Store
            if (p3NotifyCard != null) p3NotifyCard.Enabled = enabled;
            if (p3SubStoreCard != null) p3SubStoreCard.Enabled = enabled;
        }

        private static void Reparent(Control control, Control parent)
        {
            if (control == null || parent == null) return;
            control.Parent = parent;
        }

        private static void Place(Control control, int x, int y, int width, int height)
        {
            if (control == null) return;
            control.Location = new Point(x, y);
            control.Size = new Size(width, height);
            control.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        }

        private static void ApplyFontRecursively(Control parent)
        {
            foreach (Control child in parent.Controls)
            {
                if (child is RichTextBox)
                    child.Font = P3Theme.MonoFont;
                else
                    child.Font = P3Theme.UiFont;
                if (child.HasChildren) ApplyFontRecursively(child);
            }
        }
    }
}
