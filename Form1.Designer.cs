namespace subs_check.win.gui
{
    partial class Form1
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.trayIcon = new System.Windows.Forms.NotifyIcon(this.components);
            this.tmrInit = new System.Windows.Forms.Timer(this.components);
            this.grpBasic = new System.Windows.Forms.GroupBox();
            this.chkAutoStart = new System.Windows.Forms.CheckBox();
            this.txtCron = new System.Windows.Forms.TextBox();
            this.btnCheckPause = new System.Windows.Forms.Button();
            this.btnOpenWebUi = new System.Windows.Forms.Button();
            this.cboOutputFormat = new System.Windows.Forms.ComboBox();
            this.btnCopySubscription = new System.Windows.Forms.Button();
            this.txtSubscriptionUrls = new System.Windows.Forms.TextBox();
            this.cboSaveMethod = new System.Windows.Forms.ComboBox();
            this.numMinSpeedKb = new System.Windows.Forms.NumericUpDown();
            this.numTimeoutMs = new System.Windows.Forms.NumericUpDown();
            this.numIntervalMinutes = new System.Windows.Forms.NumericUpDown();
            this.numConcurrency = new System.Windows.Forms.NumericUpDown();
            this.lblSaveMethod = new System.Windows.Forms.Label();
            this.lblMinSpeedKb = new System.Windows.Forms.Label();
            this.lblTimeoutMs = new System.Windows.Forms.Label();
            this.lblIntervalMinutes = new System.Windows.Forms.Label();
            this.lblConcurrency = new System.Windows.Forms.Label();
            this.btnAdvancedToggle = new System.Windows.Forms.Button();
            this.btnKernelStartStop = new System.Windows.Forms.Button();
            this.lblSubscriptionUrls = new System.Windows.Forms.Label();
            this.numWebUiPort = new System.Windows.Forms.NumericUpDown();
            this.numSpeedSeconds = new System.Windows.Forms.NumericUpDown();
            this.lblWebUiPort = new System.Windows.Forms.Label();
            this.lblSpeedSeconds = new System.Windows.Forms.Label();
            this.numSubStorePort = new System.Windows.Forms.NumericUpDown();
            this.lblSubStorePort = new System.Windows.Forms.Label();
            this.grpLog = new System.Windows.Forms.GroupBox();
            this.lnkMoreYaml = new System.Windows.Forms.LinkLabel();
            this.btnUpdateKernel = new System.Windows.Forms.Button();
            this.rtbLog = new System.Windows.Forms.RichTextBox();
            this.grpNodeOptions = new System.Windows.Forms.GroupBox();
            this.btnEditMoreYaml = new System.Windows.Forms.Button();
            this.txtApiKey = new System.Windows.Forms.TextBox();
            this.chkEnableApiKey = new System.Windows.Forms.CheckBox();
            this.numKeepCount = new System.Windows.Forms.NumericUpDown();
            this.chkKeepCount = new System.Windows.Forms.CheckBox();
            this.btnCheckUpdates = new System.Windows.Forms.Button();
            this.chkIpQuery = new System.Windows.Forms.CheckBox();
            this.chkMediaCheck = new System.Windows.Forms.CheckBox();
            this.cboClashOverride = new System.Windows.Forms.ComboBox();
            this.lblClashOverride = new System.Windows.Forms.Label();
            this.cboGitHubProxy = new System.Windows.Forms.ComboBox();
            this.lblGitHubProxy = new System.Windows.Forms.Label();
            this.cboSpeedTestUrl = new System.Windows.Forms.ComboBox();
            this.lblSpeedTestUrl = new System.Windows.Forms.Label();
            this.pbLegacy = new System.Windows.Forms.ProgressBar();
            this.tmrCopyReset = new System.Windows.Forms.Timer(this.components);
            this.grpGist = new System.Windows.Forms.GroupBox();
            this.txtGistApiMirror = new System.Windows.Forms.TextBox();
            this.lblApiMirror = new System.Windows.Forms.Label();
            this.txtGithubToken = new System.Windows.Forms.TextBox();
            this.lblGithubToken = new System.Windows.Forms.Label();
            this.txtGistId = new System.Windows.Forms.TextBox();
            this.lblGistId = new System.Windows.Forms.Label();
            this.toolTipMain = new System.Windows.Forms.ToolTip(this.components);
            this.grpR2 = new System.Windows.Forms.GroupBox();
            this.txtWorkerToken = new System.Windows.Forms.TextBox();
            this.lblWorkerToken = new System.Windows.Forms.Label();
            this.txtWorkerUrl = new System.Windows.Forms.TextBox();
            this.lblWorkerUrl = new System.Windows.Forms.Label();
            this.grpWebDav = new System.Windows.Forms.GroupBox();
            this.txtWebDavUrl = new System.Windows.Forms.TextBox();
            this.lblWebDavUrl = new System.Windows.Forms.Label();
            this.txtWebDavPassword = new System.Windows.Forms.TextBox();
            this.lblWebDavPassword = new System.Windows.Forms.Label();
            this.txtWebDavUsername = new System.Windows.Forms.TextBox();
            this.lblWebDavUsername = new System.Windows.Forms.Label();
            this.tmrDaily = new System.Windows.Forms.Timer(this.components);
            this.tmrStatusPoll = new System.Windows.Forms.Timer(this.components);
            this.grpBasic.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numMinSpeedKb)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTimeoutMs)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numIntervalMinutes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numConcurrency)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numWebUiPort)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSpeedSeconds)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSubStorePort)).BeginInit();
            this.grpLog.SuspendLayout();
            this.grpNodeOptions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numKeepCount)).BeginInit();
            this.grpGist.SuspendLayout();
            this.grpR2.SuspendLayout();
            this.grpWebDav.SuspendLayout();
            this.SuspendLayout();
            // 
            // trayIcon
            // 
            this.trayIcon.BalloonTipTitle = "Subs-Check";
            this.trayIcon.Icon = ((System.Drawing.Icon)(resources.GetObject("trayIcon.Icon")));
            this.trayIcon.Text = "SubSieve：未运行";
            this.trayIcon.Visible = true;
            this.trayIcon.MouseClick += new System.Windows.Forms.MouseEventHandler(this.notifyIcon1_MouseClick);
            // 
            // tmrInit
            // 
            this.tmrInit.Enabled = true;
            this.tmrInit.Interval = 1;
            this.tmrInit.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // grpBasic
            // 
            this.grpBasic.Controls.Add(this.chkAutoStart);
            this.grpBasic.Controls.Add(this.txtCron);
            this.grpBasic.Controls.Add(this.btnCheckPause);
            this.grpBasic.Controls.Add(this.btnOpenWebUi);
            this.grpBasic.Controls.Add(this.cboOutputFormat);
            this.grpBasic.Controls.Add(this.btnCopySubscription);
            this.grpBasic.Controls.Add(this.txtSubscriptionUrls);
            this.grpBasic.Controls.Add(this.cboSaveMethod);
            this.grpBasic.Controls.Add(this.numMinSpeedKb);
            this.grpBasic.Controls.Add(this.numTimeoutMs);
            this.grpBasic.Controls.Add(this.numIntervalMinutes);
            this.grpBasic.Controls.Add(this.numConcurrency);
            this.grpBasic.Controls.Add(this.lblSaveMethod);
            this.grpBasic.Controls.Add(this.lblMinSpeedKb);
            this.grpBasic.Controls.Add(this.lblTimeoutMs);
            this.grpBasic.Controls.Add(this.lblIntervalMinutes);
            this.grpBasic.Controls.Add(this.lblConcurrency);
            this.grpBasic.Controls.Add(this.btnAdvancedToggle);
            this.grpBasic.Controls.Add(this.btnKernelStartStop);
            this.grpBasic.Controls.Add(this.lblSubscriptionUrls);
            this.grpBasic.Location = new System.Drawing.Point(13, 13);
            this.grpBasic.Name = "grpBasic";
            this.grpBasic.Size = new System.Drawing.Size(174, 484);
            this.grpBasic.TabIndex = 0;
            this.grpBasic.TabStop = false;
            this.grpBasic.Text = "参数设置";
            // 
            // chkAutoStart
            // 
            this.chkAutoStart.AutoSize = true;
            this.chkAutoStart.Location = new System.Drawing.Point(91, 428);
            this.chkAutoStart.Name = "chkAutoStart";
            this.chkAutoStart.Size = new System.Drawing.Size(72, 16);
            this.chkAutoStart.TabIndex = 30;
            this.chkAutoStart.Text = "开机自启";
            this.chkAutoStart.UseVisualStyleBackColor = true;
            this.chkAutoStart.CheckedChanged += new System.EventHandler(this.checkBox5_CheckedChanged);
            // 
            // txtCron
            // 
            this.txtCron.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCron.Location = new System.Drawing.Point(9, 343);
            this.txtCron.Name = "txtCron";
            this.txtCron.Size = new System.Drawing.Size(154, 21);
            this.txtCron.TabIndex = 21;
            this.txtCron.Text = "0 */2 * * *";
            this.txtCron.Visible = false;
            this.txtCron.DoubleClick += new System.EventHandler(this.切换cron表达式);
            this.txtCron.Leave += new System.EventHandler(this.textBox11_Leave);
            // 
            // btnCheckPause
            // 
            this.btnCheckPause.Enabled = false;
            this.btnCheckPause.Location = new System.Drawing.Point(7, 399);
            this.btnCheckPause.Name = "btnCheckPause";
            this.btnCheckPause.Size = new System.Drawing.Size(75, 23);
            this.btnCheckPause.TabIndex = 30;
            this.btnCheckPause.Text = "未启动";
            this.btnCheckPause.UseVisualStyleBackColor = true;
            this.btnCheckPause.Click += new System.EventHandler(this.button7_Click);
            // 
            // btnOpenWebUi
            // 
            this.btnOpenWebUi.Enabled = false;
            this.btnOpenWebUi.Location = new System.Drawing.Point(88, 399);
            this.btnOpenWebUi.Name = "btnOpenWebUi";
            this.btnOpenWebUi.Size = new System.Drawing.Size(75, 23);
            this.btnOpenWebUi.TabIndex = 29;
            this.btnOpenWebUi.Text = "访问WebUI";
            this.btnOpenWebUi.UseVisualStyleBackColor = true;
            this.btnOpenWebUi.Click += new System.EventHandler(this.button6_Click);
            // 
            // cboOutputFormat
            // 
            this.cboOutputFormat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboOutputFormat.FormattingEnabled = true;
            this.cboOutputFormat.Items.AddRange(new object[] {
            "通用订阅",
            "Clash"});
            this.cboOutputFormat.Location = new System.Drawing.Point(8, 372);
            this.cboOutputFormat.Name = "cboOutputFormat";
            this.cboOutputFormat.Size = new System.Drawing.Size(74, 20);
            this.cboOutputFormat.TabIndex = 19;
            // 
            // btnCopySubscription
            // 
            this.btnCopySubscription.Enabled = false;
            this.btnCopySubscription.Location = new System.Drawing.Point(88, 370);
            this.btnCopySubscription.Name = "btnCopySubscription";
            this.btnCopySubscription.Size = new System.Drawing.Size(75, 23);
            this.btnCopySubscription.TabIndex = 18;
            this.btnCopySubscription.Text = "复制订阅";
            this.btnCopySubscription.UseVisualStyleBackColor = true;
            this.btnCopySubscription.Click += new System.EventHandler(this.button3_Click);
            // 
            // txtSubscriptionUrls
            // 
            this.txtSubscriptionUrls.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSubscriptionUrls.Location = new System.Drawing.Point(9, 179);
            this.txtSubscriptionUrls.Multiline = true;
            this.txtSubscriptionUrls.Name = "txtSubscriptionUrls";
            this.txtSubscriptionUrls.ReadOnly = true;
            this.txtSubscriptionUrls.Size = new System.Drawing.Size(154, 185);
            this.txtSubscriptionUrls.TabIndex = 17;
            this.txtSubscriptionUrls.Text = resources.GetString("txtSubscriptionUrls.Text");
            this.txtSubscriptionUrls.WordWrap = false;
            this.txtSubscriptionUrls.Click += new System.EventHandler(this.textBox1_DoubleClick);
            this.txtSubscriptionUrls.DoubleClick += new System.EventHandler(this.textBox1_DoubleClick);
            // 
            // cboSaveMethod
            // 
            this.cboSaveMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSaveMethod.FormattingEnabled = true;
            this.cboSaveMethod.Items.AddRange(new object[] {
            "本地",
            "gist",
            "r2",
            "webdav",
            "s3"});
            this.cboSaveMethod.Location = new System.Drawing.Point(105, 135);
            this.cboSaveMethod.Name = "cboSaveMethod";
            this.cboSaveMethod.Size = new System.Drawing.Size(58, 20);
            this.cboSaveMethod.TabIndex = 16;
            this.cboSaveMethod.TextChanged += new System.EventHandler(this.comboBox1_TextChanged);
            // 
            // numMinSpeedKb
            // 
            this.numMinSpeedKb.Location = new System.Drawing.Point(105, 106);
            this.numMinSpeedKb.Maximum = new decimal(new int[] {
            20480,
            0,
            0,
            0});
            this.numMinSpeedKb.Minimum = new decimal(new int[] {
            128,
            0,
            0,
            0});
            this.numMinSpeedKb.Name = "numMinSpeedKb";
            this.numMinSpeedKb.Size = new System.Drawing.Size(58, 21);
            this.numMinSpeedKb.TabIndex = 13;
            this.numMinSpeedKb.Value = new decimal(new int[] {
            512,
            0,
            0,
            0});
            this.numMinSpeedKb.ValueChanged += new System.EventHandler(this.numericUpDown4_ValueChanged);
            // 
            // numTimeoutMs
            // 
            this.numTimeoutMs.Location = new System.Drawing.Point(105, 77);
            this.numTimeoutMs.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numTimeoutMs.Minimum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.numTimeoutMs.Name = "numTimeoutMs";
            this.numTimeoutMs.Size = new System.Drawing.Size(58, 21);
            this.numTimeoutMs.TabIndex = 12;
            this.numTimeoutMs.Value = new decimal(new int[] {
            4000,
            0,
            0,
            0});
            this.numTimeoutMs.ValueChanged += new System.EventHandler(this.numericUpDown3_ValueChanged);
            // 
            // numIntervalMinutes
            // 
            this.numIntervalMinutes.Location = new System.Drawing.Point(105, 48);
            this.numIntervalMinutes.Maximum = new decimal(new int[] {
            1440,
            0,
            0,
            0});
            this.numIntervalMinutes.Minimum = new decimal(new int[] {
            30,
            0,
            0,
            0});
            this.numIntervalMinutes.Name = "numIntervalMinutes";
            this.numIntervalMinutes.Size = new System.Drawing.Size(58, 21);
            this.numIntervalMinutes.TabIndex = 11;
            this.numIntervalMinutes.Value = new decimal(new int[] {
            120,
            0,
            0,
            0});
            this.numIntervalMinutes.DoubleClick += new System.EventHandler(this.切换cron表达式);
            // 
            // numConcurrency
            // 
            this.numConcurrency.Location = new System.Drawing.Point(105, 19);
            this.numConcurrency.Maximum = new decimal(new int[] {
            1024,
            0,
            0,
            0});
            this.numConcurrency.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numConcurrency.Name = "numConcurrency";
            this.numConcurrency.Size = new System.Drawing.Size(58, 21);
            this.numConcurrency.TabIndex = 10;
            this.numConcurrency.Value = new decimal(new int[] {
            64,
            0,
            0,
            0});
            this.numConcurrency.ValueChanged += new System.EventHandler(this.numericUpDown1_ValueChanged);
            // 
            // lblSaveMethod
            // 
            this.lblSaveMethod.AutoSize = true;
            this.lblSaveMethod.Location = new System.Drawing.Point(7, 137);
            this.lblSaveMethod.Name = "lblSaveMethod";
            this.lblSaveMethod.Size = new System.Drawing.Size(65, 12);
            this.lblSaveMethod.TabIndex = 8;
            this.lblSaveMethod.Text = "保存方法：";
            // 
            // lblMinSpeedKb
            // 
            this.lblMinSpeedKb.AutoSize = true;
            this.lblMinSpeedKb.Location = new System.Drawing.Point(7, 108);
            this.lblMinSpeedKb.Name = "lblMinSpeedKb";
            this.lblMinSpeedKb.Size = new System.Drawing.Size(101, 12);
            this.lblMinSpeedKb.TabIndex = 5;
            this.lblMinSpeedKb.Text = "测速下限(KB/s)：";
            // 
            // lblTimeoutMs
            // 
            this.lblTimeoutMs.AutoSize = true;
            this.lblTimeoutMs.Location = new System.Drawing.Point(7, 79);
            this.lblTimeoutMs.Name = "lblTimeoutMs";
            this.lblTimeoutMs.Size = new System.Drawing.Size(101, 12);
            this.lblTimeoutMs.TabIndex = 4;
            this.lblTimeoutMs.Text = "超时时间(毫秒)：";
            // 
            // lblIntervalMinutes
            // 
            this.lblIntervalMinutes.AutoSize = true;
            this.lblIntervalMinutes.Location = new System.Drawing.Point(7, 50);
            this.lblIntervalMinutes.Name = "lblIntervalMinutes";
            this.lblIntervalMinutes.Size = new System.Drawing.Size(101, 12);
            this.lblIntervalMinutes.TabIndex = 3;
            this.lblIntervalMinutes.Text = "检查间隔(分钟)：";
            this.lblIntervalMinutes.DoubleClick += new System.EventHandler(this.切换cron表达式);
            // 
            // lblConcurrency
            // 
            this.lblConcurrency.AutoSize = true;
            this.lblConcurrency.Location = new System.Drawing.Point(7, 21);
            this.lblConcurrency.Name = "lblConcurrency";
            this.lblConcurrency.Size = new System.Drawing.Size(77, 12);
            this.lblConcurrency.TabIndex = 2;
            this.lblConcurrency.Text = "并发线程数：";
            // 
            // btnAdvancedToggle
            // 
            this.btnAdvancedToggle.Location = new System.Drawing.Point(88, 450);
            this.btnAdvancedToggle.Name = "btnAdvancedToggle";
            this.btnAdvancedToggle.Size = new System.Drawing.Size(75, 23);
            this.btnAdvancedToggle.TabIndex = 1;
            this.btnAdvancedToggle.Text = "高级设置∧";
            this.btnAdvancedToggle.UseVisualStyleBackColor = true;
            this.btnAdvancedToggle.Click += new System.EventHandler(this.button2_Click);
            // 
            // btnKernelStartStop
            // 
            this.btnKernelStartStop.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnKernelStartStop.Location = new System.Drawing.Point(7, 428);
            this.btnKernelStartStop.Name = "btnKernelStartStop";
            this.btnKernelStartStop.Size = new System.Drawing.Size(75, 45);
            this.btnKernelStartStop.TabIndex = 0;
            this.btnKernelStartStop.Text = "启动内核";
            this.btnKernelStartStop.UseVisualStyleBackColor = true;
            this.btnKernelStartStop.Click += new System.EventHandler(this.button1_Click);
            // 
            // lblSubscriptionUrls
            // 
            this.lblSubscriptionUrls.AutoSize = true;
            this.lblSubscriptionUrls.Location = new System.Drawing.Point(7, 164);
            this.lblSubscriptionUrls.Name = "lblSubscriptionUrls";
            this.lblSubscriptionUrls.Size = new System.Drawing.Size(161, 12);
            this.lblSubscriptionUrls.TabIndex = 9;
            this.lblSubscriptionUrls.Text = "节点池订阅链接(点击编辑)：";
            this.lblSubscriptionUrls.Click += new System.EventHandler(this.textBox1_DoubleClick);
            // 
            // numWebUiPort
            // 
            this.numWebUiPort.Location = new System.Drawing.Point(281, 19);
            this.numWebUiPort.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.numWebUiPort.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numWebUiPort.Name = "numWebUiPort";
            this.numWebUiPort.Size = new System.Drawing.Size(58, 21);
            this.numWebUiPort.TabIndex = 15;
            this.numWebUiPort.Value = new decimal(new int[] {
            8199,
            0,
            0,
            0});
            this.numWebUiPort.ValueChanged += new System.EventHandler(this.numericUpDown6_ValueChanged);
            // 
            // numSpeedSeconds
            // 
            this.numSpeedSeconds.Location = new System.Drawing.Point(281, 45);
            this.numSpeedSeconds.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numSpeedSeconds.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numSpeedSeconds.Name = "numSpeedSeconds";
            this.numSpeedSeconds.Size = new System.Drawing.Size(58, 21);
            this.numSpeedSeconds.TabIndex = 14;
            this.numSpeedSeconds.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // lblWebUiPort
            // 
            this.lblWebUiPort.AutoSize = true;
            this.lblWebUiPort.Location = new System.Drawing.Point(191, 21);
            this.lblWebUiPort.Name = "lblWebUiPort";
            this.lblWebUiPort.Size = new System.Drawing.Size(89, 12);
            this.lblWebUiPort.TabIndex = 7;
            this.lblWebUiPort.Text = "HTTP服务端口：";
            // 
            // lblSpeedSeconds
            // 
            this.lblSpeedSeconds.AutoSize = true;
            this.lblSpeedSeconds.Location = new System.Drawing.Point(191, 48);
            this.lblSpeedSeconds.Name = "lblSpeedSeconds";
            this.lblSpeedSeconds.Size = new System.Drawing.Size(89, 12);
            this.lblSpeedSeconds.TabIndex = 6;
            this.lblSpeedSeconds.Text = "测速时间(秒)：";
            // 
            // numSubStorePort
            // 
            this.numSubStorePort.Location = new System.Drawing.Point(441, 19);
            this.numSubStorePort.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.numSubStorePort.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numSubStorePort.Name = "numSubStorePort";
            this.numSubStorePort.Size = new System.Drawing.Size(58, 21);
            this.numSubStorePort.TabIndex = 21;
            this.numSubStorePort.Value = new decimal(new int[] {
            8299,
            0,
            0,
            0});
            this.numSubStorePort.ValueChanged += new System.EventHandler(this.numericUpDown6_ValueChanged);
            // 
            // lblSubStorePort
            // 
            this.lblSubStorePort.AutoSize = true;
            this.lblSubStorePort.Location = new System.Drawing.Point(345, 21);
            this.lblSubStorePort.Name = "lblSubStorePort";
            this.lblSubStorePort.Size = new System.Drawing.Size(95, 12);
            this.lblSubStorePort.TabIndex = 20;
            this.lblSubStorePort.Text = "Sub-Store端口：";
            // 
            // grpLog
            // 
            this.grpLog.Controls.Add(this.lnkMoreYaml);
            this.grpLog.Controls.Add(this.btnUpdateKernel);
            this.grpLog.Controls.Add(this.rtbLog);
            this.grpLog.Location = new System.Drawing.Point(193, 13);
            this.grpLog.Name = "grpLog";
            this.grpLog.Size = new System.Drawing.Size(600, 484);
            this.grpLog.TabIndex = 1;
            this.grpLog.TabStop = false;
            this.grpLog.Text = "实时日志";
            // 
            // lnkMoreYaml
            // 
            this.lnkMoreYaml.AutoSize = true;
            this.lnkMoreYaml.Location = new System.Drawing.Point(460, 2);
            this.lnkMoreYaml.Name = "lnkMoreYaml";
            this.lnkMoreYaml.Size = new System.Drawing.Size(137, 12);
            this.lnkMoreYaml.TabIndex = 21;
            this.lnkMoreYaml.TabStop = true;
            this.lnkMoreYaml.Text = "关于 SubSieve";
            this.lnkMoreYaml.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel1_LinkClicked);
            // 
            // btnUpdateKernel
            // 
            this.btnUpdateKernel.Location = new System.Drawing.Point(515, 450);
            this.btnUpdateKernel.Name = "btnUpdateKernel";
            this.btnUpdateKernel.Size = new System.Drawing.Size(75, 23);
            this.btnUpdateKernel.TabIndex = 20;
            this.btnUpdateKernel.Text = "更新内核";
            this.btnUpdateKernel.UseVisualStyleBackColor = true;
            this.btnUpdateKernel.Visible = false;
            this.btnUpdateKernel.Click += new System.EventHandler(this.btnUpdateKernel_Click);
            // 
            // rtbLog
            // 
            this.rtbLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbLog.Location = new System.Drawing.Point(3, 17);
            this.rtbLog.Name = "rtbLog";
            this.rtbLog.ReadOnly = true;
            this.rtbLog.Size = new System.Drawing.Size(594, 464);
            this.rtbLog.TabIndex = 0;
            this.rtbLog.Text = "";
            this.rtbLog.DoubleClick += new System.EventHandler(this.richTextBox1_DoubleClick);
            // 
            // grpNodeOptions
            // 
            this.grpNodeOptions.Controls.Add(this.btnEditMoreYaml);
            this.grpNodeOptions.Controls.Add(this.txtApiKey);
            this.grpNodeOptions.Controls.Add(this.chkEnableApiKey);
            this.grpNodeOptions.Controls.Add(this.numKeepCount);
            this.grpNodeOptions.Controls.Add(this.chkKeepCount);
            this.grpNodeOptions.Controls.Add(this.btnCheckUpdates);
            this.grpNodeOptions.Controls.Add(this.chkIpQuery);
            this.grpNodeOptions.Controls.Add(this.numWebUiPort);
            this.grpNodeOptions.Controls.Add(this.chkMediaCheck);
            this.grpNodeOptions.Controls.Add(this.numSpeedSeconds);
            this.grpNodeOptions.Controls.Add(this.cboClashOverride);
            this.grpNodeOptions.Controls.Add(this.lblClashOverride);
            this.grpNodeOptions.Controls.Add(this.cboGitHubProxy);
            this.grpNodeOptions.Controls.Add(this.lblGitHubProxy);
            this.grpNodeOptions.Controls.Add(this.lblWebUiPort);
            this.grpNodeOptions.Controls.Add(this.cboSpeedTestUrl);
            this.grpNodeOptions.Controls.Add(this.lblSpeedTestUrl);
            this.grpNodeOptions.Controls.Add(this.lblSpeedSeconds);
            this.grpNodeOptions.Controls.Add(this.numSubStorePort);
            this.grpNodeOptions.Controls.Add(this.lblSubStorePort);
            this.grpNodeOptions.Location = new System.Drawing.Point(13, 503);
            this.grpNodeOptions.Name = "grpNodeOptions";
            this.grpNodeOptions.Size = new System.Drawing.Size(780, 103);
            this.grpNodeOptions.TabIndex = 2;
            this.grpNodeOptions.TabStop = false;
            this.grpNodeOptions.Text = "高级设置";
            this.grpNodeOptions.Visible = false;
            // 
            // btnEditMoreYaml
            // 
            this.btnEditMoreYaml.Location = new System.Drawing.Point(695, 43);
            this.btnEditMoreYaml.Name = "btnEditMoreYaml";
            this.btnEditMoreYaml.Size = new System.Drawing.Size(75, 23);
            this.btnEditMoreYaml.TabIndex = 29;
            this.btnEditMoreYaml.Text = "补充参数";
            this.btnEditMoreYaml.UseVisualStyleBackColor = true;
            this.btnEditMoreYaml.Click += new System.EventHandler(this.button8_Click);
            // 
            // txtApiKey
            // 
            this.txtApiKey.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtApiKey.Enabled = false;
            this.txtApiKey.Location = new System.Drawing.Point(141, 73);
            this.txtApiKey.Name = "txtApiKey";
            this.txtApiKey.PasswordChar = '*';
            this.txtApiKey.Size = new System.Drawing.Size(110, 21);
            this.txtApiKey.TabIndex = 6;
            this.txtApiKey.Text = "admin";
            this.txtApiKey.Enter += new System.EventHandler(this.textBox10_Enter);
            this.txtApiKey.Leave += new System.EventHandler(this.textBox10_Leave);
            // 
            // chkEnableApiKey
            // 
            this.chkEnableApiKey.AutoSize = true;
            this.chkEnableApiKey.Location = new System.Drawing.Point(9, 75);
            this.chkEnableApiKey.Name = "chkEnableApiKey";
            this.chkEnableApiKey.Size = new System.Drawing.Size(138, 16);
            this.chkEnableApiKey.TabIndex = 28;
            this.chkEnableApiKey.Text = "启用WebUI API密钥：";
            this.chkEnableApiKey.UseVisualStyleBackColor = true;
            this.chkEnableApiKey.CheckedChanged += new System.EventHandler(this.checkBox4_CheckedChanged);
            // 
            // numKeepCount
            // 
            this.numKeepCount.Enabled = false;
            this.numKeepCount.Location = new System.Drawing.Point(122, 45);
            this.numKeepCount.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.numKeepCount.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numKeepCount.Name = "numKeepCount";
            this.numKeepCount.Size = new System.Drawing.Size(58, 21);
            this.numKeepCount.TabIndex = 22;
            this.numKeepCount.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // chkKeepCount
            // 
            this.chkKeepCount.AutoSize = true;
            this.chkKeepCount.Location = new System.Drawing.Point(9, 48);
            this.chkKeepCount.Name = "chkKeepCount";
            this.chkKeepCount.Size = new System.Drawing.Size(108, 16);
            this.chkKeepCount.TabIndex = 27;
            this.chkKeepCount.Text = "节点保存数目：";
            this.chkKeepCount.UseVisualStyleBackColor = true;
            this.chkKeepCount.CheckedChanged += new System.EventHandler(this.checkBox3_CheckedChanged);
            // 
            // btnCheckUpdates
            // 
            this.btnCheckUpdates.Location = new System.Drawing.Point(695, 71);
            this.btnCheckUpdates.Name = "btnCheckUpdates";
            this.btnCheckUpdates.Size = new System.Drawing.Size(75, 23);
            this.btnCheckUpdates.TabIndex = 26;
            this.btnCheckUpdates.Text = "检查更新";
            this.btnCheckUpdates.UseVisualStyleBackColor = true;
            this.btnCheckUpdates.Click += new System.EventHandler(this.button4_Click);
            // 
            // chkIpQuery
            // 
            this.chkIpQuery.AutoSize = true;
            this.chkIpQuery.Checked = true;
            this.chkIpQuery.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkIpQuery.Location = new System.Drawing.Point(9, 20);
            this.chkIpQuery.Name = "chkIpQuery";
            this.chkIpQuery.Size = new System.Drawing.Size(96, 16);
            this.chkIpQuery.TabIndex = 22;
            this.chkIpQuery.Text = "节点地址查询";
            this.chkIpQuery.UseVisualStyleBackColor = true;
            this.chkIpQuery.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // chkMediaCheck
            // 
            this.chkMediaCheck.AutoSize = true;
            this.chkMediaCheck.Location = new System.Drawing.Point(106, 20);
            this.chkMediaCheck.Name = "chkMediaCheck";
            this.chkMediaCheck.Size = new System.Drawing.Size(84, 16);
            this.chkMediaCheck.TabIndex = 25;
            this.chkMediaCheck.Text = "流媒体检测";
            this.chkMediaCheck.UseVisualStyleBackColor = true;
            this.chkMediaCheck.CheckedChanged += new System.EventHandler(this.checkBox2_CheckedChanged);
            // 
            // cboClashOverride
            // 
            this.cboClashOverride.FormattingEnabled = true;
            this.cboClashOverride.Items.AddRange(new object[] {
            "[内置]布丁狗的订阅转换",
            "[内置]ACL4SSR_Online_Full",
            "https://raw.githubusercontent.com/mihomo-party-org/override-hub/main/yaml/布丁狗的订阅转" +
                "换.yaml",
            "https://raw.githubusercontent.com/mihomo-party-org/override-hub/main/yaml/ACL4SSR" +
                "_Online_Full.yaml",
            "https://raw.githubusercontent.com/mihomo-party-org/override-hub/main/yaml/ACL4SSR" +
                "_Online_Full_WithIcon.yaml",
            "https://raw.githubusercontent.com/mihomo-party-org/override-hub/main/yaml/添加直连规则." +
                "yaml",
            "https://fastly.jsdelivr.net/gh/mihomo-party-org/override-hub@main/yaml/布丁狗的订阅转换.y" +
                "aml",
            "https://fastly.jsdelivr.net/gh/mihomo-party-org/override-hub@main/yaml/ACL4SSR_On" +
                "line_Full.yaml",
            "https://fastly.jsdelivr.net/gh/mihomo-party-org/override-hub@main/yaml/ACL4SSR_On" +
                "line_Full_WithIcon.yaml",
            "https://fastly.jsdelivr.net/gh/mihomo-party-org/override-hub@main/yaml/添加直连规则.yam" +
                "l"});
            this.cboClashOverride.Location = new System.Drawing.Point(414, 73);
            this.cboClashOverride.Name = "cboClashOverride";
            this.cboClashOverride.Size = new System.Drawing.Size(275, 20);
            this.cboClashOverride.TabIndex = 24;
            this.cboClashOverride.SelectedIndexChanged += new System.EventHandler(this.comboBox5_SelectedIndexChanged);
            // 
            // lblClashOverride
            // 
            this.lblClashOverride.AutoSize = true;
            this.lblClashOverride.Location = new System.Drawing.Point(260, 76);
            this.lblClashOverride.Name = "lblClashOverride";
            this.lblClashOverride.Size = new System.Drawing.Size(149, 12);
            this.lblClashOverride.TabIndex = 23;
            this.lblClashOverride.Text = "Clash订阅 覆写配置文件：";
            // 
            // cboGitHubProxy
            // 
            this.cboGitHubProxy.FormattingEnabled = true;
            this.cboGitHubProxy.Items.AddRange(new object[] {
            "自动选择",
            "1.github.010716.xyz",
            "113355.kabaka.xyz",
            "80888888.xyz",
            "aa.w0x7ce.eu",
            "acc.meiqer.com",
            "api-ghp.fjy.zone",
            "armg1.jyhk.tk",
            "armg2.jyhk.tk",
            "b.yesican.top",
            "bakht1.jsdelivr.fyi",
            "bakht2.jsdelivr.fyi",
            "bakht3.jsdelivr.fyi",
            "booster.ookkk.ggff.net",
            "c.gatepro.cn",
            "cc.ikakatoo.us",
            "ccgit1.5gyh.cf",
            "ccgit2.5gyh.cf",
            "cdn-gh.141888.xyz",
            "cfghproxy.165683.xyz",
            "chirophy.online",
            "choner.eu.org",
            "d.scyun.top",
            "daili.6dot.cn",
            "dh.guluy.top",
            "dh.jeblove.com",
            "dl.github.mirror.shalo.link",
            "dnsvip.uk",
            "docker.bkxhkoo.com",
            "docker.ppp.ac.cn",
            "down.avi.gs",
            "download.ojbk.one",
            "download.serein.cc",
            "f.shenbing.nyc.mn",
            "fastgithub.starryfun.icu",
            "file.justgame.top",
            "ft.v1k1.xin",
            "fuck-flow.nobige.cn",
            "g.108964.xyz",
            "g.blfrp.cn",
            "g.bravexist.cn",
            "g.down.0ms.net",
            "g.jscdn.cn",
            "g.yeyuqiufeng.cn",
            "gh.136361.xyz",
            "gh.13x.plus",
            "gh.19121912.xyz",
            "gh.193.gs",
            "gh.220106.xyz",
            "gh.222322.xyz",
            "gh.244224659.xyz",
            "gh.2i.gs",
            "gh.316688.xyz",
            "gh.321122.xyz",
            "gh.334433.xyz",
            "gh.39.al",
            "gh.518298.xyz",
            "gh.52099520.xyz",
            "gh.654535.xyz",
            "gh.777000.best",
            "gh.799154.xyz",
            "gh.860686.xyz",
            "gh.8p.gs",
            "gh.960980.xyz",
            "gh.accn.eu.org",
            "gh.amirrors.com",
            "gh.andiest.com",
            "gh.aurzex.top",
            "gh.avmine.com",
            "gh.b52m.cn",
            "gh.bhexo.cn",
            "gh.cdn.fullcone.cn",
            "gh.chewable.eu.org",
            "gh.chillwaytech.com",
            "gh.cnbattle.com",
            "gh.crond.dev",
            "gh.dev.438250.xyz",
            "gh.duang.io",
            "gh.duckcc.com",
            "gh.dwsy.link",
            "gh.ecdn.ip-ddns.com",
            "gh.flewsea.news",
            "gh.flewsea.pw",
            "gh.flyrr.cc",
            "gh.gongyi.tk",
            "gh.gorun.eu.org",
            "gh.gxb.pub",
            "gh.haloless.com",
            "gh.heshiheng.top",
            "gh.hitcs.cc",
            "gh.i3.pw",
            "gh.ibridge.eu.org",
            "gh.iinx.top",
            "gh.j8.work",
            "gh.jadelive.top",
            "gh.jscdn.cn",
            "gh.jxq.io",
            "gh.kejilion.pro",
            "gh.kemon.ai",
            "gh.kmxm.online",
            "gh.lib.cx",
            "gh.lkwplus.com",
            "gh.lux1983.com",
            "gh.luzy.top",
            "gh.lyh.moe",
            "gh.miaomiao.video",
            "gh.micedns.cloudns.org",
            "gh.mirror.190211.xyz",
            "gh.mirror.coolfeature.top",
            "gh.moetools.net",
            "gh.momonomi.xyz",
            "gh.mrskye.cn",
            "gh.mtx72.cc",
            "gh.nekhill.top",
            "gh.nekorect.eu.org",
            "gh.nextfuture.top",
            "gh.oevery.me",
            "gh.oneproxy.top",
            "gh.opsproxy.com",
            "gh.osspub.cn",
            "gh.padao.fun",
            "gh.prlrr.com",
            "gh.pylas.xyz",
            "gh.qptf.eu.org",
            "gh.qsd.onl",
            "gh.qsq.one",
            "gh.rem.asia",
            "gh.riye.de",
            "gh.scy.ink",
            "gh.someo.top",
            "gh.stanl.ee",
            "gh.stewitch.com",
            "gh.suite.eu.org",
            "gh.tbw.wiki",
            "gh.tou.lu",
            "gh.tryxd.cn",
            "gh.uclort.com",
            "gh.wglee.org",
            "gh.wowforever.xyz",
            "gh.wuuu.cc",
            "gh.wwang.de",
            "gh.wygg.us.kg",
            "gh.xbzza.cn",
            "gh.xda.plus",
            "gh.yahool.com.cn",
            "gh.yushum.com",
            "ghac.760710.xyz",
            "ghacc.cpuhk.eu.org",
            "ghb.wglee.org",
            "gh-boost.oneboy.app",
            "gh-deno.mocn.top",
            "ghfast.top",
            "ghjs.131412.eu.org",
            "ghp.618032.xyz",
            "ghp.9e6.site",
            "ghp.dnsplus.uk",
            "ghp.fit2.fun",
            "ghp.imc.re",
            "ghp.jokeme.top",
            "ghp.lanchonghai.com",
            "ghp.miaostay.com",
            "ghp.opendatahub.xyz",
            "ghp.pbren.com",
            "ghp.src.moe",
            "ghp.tryanks.com",
            "ghp.vatery.com",
            "ghp.xiaopan.ai",
            "ghp.ybot.xin",
            "ghp.yeye.f5.si",
            "ghproxy.0081024.xyz",
            "ghproxy.053000.xyz",
            "ghproxy.200502.xyz",
            "ghproxy.943689.xyz",
            "ghproxy.alltobid.cc",
            "ghproxy.amayakite.xyz",
            "ghproxy.bugungu.top",
            "gh-proxy.dorz.tech",
            "ghproxy.dsdog.tk",
            "ghproxy.ducknet.work",
            "ghproxy.gopher.ink",
            "ghproxy.gpnu.org",
            "ghproxy.hoshizukimio.top",
            "gh-proxy.iflyelf.com",
            "ghproxy.imoyuapp.win",
            "gh-proxy.jacksixth.top",
            "gh-proxy.jmper.me",
            "ghproxy.joylian.com",
            "gh-proxy.just520.top",
            "ghproxy.licardo.vip",
            "gh-proxy.mereith.com",
            "ghproxy.minge.dev",
            "ghproxy.missfuture.eu.org",
            "ghproxy.moweilong.com",
            "ghproxy.nanakorobi.com",
            "ghproxy.net",
            "gh-proxy.not.icu",
            "ghproxy.ownyuan.top",
            "gh-proxy.rxliuli.com",
            "ghproxy.sakuramoe.dev",
            "ghproxy.smallfawn.work",
            "ghproxy.sveir.xyz",
            "ghproxy.temoa.fun",
            "ghproxy.thefoxnet.com",
            "ghproxy.tracemouse.top",
            "ghproxy.txq.life",
            "ghproxy.viper.pub",
            "ghproxy.vyronlee-lab.com",
            "ghproxy.weizhiwen.net",
            "ghproxy.wjsphy.top",
            "ghproxy.workers.haoutil.com",
            "ghproxy.xiaohei-studio-chatgpt-proxy.com.cn",
            "gh-proxy.yuntao.me",
            "git.1999111.xyz",
            "git.22345678.xyz",
            "git.40609891.xyz",
            "git.5gyh.cf",
            "git.988896.xyz",
            "git.aaltozz.info",
            "git.acap.cc",
            "git.amoluo.win",
            "git.anye.in",
            "git.binbow.link",
            "git.blaow.cloudns.org",
            "git.closersyu.top",
            "git.ifso.site",
            "git.imvery.moe",
            "git.ixdd.de",
            "git.ldvx.de",
            "git.lincloud.pro",
            "git.liunasc.xyz",
            "git.llvho.com",
            "git.loushi.site",
            "git.lzzz.ink",
            "git.maomao.ovh",
            "git.mokoc.live",
            "git.niege.app",
            "git.nyar.work",
            "git.o8.cx",
            "git.outtw.com",
            "git.ppp.ac.cn",
            "git.repcz.link",
            "git.txaff.com",
            "git.verynb.org",
            "git.wsl.icu",
            "git.wyy.sh",
            "git.xiny.eu.org",
            "git.xuantan.icu",
            "git.zlong.eu.org",
            "git3.openapi.site",
            "git-clone.ccrui.dev",
            "github.08050611.xyz",
            "github.143760.xyz",
            "github.170011.xyz",
            "github.17263241.xyz",
            "github.180280.xyz",
            "github.197909.xyz",
            "github.19890821.xyz",
            "github.201068.xyz",
            "github.333033.xyz",
            "github.4240333.xyz",
            "github.564456.xyz",
            "github.732086.xyz",
            "github.776884.xyz",
            "github.789056.xyz",
            "github.818668.xyz",
            "github.8void.sbs",
            "github.9394961.xyz",
            "github.960118.xyz",
            "github.abyss.moe",
            "github.atzzz.com",
            "github.axcio.dns-dynamic.net",
            "github.boki.moe",
            "github.boringhex.top",
            "github.bullb.net",
            "github.c1g.top",
            "github.cf.xihale.top",
            "github.chasun.top",
            "github.chuancey.eu.org",
            "github.cnxiaobai.com",
            "github.computerqwq.top",
            "github.cswklt.top",
            "github.ctios.cn",
            "github.ddlink.asia",
            "github.dockerspeed.site",
            "github.eejsq.net",
            "github.ffffffff0x.com",
            "github.gdzja.site",
            "github.haodiy.xyz",
            "github.hhh.sd",
            "github.hi.edu.rs",
            "github.hostscc.top",
            "github.hx208.top",
            "github.ilxyz.xyz",
            "github.intellisensing.tech",
            "github.jerryliang.win",
            "github.jimmyshjj.top",
            "github.jinenyy.vip",
            "github.jscdn.cn",
            "github.kidos.top",
            "github.kuugo.top",
            "github.lao.plus",
            "github.mayx.eu.org",
            "github.mirror.qlnu-sec.cn",
            "github.mirror.vurl.eu.org",
            "github.mirrors.hikafeng.com",
            "github.mistudio.top",
            "github.orangbus.cn",
            "github.pipers.cn",
            "github.proxy.zerozone.tech",
            "github.pxy.lnsee.com",
            "github.quickso.net",
            "github.ruxi.org",
            "github.sagolu.top",
            "github.serein.cc",
            "github.snakexgc.com",
            "github.space520.eu.org",
            "github.sssss.work",
            "github.static.cv",
            "github.suyijun.top",
            "github.try255.com",
            "github.unipus.site",
            "github.verynb.org",
            "github.vipchanel.com",
            "github.widiazine.top",
            "github.workers.lv10.ren",
            "github.workersnail.com",
            "github.xin-yu.cloud",
            "github.xiongmx.com",
            "github.xwb009.xyz",
            "github.xxlab.tech",
            "github.xxqq.de",
            "github.xykcloud.com",
            "github.yeep6.eu.org",
            "github.ylyhtools.top",
            "github.yoloarea.com",
            "github.yunfile.fun",
            "github.zhaolele.top",
            "github.zhou2008.cn",
            "github.zhulin240520.buzz",
            "github.zyhmifan.top",
            "githubacc.caiaiwan.com",
            "githubapi.jjchizha.com",
            "githubgo.856798.xyz",
            "github-proxy.ai-lulu.top",
            "github-proxy.caoayu.top",
            "github-proxy.explorexd.uk",
            "github-proxy.fjiabinc.cn",
            "github-proxy.sharefree.site",
            "githubproxy.unix.do",
            "github-quick.1ms.dev",
            "github-raw-download.nekhill.top",
            "githubsg.lilyya.top",
            "gitproxy.mrhjx.cn",
            "gitproxy.ozoo.top",
            "godlike.ezpull.top",
            "gp.19841106.xyz",
            "gp.dahe.now.cc",
            "gp.daxei.now.cc",
            "g-p.loli.us",
            "gp.ownorigin.top",
            "gt.changqqq.xyz",
            "gxb.pub",
            "hay.uxio.cn",
            "hg.19840228.top",
            "hh.newhappy.cf",
            "hk.114914.xyz",
            "hub.12138.3653655.xyz",
            "hub.326998.xyz",
            "hub.885666.xyz",
            "hub.fnas64.xin",
            "hub.jeblove.com",
            "hub.naloong.de",
            "hub.vps.861020.xyz",
            "hub.vvn.me",
            "hub.why-ing.top",
            "hub.xjl.ch",
            "jh.ussh.net",
            "jias.ayanjiu.top",
            "jiasu.iwtriptqt1016.eu.org",
            "jiasughapi.lingjun.cc",
            "jiasuqi.167889.xyz",
            "jisuan.xyz",
            "js.wd666.cloudns.biz",
            "l0l0l.cc",
            "m.seafood.loan",
            "mc.cn.eu.org",
            "mdv.162899.xyz",
            "micromatrix.gq",
            "mip.cnzzla.com",
            "my.iiso.site",
            "my.losesw.live",
            "mygh.api.xiaomao.eu.org",
            "nav.253874.net",
            "nav.cxycsx.vip",
            "nav.gjcloak.xyz",
            "nav.hgd1999.com",
            "nav.hoiho.cn",
            "nav.syss.fun",
            "nav.tossp.com",
            "nav.wxapp.xyz",
            "nav.yyxw.tk",
            "navs.itmax.cn",
            "neoz.chat",
            "noad.keliyan.top",
            "node2.txq.life",
            "or.tianba.eu.org",
            "p.jackyu.cn",
            "privateghproxy.iil.im",
            "proxy.191027.xyz",
            "proxy.atoposs.com",
            "proxy.ccc8.vip",
            "proxy.dragontea.cc",
            "proxy.fakups.cn",
            "proxydl.lcayun.cn",
            "proxy-gh.1l1.icu",
            "q-github.cnxiaobai.com",
            "ql.l50.top",
            "raw.nmd.im",
            "rst.567812.xyz",
            "static.kaixinwu.vip",
            "static.yiwangmeng.com",
            "t.992699.xyz",
            "tpe.corpa.me",
            "tube.20140301.xyz",
            "vps.pansen626.com",
            "wfgithub.xiaonuomi.ie.eu.org"});
            this.cboGitHubProxy.Location = new System.Drawing.Point(600, 19);
            this.cboGitHubProxy.Name = "cboGitHubProxy";
            this.cboGitHubProxy.Size = new System.Drawing.Size(170, 20);
            this.cboGitHubProxy.TabIndex = 21;
            this.cboGitHubProxy.Leave += new System.EventHandler(this.comboBox3_Leave);
            // 
            // lblGitHubProxy
            // 
            this.lblGitHubProxy.AutoSize = true;
            this.lblGitHubProxy.Location = new System.Drawing.Point(505, 21);
            this.lblGitHubProxy.Name = "lblGitHubProxy";
            this.lblGitHubProxy.Size = new System.Drawing.Size(89, 12);
            this.lblGitHubProxy.TabIndex = 20;
            this.lblGitHubProxy.Text = "Github Proxy：";
            // 
            // cboSpeedTestUrl
            // 
            this.cboSpeedTestUrl.FormattingEnabled = true;
            this.cboSpeedTestUrl.Items.AddRange(new object[] {
            "https://github.com/AaronFeng753/Waifu2x-Extension-GUI/releases/download/v2.21.12/" +
                "Waifu2x-Extension-GUI-v2.21.12-Portable.7z",
            "https://github.com/2dust/v2rayN/releases/download/7.10.4/v2rayN-windows-64-deskto" +
                "p.zip",
            "https://github.com/VSCodium/vscodium/releases/download/1.98.0.25067/codium-1.98.0" +
                ".25067-el9.aarch64.rpm"});
            this.cboSpeedTestUrl.Location = new System.Drawing.Point(414, 45);
            this.cboSpeedTestUrl.Name = "cboSpeedTestUrl";
            this.cboSpeedTestUrl.Size = new System.Drawing.Size(275, 20);
            this.cboSpeedTestUrl.TabIndex = 19;
            this.cboSpeedTestUrl.Text = "https://github.com/AaronFeng753/Waifu2x-Extension-GUI/releases/download/v2.21.12/" +
    "Waifu2x-Extension-GUI-v2.21.12-Portable.7z";
            // 
            // lblSpeedTestUrl
            // 
            this.lblSpeedTestUrl.AutoSize = true;
            this.lblSpeedTestUrl.Location = new System.Drawing.Point(344, 48);
            this.lblSpeedTestUrl.Name = "lblSpeedTestUrl";
            this.lblSpeedTestUrl.Size = new System.Drawing.Size(65, 12);
            this.lblSpeedTestUrl.TabIndex = 18;
            this.lblSpeedTestUrl.Text = "测速地址：";
            // 
            // pbLegacy
            // 
            this.pbLegacy.Location = new System.Drawing.Point(13, 3);
            this.pbLegacy.Name = "pbLegacy";
            this.pbLegacy.Size = new System.Drawing.Size(780, 3);
            this.pbLegacy.TabIndex = 3;
            // 
            // tmrCopyReset
            // 
            this.tmrCopyReset.Interval = 2000;
            this.tmrCopyReset.Tick += new System.EventHandler(this.timer2_Tick);
            // 
            // grpGist
            // 
            this.grpGist.Controls.Add(this.txtGistApiMirror);
            this.grpGist.Controls.Add(this.lblApiMirror);
            this.grpGist.Controls.Add(this.txtGithubToken);
            this.grpGist.Controls.Add(this.lblGithubToken);
            this.grpGist.Controls.Add(this.txtGistId);
            this.grpGist.Controls.Add(this.lblGistId);
            this.grpGist.Location = new System.Drawing.Point(13, 612);
            this.grpGist.Name = "grpGist";
            this.grpGist.Size = new System.Drawing.Size(780, 51);
            this.grpGist.TabIndex = 4;
            this.grpGist.TabStop = false;
            this.grpGist.Text = "Gist 上传参数";
            this.grpGist.Visible = false;
            // 
            // txtGistApiMirror
            // 
            this.txtGistApiMirror.Location = new System.Drawing.Point(467, 18);
            this.txtGistApiMirror.Name = "txtGistApiMirror";
            this.txtGistApiMirror.Size = new System.Drawing.Size(306, 21);
            this.txtGistApiMirror.TabIndex = 5;
            // 
            // lblApiMirror
            // 
            this.lblApiMirror.AutoSize = true;
            this.lblApiMirror.Location = new System.Drawing.Point(359, 21);
            this.lblApiMirror.Name = "lblApiMirror";
            this.lblApiMirror.Size = new System.Drawing.Size(113, 12);
            this.lblApiMirror.TabIndex = 4;
            this.lblApiMirror.Text = "API Mirror(可选)：";
            // 
            // txtGithubToken
            // 
            this.txtGithubToken.Location = new System.Drawing.Point(253, 18);
            this.txtGithubToken.Name = "txtGithubToken";
            this.txtGithubToken.PasswordChar = '*';
            this.txtGithubToken.Size = new System.Drawing.Size(100, 21);
            this.txtGithubToken.TabIndex = 3;
            this.txtGithubToken.Enter += new System.EventHandler(this.textBox3_Enter);
            this.txtGithubToken.Leave += new System.EventHandler(this.textBox3_Leave);
            // 
            // lblGithubToken
            // 
            this.lblGithubToken.AutoSize = true;
            this.lblGithubToken.Location = new System.Drawing.Point(168, 21);
            this.lblGithubToken.Name = "lblGithubToken";
            this.lblGithubToken.Size = new System.Drawing.Size(89, 12);
            this.lblGithubToken.TabIndex = 2;
            this.lblGithubToken.Text = "Github Token：";
            // 
            // txtGistId
            // 
            this.txtGistId.Location = new System.Drawing.Point(62, 18);
            this.txtGistId.Name = "txtGistId";
            this.txtGistId.Size = new System.Drawing.Size(100, 21);
            this.txtGistId.TabIndex = 1;
            // 
            // lblGistId
            // 
            this.lblGistId.AutoSize = true;
            this.lblGistId.Location = new System.Drawing.Point(7, 21);
            this.lblGistId.Name = "lblGistId";
            this.lblGistId.Size = new System.Drawing.Size(59, 12);
            this.lblGistId.TabIndex = 0;
            this.lblGistId.Text = "Gist ID：";
            // 
            // toolTipMain
            // 
            this.toolTipMain.AutoPopDelay = 5000;
            this.toolTipMain.InitialDelay = 500;
            this.toolTipMain.ReshowDelay = 500;
            this.toolTipMain.ShowAlways = true;
            // 
            // grpR2
            // 
            this.grpR2.Controls.Add(this.txtWorkerToken);
            this.grpR2.Controls.Add(this.lblWorkerToken);
            this.grpR2.Controls.Add(this.txtWorkerUrl);
            this.grpR2.Controls.Add(this.lblWorkerUrl);
            this.grpR2.Location = new System.Drawing.Point(13, 669);
            this.grpR2.Name = "grpR2";
            this.grpR2.Size = new System.Drawing.Size(780, 51);
            this.grpR2.TabIndex = 6;
            this.grpR2.TabStop = false;
            this.grpR2.Text = "R2 上传参数";
            this.grpR2.Visible = false;
            // 
            // txtWorkerToken
            // 
            this.txtWorkerToken.Location = new System.Drawing.Point(467, 18);
            this.txtWorkerToken.Name = "txtWorkerToken";
            this.txtWorkerToken.PasswordChar = '*';
            this.txtWorkerToken.Size = new System.Drawing.Size(306, 21);
            this.txtWorkerToken.TabIndex = 3;
            this.txtWorkerToken.Text = "1234567890";
            this.txtWorkerToken.Enter += new System.EventHandler(this.textBox3_Enter);
            this.txtWorkerToken.Leave += new System.EventHandler(this.textBox3_Leave);
            // 
            // lblWorkerToken
            // 
            this.lblWorkerToken.AutoSize = true;
            this.lblWorkerToken.Location = new System.Drawing.Point(382, 21);
            this.lblWorkerToken.Name = "lblWorkerToken";
            this.lblWorkerToken.Size = new System.Drawing.Size(89, 12);
            this.lblWorkerToken.TabIndex = 2;
            this.lblWorkerToken.Text = "Worker Token：";
            // 
            // txtWorkerUrl
            // 
            this.txtWorkerUrl.Location = new System.Drawing.Point(88, 18);
            this.txtWorkerUrl.Name = "txtWorkerUrl";
            this.txtWorkerUrl.Size = new System.Drawing.Size(285, 21);
            this.txtWorkerUrl.TabIndex = 1;
            this.txtWorkerUrl.Text = "https://example.worker.dev";
            this.txtWorkerUrl.Leave += new System.EventHandler(this.textBox7_Leave);
            // 
            // lblWorkerUrl
            // 
            this.lblWorkerUrl.AutoSize = true;
            this.lblWorkerUrl.Location = new System.Drawing.Point(7, 21);
            this.lblWorkerUrl.Name = "lblWorkerUrl";
            this.lblWorkerUrl.Size = new System.Drawing.Size(77, 12);
            this.lblWorkerUrl.TabIndex = 0;
            this.lblWorkerUrl.Text = "Worker URL：";
            // 
            // grpWebDav
            // 
            this.grpWebDav.Controls.Add(this.txtWebDavUrl);
            this.grpWebDav.Controls.Add(this.lblWebDavUrl);
            this.grpWebDav.Controls.Add(this.txtWebDavPassword);
            this.grpWebDav.Controls.Add(this.lblWebDavPassword);
            this.grpWebDav.Controls.Add(this.txtWebDavUsername);
            this.grpWebDav.Controls.Add(this.lblWebDavUsername);
            this.grpWebDav.Location = new System.Drawing.Point(13, 726);
            this.grpWebDav.Name = "grpWebDav";
            this.grpWebDav.Size = new System.Drawing.Size(780, 51);
            this.grpWebDav.TabIndex = 6;
            this.grpWebDav.TabStop = false;
            this.grpWebDav.Text = "Webdav 上传参数";
            this.grpWebDav.Visible = false;
            // 
            // txtWebDavUrl
            // 
            this.txtWebDavUrl.Location = new System.Drawing.Point(467, 18);
            this.txtWebDavUrl.Name = "txtWebDavUrl";
            this.txtWebDavUrl.Size = new System.Drawing.Size(306, 21);
            this.txtWebDavUrl.TabIndex = 5;
            this.txtWebDavUrl.Text = "https://example.com/dav/";
            // 
            // lblWebDavUrl
            // 
            this.lblWebDavUrl.AutoSize = true;
            this.lblWebDavUrl.Location = new System.Drawing.Point(382, 21);
            this.lblWebDavUrl.Name = "lblWebDavUrl";
            this.lblWebDavUrl.Size = new System.Drawing.Size(77, 12);
            this.lblWebDavUrl.TabIndex = 4;
            this.lblWebDavUrl.Text = "Webdav URL：";
            // 
            // txtWebDavPassword
            // 
            this.txtWebDavPassword.Location = new System.Drawing.Point(257, 18);
            this.txtWebDavPassword.Name = "txtWebDavPassword";
            this.txtWebDavPassword.PasswordChar = '*';
            this.txtWebDavPassword.Size = new System.Drawing.Size(110, 21);
            this.txtWebDavPassword.TabIndex = 3;
            this.txtWebDavPassword.Text = "admin";
            this.txtWebDavPassword.Enter += new System.EventHandler(this.textBox3_Enter);
            this.txtWebDavPassword.Leave += new System.EventHandler(this.textBox3_Leave);
            // 
            // lblWebDavPassword
            // 
            this.lblWebDavPassword.AutoSize = true;
            this.lblWebDavPassword.Location = new System.Drawing.Point(186, 21);
            this.lblWebDavPassword.Name = "lblWebDavPassword";
            this.lblWebDavPassword.Size = new System.Drawing.Size(65, 12);
            this.lblWebDavPassword.TabIndex = 2;
            this.lblWebDavPassword.Text = "Password：";
            // 
            // txtWebDavUsername
            // 
            this.txtWebDavUsername.Location = new System.Drawing.Point(70, 18);
            this.txtWebDavUsername.Name = "txtWebDavUsername";
            this.txtWebDavUsername.Size = new System.Drawing.Size(110, 21);
            this.txtWebDavUsername.TabIndex = 1;
            this.txtWebDavUsername.Text = "admin";
            // 
            // lblWebDavUsername
            // 
            this.lblWebDavUsername.AutoSize = true;
            this.lblWebDavUsername.Location = new System.Drawing.Point(7, 21);
            this.lblWebDavUsername.Name = "lblWebDavUsername";
            this.lblWebDavUsername.Size = new System.Drawing.Size(65, 12);
            this.lblWebDavUsername.TabIndex = 0;
            this.lblWebDavUsername.Text = "Username：";
            // 
            // tmrDaily
            // 
            this.tmrDaily.Interval = 86400000;
            this.tmrDaily.Tick += new System.EventHandler(this.timer3_Tick);
            // 
            // tmrStatusPoll
            // 
            this.tmrStatusPoll.Interval = 1000;
            this.tmrStatusPoll.Tick += new System.EventHandler(this.timer4_Tick);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            // 高 DPI 缩放由 ApplyDpiScaling() 在窗体显示后按 DeviceDpi 统一处理。
            // 这里关闭 WinForms 隐式 AutoScale：界面用运行时绝对坐标搭建，若再叠加
            // AutoScale 会与 Point 字体的 GDI 放大不同步，导致 4K 屏幕上文字撑破控件重叠。
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoSize = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ClientSize = new System.Drawing.Size(800, 784);
            this.Controls.Add(this.grpWebDav);
            this.Controls.Add(this.grpR2);
            this.Controls.Add(this.grpGist);
            this.Controls.Add(this.grpNodeOptions);
            this.Controls.Add(this.grpLog);
            this.Controls.Add(this.grpBasic);
            this.Controls.Add(this.pbLegacy);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.Text = "SubSieve";
            this.grpBasic.ResumeLayout(false);
            this.grpBasic.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numMinSpeedKb)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTimeoutMs)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numIntervalMinutes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numConcurrency)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numWebUiPort)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSpeedSeconds)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSubStorePort)).EndInit();
            this.grpLog.ResumeLayout(false);
            this.grpLog.PerformLayout();
            this.grpNodeOptions.ResumeLayout(false);
            this.grpNodeOptions.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numKeepCount)).EndInit();
            this.grpGist.ResumeLayout(false);
            this.grpGist.PerformLayout();
            this.grpR2.ResumeLayout(false);
            this.grpR2.PerformLayout();
            this.grpWebDav.ResumeLayout(false);
            this.grpWebDav.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.NotifyIcon trayIcon;
        private System.Windows.Forms.Timer tmrInit;
        private System.Windows.Forms.GroupBox grpBasic;
        private System.Windows.Forms.GroupBox grpLog;
        private System.Windows.Forms.Button btnAdvancedToggle;
        private System.Windows.Forms.Button btnKernelStartStop;
        private System.Windows.Forms.GroupBox grpNodeOptions;
        private System.Windows.Forms.Label lblSubscriptionUrls;
        private System.Windows.Forms.Label lblSaveMethod;
        private System.Windows.Forms.Label lblWebUiPort;
        private System.Windows.Forms.Label lblSpeedSeconds;
        private System.Windows.Forms.Label lblMinSpeedKb;
        private System.Windows.Forms.Label lblTimeoutMs;
        private System.Windows.Forms.Label lblIntervalMinutes;
        private System.Windows.Forms.Label lblConcurrency;
        private System.Windows.Forms.NumericUpDown numWebUiPort;
        private System.Windows.Forms.NumericUpDown numSpeedSeconds;
        private System.Windows.Forms.NumericUpDown numMinSpeedKb;
        private System.Windows.Forms.NumericUpDown numTimeoutMs;
        private System.Windows.Forms.NumericUpDown numIntervalMinutes;
        private System.Windows.Forms.NumericUpDown numConcurrency;
        private System.Windows.Forms.TextBox txtSubscriptionUrls;
        private System.Windows.Forms.ComboBox cboSaveMethod;
        private System.Windows.Forms.ComboBox cboSpeedTestUrl;
        private System.Windows.Forms.Label lblSpeedTestUrl;
        private System.Windows.Forms.ComboBox cboGitHubProxy;
        private System.Windows.Forms.Label lblGitHubProxy;
        private System.Windows.Forms.CheckBox chkIpQuery;
        private System.Windows.Forms.RichTextBox rtbLog;
        private System.Windows.Forms.ProgressBar pbLegacy;
        private System.Windows.Forms.Button btnCopySubscription;
        private System.Windows.Forms.Timer tmrCopyReset;
        private System.Windows.Forms.GroupBox grpGist;
        private System.Windows.Forms.TextBox txtGistApiMirror;
        private System.Windows.Forms.Label lblApiMirror;
        private System.Windows.Forms.TextBox txtGithubToken;
        private System.Windows.Forms.Label lblGithubToken;
        private System.Windows.Forms.TextBox txtGistId;
        private System.Windows.Forms.Label lblGistId;
        private System.Windows.Forms.ToolTip toolTipMain;
        private System.Windows.Forms.GroupBox grpR2;
        private System.Windows.Forms.TextBox txtWorkerToken;
        private System.Windows.Forms.Label lblWorkerToken;
        private System.Windows.Forms.TextBox txtWorkerUrl;
        private System.Windows.Forms.Label lblWorkerUrl;
        private System.Windows.Forms.GroupBox grpWebDav;
        private System.Windows.Forms.TextBox txtWebDavUrl;
        private System.Windows.Forms.Label lblWebDavUrl;
        private System.Windows.Forms.TextBox txtWebDavPassword;
        private System.Windows.Forms.Label lblWebDavPassword;
        private System.Windows.Forms.TextBox txtWebDavUsername;
        private System.Windows.Forms.Label lblWebDavUsername;
        private System.Windows.Forms.Button btnUpdateKernel;
        private System.Windows.Forms.ComboBox cboOutputFormat;
        private System.Windows.Forms.NumericUpDown numSubStorePort;
        private System.Windows.Forms.Label lblSubStorePort;
        private System.Windows.Forms.Label lblClashOverride;
        private System.Windows.Forms.ComboBox cboClashOverride;
        private System.Windows.Forms.CheckBox chkMediaCheck;
        private System.Windows.Forms.Timer tmrDaily;
        private System.Windows.Forms.Button btnCheckUpdates;
        private System.Windows.Forms.NumericUpDown numKeepCount;
        private System.Windows.Forms.CheckBox chkKeepCount;
        private System.Windows.Forms.TextBox txtApiKey;
        private System.Windows.Forms.CheckBox chkEnableApiKey;
        private System.Windows.Forms.Button btnOpenWebUi;
        private System.Windows.Forms.Timer tmrStatusPoll;
        private System.Windows.Forms.Button btnCheckPause;
        private System.Windows.Forms.TextBox txtCron;
        private System.Windows.Forms.LinkLabel lnkMoreYaml;
        private System.Windows.Forms.Button btnEditMoreYaml;
        private System.Windows.Forms.CheckBox chkAutoStart;
    }
}

