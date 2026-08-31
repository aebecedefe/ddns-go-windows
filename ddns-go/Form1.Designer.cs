namespace ddns_go
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            backgroundWorker2 = new System.ComponentModel.BackgroundWorker();
            LogOutput_GroupBox = new GroupBox();
            LogOutput_Label = new Label();
            LogOutput_RichTextBox = new RichTextBox();
            Control_groupBox = new GroupBox();
            Stop_button = new Button();
            notifyicon_checkBox = new CheckBox();
            BootStart_checkBox = new CheckBox();
            InfoOutput_label = new Label();
            ProcessConfig_button1 = new Button();
            Web_button = new Button();
            KillProcess_button = new Button();
            StartProcess_button = new Button();
            notifyIcon = new NotifyIcon(components);
            contextMenuStrip = new ContextMenuStrip(components);
            启动服务ToolStripMenuItem = new ToolStripMenuItem();
            关闭服务ToolStripMenuItem = new ToolStripMenuItem();
            打开Web页面ToolStripMenuItem = new ToolStripMenuItem();
            打开配置文件ToolStripMenuItem = new ToolStripMenuItem();
            退出ToolStripMenuItem = new ToolStripMenuItem();
            LogOutput_GroupBox.SuspendLayout();
            Control_groupBox.SuspendLayout();
            contextMenuStrip.SuspendLayout();
            SuspendLayout();
            // 
            // LogOutput_GroupBox
            // 
            LogOutput_GroupBox.Controls.Add(LogOutput_Label);
            LogOutput_GroupBox.Controls.Add(LogOutput_RichTextBox);
            LogOutput_GroupBox.Location = new Point(41, 27);
            LogOutput_GroupBox.Name = "LogOutput_GroupBox";
            LogOutput_GroupBox.Size = new Size(779, 624);
            LogOutput_GroupBox.TabIndex = 0;
            LogOutput_GroupBox.TabStop = false;
            // 
            // LogOutput_Label
            // 
            LogOutput_Label.AutoSize = true;
            LogOutput_Label.Location = new Point(22, 25);
            LogOutput_Label.Name = "LogOutput_Label";
            LogOutput_Label.Size = new Size(69, 20);
            LogOutput_Label.TabIndex = 1;
            LogOutput_Label.Text = "日志输出";
            // 
            // LogOutput_RichTextBox
            // 
            LogOutput_RichTextBox.BackColor = Color.White;
            LogOutput_RichTextBox.Location = new Point(17, 59);
            LogOutput_RichTextBox.Name = "LogOutput_RichTextBox";
            LogOutput_RichTextBox.Size = new Size(741, 541);
            LogOutput_RichTextBox.TabIndex = 0;
            LogOutput_RichTextBox.Text = "";
            // 
            // Control_groupBox
            // 
            Control_groupBox.Controls.Add(Stop_button);
            Control_groupBox.Controls.Add(notifyicon_checkBox);
            Control_groupBox.Controls.Add(BootStart_checkBox);
            Control_groupBox.Controls.Add(InfoOutput_label);
            Control_groupBox.Controls.Add(ProcessConfig_button1);
            Control_groupBox.Controls.Add(Web_button);
            Control_groupBox.Controls.Add(KillProcess_button);
            Control_groupBox.Controls.Add(StartProcess_button);
            Control_groupBox.Location = new Point(845, 27);
            Control_groupBox.Name = "Control_groupBox";
            Control_groupBox.Size = new Size(201, 624);
            Control_groupBox.TabIndex = 0;
            Control_groupBox.TabStop = false;
            // 
            // Stop_button
            // 
            Stop_button.Location = new Point(41, 397);
            Stop_button.Name = "Stop_button";
            Stop_button.Size = new Size(120, 40);
            Stop_button.TabIndex = 4;
            Stop_button.Text = "退出软件";
            Stop_button.UseVisualStyleBackColor = true;
            Stop_button.Click += Stop_button_Click;
            // 
            // notifyicon_checkBox
            // 
            notifyicon_checkBox.AutoSize = true;
            notifyicon_checkBox.Location = new Point(52, 576);
            notifyicon_checkBox.Name = "notifyicon_checkBox";
            notifyicon_checkBox.Size = new Size(91, 24);
            notifyicon_checkBox.TabIndex = 3;
            notifyicon_checkBox.Text = "托盘启动";
            notifyicon_checkBox.UseVisualStyleBackColor = true;
            notifyicon_checkBox.CheckedChanged += notifyicon_checkBox_CheckedChanged;
            // 
            // BootStart_checkBox
            // 
            BootStart_checkBox.AutoSize = true;
            BootStart_checkBox.Location = new Point(52, 494);
            BootStart_checkBox.Name = "BootStart_checkBox";
            BootStart_checkBox.Size = new Size(91, 24);
            BootStart_checkBox.TabIndex = 2;
            BootStart_checkBox.Text = "开机自启";
            BootStart_checkBox.UseVisualStyleBackColor = true;
            BootStart_checkBox.CheckedChanged += BootStart_checkBox_CheckedChanged;
            // 
            // InfoOutput_label
            // 
            InfoOutput_label.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            InfoOutput_label.AutoSize = true;
            InfoOutput_label.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 134);
            InfoOutput_label.Location = new Point(41, 57);
            InfoOutput_label.Name = "InfoOutput_label";
            InfoOutput_label.Size = new Size(0, 27);
            InfoOutput_label.TabIndex = 1;
            // 
            // ProcessConfig_button1
            // 
            ProcessConfig_button1.Location = new Point(41, 321);
            ProcessConfig_button1.Name = "ProcessConfig_button1";
            ProcessConfig_button1.Size = new Size(120, 40);
            ProcessConfig_button1.TabIndex = 0;
            ProcessConfig_button1.Text = "配置目录";
            ProcessConfig_button1.UseVisualStyleBackColor = true;
            ProcessConfig_button1.Click += ProcessConfig_button1_Click;
            // 
            // Web_button
            // 
            Web_button.Location = new Point(41, 252);
            Web_button.Name = "Web_button";
            Web_button.Size = new Size(120, 40);
            Web_button.TabIndex = 0;
            Web_button.Text = "Web界面";
            Web_button.UseVisualStyleBackColor = true;
            Web_button.Click += StartWeb_button_Click;
            // 
            // KillProcess_button
            // 
            KillProcess_button.ImageAlign = ContentAlignment.BottomCenter;
            KillProcess_button.Location = new Point(41, 181);
            KillProcess_button.Name = "KillProcess_button";
            KillProcess_button.Size = new Size(120, 40);
            KillProcess_button.TabIndex = 0;
            KillProcess_button.Text = "结束服务";
            KillProcess_button.UseVisualStyleBackColor = true;
            KillProcess_button.Click += StopProcess_button_Click;
            // 
            // StartProcess_button
            // 
            StartProcess_button.Location = new Point(41, 109);
            StartProcess_button.Name = "StartProcess_button";
            StartProcess_button.Size = new Size(120, 40);
            StartProcess_button.TabIndex = 0;
            StartProcess_button.Text = "启动服务";
            StartProcess_button.UseVisualStyleBackColor = true;
            StartProcess_button.Click += StartProcess_button_Click;
            // 
            // notifyIcon
            // 
            notifyIcon.ContextMenuStrip = contextMenuStrip;
            notifyIcon.Text = "Ddns-Go-Windows";
            notifyIcon.Visible = true;
            notifyIcon.MouseDoubleClick += notifyIcon_MouseDoubleClick;
            // 
            // contextMenuStrip
            // 
            contextMenuStrip.ImageScalingSize = new Size(20, 20);
            contextMenuStrip.Items.AddRange(new ToolStripItem[] { 启动服务ToolStripMenuItem, 关闭服务ToolStripMenuItem, 打开Web页面ToolStripMenuItem, 打开配置文件ToolStripMenuItem, 退出ToolStripMenuItem });
            contextMenuStrip.Name = "contextMenuStrip";
            contextMenuStrip.Size = new Size(173, 124);
            // 
            // 启动服务ToolStripMenuItem
            // 
            启动服务ToolStripMenuItem.Name = "启动服务ToolStripMenuItem";
            启动服务ToolStripMenuItem.Size = new Size(172, 24);
            启动服务ToolStripMenuItem.Text = "启动服务";
            启动服务ToolStripMenuItem.Click += 启动服务ToolStripMenuItem_Click;
            // 
            // 关闭服务ToolStripMenuItem
            // 
            关闭服务ToolStripMenuItem.Name = "关闭服务ToolStripMenuItem";
            关闭服务ToolStripMenuItem.Size = new Size(172, 24);
            关闭服务ToolStripMenuItem.Text = "关闭服务";
            关闭服务ToolStripMenuItem.Click += 关闭服务ToolStripMenuItem_Click;
            // 
            // 打开Web页面ToolStripMenuItem
            // 
            打开Web页面ToolStripMenuItem.Name = "打开Web页面ToolStripMenuItem";
            打开Web页面ToolStripMenuItem.Size = new Size(172, 24);
            打开Web页面ToolStripMenuItem.Text = "打开Web页面";
            打开Web页面ToolStripMenuItem.Click += 打开Web页面ToolStripMenuItem_Click;
            // 
            // 打开配置文件ToolStripMenuItem
            // 
            打开配置文件ToolStripMenuItem.Name = "打开配置文件ToolStripMenuItem";
            打开配置文件ToolStripMenuItem.Size = new Size(172, 24);
            打开配置文件ToolStripMenuItem.Text = "打开配置文件";
            // 
            // 退出ToolStripMenuItem
            // 
            退出ToolStripMenuItem.Name = "退出ToolStripMenuItem";
            退出ToolStripMenuItem.Size = new Size(172, 24);
            退出ToolStripMenuItem.Text = "退出";
            退出ToolStripMenuItem.Click += 退出ToolStripMenuItem_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1068, 703);
            Controls.Add(Control_groupBox);
            Controls.Add(LogOutput_GroupBox);
            MaximizeBox = false;
            Name = "Form1";
            Text = "Ddns-Go-Windows";
            FormClosing += Form1_FormClosing;
            Load += Form1_Load;
            LogOutput_GroupBox.ResumeLayout(false);
            LogOutput_GroupBox.PerformLayout();
            Control_groupBox.ResumeLayout(false);
            Control_groupBox.PerformLayout();
            contextMenuStrip.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.ComponentModel.BackgroundWorker backgroundWorker2;
        private GroupBox LogOutput_GroupBox;
        private Label LogOutput_Label;
        private RichTextBox LogOutput_RichTextBox;
        private GroupBox Control_groupBox;
        private Label InfoOutput_label;
        private Button StartProcess_button;
        private Button KillProcess_button;
        private CheckBox BootStart_checkBox;
        private Button ProcessConfig_button1;
        private Button Web_button;
        private NotifyIcon notifyIcon;
        private ContextMenuStrip contextMenuStrip;
        private ToolStripMenuItem 退出ToolStripMenuItem;
        private ToolStripMenuItem 启动服务ToolStripMenuItem;
        private ToolStripMenuItem 关闭服务ToolStripMenuItem;
        private ToolStripMenuItem 打开Web页面ToolStripMenuItem;
        private ToolStripMenuItem 打开配置文件ToolStripMenuItem;
        private CheckBox notifyicon_checkBox;
        private Button Stop_button;
    }
}
