# 💬 YMH219 - İstemci-Sunucu Chat Uygulaması

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET%2010-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![WinForms](https://img.shields.io/badge/Windows%20Forms-0078D6?style=for-the-badge&logo=windows&logoColor=white)
![TCP](https://img.shields.io/badge/TCP%2FIP-555555?style=for-the-badge)

`TcpListener` / `TcpClient` ile yazılmış, aynı bilgisayarda veya aynı yerel ağda çalışan bir sohbet sistemi.
Bir **sunucu** uygulaması ve istediğiniz kadar **istemci** uygulamasından oluşur. Tüm istemciler aynı odaya katılır,
isterlerse birbirlerine özel mesaj gönderebilirler.

<p align="center">
  <img src="screenshots/02_istemci_akin.png" width="640" alt="İstemci">
</p>

## 📸 Ekran Görüntüleri

| Sunucu | İstemci (akin) |
|:---:|:---:|
| ![Sunucu](screenshots/01_sunucu.png) | ![akin](screenshots/02_istemci_akin.png) |
| **İstemci (ayse) - özel mesaj** | **Sunucu kapanınca istemci** |
| ![ayse](screenshots/03_istemci_ayse.png) | ![Bağlantı koptu](screenshots/04_baglanti_koptu.png) |

## ✨ Özellikler

**Sunucu (`ChatServer`)**
- Port seçerek başlatma / durdurma, çalışma durumu göstergesi
- Bağlı istemcilerin listesi: kullanıcı adı, IP:Port, bağlanma saati, mesaj sayısı
- Sunucu günlüğü (bağlanma, ayrılma, mesajlar)
- Aynı kullanıcı adıyla ikinci bağlantıyı reddetme

**İstemci (`ChatClient`)**
- Sunucu adresi, port ve **kullanıcı adı** ile bağlanma
- **Bağlan / Gönder / Bağlantıyı Kes** butonları (Enter ile de gönderilir)
- Gönderilen ve alınan mesajlar **saat bilgisiyle** gösterilir
- Çevrimiçi kullanıcı listesi
- **Özel mesaj** (listeden kullanıcı seçip "Seçiliye özel mesaj")
- **Mesaj geçmişini .txt dosyasına kaydetme**
- Sunucu kapanırsa / bağlantı koparsa uygulama kapanmaz, kullanıcıya bildirilir

## 🔌 Protokol

Her mesaj tek satırlık bir metindir: `KOMUT|alan1|alan2...` (UTF-8, satır sonu ile ayrılır)

| Yön | Paket | Açıklama |
|---|---|---|
| İstemci → Sunucu | `JOIN\|ad` | Bağlanınca ilk paket |
| İstemci → Sunucu | `MSG\|metin` | Odaya mesaj |
| İstemci → Sunucu | `PM\|alıcı\|metin` | Özel mesaj |
| İstemci → Sunucu | `LEAVE` | Ayrılma |
| Sunucu → İstemci | `WELCOME\|ad` / `ERR\|açıklama` | Bağlantı cevabı / hata |
| Sunucu → İstemci | `MSG\|saat\|gönderen\|metin` | Odaya gelen mesaj |
| Sunucu → İstemci | `PM\|saat\|gönderen\|alıcı\|metin` | Özel mesaj |
| Sunucu → İstemci | `SYS\|saat\|metin` | Sistem bildirimi (katıldı/ayrıldı) |
| Sunucu → İstemci | `USERS\|ali,ayse` | Çevrimiçi listesi |

## 🧱 Proje ve Sınıf Yapısı

```
ChatApp.slnx
├── ChatCommon/            (ortak sınıf kütüphanesi)
│   ├── Packet.cs          paket oluşturma / ayrıştırma
│   └── Commands.cs        komut adları, port, kullanıcı adı kontrolü
├── ChatServer/            (Windows Forms)
│   ├── ChatServerService.cs   TcpListener, istemci kabulü, yayın (broadcast), özel mesaj
│   ├── ClientConnection.cs    tek istemci: TcpClient + StreamReader/StreamWriter
│   └── MainForm.cs
└── ChatClient/            (Windows Forms)
    ├── ChatClientService.cs   TcpClient, bağlanma, gönderme, dinleme döngüsü
    └── MainForm.cs
```

- Ağ işlemleri **`async/await`** ile yapılır (`AcceptTcpClientAsync`, `ReadLineAsync`, `WriteLineAsync`), arayüz donmaz.
- Sunucuda her istemci kendi `Task`'inde dinlenir; arayüz güncellemeleri `BeginInvoke` ile UI thread'ine aktarılır.
- Aynı istemciye aynı anda iki yazma olmasın diye `SemaphoreSlim` kullanılır.

## 🛠️ Kullanılan Teknolojiler

- C# / .NET 10 (`net10.0-windows`), Windows Forms
- `System.Net.Sockets` (`TcpListener`, `TcpClient`, `NetworkStream`)
- `StreamReader` / `StreamWriter`, `async/await`, `ConcurrentDictionary`
- Harici NuGet paketi yok

## ▶️ Kurulum ve Çalıştırma

1. `git clone https://github.com/AkinAgacbacak/YMH219-ChatApp.git`
2. `ChatApp.slnx`'i Visual Studio ile açın.
3. Çözüme sağ tık → **Başlangıç Projelerini Yapılandır** → *Birden çok başlangıç projesi* → `ChatServer` ve `ChatClient` = Başlat.
4. Önce sunucuda **Sunucuyu Başlat**, sonra istemcide kullanıcı adı yazıp **Bağlan**.

Komut satırından (ayrı terminallerde):
```bash
dotnet run --project ChatServer
dotnet run --project ChatClient
dotnet run --project ChatClient   # ikinci istemci
```

Yerel ağda denemek için istemcide "Sunucu" alanına sunucu bilgisayarın IP adresini yazın
(Windows Güvenlik Duvarı ilk çalıştırmada sunucu için izin isteyebilir).

## ⚠️ Bilinen Sınırlamalar / Geliştirme Notları

- Tek bir ortak oda vardır; farklı odalar yoktur.
- Mesajlar şifrelenmez (TLS yok), sadece yerel ağ/ders amaçlıdır.
- Kullanıcı adı 2-20 karakter, sadece harf/rakam/`_` olabilir (protokol ayırıcılarını bozmasın diye).

## 👤 Öğrenci

- **Ad Soyad:** Akın Ağaçbacak
- **Öğrenci No:** 250542018
- **Ders:** YMH 219 - Nesne Tabanlı Programlama
