# YMH219-KeyEventLogger

Nesne Tabanlı Programlama (YMH 219) dersi için geliştirilmiş eğitsel bir Key Event Logger uygulamasıdır. Uygulama yalnızca kendi penceresi aktifken basılan tuşları zaman bilgisiyle listeler ve kullanıcı isterse kayıtları .txt dosyasına kaydeder. Amaç, Windows Forms'ta klavye olaylarının (KeyDown, KeyUp) nasıl yakalandığını ve işlendiğini göstermektir.

**Güvenlik notu:** Bu uygulama gerçek bir sistem keylogger'ı değildir. Global klavye kancası (hook), gizli/arka plan çalışma, otomatik başlatma, başka uygulamalardan veri toplama veya ağ üzerinden veri gönderme içermez.

## Kullanılan Teknolojiler

- C#
- .NET (LTS) ve Windows Forms
- System.IO (StreamWriter) ve SaveFileDialog
- Visual Studio
- Git ve GitHub

## Kurulum ve Çalıştırma

1. Depoyu klonlayın veya GitHub'da **Code → Download ZIP** ile indirin.
2. `YMH219-KeyEventLogger.sln` dosyasını Visual Studio ile açın.
3. **F5** tuşuna basarak uygulamayı çalıştırın.

## Özellikler

- **Başlat / Durdur:** Tuş kaydını başlatır ve durdurur.
- **Kayıt durumu göstergesi:** Kayıt açıkken yeşil "● Kayıt Yapılıyor", kapalıyken kırmızı "● Kayıt Durduruldu" yazar.
- **Tuş listesi:** Her tuş için zaman (saat:dakika:saniye.milisaniye), olay türü (KeyDown/KeyUp) ve tuş adı listelenir.
- **Temizle:** Onay alındıktan sonra ekrandaki tüm kayıtları siler.
- **Dosyaya Kaydet:** Kayıtları seçilen konuma .txt dosyası olarak kaydeder.
- **Hata yönetimi:** Kayıt yokken temizleme/kaydetme denemesinde uyarı verilir. Dosya yazma izni olmadığında veya dosya hatasında uygulama kapanmadan kullanıcıya mesaj gösterilir.

## Proje Yapısı

- `TusKaydi.cs`: Bir tuş kaydını temsil eden sınıf (Zaman, TusAdi, OlayTuru, ToString).
- `Form1.cs`: Klavye olayları, buton işlemleri, dosyaya kaydetme ve durum göstergesi.
- `Form1.Designer.cs`: Form tasarımı (Visual Studio tarafından oluşturulur).
- `Program.cs`: Uygulamanın başlangıç noktası.
- `screenshots/`: README'deki ekran görüntüleri.

## Ekran Görüntüleri

Kayıt yapılırken:

![Kayıt yapılırken](screenshots/kayit-yapiliyor.png)

Kayıtların dosyaya kaydedilmesi:

![Dosyaya kaydetme](screenshots/dosyaya-kaydet.png)

Kaydedilen .txt dosyasının içeriği:

![TXT dosyası](screenshots/txt-dosyasi.png)

## Bilinen Sınırlamalar

- Tuşlar yalnızca uygulama penceresi aktifken yakalanır (bilinçli bir güvenlik tercihi).
- Tuş adları .NET `Keys` adlarıyla gösterilir (ör. Space, Return, ShiftKey). Türkçe harfler (ğ, ş, ı gibi) klavye kodu adıyla görünebilir.
- Basılı tutulan tuş art arda KeyDown kaydı oluşturur.
- Kayıtlar uygulama kapanınca silinir. Saklamak için **Dosyaya Kaydet** kullanılmalıdır.

## Geliştirici

- **Ad Soyad:** Ayşe Eslem Çekici
- **Öğrenci No:** 250541026