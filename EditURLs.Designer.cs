using System.Windows.Forms;

namespace subs_check.win.gui
{
    partial class EditURLs
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.button1 = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPageLocal = new System.Windows.Forms.TabPage();
            this.tabPageRemote = new System.Windows.Forms.TabPage();
            this.listBoxRemote = new System.Windows.Forms.ListBox();
            this.textBoxNewRemote = new System.Windows.Forms.TextBox();
            this.btnAddRemote = new System.Windows.Forms.Button();
            this.btnRemoveRemote = new System.Windows.Forms.Button();
            this.btnUpRemote = new System.Windows.Forms.Button();
            this.btnDownRemote = new System.Windows.Forms.Button();
            this.btnAddOfficial = new System.Windows.Forms.Button();
            this.btnPreviewRemote = new System.Windows.Forms.Button();
            this.labelRemoteHint = new System.Windows.Forms.Label();
            this.tabControl1.SuspendLayout();
            this.tabPageLocal.SuspendLayout();
            this.tabPageRemote.SuspendLayout();
            this.SuspendLayout();
            //
            // tabControl1
            //
            this.tabControl1.Controls.Add(this.tabPageLocal);
            this.tabControl1.Controls.Add(this.tabPageRemote);
            this.tabControl1.Location = new System.Drawing.Point(12, 12);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(776, 397);
            this.tabControl1.TabIndex = 10;
            //
            // tabPageLocal
            //
            this.tabPageLocal.Controls.Add(this.textBox1);
            this.tabPageLocal.Location = new System.Drawing.Point(4, 22);
            this.tabPageLocal.Name = "tabPageLocal";
            this.tabPageLocal.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageLocal.Size = new System.Drawing.Size(768, 371);
            this.tabPageLocal.TabIndex = 0;
            this.tabPageLocal.Text = "订阅链接 (本地)";
            this.tabPageLocal.UseVisualStyleBackColor = true;
            //
            // textBox1
            //
            this.textBox1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            this.textBox1.Location = new System.Drawing.Point(6, 6);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBox1.Size = new System.Drawing.Size(756, 359);
            this.textBox1.TabIndex = 1;
            //
            // tabPageRemote
            //
            this.tabPageRemote.Controls.Add(this.labelRemoteHint);
            this.tabPageRemote.Controls.Add(this.btnPreviewRemote);
            this.tabPageRemote.Controls.Add(this.btnAddOfficial);
            this.tabPageRemote.Controls.Add(this.btnDownRemote);
            this.tabPageRemote.Controls.Add(this.btnUpRemote);
            this.tabPageRemote.Controls.Add(this.btnRemoveRemote);
            this.tabPageRemote.Controls.Add(this.btnAddRemote);
            this.tabPageRemote.Controls.Add(this.textBoxNewRemote);
            this.tabPageRemote.Controls.Add(this.listBoxRemote);
            this.tabPageRemote.Location = new System.Drawing.Point(4, 22);
            this.tabPageRemote.Name = "tabPageRemote";
            this.tabPageRemote.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageRemote.Size = new System.Drawing.Size(768, 371);
            this.tabPageRemote.TabIndex = 1;
            this.tabPageRemote.Text = "远程清单 (自动更新)";
            this.tabPageRemote.UseVisualStyleBackColor = true;
            //
            // labelRemoteHint
            //
            this.labelRemoteHint.Location = new System.Drawing.Point(6, 340);
            this.labelRemoteHint.Name = "labelRemoteHint";
            this.labelRemoteHint.Size = new System.Drawing.Size(756, 28);
            this.labelRemoteHint.TabIndex = 9;
            this.labelRemoteHint.Text = "远程清单由内核每轮自动拉取并合并去重；支持 {Ymd}/{Y-m-d} 等占位符与 ±N 天偏移。双击条目可预览替换结果。";
            //
            // listBoxRemote
            //
            this.listBoxRemote.FormattingEnabled = true;
            this.listBoxRemote.Location = new System.Drawing.Point(6, 6);
            this.listBoxRemote.Name = "listBoxRemote";
            this.listBoxRemote.Size = new System.Drawing.Size(756, 240);
            this.listBoxRemote.TabIndex = 2;
            this.listBoxRemote.DoubleClick += new System.EventHandler(this.btnPreviewRemote_Click);
            //
            // textBoxNewRemote
            //
            this.textBoxNewRemote.Location = new System.Drawing.Point(6, 252);
            this.textBoxNewRemote.Name = "textBoxNewRemote";
            this.textBoxNewRemote.Size = new System.Drawing.Size(560, 20);
            this.textBoxNewRemote.TabIndex = 3;
            //
            // btnAddRemote
            //
            this.btnAddRemote.Location = new System.Drawing.Point(572, 250);
            this.btnAddRemote.Name = "btnAddRemote";
            this.btnAddRemote.Size = new System.Drawing.Size(60, 23);
            this.btnAddRemote.TabIndex = 4;
            this.btnAddRemote.Text = "添加";
            this.btnAddRemote.UseVisualStyleBackColor = true;
            this.btnAddRemote.Click += new System.EventHandler(this.btnAddRemote_Click);
            //
            // btnRemoveRemote
            //
            this.btnRemoveRemote.Location = new System.Drawing.Point(638, 250);
            this.btnRemoveRemote.Name = "btnRemoveRemote";
            this.btnRemoveRemote.Size = new System.Drawing.Size(60, 23);
            this.btnRemoveRemote.TabIndex = 5;
            this.btnRemoveRemote.Text = "删除";
            this.btnRemoveRemote.UseVisualStyleBackColor = true;
            this.btnRemoveRemote.Click += new System.EventHandler(this.btnRemoveRemote_Click);
            //
            // btnUpRemote
            //
            this.btnUpRemote.Location = new System.Drawing.Point(704, 250);
            this.btnUpRemote.Name = "btnUpRemote";
            this.btnUpRemote.Size = new System.Drawing.Size(28, 23);
            this.btnUpRemote.TabIndex = 6;
            this.btnUpRemote.Text = "↑";
            this.btnUpRemote.UseVisualStyleBackColor = true;
            this.btnUpRemote.Click += new System.EventHandler(this.btnUpRemote_Click);
            //
            // btnDownRemote
            //
            this.btnDownRemote.Location = new System.Drawing.Point(734, 250);
            this.btnDownRemote.Name = "btnDownRemote";
            this.btnDownRemote.Size = new System.Drawing.Size(28, 23);
            this.btnDownRemote.TabIndex = 7;
            this.btnDownRemote.Text = "↓";
            this.btnDownRemote.UseVisualStyleBackColor = true;
            this.btnDownRemote.Click += new System.EventHandler(this.btnDownRemote_Click);
            //
            // btnAddOfficial
            //
            this.btnAddOfficial.Location = new System.Drawing.Point(6, 282);
            this.btnAddOfficial.Name = "btnAddOfficial";
            this.btnAddOfficial.Size = new System.Drawing.Size(180, 25);
            this.btnAddOfficial.TabIndex = 8;
            this.btnAddOfficial.Text = "+ 启用官方源 (小而美)";
            this.btnAddOfficial.UseVisualStyleBackColor = true;
            this.btnAddOfficial.Click += new System.EventHandler(this.btnAddOfficial_Click);
            //
            // btnPreviewRemote
            //
            this.btnPreviewRemote.Location = new System.Drawing.Point(192, 282);
            this.btnPreviewRemote.Name = "btnPreviewRemote";
            this.btnPreviewRemote.Size = new System.Drawing.Size(120, 25);
            this.btnPreviewRemote.TabIndex = 8;
            this.btnPreviewRemote.Text = "预览占位符替换";
            this.btnPreviewRemote.UseVisualStyleBackColor = true;
            this.btnPreviewRemote.Click += new System.EventHandler(this.btnPreviewRemote_Click);
            //
            // button1
            //
            this.button1.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            this.button1.Location = new System.Drawing.Point(12, 415);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 0;
            this.button1.Text = "保存";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            //
            // button2
            //
            this.button2.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            this.button2.Location = new System.Drawing.Point(93, 415);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(85, 23);
            this.button2.TabIndex = 0;
            this.button2.Text = "在线获取";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            //
            // button3
            //
            this.button3.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            this.button3.Location = new System.Drawing.Point(184, 415);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(75, 23);
            this.button3.TabIndex = 0;
            this.button3.Text = "去重";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            //
            // button4
            //
            this.button4.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.button4.Location = new System.Drawing.Point(713, 415);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(75, 23);
            this.button4.TabIndex = 4;
            this.button4.Text = "返回";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            //
            // timer1
            //
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            //
            // comboBox1
            //
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(265, 418);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(120, 20);
            this.comboBox1.TabIndex = 22;
            this.comboBox1.Visible = false;
            //
            // EditURLs
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.tabControl1);
            this.MinimizeBox = false;
            this.Name = "EditURLs";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "编辑订阅源";
            this.tabControl1.ResumeLayout(false);
            this.tabPageLocal.ResumeLayout(false);
            this.tabPageLocal.PerformLayout();
            this.tabPageRemote.ResumeLayout(false);
            this.tabPageRemote.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPageLocal;
        private System.Windows.Forms.TabPage tabPageRemote;
        private System.Windows.Forms.ListBox listBoxRemote;
        private System.Windows.Forms.TextBox textBoxNewRemote;
        private System.Windows.Forms.Button btnAddRemote;
        private System.Windows.Forms.Button btnRemoveRemote;
        private System.Windows.Forms.Button btnUpRemote;
        private System.Windows.Forms.Button btnDownRemote;
        private System.Windows.Forms.Button btnAddOfficial;
        private System.Windows.Forms.Button btnPreviewRemote;
        private System.Windows.Forms.Label labelRemoteHint;
    }
}
