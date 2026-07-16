using System;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    partial class Form1
    {
        /// <summary>清理组件</summary>
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            // ============================================
            // 顶部蓝色标题栏
            // ============================================
            this.pnlTitle = new Panel();
            this.lblTitle = new Label();
            this.lblConnection = new Label();

            // ============================================
            // 左侧：串口配置区
            // ============================================
            this.grpConfig = new GroupBox();
            this.lblPort = new Label();
            this.cmbPort = new ComboBox();
            this.lblBaudRate = new Label();
            this.cmbBaudRate = new ComboBox();
            this.lblDataBits = new Label();
            this.cmbDataBits = new ComboBox();
            this.lblParity = new Label();
            this.cmbParity = new ComboBox();
            this.lblStopBits = new Label();
            this.cmbStopBits = new ComboBox();
            this.lblConfigSummary = new Label();
            this.btnOpenClose = new Button();
            this.btnRefresh = new Button();

            // ============================================
            // 右侧上方：发送区
            // ============================================
            this.grpSend = new GroupBox();
            this.txtSend = new TextBox();
            this.btnSendText = new Button();
            this.btnSendHex = new Button();

            // ============================================
            // 右侧下方：接收日志区
            // ============================================
            this.grpLog = new GroupBox();
            this.txtLog = new TextBox();
            this.btnClear = new Button();

            // ============================================
            // 底部状态栏
            // ============================================
            this.pnlStatus = new Panel();
            this.lblStatus = new Label();

            // ---------- pnlTitle ----------
            this.pnlTitle.SuspendLayout();
            this.grpConfig.SuspendLayout();
            this.grpSend.SuspendLayout();
            this.grpLog.SuspendLayout();
            this.pnlStatus.SuspendLayout();
            this.SuspendLayout();

            // pnlTitle
            this.pnlTitle.BackColor = Color.FromArgb(0x00, 0x78, 0xD4);
            this.pnlTitle.Controls.Add(this.lblTitle);
            this.pnlTitle.Controls.Add(this.lblConnection);
            this.pnlTitle.Dock = DockStyle.Top;
            this.pnlTitle.Height = 42;
            this.pnlTitle.Location = new Point(0, 0);
            this.pnlTitle.Padding = new Padding(12, 0, 12, 0);

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Microsoft YaHei UI", 11F, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.White;
            this.lblTitle.Location = new Point(12, 10);
            this.lblTitle.Text = "串口通信学习工具  |  SerialPort = COM口寻址的字节流，跟 TCP Socket 本质一样";

            // lblConnection
            this.lblConnection.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.lblConnection.AutoSize = true;
            this.lblConnection.Font = new Font("Microsoft YaHei UI", 10F);
            this.lblConnection.ForeColor = Color.White;
            this.lblConnection.Location = new Point(720, 10);
            this.lblConnection.Text = "○ 未连接";

            // ---------- grpConfig ----------
            this.grpConfig.Controls.Add(this.lblPort);
            this.grpConfig.Controls.Add(this.cmbPort);
            this.grpConfig.Controls.Add(this.lblBaudRate);
            this.grpConfig.Controls.Add(this.cmbBaudRate);
            this.grpConfig.Controls.Add(this.lblDataBits);
            this.grpConfig.Controls.Add(this.cmbDataBits);
            this.grpConfig.Controls.Add(this.lblParity);
            this.grpConfig.Controls.Add(this.cmbParity);
            this.grpConfig.Controls.Add(this.lblStopBits);
            this.grpConfig.Controls.Add(this.cmbStopBits);
            this.grpConfig.Controls.Add(this.lblConfigSummary);
            this.grpConfig.Controls.Add(this.btnOpenClose);
            this.grpConfig.Controls.Add(this.btnRefresh);
            this.grpConfig.Font = new Font("Microsoft YaHei UI", 10F, FontStyle.Bold);
            this.grpConfig.Location = new Point(12, 52);
            this.grpConfig.Size = new Size(265, 350);
            this.grpConfig.Text = "串口配置";

            // lblPort
            this.lblPort.AutoSize = true;
            this.lblPort.Font = new Font("Microsoft YaHei UI", 9F);
            this.lblPort.Location = new Point(10, 28);
            this.lblPort.Text = "COM口：";

            // cmbPort
            this.cmbPort.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbPort.Font = new Font("Microsoft YaHei UI", 9F);
            this.cmbPort.Location = new Point(80, 25);
            this.cmbPort.Size = new Size(170, 24);

            // lblBaudRate
            this.lblBaudRate.AutoSize = true;
            this.lblBaudRate.Font = new Font("Microsoft YaHei UI", 9F);
            this.lblBaudRate.Location = new Point(10, 60);
            this.lblBaudRate.Text = "波特率：";

            // cmbBaudRate
            this.cmbBaudRate.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbBaudRate.Font = new Font("Microsoft YaHei UI", 9F);
            this.cmbBaudRate.Location = new Point(80, 57);
            this.cmbBaudRate.Size = new Size(170, 24);

            // lblDataBits
            this.lblDataBits.AutoSize = true;
            this.lblDataBits.Font = new Font("Microsoft YaHei UI", 9F);
            this.lblDataBits.Location = new Point(10, 92);
            this.lblDataBits.Text = "数据位：";

            // cmbDataBits
            this.cmbDataBits.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbDataBits.Font = new Font("Microsoft YaHei UI", 9F);
            this.cmbDataBits.Location = new Point(80, 89);
            this.cmbDataBits.Size = new Size(170, 24);

            // lblParity
            this.lblParity.AutoSize = true;
            this.lblParity.Font = new Font("Microsoft YaHei UI", 9F);
            this.lblParity.Location = new Point(10, 124);
            this.lblParity.Text = "校验位：";

            // cmbParity
            this.cmbParity.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbParity.Font = new Font("Microsoft YaHei UI", 9F);
            this.cmbParity.Location = new Point(80, 121);
            this.cmbParity.Size = new Size(170, 24);

            // lblStopBits
            this.lblStopBits.AutoSize = true;
            this.lblStopBits.Font = new Font("Microsoft YaHei UI", 9F);
            this.lblStopBits.Location = new Point(10, 156);
            this.lblStopBits.Text = "停止位：";

            // cmbStopBits
            this.cmbStopBits.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbStopBits.Font = new Font("Microsoft YaHei UI", 9F);
            this.cmbStopBits.Location = new Point(80, 153);
            this.cmbStopBits.Size = new Size(170, 24);

            // lblConfigSummary
            this.lblConfigSummary.AutoSize = true;
            this.lblConfigSummary.Font = new Font("Microsoft YaHei UI", 8.5F);
            this.lblConfigSummary.ForeColor = Color.Gray;
            this.lblConfigSummary.Location = new Point(10, 190);
            this.lblConfigSummary.Text = "9600-8-None-One";

            // btnOpenClose
            this.btnOpenClose.BackColor = Color.FromArgb(0x38, 0x8E, 0x3C);
            this.btnOpenClose.FlatStyle = FlatStyle.Flat;
            this.btnOpenClose.FlatAppearance.BorderSize = 0;
            this.btnOpenClose.Font = new Font("Microsoft YaHei UI", 11F, FontStyle.Bold);
            this.btnOpenClose.ForeColor = Color.White;
            this.btnOpenClose.Location = new Point(10, 220);
            this.btnOpenClose.Size = new Size(240, 36);
            this.btnOpenClose.Text = "打开串口";
            this.btnOpenClose.UseVisualStyleBackColor = false;
            this.btnOpenClose.Click += new EventHandler(this.btnOpenClose_Click);

            // btnRefresh
            this.btnRefresh.Font = new Font("Microsoft YaHei UI", 9F);
            this.btnRefresh.Location = new Point(10, 268);
            this.btnRefresh.Size = new Size(240, 28);
            this.btnRefresh.Text = "刷新端口";
            this.btnRefresh.Click += new EventHandler(this.btnRefresh_Click);

            // ---------- grpSend ----------
            this.grpSend.Controls.Add(this.txtSend);
            this.grpSend.Controls.Add(this.btnSendText);
            this.grpSend.Controls.Add(this.btnSendHex);
            this.grpSend.Font = new Font("Microsoft YaHei UI", 10F, FontStyle.Bold);
            this.grpSend.Location = new Point(290, 52);
            this.grpSend.Size = new Size(615, 140);
            this.grpSend.Text = "发送数据";

            // txtSend
            this.txtSend.Font = new Font("Consolas", 10F);
            this.txtSend.Location = new Point(10, 24);
            this.txtSend.Multiline = true;
            this.txtSend.ScrollBars = ScrollBars.Vertical;
            this.txtSend.Size = new Size(595, 50);
            this.txtSend.Text = "01 03 00 00 00 01 84 0A";

            // btnSendText
            this.btnSendText.Font = new Font("Microsoft YaHei UI", 9F);
            this.btnSendText.Location = new Point(385, 84);
            this.btnSendText.Size = new Size(100, 28);
            this.btnSendText.Text = "发送文本(ASCII)";
            this.btnSendText.Click += new EventHandler(this.btnSendText_Click);

            // btnSendHex
            this.btnSendHex.Font = new Font("Microsoft YaHei UI", 9F);
            this.btnSendHex.Location = new Point(495, 84);
            this.btnSendHex.Size = new Size(110, 28);
            this.btnSendHex.Text = "发送十六进制";
            this.btnSendHex.Click += new EventHandler(this.btnSendHex_Click);

            // ---------- grpLog ----------
            this.grpLog.Controls.Add(this.txtLog);
            this.grpLog.Controls.Add(this.btnClear);
            this.grpLog.Font = new Font("Microsoft YaHei UI", 10F, FontStyle.Bold);
            this.grpLog.Location = new Point(290, 202);
            this.grpLog.Size = new Size(615, 348);
            this.grpLog.Text = "接收日志";

            // txtLog
            this.txtLog.BackColor = Color.FromArgb(0x1E, 0x1E, 0x1E);
            this.txtLog.Font = new Font("Consolas", 9.5F);
            this.txtLog.ForeColor = Color.FromArgb(0xDC, 0xDC, 0xDC);
            this.txtLog.Location = new Point(10, 24);
            this.txtLog.Multiline = true;
            this.txtLog.ReadOnly = true;
            this.txtLog.ScrollBars = ScrollBars.Both;
            this.txtLog.Size = new Size(595, 280);
            this.txtLog.WordWrap = false;

            // btnClear
            this.btnClear.Font = new Font("Microsoft YaHei UI", 9F);
            this.btnClear.Location = new Point(510, 312);
            this.btnClear.Size = new Size(90, 26);
            this.btnClear.Text = "清空日志";
            this.btnClear.Click += new EventHandler(this.btnClear_Click);

            // ---------- pnlStatus ----------
            this.pnlStatus.BackColor = Color.FromArgb(0xF0, 0xF0, 0xF0);
            this.pnlStatus.Controls.Add(this.lblStatus);
            this.pnlStatus.Dock = DockStyle.Bottom;
            this.pnlStatus.Height = 28;
            this.pnlStatus.Padding = new Padding(12, 0, 12, 0);

            // lblStatus
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new Font("Microsoft YaHei UI", 9F);
            this.lblStatus.ForeColor = Color.FromArgb(0x55, 0x55, 0x55);
            this.lblStatus.Location = new Point(12, 5);
            this.lblStatus.Text = "就绪 — 请选择 COM 口";

            // ---------- Form1 ----------
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(920, 620);
            this.Controls.Add(this.pnlStatus);
            this.Controls.Add(this.grpLog);
            this.Controls.Add(this.grpSend);
            this.Controls.Add(this.grpConfig);
            this.Controls.Add(this.pnlTitle);
            this.MinimumSize = new Size(720, 480);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "串口通信学习工具";

            this.pnlTitle.ResumeLayout(false);
            this.pnlTitle.PerformLayout();
            this.grpConfig.ResumeLayout(false);
            this.grpConfig.PerformLayout();
            this.grpSend.ResumeLayout(false);
            this.grpSend.PerformLayout();
            this.grpLog.ResumeLayout(false);
            this.grpLog.PerformLayout();
            this.pnlStatus.ResumeLayout(false);
            this.pnlStatus.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        // ============ 控件声明 ============
        private Panel pnlTitle;
        private Label lblTitle;
        private Label lblConnection;

        private GroupBox grpConfig;
        private Label lblPort;
        private ComboBox cmbPort;
        private Label lblBaudRate;
        private ComboBox cmbBaudRate;
        private Label lblDataBits;
        private ComboBox cmbDataBits;
        private Label lblParity;
        private ComboBox cmbParity;
        private Label lblStopBits;
        private ComboBox cmbStopBits;
        private Label lblConfigSummary;
        private Button btnOpenClose;
        private Button btnRefresh;

        private GroupBox grpSend;
        private TextBox txtSend;
        private Button btnSendText;
        private Button btnSendHex;

        private GroupBox grpLog;
        private TextBox txtLog;
        private Button btnClear;

        private Panel pnlStatus;
        private Label lblStatus;
    }
}
