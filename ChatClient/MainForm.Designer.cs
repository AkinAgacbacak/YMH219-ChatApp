namespace ChatClient;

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
        lblServer = new Label();
        txtServer = new TextBox();
        lblPort = new Label();
        txtPort = new TextBox();
        lblUsername = new Label();
        txtUsername = new TextBox();
        btnConnect = new Button();
        btnDisconnect = new Button();
        lblConnStatus = new Label();
        lstMessages = new ListBox();
        lblUsers = new Label();
        lstUsers = new ListBox();
        txtMessage = new TextBox();
        btnSend = new Button();
        chkPrivate = new CheckBox();
        btnSaveHistory = new Button();
        SuspendLayout();
        //
        // lblServer
        //
        lblServer.Location = new Point(12, 17);
        lblServer.Size = new Size(60, 24);
        lblServer.Text = "Sunucu:";
        //
        // txtServer
        //
        txtServer.Location = new Point(76, 14);
        txtServer.Size = new Size(130, 29);
        //
        // lblPort
        //
        lblPort.Location = new Point(214, 17);
        lblPort.Size = new Size(40, 24);
        lblPort.Text = "Port:";
        //
        // txtPort
        //
        txtPort.Location = new Point(256, 14);
        txtPort.Size = new Size(65, 29);
        //
        // lblUsername
        //
        lblUsername.Location = new Point(330, 17);
        lblUsername.Size = new Size(95, 24);
        lblUsername.Text = "Kullanıcı adı:";
        //
        // txtUsername
        //
        txtUsername.Location = new Point(428, 14);
        txtUsername.Size = new Size(130, 29);
        //
        // btnConnect
        //
        btnConnect.Location = new Point(568, 12);
        btnConnect.Size = new Size(95, 32);
        btnConnect.Text = "Bağlan";
        btnConnect.UseVisualStyleBackColor = true;
        btnConnect.Click += BtnConnect_Click;
        //
        // btnDisconnect
        //
        btnDisconnect.Location = new Point(669, 12);
        btnDisconnect.Size = new Size(139, 32);
        btnDisconnect.Text = "Bağlantıyı Kes";
        btnDisconnect.UseVisualStyleBackColor = true;
        btnDisconnect.Click += BtnDisconnect_Click;
        //
        // lblConnStatus
        //
        lblConnStatus.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblConnStatus.Location = new Point(12, 52);
        lblConnStatus.Size = new Size(400, 24);
        lblConnStatus.Text = "● Bağlı değil";
        //
        // lstMessages
        //
        lstMessages.Font = new Font("Segoe UI", 10F);
        lstMessages.HorizontalScrollbar = true;
        lstMessages.IntegralHeight = false;
        lstMessages.Location = new Point(12, 82);
        lstMessages.Size = new Size(620, 380);
        //
        // lblUsers
        //
        lblUsers.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblUsers.Location = new Point(644, 52);
        lblUsers.Size = new Size(164, 24);
        lblUsers.Text = "Çevrimiçi";
        //
        // lstUsers
        //
        lstUsers.Font = new Font("Segoe UI", 10F);
        lstUsers.IntegralHeight = false;
        lstUsers.Location = new Point(644, 82);
        lstUsers.Size = new Size(164, 336);
        //
        // btnSaveHistory
        //
        btnSaveHistory.Location = new Point(644, 425);
        btnSaveHistory.Size = new Size(164, 37);
        btnSaveHistory.Text = "Geçmişi Kaydet";
        btnSaveHistory.UseVisualStyleBackColor = true;
        btnSaveHistory.Click += BtnSaveHistory_Click;
        //
        // txtMessage
        //
        txtMessage.Font = new Font("Segoe UI", 10.5F);
        txtMessage.Location = new Point(12, 474);
        txtMessage.Size = new Size(500, 31);
        txtMessage.KeyDown += TxtMessage_KeyDown;
        //
        // btnSend
        //
        btnSend.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnSend.Location = new Point(520, 472);
        btnSend.Size = new Size(112, 35);
        btnSend.Text = "Gönder";
        btnSend.UseVisualStyleBackColor = true;
        btnSend.Click += BtnSend_Click;
        //
        // chkPrivate
        //
        chkPrivate.Location = new Point(644, 476);
        chkPrivate.Size = new Size(164, 28);
        chkPrivate.Text = "Seçiliye özel mesaj";
        //
        // MainForm
        //
        AcceptButton = null;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(820, 520);
        Controls.Add(lblServer);
        Controls.Add(txtServer);
        Controls.Add(lblPort);
        Controls.Add(txtPort);
        Controls.Add(lblUsername);
        Controls.Add(txtUsername);
        Controls.Add(btnConnect);
        Controls.Add(btnDisconnect);
        Controls.Add(lblConnStatus);
        Controls.Add(lstMessages);
        Controls.Add(lblUsers);
        Controls.Add(lstUsers);
        Controls.Add(btnSaveHistory);
        Controls.Add(txtMessage);
        Controls.Add(btnSend);
        Controls.Add(chkPrivate);
        Font = new Font("Segoe UI", 9.5F);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH219 Chat - İstemci";
        FormClosing += MainForm_FormClosing;
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblServer;
    private TextBox txtServer;
    private Label lblPort;
    private TextBox txtPort;
    private Label lblUsername;
    private TextBox txtUsername;
    private Button btnConnect;
    private Button btnDisconnect;
    private Label lblConnStatus;
    private ListBox lstMessages;
    private Label lblUsers;
    private ListBox lstUsers;
    private TextBox txtMessage;
    private Button btnSend;
    private CheckBox chkPrivate;
    private Button btnSaveHistory;
}
