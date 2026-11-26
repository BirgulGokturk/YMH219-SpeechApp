using System.Speech.Synthesis;

namespace YMH219_SpeechApp.Services
{
    /// <summary>
    /// Metni sese dönüştüren (Text-to-Speech) ve oynatma kontrollerini yöneten servis.
    /// </summary>
    public class TextToSpeechService : IDisposable
    {
        private readonly SpeechSynthesizer _synthesizer;

        public SynthesizerState State => _synthesizer.State;

        public event EventHandler<SpeakStartedEventArgs>? SpeakStarted;
        public event EventHandler<SpeakCompletedEventArgs>? SpeakCompleted;
        public event EventHandler<StateChangedEventArgs>? StateChanged;

        public TextToSpeechService()
        {
            _synthesizer = new SpeechSynthesizer();
            _synthesizer.SpeakStarted += (s, e) => SpeakStarted?.Invoke(this, e);
            _synthesizer.SpeakCompleted += (s, e) => SpeakCompleted?.Invoke(this, e);
            _synthesizer.StateChanged += (s, e) => StateChanged?.Invoke(this, e);
        }

        /// <summary>
        /// Sistemde yüklü olan tüm seslerin adlarını listeler.
        /// </summary>
        public List<string> GetInstalledVoices()
        {
            return _synthesizer.GetInstalledVoices()
                .Where(v => v.Enabled)
                .Select(v => v.VoiceInfo.Name)
                .ToList();
        }

        /// <summary>
        /// Kullanılacak sesi seçer.
        /// </summary>
        public void SelectVoice(string voiceName)
        {
            try
            {
                _synthesizer.SelectVoice(voiceName);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Ses seçilemedi: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Okuma hızını ayarlar (-10 ile +10 arası).
        /// </summary>
        public void SetRate(int rate)
        {
            _synthesizer.Rate = Math.Clamp(rate, -10, 10);
        }

        /// <summary>
        /// Ses seviyesini ayarlar (0 ile 100 arası).
        /// </summary>
        public void SetVolume(int volume)
        {
            _synthesizer.Volume = Math.Clamp(volume, 0, 100);
        }

        /// <summary>
        /// Verilen metni asenkron olarak seslendirir.
        /// </summary>
        public void SpeakAsync(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return;

            // Eğer duraklatılmışsa önce devam ettir
            if (_synthesizer.State == SynthesizerState.Paused)
            {
                _synthesizer.Resume();
            }

            // Halihazırda konuşuyorsa önce temizle
            if (_synthesizer.State == SynthesizerState.Speaking)
            {
                _synthesizer.SpeakAsyncCancelAll();
            }

            _synthesizer.SpeakAsync(text);
        }

        /// <summary>
        /// Seslendirmeyi duraklatır.
        /// </summary>
        public void Pause()
        {
            if (_synthesizer.State == SynthesizerState.Speaking)
            {
                _synthesizer.Pause();
            }
        }

        /// <summary>
        /// Duraklatılmış seslendirmeyi devam ettirir.
        /// </summary>
        public void Resume()
        {
            if (_synthesizer.State == SynthesizerState.Paused)
            {
                _synthesizer.Resume();
            }
        }

        /// <summary>
        /// Seslendirmeyi tamamen durdurur.
        /// </summary>
        public void Stop()
        {
            // Duraklatılmış bir seslendirme iptal edilse bile motor "Paused" durumunda kalıyordu;
            // bu yüzden önce devam ettirilir, sonra iptal edilir
            if (_synthesizer.State == SynthesizerState.Paused)
            {
                _synthesizer.Resume();
            }
            _synthesizer.SpeakAsyncCancelAll();
        }

        public void Dispose()
        {
            _synthesizer.Dispose();
        }
    }
}
