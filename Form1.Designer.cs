namespace TalkTO;

partial class Form1
{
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
        components = new System.ComponentModel.Container();
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
        txtRemoteIp = new TextBox();
        lblIp = new Label();
        lblPort = new Label();
        nudPort = new NumericUpDown();
        btnConnect = new Button();
        lblStatus = new Label();
        rtbLog = new RichTextBox();
        btnListen = new Button();
        tmrKeepAlive = new System.Windows.Forms.Timer(components);
        label1 = new Label();
        linkLabel1 = new LinkLabel();
        ((System.ComponentModel.ISupportInitialize)nudPort).BeginInit();
        SuspendLayout();
        // 
        // txtRemoteIp
        // 
        txtRemoteIp.BackColor = Color.FromArgb(45, 45, 48);
        txtRemoteIp.BorderStyle = BorderStyle.FixedSingle;
        txtRemoteIp.ForeColor = Color.White;
        txtRemoteIp.Location = new Point(210, 15);
        txtRemoteIp.Name = "txtRemoteIp";
        txtRemoteIp.Size = new Size(200, 31);
        txtRemoteIp.TabIndex = 0;
        txtRemoteIp.Text = "127.0.0.1";
        // 
        // lblIp
        // 
        lblIp.AutoSize = true;
        lblIp.ForeColor = Color.White;
        lblIp.Location = new Point(15, 18);
        lblIp.Name = "lblIp";
        lblIp.Size = new Size(182, 25);
        lblIp.TabIndex = 1;
        lblIp.Text = "Remote Computer IP:";
        // 
        // lblPort
        // 
        lblPort.AutoSize = true;
        lblPort.ForeColor = Color.White;
        lblPort.Location = new Point(419, 18);
        lblPort.Name = "lblPort";
        lblPort.Size = new Size(48, 25);
        lblPort.TabIndex = 2;
        lblPort.Text = "Port:";
        // 
        // nudPort
        // 
        nudPort.BackColor = Color.FromArgb(45, 45, 48);
        nudPort.ForeColor = Color.White;
        nudPort.Location = new Point(471, 16);
        nudPort.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
        nudPort.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        nudPort.Name = "nudPort";
        nudPort.Size = new Size(80, 31);
        nudPort.TabIndex = 3;
        nudPort.Value = new decimal(new int[] { 5000, 0, 0, 0 });
        // 
        // btnConnect
        // 
        btnConnect.BackColor = Color.FromArgb(63, 63, 70);
        btnConnect.FlatAppearance.BorderSize = 0;
        btnConnect.FlatStyle = FlatStyle.Flat;
        btnConnect.ForeColor = Color.White;
        btnConnect.Location = new Point(565, 16);
        btnConnect.Name = "btnConnect";
        btnConnect.Size = new Size(100, 30);
        btnConnect.TabIndex = 4;
        btnConnect.Text = "Connect";
        btnConnect.UseVisualStyleBackColor = false;
        btnConnect.Click += btnConnect_Click;
        // 
        // lblStatus
        // 
        lblStatus.AutoSize = true;
        lblStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblStatus.ForeColor = Color.FromArgb(255, 128, 128);
        lblStatus.Location = new Point(15, 55);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(190, 25);
        lblStatus.TabIndex = 5;
        lblStatus.Text = "Status: Disconnected";
        // 
        // rtbLog
        // 
        rtbLog.BackColor = Color.FromArgb(30, 30, 30);
        rtbLog.BorderStyle = BorderStyle.None;
        rtbLog.Font = new Font("Consolas", 10F);
        rtbLog.ForeColor = Color.Gainsboro;
        rtbLog.Location = new Point(15, 85);
        rtbLog.Name = "rtbLog";
        rtbLog.ReadOnly = true;
        rtbLog.Size = new Size(820, 450);
        rtbLog.TabIndex = 6;
        rtbLog.Text = "";
        // 
        // btnListen
        // 
        btnListen.BackColor = Color.FromArgb(63, 63, 70);
        btnListen.FlatAppearance.BorderSize = 0;
        btnListen.FlatStyle = FlatStyle.Flat;
        btnListen.ForeColor = Color.White;
        btnListen.Location = new Point(685, 16);
        btnListen.Name = "btnListen";
        btnListen.Size = new Size(150, 30);
        btnListen.TabIndex = 7;
        btnListen.Text = "Start Listening";
        btnListen.UseVisualStyleBackColor = false;
        btnListen.Click += btnListen_Click;
        // 
        // tmrKeepAlive
        // 
        tmrKeepAlive.Interval = 2000;
        tmrKeepAlive.Tick += tmrKeepAlive_Tick;
        // 
        // label1
        // 
        label1.AutoSize = true;
        label1.ForeColor = SystemColors.ButtonFace;
        label1.Location = new Point(15, 544);
        label1.Name = "label1";
        label1.Size = new Size(258, 25);
        label1.TabIndex = 8;
        label1.Text = "© MedLife SA | Laboratory 404";
        // 
        // linkLabel1
        // 
        linkLabel1.ActiveLinkColor = Color.LightGray;
        linkLabel1.AutoSize = true;
        linkLabel1.ForeColor = SystemColors.ControlText;
        linkLabel1.LinkColor = Color.FromArgb(224, 224, 224);
        linkLabel1.Location = new Point(770, 544);
        linkLabel1.Name = "linkLabel1";
        linkLabel1.Size = new Size(68, 25);
        linkLabel1.TabIndex = 9;
        linkLabel1.TabStop = true;
        linkLabel1.Text = "GitHub";
        linkLabel1.VisitedLinkColor = Color.FromArgb(224, 224, 224);
        linkLabel1.LinkClicked += linkLabel1_LinkClicked;
        // 
        // Form1
        // 
        BackColor = Color.FromArgb(28, 28, 28);
        ClientSize = new Size(847, 578);
        Controls.Add(linkLabel1);
        Controls.Add(label1);
        Controls.Add(btnListen);
        Controls.Add(rtbLog);
        Controls.Add(lblStatus);
        Controls.Add(btnConnect);
        Controls.Add(nudPort);
        Controls.Add(lblPort);
        Controls.Add(lblIp);
        Controls.Add(txtRemoteIp);
        Icon = (Icon)resources.GetObject("$this.Icon");
        MaximizeBox = false;
        Name = "Form1";
        Text = "TalkTO Network Connectivity Tester";
        ((System.ComponentModel.ISupportInitialize)nudPort).EndInit();
        ResumeLayout(false);
        PerformLayout();

    }

    #endregion

    private System.Windows.Forms.TextBox txtRemoteIp;
    private System.Windows.Forms.Label lblIp;
    private System.Windows.Forms.Label lblPort;
    private System.Windows.Forms.NumericUpDown nudPort;
    private System.Windows.Forms.Button btnConnect;
    private System.Windows.Forms.Label lblStatus;
    private System.Windows.Forms.RichTextBox rtbLog;
    private System.Windows.Forms.Button btnListen;
    private System.Windows.Forms.Timer tmrKeepAlive;
    private Label label1;
    private LinkLabel linkLabel1;
}
