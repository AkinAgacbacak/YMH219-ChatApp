namespace ChatCommon;

/// <summary>
/// Sunucu ve istemci arasında gönderilen tek satırlık mesaj paketi.
/// Biçim: KOMUT|alan1|alan2|...  (son alan metin olduğu için '|' içerebilir)
/// </summary>
public class Packet
{
    public const char Separator = '|';

    public string Command { get; }
    public string[] Args { get; }

    public Packet(string command, params string[] args)
    {
        Command = command;
        Args = args;
    }

    public string Arg(int index) => index < Args.Length ? Args[index] : string.Empty;

    public string ToLine()
    {
        // Satır sonu karakterleri protokolü bozmasın.
        var clean = Args.Select(a => a.Replace("\r", " ").Replace("\n", " "));
        return Args.Length == 0 ? Command : Command + Separator + string.Join(Separator, clean);
    }

    /// <summary>
    /// Gelen satırı pakete çevirir. fieldCount, komutun kaç alanı olduğunu söyler
    /// (sunucu ve istemci için farklıdır, bkz. Commands).
    /// </summary>
    public static Packet? Parse(string? line, Func<string, int> fieldCount)
    {
        if (string.IsNullOrWhiteSpace(line)) return null;

        int firstSep = line.IndexOf(Separator);
        string command = firstSep < 0 ? line : line[..firstSep];
        if (firstSep < 0) return new Packet(command);

        string[] args = line[(firstSep + 1)..].Split(Separator, Math.Max(fieldCount(command), 1));
        return new Packet(command, args);
    }

    public override string ToString() => ToLine();
}
