using System.Net.Sockets;
using ChatCommon;

namespace ChatClient;

public partial class MainForm : Form
{
    private readonly ChatClientService _client = new();

    public MainForm()
    {
        InitializeComponent();
        txtServer.Text = "127.0.0.1";
        txtPort.Text = Commands.DefaultPort.ToString();

        _client.PacketReceived += packet => RunOnUi(() => HandlePacket(packet));
        _client.Disconnected += reason => RunOnUi(() =>
        {
            AddLine($"[{DateTime.Now:HH:mm:ss}] *** {reason}");
            lstUsers.Items.Clear();
            UpdateConnectionState();
        });

        UpdateConnectionState();
    }

    // ---------------- Bağlantı ----------------

    private async void BtnConnect_Click(object? sender, EventArgs e)
    {
        string username = txtUsername.Text.Trim();
        if (!Commands.IsValidUsername(username))
        {
            ShowWarning("Kullanıcı adı 2-20 karakter olmalı ve sadece harf, rakam veya _ içermeli.");
            return;
        }
        if (!int.TryParse(txtPort.Text, out int port))
        {
            ShowWarning("Port bir sayı olmalı.");
            return;
        }

        btnConnect.Enabled = false;
        lblConnStatus.Text = "Bağlanıyor...";
        try
        {
            await _client.ConnectAsync(txtServer.Text.Trim(), port, username);
            AddLine($"[{DateTime.Now:HH:mm:ss}] *** {txtServer.Text}:{port} sunucusuna '{username}' olarak bağlanıldı.");
        }
        catch (Exception ex) when (ex is SocketException or IOException or OperationCanceledException or InvalidOperationException)
        {
            string msg = ex is OperationCanceledException ? "Zaman aşımı: sunucuya ulaşılamadı." : ex.Message;
            MessageBox.Show("Bağlanılamadı:\n" + msg, "Bağlantı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        UpdateConnectionState();
    }

    private async void BtnDisconnect_Click(object? sender, EventArgs e)
    {
        await _client.DisconnectAsync();
        UpdateConnectionState();
    }

    // ---------------- Mesaj gönderme ----------------

    private async void BtnSend_Click(object? sender, EventArgs e) => await SendCurrentMessageAsync();

    private async void TxtMessage_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true; // "ding" sesini engelle
            await SendCurrentMessageAsync();
        }
    }

    private async Task SendCurrentMessageAsync()
    {
        string text = txtMessage.Text.Trim();
        if (text.Length == 0 || !_client.IsConnected) return;

        try
        {
            if (chkPrivate.Checked)
            {
                if (lstUsers.SelectedItem is not string to)
                {
                    ShowWarning("Özel mesaj için sağdaki listeden bir kullanıcı seçin.");
                    return;
                }
                await _client.SendPrivateAsync(to, text);
            }
            else
            {
                await _client.SendMessageAsync(text);
            }
            txtMessage.Clear();
        }
        catch (Exception ex) when (ex is IOException or InvalidOperationException or ObjectDisposedException)
        {
            MessageBox.Show("Mesaj gönderilemedi:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // ---------------- Gelen paketler ----------------

    private void HandlePacket(Packet p)
    {
        switch (p.Command)
        {
            case Commands.Message:
                string who = p.Arg(1) == _client.Username ? "Ben" : p.Arg(1);
                AddLine($"[{p.Arg(0)}] {who}: {p.Arg(2)}");
                break;
            case Commands.Private:
                string direction = p.Arg(1) == _client.Username ? $"Ben -> {p.Arg(2)}" : $"{p.Arg(1)} -> Ben";
                AddLine($"[{p.Arg(0)}] (Özel) {direction}: {p.Arg(3)}");
                break;
            case Commands.System:
                AddLine($"[{p.Arg(0)}] *** {p.Arg(1)}");
                break;
            case Commands.Error:
                AddLine($"[{DateTime.Now:HH:mm:ss}] !!! {p.Arg(0)}");
                break;
            case Commands.Users:
                UpdateUserList(p.Arg(0));
                break;
        }
    }

    private void UpdateUserList(string csv)
    {
        string? selected = lstUsers.SelectedItem as string;
        lstUsers.Items.Clear();
        foreach (var user in csv.Split(',', StringSplitOptions.RemoveEmptyEntries))
        {
            lstUsers.Items.Add(user);
        }
        if (selected != null && lstUsers.Items.Contains(selected)) lstUsers.SelectedItem = selected;
        lblUsers.Text = $"Çevrimiçi ({lstUsers.Items.Count})";
    }

    // ---------------- Geçmişi kaydetme ----------------

    private void BtnSaveHistory_Click(object? sender, EventArgs e)
    {
        if (lstMessages.Items.Count == 0)
        {
            ShowWarning("Kaydedilecek mesaj yok.");
            return;
        }
        using var dialog = new SaveFileDialog
        {
            Filter = "Metin dosyası (*.txt)|*.txt",
            FileName = $"sohbet_{DateTime.Now:yyyyMMdd_HHmm}.txt"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            File.WriteAllLines(dialog.FileName, lstMessages.Items.Cast<string>());
            MessageBox.Show("Mesaj geçmişi kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show("Dosya yazılamadı:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // ---------------- Yardımcılar ----------------

    private void AddLine(string line)
    {
        lstMessages.Items.Add(line);
        lstMessages.TopIndex = lstMessages.Items.Count - 1;
    }

    private void UpdateConnectionState()
    {
        bool on = _client.IsConnected;
        btnConnect.Enabled = !on;
        btnDisconnect.Enabled = on;
        btnSend.Enabled = on;
        txtMessage.Enabled = on;
        txtServer.Enabled = txtPort.Enabled = txtUsername.Enabled = !on;
        lblConnStatus.Text = on ? $"● Bağlı ({_client.Username})" : "● Bağlı değil";
        lblConnStatus.ForeColor = on ? Color.ForestGreen : Color.Firebrick;
        Text = on ? $"YMH219 Chat - İstemci ({_client.Username})" : "YMH219 Chat - İstemci";
        if (!on) lblUsers.Text = "Çevrimiçi";
    }

    private void ShowWarning(string text) =>
        MessageBox.Show(text, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    private void RunOnUi(Action action)
    {
        if (IsDisposed) return;
        if (InvokeRequired) BeginInvoke(action);
        else action();
    }

    private async void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (_client.IsConnected) await _client.DisconnectAsync();
    }
}
