namespace ChatCommon;

/// <summary>
/// Protokoldeki komut adları.
///
/// İstemci -> Sunucu
///   JOIN|kullanıcıAdı
///   MSG|metin
///   PM|alıcı|metin
///   LEAVE
///
/// Sunucu -> İstemci
///   WELCOME|kullanıcıAdı
///   ERR|açıklama
///   SYS|zaman|metin
///   MSG|zaman|gönderen|metin
///   PM|zaman|gönderen|alıcı|metin
///   USERS|ali,ayse,mehmet
/// </summary>
public static class Commands
{
    public const string Join = "JOIN";
    public const string Leave = "LEAVE";
    public const string Message = "MSG";
    public const string Private = "PM";
    public const string Welcome = "WELCOME";
    public const string Error = "ERR";
    public const string System = "SYS";
    public const string Users = "USERS";

    public const int DefaultPort = 5000;
    public const string TimeFormat = "HH:mm:ss";

    /// <summary>Sunucunun, istemciden gelen paketleri ayrıştırırken kullandığı alan sayıları.</summary>
    public static int ClientFieldCount(string command) => command switch
    {
        Private => 2,
        _ => 1
    };

    /// <summary>İstemcinin, sunucudan gelen paketleri ayrıştırırken kullandığı alan sayıları.</summary>
    public static int ServerFieldCount(string command) => command switch
    {
        System => 2,
        Message => 3,
        Private => 4,
        _ => 1
    };

    /// <summary>Kullanıcı adı 2-20 karakter, harf/rakam/_ olmalı (ayırıcıları bozmasın).</summary>
    public static bool IsValidUsername(string? name) =>
        !string.IsNullOrWhiteSpace(name) && name.Length is >= 2 and <= 20 &&
        name.All(c => char.IsLetterOrDigit(c) || c == '_');
}
