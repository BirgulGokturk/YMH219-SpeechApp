using System.Globalization;
using System.Speech.Recognition;
using YMH219_SpeechApp.Models;

namespace YMH219_SpeechApp.Services
{
    /// <summary>
    /// Mikrofondan gelen sesi metne dönüştüren (Speech-to-Text) servis.
    /// </summary>
    public class SpeechToTextService : IDisposable
    {
        private SpeechRecognitionEngine? _engine;

        public bool IsListening { get; private set; } = false;

        public event Action<SpeechRecognitionLog>? SpeechRecognized;
        public event Action<string>? SpeechHypothesized;
        public event Action<bool>? ListeningStateChanged;
        public event Action<string>? ErrorOccurred;

        public SpeechToTextService()
        {
        }

        /// <summary>
        /// Konuşma tanıma motorunu sistem diline göre hazırlar.
        /// </summary>
        private void InitializeEngine()
        {
            if (_engine != null) return;

            try
            {
                // Sistemde yüklü olan ilk geçerli konuşma tanıma dilini seç
                var installedRecognizers = SpeechRecognitionEngine.InstalledRecognizers();
                if (installedRecognizers.Count == 0)
                {
                    throw new InvalidOperationException("Sisteminizde yüklü bir konuşma tanıma motoru (Speech Recognition Engine) bulunamadı. Lütfen Windows Ayarları > Dil > Konuşma paketlerini kontrol ediniz.");
                }

                // Öncelikli olarak Türkçe veya İngilizce ara, yoksa ilkini seç
                var selectedInfo = installedRecognizers.FirstOrDefault(r => r.Culture.TwoLetterISOLanguageName.Equals("tr", StringComparison.OrdinalIgnoreCase))
                                   ?? installedRecognizers.FirstOrDefault(r => r.Culture.TwoLetterISOLanguageName.Equals("en", StringComparison.OrdinalIgnoreCase))
                                   ?? installedRecognizers[0];

                _engine = new SpeechRecognitionEngine(selectedInfo.Culture);

                // Serbest dikte grameri yükle
                var dictation = new DictationGrammar();
                _engine.LoadGrammar(dictation);

                // Olayları bağla
                _engine.SpeechRecognized += (s, e) =>
                {
                    if (e.Result != null && !string.IsNullOrWhiteSpace(e.Result.Text))
                    {
                        var log = new SpeechRecognitionLog(e.Result.Text, e.Result.Confidence);
                        SpeechRecognized?.Invoke(log);
                    }
                };

                _engine.SpeechHypothesized += (s, e) =>
                {
                    if (e.Result != null && !string.IsNullOrWhiteSpace(e.Result.Text))
                    {
                        SpeechHypothesized?.Invoke(e.Result.Text);
                    }
                };

                _engine.RecognizeCompleted += (s, e) =>
                {
                    if (IsListening)
                    {
                        // Sürekli dinleme için tekrar başlat
                        try { _engine.RecognizeAsync(RecognizeMode.Multiple); } catch { }
                    }
                };
            }
            catch (Exception ex)
            {
                _engine = null;
                throw new InvalidOperationException($"Konuşma tanıma servisi başlatılamadı: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Mikrofon dinlemesini başlatır.
        /// </summary>
        public void StartListening()
        {
            if (IsListening) return;

            try
            {
                InitializeEngine();

                if (_engine == null) return;

                // Varsayılan ses giriş cihazını ayarla
                _engine.SetInputToDefaultAudioDevice();
                _engine.RecognizeAsync(RecognizeMode.Multiple);

                IsListening = true;
                ListeningStateChanged?.Invoke(true);
            }
            catch (Exception ex)
            {
                IsListening = false;
                ListeningStateChanged?.Invoke(false);
                ErrorOccurred?.Invoke($"Mikrofona erişilemedi veya konuşma tanıma başlatılamadı:\n{ex.Message}\n\nLütfen mikrofonunuzun bağlı ve varsayılan ses giriş cihazı olarak ayarlı olduğundan emin olunuz.");
            }
        }

        /// <summary>
        /// Mikrofon dinlemesini durdurur.
        /// </summary>
        public void StopListening()
        {
            if (!IsListening) return;

            try
            {
                _engine?.RecognizeAsyncCancel();
            }
            catch { }

            IsListening = false;
            ListeningStateChanged?.Invoke(false);
        }

        public void Dispose()
        {
            StopListening();
            _engine?.Dispose();
            _engine = null;
        }
    }
}
