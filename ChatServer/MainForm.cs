using System.Net.Sockets;
using ChatCommon;

namespace ChatServer;

public partial class MainForm : Form
{
    private readonly ChatServerService _server = new();

    public MainForm()
    {
        InitializeComponent();
        txtPort.Text = Commands.DefaultPort.ToString();

        // Sunucu olayları arka plan iş parçacığından gelir; arayüzü UI thread'inde güncelle.
        _server.Log += text => RunOnUi(() =>
        {
            lstLog.Items.Add(text);
            lstLog.TopIndex = lstLog.Items.Count - 1;
        });
        _server.ClientsChanged += () => RunOnUi(RefreshClientList);

        UpdateServerState();
    }

    private void BtnStart_Click(object? sender, EventArgs e)
    {
        if (!int.TryParse(txtPort.Text, out int port) || port is < 1024 or > 65535)
        {
            MessageBox.Show("Port 1024-65535 arasında bir sayı olmalı.", "Uyarı",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            _server.Start(port);
        }
        catch (SocketException ex)
        {
            MessageBox.Show($"Sunucu başlatılamadı (port kullanımda olabilir):\n{ex.Message}", "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        UpdateServerState();
    }

    private void BtnStop_Click(object? sender, EventArgs e)
    {
        _server.Stop();
        UpdateServerState();
    }

    private void RefreshClientList()
    {
        lvClients.BeginUpdate();
        lvClients.Items.Clear();
        foreach (var c in _server.Clients.OrderBy(c => c.ConnectedAt))
        {
            var item = new ListViewItem(c.Username);
            item.SubItems.Add(c.EndPoint);
            item.SubItems.Add(c.ConnectedAt.ToString("HH:mm:ss"));
            item.SubItems.Add(c.MessageCount.ToString());
            lvClients.Items.Add(item);
        }
        lvClients.EndUpdate();
        lblClientCount.Text = $"Bağlı istemci: {_server.Clients.Count}";
    }

    private void UpdateServerState()
    {
        bool running = _server.IsRunning;
        btnStart.Enabled = !running;
        btnStop.Enabled = running;
        txtPort.Enabled = !running;
        lblStatus.Text = running ? $"● Çalışıyor (port {_server.Port})" : "● Durduruldu";
        lblStatus.ForeColor = running ? Color.ForestGreen : Color.Firebrick;
        RefreshClientList();
    }

    private void RunOnUi(Action action)
    {
        if (IsDisposed) return;
        if (InvokeRequired) BeginInvoke(action);
        else action();
    }

    private void MainForm_FormClosing(object? sender, FormClosingEventArgs e) => _server.Stop();
}
