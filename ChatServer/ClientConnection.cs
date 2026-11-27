using System.Net.Sockets;
using System.Text;
using ChatCommon;

namespace ChatServer;

/// <summary>
/// Sunucuya bağlı tek bir istemciyi temsil eder.
/// </summary>
public class ClientConnection : IDisposable
{
    private readonly TcpClient _tcp;
    private readonly StreamWriter _writer;
    private readonly SemaphoreSlim _writeLock = new(1, 1);

    public StreamReader Reader { get; }
    public string Username { get; set; } = "";
    public string EndPoint { get; }
    public DateTime ConnectedAt { get; } = DateTime.Now;
    public int MessageCount { get; set; }

    public ClientConnection(TcpClient tcp)
    {
        _tcp = tcp;
        var stream = tcp.GetStream();
        Reader = new StreamReader(stream, Encoding.UTF8);
        _writer = new StreamWriter(stream, new UTF8Encoding(false)) { AutoFlush = true };
        EndPoint = tcp.Client.RemoteEndPoint?.ToString() ?? "?";
    }

    /// <summary>Aynı anda iki görev yazmaya çalışırsa satırlar karışmasın diye kilitli gönderim.</summary>
    public async Task SendAsync(Packet packet)
    {
        await _writeLock.WaitAsync();
        try
        {
            await _writer.WriteLineAsync(packet.ToLine());
        }
        finally
        {
            _writeLock.Release();
        }
    }

    public void Dispose()
    {
        try { _tcp.Close(); } catch { /* zaten kapalı */ }
        _writeLock.Dispose();
    }
}
