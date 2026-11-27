using System.Net.Sockets;
using System.Text;
using ChatCommon;

namespace ChatClient;

/// <summary>
/// TcpClient ile sunucuya bağlanan, mesaj gönderip alan sınıf.
/// </summary>
public class ChatClientService
{
    private TcpClient? _tcp;
    private StreamReader? _reader;
    private StreamWriter? _writer;

    public bool IsConnected { get; private set; }
    public string Username { get; private set; } = "";

    /// <summary>Sunucudan her paket geldiğinde tetiklenir.</summary>
    public event Action<Packet>? PacketReceived;

    /// <summary>Bağlantı kapandığında tetiklenir (sebep metni ile).</summary>
    public event Action<string>? Disconnected;

    /// <summary>
    /// Sunucuya bağlanır, JOIN gönderir ve WELCOME/ERR cevabını bekler.
    /// Hata olursa exception fırlatır; form bunu kullanıcıya gösterir.
    /// </summary>
    public async Task ConnectAsync(string host, int port, string username)
    {
        if (IsConnected) return;

        _tcp = new TcpClient();
        using (var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5)))
        {
            await _tcp.ConnectAsync(host, port, timeout.Token);
        }

        var stream = _tcp.GetStream();
        _reader = new StreamReader(stream, Encoding.UTF8);
        _writer = new StreamWriter(stream, new UTF8Encoding(false)) { AutoFlush = true };

        await SendAsync(new Packet(Commands.Join, username));
        var answer = Packet.Parse(await _reader.ReadLineAsync(), Commands.ServerFieldCount);

        if (answer?.Command != Commands.Welcome)
        {
            Close();
            throw new InvalidOperationException(answer?.Arg(0) ?? "Sunucu cevap vermedi.");
        }

        Username = username;
        IsConnected = true;
        _ = ReceiveLoopAsync();
    }

    public Task SendMessageAsync(string text) => SendAsync(new Packet(Commands.Message, text));

    public Task SendPrivateAsync(string to, string text) => SendAsync(new Packet(Commands.Private, to, text));

    public async Task DisconnectAsync()
    {
        if (!IsConnected) return;
        try
        {
            await SendAsync(new Packet(Commands.Leave));
        }
        catch (IOException) { /* sunucu zaten gitmiş olabilir */ }
        Close();
        Disconnected?.Invoke("Bağlantı kesildi.");
    }

    private async Task SendAsync(Packet packet)
    {
        if (_writer == null) throw new InvalidOperationException("Bağlı değilsiniz.");
        await _writer.WriteLineAsync(packet.ToLine());
    }

    private async Task ReceiveLoopAsync()
    {
        string reason = "Sunucu bağlantıyı kapattı.";
        try
        {
            while (IsConnected && _reader != null)
            {
                string? line = await _reader.ReadLineAsync();
                if (line == null) break;

                var packet = Packet.Parse(line, Commands.ServerFieldCount);
                if (packet != null) PacketReceived?.Invoke(packet);
            }
        }
        catch (Exception ex) when (ex is IOException or SocketException or ObjectDisposedException)
        {
            reason = "Bağlantı koptu: " + ex.Message;
        }

        if (IsConnected) // kullanıcı kendisi kesmediyse
        {
            Close();
            Disconnected?.Invoke(reason);
        }
    }

    private void Close()
    {
        IsConnected = false;
        try { _tcp?.Close(); } catch { /* yoksay */ }
        _tcp = null;
        _reader = null;
        _writer = null;
    }
}
