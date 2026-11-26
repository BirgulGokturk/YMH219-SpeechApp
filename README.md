# YMH219 - Speech-to-Text ve Text-to-Speech Uygulaması

Bu proje, Fırat Üniversitesi **Nesne Tabanlı Programlama (YMH 219)** dersi kapsamında Windows Forms ortamında C# dili kullanılarak geliştirilmiş çift yönlü ses ve metin dönüştürme masaüstü uygulamasıdır. Metin okuma için `System.Speech`, Türkçe konuşma tanıma için çevrimdışı çalışan **Vosk** kütüphanesi kullanılmıştır.

---

## 📌 Projenin Amacı ve Kısa Açıklama

Uygulamanın amacı; kullanıcı tarafından girilen veya bir metin dosyasından yüklenen metinleri sesli olarak okutmak (Text-to-Speech), aynı zamanda mikrofondan veya bir `.wav` ses dosyasından alınan Türkçe konuşmayı yazıya dökmektir (Speech-to-Text). Proje, Windows Forms üzerinde harici kütüphanelerin entegrasyonu, arka planda ses işleme ve kullanıcı geri bildirimlerini nesne yönelimli mimariyle ele alır.

---

## 🛠️ Kullanılan Teknolojiler ve Kütüphaneler

- **Programlama Dili:** C# (.NET 10.0 / Windows Desktop SDK)
- **NuGet Paketleri:**
  - `System.Speech` (10.0.14): Metin okuma (`SpeechSynthesizer`)
  - `Vosk` (0.3.38): Çevrimdışı konuşma tanıma motoru
  - `NAudio` (2.2.1): Mikrofon kaydı (`WaveInEvent`) ve `.wav` dosyası okuma / dönüştürme
- **Konuşma Tanıma Modeli:** `vosk-model-small-tr-0.3` (Türkçe, ~57 MB). Model, Vosk projesinin resmî sitesinden ([alphacephei.com/vosk/models](https://alphacephei.com/vosk/models)) alınmış ve depoya eklenmiştir; ayrıca indirme gerekmez.
- **Arayüz Çerçevesi:** Windows Forms (WinForms, TabControl, TrackBar, ListView, RichTextBox, FlowLayoutPanel)
- **Sürüm Kontrolü:** Git & GitHub

> **Neden Vosk?** `System.Speech` içindeki konuşma tanıma, Windows'un eski "Windows Konuşma Tanıma" motoruna bağlıdır. Bu motor Windows 11'in güncel sürümlerinde kaldırılmıştır ve Türkçeyi hiç desteklemez. Vosk ise internet bağlantısı veya Windows dil paketi gerektirmeden Türkçe tanıma yapar.

---

## 🚀 Kurulum ve Çalıştırma Adımları

### Gereksinimler
- Windows 10 veya Windows 11 (64 bit)
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- Visual Studio 2026 (".NET masaüstü geliştirme" iş yükü) **veya** komut satırı için yalnızca .NET 10 SDK
- Konuşma tanıma için mikrofon (yoksa `.wav` dosyasından tanıma kullanılabilir)

> Proje `net10.0-windows` hedeflediği için Visual Studio 2022 ile açılamaz. NuGet paketleri ilk derlemede otomatik indirilir; Türkçe model derleme sırasında `bin/.../vosk-model/` klasörüne kopyalanır.

### Çalıştırma
1. Projeyi bilgisayarınıza klonlayın:
   ```bash
   git clone https://github.com/BirgulGokturk/YMH219-SpeechApp.git
   cd YMH219-SpeechApp
   ```
2. Projeyi derleyin ve çalıştırın:
   ```bash
   dotnet build
   dotnet run
   ```
   *Veya `YMH219_SpeechApp.sln` dosyasını Visual Studio ile açarak F5 tuşu ile başlatabilirsiniz.*

---

## ⚙️ Uygulamanın Temel Özellikleri

### 1. Metin Okuma (Text-to-Speech / TTS)
- **Metin Seslendirme:** Metin alanına yazılan metin "▶ Seslendir" butonu ile asenkron olarak okunur.
- **Oynatma Kontrolleri:** "⏸ Duraklat", "▶ Devam Et", "⏹ Durdur" ve "🗑 Temizle" işlevleri bulunur.
- **Ses ve Hız Ayarları (Bonus):**
  - Sistemde yüklü masaüstü (SAPI) sesleri ComboBox üzerinden seçilebilir.
  - Okuma hızı (-10 ile +10 aralığında) ve ses seviyesi (%0 - %100) TrackBar kontrolleri ile ayarlanabilir.
- **Dosyadan Yükleme (Bonus):** "📂 Dosyadan Yükle (.txt)" butonu ile bilgisayardaki bir metin belgesi okunmak üzere aktarılabilir.

### 2. Konuşma Tanıma (Speech-to-Text / STT)
- **Mikrofondan Metne Çeviri:** "🎙️ Dinlemeyi Başlat" butonu ile mikrofon dinlenir; Türkçe konuşulan her cümle tamamlandığında metin kutusuna aktarılır. "⏹ Durdur" denildiğinde o ana kadar söylenen son cümle de eklenir.
- **`.wav` Dosyasından Tanıma (Bonus):** "📂 .wav'dan Tanı" butonu ile seçilen ses dosyası metne dönüştürülür. 16 kHz dışındaki örnekleme hızları ve stereo dosyalar otomatik olarak 16 kHz mono'ya çevrilir. Mikrofon olmayan bilgisayarlarda da uygulama bu şekilde denenebilir.
- **Canlı Tahmin Göstergesi:** Konuşma devam ederken algılanan kelimeler anlık tahmin olarak gösterilir.
- **Hata ve Donanım Kontrolü:** Mikrofon bulunamadığında, mikrofon kaydı beklenmedik şekilde durduğunda, model klasörü eksik olduğunda veya geçersiz bir ses dosyası seçildiğinde uygulama çökmez; kullanıcıya anlaşılır bir hata mesajı gösterilir.
- **Zaman Damgalı Geçmiş (Bonus):** Tanınan her cümle, zaman damgası ve güven skoru (kelimelerin güven değerlerinin ortalaması) ile alt tablodaki geçmişe eklenir.
- **Metin Olarak Kaydetme (Bonus):** Konuşmadan üretilen metin "💾 Kaydet (.txt)" butonu ile bilgisayara kaydedilebilir.

### 3. Durum Geri Bildirimi
- Her iki sekmede de mevcut işlem renkli etiketlerle gösterilir: `● Okunuyor...`, `⏸ Duraklatıldı`, `⏳ Model hazırlanıyor...`, `🔴 Dinleniyor (Konuşun...)`, `📂 Dosya işleniyor...`, `○ Mikrofon Kapalı`.

---

## 📸 Ekran Görüntüleri

| Metin Okuma (TTS) Ekranı | Konuşma Tanıma (STT) ve Geçmiş |
|:---:|:---:|
| ![Ekran Görüntüsü 1](screenshots/ekran1.png) | ![Ekran Görüntüsü 2](screenshots/ekran2.png) |

---

## 🏗️ Nesne Tabanlı Mimari

```
YMH219-SpeechApp/
├── Models/
│   └── SpeechRecognitionLog.cs # Konuşma tanıma kaydı, zaman damgası ve güven skoru modeli
├── Services/
│   ├── TextToSpeechService.cs  # SpeechSynthesizer sarmalayıcısı, hız, ses ve oynatma yönetimi
│   └── SpeechToTextService.cs  # Vosk + NAudio: mikrofondan ve .wav dosyasından Türkçe tanıma
├── vosk-model/
│   └── vosk-model-small-tr-0.3/ # Türkçe Vosk konuşma tanıma modeli
├── screenshots/
│   ├── ekran1.png
│   └── ekran2.png
├── Form1.cs                    # Sekmeli form mantığı, olay bağlama ve UI thread senkronizasyonu
├── Form1.Designer.cs           # TTS ve STT arayüz kontrolleri ve TrackBar bileşenleri
├── Program.cs                  # Giriş noktası
├── YMH219_SpeechApp.csproj
└── YMH219_SpeechApp.sln
```

`SpeechToTextService` sınıfının dışarıya açtığı olaylar (`SpeechRecognized`, `SpeechHypothesized`, `ListeningStateChanged`, `ErrorOccurred`) değişmeden kaldığı için tanıma motorunun değiştirilmesi form kodunu etkilememiştir.

---

## 📝 Bilinen Sınırlamalar / Geliştirme Notları

- Küçük Türkçe model hızlıdır ancak gürültülü ortamda, hızlı konuşmada veya modelin sözlüğünde olmayan özel isimlerde hata yapabilir. Tanınan metinde noktalama ve büyük harf bulunmaz.
- Konuşma tanıma ilk kez başlatıldığında model belleğe yüklenir; bu birkaç saniye sürebilir.
- Mikrofondan metin gelmiyorsa Windows Ayarları > Gizlilik ve güvenlik > Mikrofon bölümünde masaüstü uygulamalarının mikrofona erişimine izin verildiğinden emin olun.
- Metin okuma `System.Speech` ile yapıldığı için yalnızca masaüstü (SAPI) sesleri listelenir. Windows'un yeni Türkçe sesi (ör. "Tolga") bu listede görünmeyebilir; bu durumda Türkçe metin yüklü İngilizce sesle okunur.

---

## 👤 Öğrenci Bilgileri

- **Adı Soyadı:** Birgül Göktürk
- **Öğrenci Numarası:** 250541094
- **Ders:** Nesne Tabanlı Programlama (YMH 219)
- **Dönem:** 2026-2027 Güz
