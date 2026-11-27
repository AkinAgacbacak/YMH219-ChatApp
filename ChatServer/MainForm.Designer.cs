namespace ChatServer;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null!;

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
        lblPort = new Label();
        txtPort = new TextBox();
        btnStart = new Button();
        btnStop = new Button();
        lblStatus = new Label();
        lblClients = new Label();
        lblClientCount = new Label();
        lvClients = new ListView();
        colUser = new ColumnHeader();
        colAddress = new ColumnHeader();
        colTime = new ColumnHeader();
        colCount = new ColumnHeader();
        lblLog = new Label();
        lstLog = new ListBox();
        SuspendLayout();
        //
        // lblPort
        //
        lblPort.Location = new Point(14, 19);
        lblPort.Size = new Size(45, 24);
        lblPort.Text = "Port:";
        //
        // txtPort
        //
        txtPort.Location = new Point(62, 16);
        txtPort.Size = new Size(80, 29);
        //
        // btnStart
        //
        btnStart.Location = new Point(155, 13);
        btnStart.Size = new Size(140, 34);
        btnStart.Text = "Sunucuyu Başlat";
        btnStart.UseVisualStyleBackColor = true;
        btnStart.Click += BtnStart_Click;
        //
        // btnStop
        //
        btnStop.Location = new Point(303, 13);
        btnStop.Size = new Size(140, 34);
        btnStop.Text = "Durdur";
        btnStop.UseVisualStyleBackColor = true;
        btnStop.Click += BtnStop_Click;
        //
        // lblStatus
        //
        lblStatus.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblStatus.Location = new Point(460, 18);
        lblStatus.Size = new Size(250, 26);
        lblStatus.Text = "● Durduruldu";
        //
        // lblClients
        //
        lblClients.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblClients.Location = new Point(14, 62);
        lblClients.Size = new Size(250, 24);
        lblClients.Text = "Bağlı İstemciler";
        //
        // lblClientCount
        //
        lblClientCount.ForeColor = Color.DimGray;
        lblClientCount.Location = new Point(460, 62);
        lblClientCount.Size = new Size(250, 24);
        lblClientCount.Text = "Bağlı istemci: 0";
        lblClientCount.TextAlign = ContentAlignment.MiddleRight;
        //
        // lvClients
        //
        lvClients.Columns.AddRange(new ColumnHeader[] { colUser, colAddress, colTime, colCount });
        lvClients.FullRowSelect = true;
        lvClients.GridLines = true;
        lvClients.Location = new Point(14, 90);
        lvClients.Size = new Size(696, 170);
        lvClients.View = View.Details;
        //
        // columns
        //
        colUser.Text = "Kullanıcı";
        colUser.Width = 170;
        colAddress.Text = "IP:Port";
        colAddress.Width = 220;
        colTime.Text = "Bağlanma";
        colTime.Width = 140;
        colCount.Text = "Mesaj";
        colCount.Width = 100;
        //
        // lblLog
        //
        lblLog.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblLog.Location = new Point(14, 272);
        lblLog.Size = new Size(250, 24);
        lblLog.Text = "Sunucu Günlüğü";
        //
        // lstLog
        //
        lstLog.Font = new Font("Consolas", 9.5F);
        lstLog.HorizontalScrollbar = true;
        lstLog.IntegralHeight = false;
        lstLog.Location = new Point(14, 300);
        lstLog.Size = new Size(696, 230);
        //
        // MainForm
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(724, 545);
        Controls.Add(lblPort);
        Controls.Add(txtPort);
        Controls.Add(btnStart);
        Controls.Add(btnStop);
        Controls.Add(lblStatus);
        Controls.Add(lblClients);
        Controls.Add(lblClientCount);
        Controls.Add(lvClients);
        Controls.Add(lblLog);
        Controls.Add(lstLog);
        Font = new Font("Segoe UI", 9.5F);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH219 Chat - Sunucu";
        FormClosing += MainForm_FormClosing;
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblPort;
    private TextBox txtPort;
    private Button btnStart;
    private Button btnStop;
    private Label lblStatus;
    private Label lblClients;
    private Label lblClientCount;
    private ListView lvClients;
    private ColumnHeader colUser;
    private ColumnHeader colAddress;
    private ColumnHeader colTime;
    private ColumnHeader colCount;
    private Label lblLog;
    private ListBox lstLog;
}
