# YMH219 - Speech-to-Text ve Text-to-Speech Uygulaması

Bu proje, Fırat Üniversitesi **Nesne Tabanlı Programlama (YMH 219)** dersi kapsamında Windows Forms ortamında C# dili ve `System.Speech` kütüphanesi kullanılarak geliştirilmiş çift yönlü ses ve metin dönüştürme masaüstü uygulamasıdır.

---

## 📌 Projenin Amacı ve Kısa Açıklama

Uygulamanın amacı; kullanıcı tarafından girilen veya bir metin dosyasından yüklenen metinleri sesli olarak okutmak (Text-to-Speech), aynı zamanda mikrofondan alınan insan konuşmasını gerçek zamanlı olarak yazıya dökmektir (Speech-to-Text). Proje, Windows Forms üzerinde multimedya kütüphanelerinin entegrasyonu, asenkron ses akışı ve kullanıcı geri bildirimlerini nesne yönelimli mimariyle ele alır.

---

## 🛠️ Kullanılan Teknolojiler ve Kütüphaneler

- **Programlama Dili:** C# (.NET 10.0 / Windows Desktop SDK)
- **Konuşma Kütüphanesi:** `System.Speech` (Sürüm: 10.0.14)
  - `System.Speech.Synthesis.SpeechSynthesizer` (Metin Okuma Motoru)
  - `System.Speech.Recognition.SpeechRecognitionEngine` (Konuşma Tanıma Motoru)
- **Arayüz Çerçevesi:** Windows Forms (WinForms, TabControl, TrackBar, ListView, RichTextBox)
- **Sürüm Kontrolü:** Git & GitHub

---

## 🚀 Kurulum ve Çalıştırma Adımları

1. Proje dizinine gidin:
   ```bash
   cd YMH219-SpeechApp
   ```
2. Bağımlılıkları geri yükleyip projeyi çalıştırın:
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
  - Sistemde yüklü olan farklı sesler (Türkçe / İngilizce ses modelleri) ComboBox üzerinden seçilebilir.
  - Okuma hızı (-10 ile +10 aralığında) ve ses seviyesi (%0 - %100) TrackBar kontrolleri ile dinamik olarak ayarlanabilir.
- **Dosyadan Yükleme (Bonus):** "📂 Dosyadan Yükle (.txt)" butonu ile bilgisayardaki bir metin belgesi doğrudan okunmak üzere aktarılabilir.

### 2. Konuşma Tanıma (Speech-to-Text / STT)
- **Mikrofondan Metne Çeviri:** "🎙️ Dinlemeyi Başlat" butonu ile mikrofon dinlenir ve konuşulan cümleler anlık olarak metin kutusuna aktarılır.
- **Canlı Tahmin Göstergesi:** Konuşma devam ederken algılanan kelimeler anlık fısıltı tahmini (hypothesis) olarak kullanıcıya sunulur.
- **Hata ve Donanım Kontrolü:** Mikrofon takılı olmadığında veya konuşma tanıma motoruna erişilemediğinde uygulamanın çökmesi engellenir ve kullanıcıya anlaşılır hata diyaloğu gösterilir.
- **Zaman Damgalı Geçmiş (Bonus):** Tanınan her konuşma, zaman damgası ve motorun güven skoru (% Confidence) ile birlikte alt tablodaki geçmişe kaydedilir.
- **Metin Olarak Kaydetme (Bonus):** Konuşmadan üretilen metin "💾 Metni Kaydet (.txt)" butonu ile doğrudan bilgisayara kaydedilebilir.

### 3. Durum Geri Bildirimi
- Her iki sekmede de mevcut işlem açık ve renkli etiketlerle (`● Okunuyor...`, `⏸ Duraklatıldı`, `🔴 Dinleniyor... (Konuşun)`, `○ Mikrofon Kapalı`) kullanıcıya bildirilir.

---

## 📸 Ekran Görüntüleri

<!-- Buraya uygulamanın ekran görüntülerini ekleyebilirsiniz (screenshots klasörüne ekran1.png ve ekran2.png olarak kaydedebilirsiniz) -->

| Metin Okuma (TTS) Ekranı | Konuşma Tanıma (STT) ve Geçmiş |
|:---:|:---:|
| ![Ekran Görüntüsü 1](screenshots/ekran1.png) | ![Ekran Görüntüsü 2](screenshots/ekran2.png) |

*(Not: `screenshots/` klasörüne `ekran1.png` ve `ekran2.png` isimli ekran görüntülerinizi eklediğinizde yukarıdaki tabloda otomatik olarak görünecektir.)*

---

## 🏗️ Nesne Tabanlı Mimari

```
YMH219-SpeechApp/
├── Models/
│   └── SpeechRecognitionLog.cs # Konuşma tanıma kaydı, zaman damgası ve güven skoru modeli
├── Services/
│   ├── TextToSpeechService.cs  # SpeechSynthesizer sarmalayıcısı, hız, ses ve oynatma yönetimi
│   └── SpeechToTextService.cs  # SpeechRecognitionEngine sarmalayıcısı ve mikrofon hata kontrolü
├── screenshots/
│   └── .gitkeep                # Ekran görüntüleri klasörü
├── Form1.cs                    # Sekmeli form mantığı, olay bağlama ve UI thread senkronizasyonu
├── Form1.Designer.cs           # TTS ve STT arayüz kontrolleri ve TrackBar bileşenleri
├── Program.cs                  # Giriş noktası
├── YMH219_SpeechApp.csproj
└── YMH219_SpeechApp.sln
```

---

## 📝 Bilinen Sınırlamalar / Geliştirme Notları

- Konuşma tanıma başarısı, Windows işletim sisteminde yüklü olan konuşma tanıma dil paketlerine (Türkçe / İngilizce) ve mikrofon kalitesine bağlıdır.
- Windows Ayarları > Zaman ve Dil > Konuşma menüsünden Türkçe konuşma paketinin kurulu olması önerilir.

---

## 👤 Öğrenci Bilgileri

- **Adı Soyadı:** Birgül Göktürk
- **Öğrenci Numarası:** 250541094
- **Ders:** Nesne Tabanlı Programlama (YMH 219)
- **Dönem:** 2026-2027 Güz
