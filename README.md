# YMH219-SpeechApp

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi: ses ile metin arasında **çift yönlü dönüşüm** yapan bir Windows Forms uygulaması.

- **Text-to-Speech:** Yazılan metni seçilen sesle (ör. Türkçe *Microsoft Tolga*) sesli okur. Başlat, Duraklat/Devam, Durdur ve Temizle işlevleri vardır.
- **Speech-to-Text:** Mikrofondan alınan Türkçe konuşmayı **çevrimdışı** olarak metne çevirir. Sonuçlar zaman damgasıyla listelenir ve `.txt` olarak kaydedilebilir.

## Kullanılan Teknolojiler / NuGet Paketleri

| Teknoloji | Kullanım amacı |
|---|---|
| C# / .NET 8 (`net8.0-windows10.0.19041.0`) | Uygulama, Windows 10 API'lerine erişim |
| Windows Forms | Arayüz |
| `Windows.Media.SpeechSynthesis` (Windows yerleşik) | Metni ses akışına çevirme |
| `Windows.Media.Playback.MediaPlayer` (Windows yerleşik) | Sesi çalma, duraklatma, devam ettirme |
| **Vosk** `0.3.38` (NuGet) | Çevrimdışı konuşma tanıma |
| **NAudio** `2.2.1` (NuGet) | Mikrofondan 16 kHz / 16 bit / mono ses kaydı |
| Vosk Türkçe modeli `vosk-model-small-tr-0.3` | Türkçe akustik ve dil modeli (~35 MB, Apache 2.0) |

## Kurulum ve Çalıştırma

1. Depoyu klonlayın: `git clone https://github.com/<kullanici-adi>/YMH219-SpeechApp.git`
2. `YMH219-SpeechApp.sln` dosyasını Visual Studio ile açın (NuGet paketleri otomatik yüklenir).
3. `F5` ile çalıştırın.

Komut satırından: `dotnet run --project SpeechApp`

**Türkçe konuşma modeli** depoda `SpeechApp/Models/vosk-model-small-tr-0.3` klasöründe bulunur ve derlemede çıktı klasörüne kopyalanır. Model silinirse veya başka bir model kullanılmak istenirse:
1. [alphacephei.com/vosk/models](https://alphacephei.com/vosk/models) adresinden `vosk-model-small-tr-0.3.zip` dosyasını indirin.
2. Zip'i `SpeechApp/Models/` klasörüne çıkarın ya da uygulamadaki **Model Seç...** butonuyla klasörü gösterin.

**Gereksinimler**
- Windows 10/11, 64 bit
- Text-to-Speech için en az bir Windows konuşma sesi. Türkçe ses yoksa *Ayarlar → Saat ve dil → Konuşma → Ses ekle*.
- Speech-to-Text için mikrofon. *Ayarlar → Gizlilik ve güvenlik → Mikrofon* bölümünde masaüstü uygulamalarına izin verilmeli.

## Temel Özellikler

**Text-to-Speech**
- RichTextBox içindeki metni sesli okuma
- **Başlat**, **Duraklat / Devam**, **Durdur**, **Temizle**
- *İsteğe bağlı:* ses seçimi (kurulu tüm sesler listelenir) ve hız ayarı (0.5x – 2.0x)

**Speech-to-Text**
- Mikrofondan konuşmayı metne çevirme (**Dinlemeye Başla / Durdur**)
- Konuşurken anlık tahmin, cümle bitince kesin sonuç
- Mikrofon ses seviyesi göstergesi
- **Temizle**
- *İsteğe bağlı:* metni `.txt` dosyasına kaydetme, sonuçları **zaman damgasıyla** listeleme

**Kullanıcı geri bildirimi**
- Üstteki renkli durum çubuğu o an hangi işlemin aktif olduğunu gösterir: *Hazır / Metin okunuyor / Okuma duraklatıldı / Dinleniyor / Model yükleniyor*.
- Mikrofon yoksa, mikrofona erişim izni yoksa, model bulunamazsa, konuşma sesi yoksa veya dosya kaydedilemezse uygulama kapanmadan anlaşılır bir hata mesajı gösterilir.
- Mikrofon hoparlörden çıkan sesi de duyacağı için okuma ve dinleme aynı anda yapılamaz.

## Proje Yapısı

```
SpeechApp/
├── Program.cs
├── MainForm.cs / MainForm.Designer.cs     Arayüz ve olaylar
├── Services/
│   ├── TextToSpeechService.cs   Sentez (SpeechSynthesizer) + çalma (MediaPlayer), durum yönetimi
│   ├── SpeechToTextService.cs   Mikrofon (NAudio) + tanıma (Vosk), anlık/kesin sonuç olayları
│   ├── TextFileService.cs       Metni .txt dosyasına yazma
│   └── SpeechServiceException.cs Kullanıcıya gösterilecek anlaşılır hata
└── Models/vosk-model-small-tr-0.3/  Türkçe konuşma modeli
```

## Ekran Görüntüleri

| Hazır | Metin okunuyor |
|---|---|
| ![Hazır](docs/01-hazir.png) | ![Okunuyor](docs/02-okunuyor.png) |

**Okuma duraklatıldı**

![Duraklatıldı](docs/03-duraklatildi.png)

## Bilinen Sınırlamalar / Geliştirme Notları

- Küçük Türkçe model (`small`) hızlı ve hafiftir, ancak gürültülü ortamda veya özel isimlerde hata yapabilir. Daha büyük Vosk modelleri daha doğrudur.
- Text-to-Speech, Windows'ta kurulu seslere bağlıdır; Türkçe ses kurulu değilse yalnızca diğer diller okunabilir.
- Uygulama yalnızca 64 bit Windows'ta çalışır (Vosk yerel kütüphanesi).

## Öğrenci

- **Ad Soyad:** Arda Yeşil
- **Öğrenci No:** 250542013
