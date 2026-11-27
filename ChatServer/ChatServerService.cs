using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using ChatCommon;

namespace ChatServer;

/// <summary>
/// TcpListener ile istemcileri kabul eden ve mesajları dağıtan sunucu.
/// Arayüzden bağımsızdır; olaylar (event) ile forma bilgi verir.
/// </summary>
public class ChatServerService
{
    private readonly ConcurrentDictionary<string, ClientConnection> _clients = new(StringComparer.OrdinalIgnoreCase);
    private TcpListener? _listener;
    private CancellationTokenSource? _cts;

    public bool IsRunning { get; private set; }
    public int Port { get; private set; }

    public event Action<string>? Log;
    public event Action? ClientsChanged;

    public IReadOnlyCollection<ClientConnection> Clients => _clients.Values.ToList();

    public void Start(int port)
    {
        if (IsRunning) return;

        _listener = new TcpListener(IPAddress.Any, port);
        _listener.Start(); // port doluysa SocketException fırlatır, form yakalar
        _cts = new CancellationTokenSource();
        Port = port;
        IsRunning = true;
        WriteLog($"Sunucu {port} portunda başlatıldı.");

        _ = AcceptLoopAsync(_cts.Token);
    }

    public void Stop()
    {
        if (!IsRunning) return;
        IsRunning = false;
        _cts?.Cancel();
        _listener?.Stop();

        foreach (var client in _clients.Values) client.Dispose();
        _clients.Clear();
        ClientsChanged?.Invoke();
        WriteLog("Sunucu durduruldu.");
    }

    private async Task AcceptLoopAsync(CancellationToken token)
    {
        while (!token.IsCancellationRequested)
        {
            try
            {
                TcpClient tcp = await _listener!.AcceptTcpClientAsync(token);
                _ = HandleClientAsync(new ClientConnection(tcp), token);
            }
            catch (OperationCanceledException) { break; }
            catch (ObjectDisposedException) { break; }
            catch (SocketException ex)
            {
                WriteLog("Bağlantı kabul hatası: " + ex.Message);
            }
        }
    }

    private async Task HandleClientAsync(ClientConnection client, CancellationToken token)
    {
        try
        {
            // İlk paket JOIN olmalı.
            var join = Packet.Parse(await client.Reader.ReadLineAsync(token), Commands.ClientFieldCount);
            if (join?.Command != Commands.Join || !await TryRegisterAsync(client, join.Arg(0)))
            {
                client.Dispose();
                return;
            }

            while (!token.IsCancellationRequested)
            {
                string? line = await client.Reader.ReadLineAsync(token);
                if (line == null) break; // istemci bağlantıyı kapattı

                var packet = Packet.Parse(line, Commands.ClientFieldCount);
                if (packet == null) continue;
                if (packet.Command == Commands.Leave) break;

                await ProcessPacketAsync(client, packet);
            }
        }
        catch (Exception ex) when (ex is IOException or SocketException or ObjectDisposedException or OperationCanceledException)
        {
            // Bağlantı koptu; aşağıda temizlenecek.
        }

        await RemoveClientAsync(client);
    }

    private async Task<bool> TryRegisterAsync(ClientConnection client, string username)
    {
        if (!Commands.IsValidUsername(username))
        {
            await client.SendAsync(new Packet(Commands.Error, "Geçersiz kullanıcı adı (2-20 harf/rakam)."));
            return false;
        }
        if (!_clients.TryAdd(username, client))
        {
            await client.SendAsync(new Packet(Commands.Error, $"'{username}' adı kullanımda."));
            return false;
        }

        client.Username = username;
        await client.SendAsync(new Packet(Commands.Welcome, username));
        WriteLog($"{username} bağlandı ({client.EndPoint}).");
        ClientsChanged?.Invoke();

        await BroadcastAsync(SystemPacket($"{username} sohbete katıldı."));
        await BroadcastUserListAsync();
        return true;
    }

    private async Task ProcessPacketAsync(ClientConnection sender, Packet packet)
    {
        string time = DateTime.Now.ToString(Commands.TimeFormat);

        switch (packet.Command)
        {
            case Commands.Message:
                sender.MessageCount++;
                WriteLog($"{sender.Username}: {packet.Arg(0)}");
                await BroadcastAsync(new Packet(Commands.Message, time, sender.Username, packet.Arg(0)));
                ClientsChanged?.Invoke();
                break;

            case Commands.Private:
                string to = packet.Arg(0);
                if (_clients.TryGetValue(to, out var target))
                {
                    sender.MessageCount++;
                    var pm = new Packet(Commands.Private, time, sender.Username, to, packet.Arg(1));
                    await target.SendAsync(pm);
                    if (target != sender) await sender.SendAsync(pm);
                    WriteLog($"{sender.Username} -> {to} (özel mesaj)");
                    ClientsChanged?.Invoke();
                }
                else
                {
                    await sender.SendAsync(new Packet(Commands.Error, $"'{to}' çevrimiçi değil."));
                }
                break;
        }
    }

    private async Task RemoveClientAsync(ClientConnection client)
    {
        if (client.Username != "" && _clients.TryRemove(client.Username, out _))
        {
            WriteLog($"{client.Username} ayrıldı.");
            ClientsChanged?.Invoke();
            await BroadcastAsync(SystemPacket($"{client.Username} sohbetten ayrıldı."));
            await BroadcastUserListAsync();
        }
        client.Dispose();
    }

    private async Task BroadcastAsync(Packet packet)
    {
        foreach (var client in _clients.Values)
        {
            try
            {
                await client.SendAsync(packet);
            }
            catch (Exception ex) when (ex is IOException or ObjectDisposedException)
            {
                // Bu istemcinin kendi okuma döngüsü kopmayı fark edip temizleyecek.
            }
        }
    }

    private Task BroadcastUserListAsync() =>
        BroadcastAsync(new Packet(Commands.Users, string.Join(",", _clients.Keys.OrderBy(k => k))));

    private static Packet SystemPacket(string text) =>
        new(Commands.System, DateTime.Now.ToString(Commands.TimeFormat), text);

    private void WriteLog(string text) => Log?.Invoke($"[{DateTime.Now:HH:mm:ss}] {text}");
}
