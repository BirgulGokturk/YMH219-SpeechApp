using System.Text.Json;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;
using Vosk;
using YMH219_SpeechApp.Models;

namespace YMH219_SpeechApp.Services
{
    /// <summary>
    /// Mikrofondan veya .wav dosyasından gelen sesi metne dönüştüren (Speech-to-Text) servis.
    ///
    /// Tanıma için çevrimdışı çalışan Vosk kütüphanesi ve Türkçe modeli kullanılır.
    /// (Önceki System.Speech altyapısı Windows 11'in yeni sürümlerinde kaldırılan eski
    /// "Windows Konuşma Tanıma" motoruna bağlıydı ve Türkçeyi hiç desteklemiyordu.)
    /// Mikrofon kaydı NAudio ile yapılır.
    /// </summary>
    public class SpeechToTextService : IDisposable
    {
        // Vosk modeli 16 kHz, tek kanal (mono), 16 bit ses bekler
        private const int SampleRate = 16000;

        private readonly string _modelPath;
        private readonly object _recognizerLock = new();

        private Model? _model;
        private VoskRecognizer? _recognizer;
        private WaveInEvent? _waveIn;

        public bool IsListening { get; private set; } = false;

        public event Action<SpeechRecognitionLog>? SpeechRecognized;
        public event Action<string>? SpeechHypothesized;
        public event Action<bool>? ListeningStateChanged;
        public event Action<string>? ErrorOccurred;

        public SpeechToTextService(string? modelPath = null)
        {
            _modelPath = modelPath ?? Path.Combine(AppContext.BaseDirectory, "vosk-model", "vosk-model-small-tr-0.3");
        }

        /// <summary>
        /// Türkçe modeli ilk kullanımda belleğe yükler (yükleme birkaç saniye sürebilir).
        /// </summary>
        private void EnsureModelLoaded()
        {
            if (_model != null) return;

            if (!Directory.Exists(_modelPath) || !File.Exists(Path.Combine(_modelPath, "final.mdl")))
            {
                throw new DirectoryNotFoundException(
                    $"Türkçe konuşma tanıma modeli bulunamadı:\n{_modelPath}\n\n" +
                    "Proje klasöründeki 'vosk-model' klasörünün silinmediğinden emin olun ve projeyi yeniden derleyin.");
            }

            Vosk.Vosk.SetLogLevel(-1); // Vosk'un konsola yazdığı ayrıntılı günlükleri kapat
            _model = new Model(_modelPath);
        }

        /// <summary>
        /// Mikrofon dinlemesini başlatır.
        /// </summary>
        public void StartListening()
        {
            if (IsListening) return;

            try
            {
                EnsureModelLoaded();

                if (WaveInEvent.DeviceCount == 0)
                {
                    throw new InvalidOperationException("Bilgisayara bağlı bir mikrofon bulunamadı.");
                }

                _recognizer = new VoskRecognizer(_model!, SampleRate);
                _recognizer.SetWords(true); // kelime bazında güven skoru için

                _waveIn = new WaveInEvent
                {
                    WaveFormat = new WaveFormat(SampleRate, 16, 1),
                    BufferMilliseconds = 100
                };
                _waveIn.DataAvailable += WaveIn_DataAvailable;
                _waveIn.RecordingStopped += WaveIn_RecordingStopped;
                _waveIn.StartRecording();

                IsListening = true;
                ListeningStateChanged?.Invoke(true);
            }
            catch (Exception ex)
            {
                CleanupMicrophone();
                IsListening = false;
                ListeningStateChanged?.Invoke(false);
                ErrorOccurred?.Invoke(
                    $"Mikrofona erişilemedi veya konuşma tanıma başlatılamadı:\n{ex.Message}\n\n" +
                    "Mikrofonun bağlı olduğundan ve Windows Ayarları > Gizlilik ve güvenlik > Mikrofon bölümünde " +
                    "masaüstü uygulamalarının mikrofona erişimine izin verildiğinden emin olun.");
            }
        }

        /// <summary>
        /// Mikrofondan gelen her ses parçası tanıyıcıya verilir. Bir cümle tamamlandığında
        /// kesin sonuç, konuşma sürerken ara (tahmini) sonuç üretilir.
        /// Bu olay NAudio'nun arka plan thread'inde çalışır.
        /// </summary>
        private void WaveIn_DataAvailable(object? sender, WaveInEventArgs e)
        {
            lock (_recognizerLock)
            {
                if (_recognizer == null) return;

                if (_recognizer.AcceptWaveform(e.Buffer, e.BytesRecorded))
                {
                    RaiseFinalResult(_recognizer.Result());
                }
                else
                {
                    string partial = ReadJsonString(_recognizer.PartialResult(), "partial");
                    if (!string.IsNullOrWhiteSpace(partial))
                    {
                        SpeechHypothesized?.Invoke(partial);
                    }
                }
            }
        }

        private void WaveIn_RecordingStopped(object? sender, StoppedEventArgs e)
        {
            // Kayıt beklenmedik şekilde durduysa (ör. mikrofon çıkarıldı) kullanıcıya bildirilir
            if (e.Exception != null)
            {
                ErrorOccurred?.Invoke($"Mikrofon kaydı beklenmedik şekilde durdu:\n{e.Exception.Message}");
            }

            FinishListening();
        }

        /// <summary>
        /// Mikrofon dinlemesini durdurur; o ana kadar söylenen son cümle de metne aktarılır.
        /// </summary>
        public void StopListening()
        {
            if (!IsListening) return;

            try
            {
                _waveIn?.StopRecording(); // RecordingStopped olayı FinishListening'i çağırır
            }
            catch
            {
                FinishListening();
            }
        }

        private void FinishListening()
        {
            lock (_recognizerLock)
            {
                if (_recognizer != null)
                {
                    RaiseFinalResult(_recognizer.FinalResult());
                    _recognizer.Dispose();
                    _recognizer = null;
                }
            }

            CleanupMicrophone();

            if (IsListening)
            {
                IsListening = false;
                ListeningStateChanged?.Invoke(false);
            }
        }

        private void CleanupMicrophone()
        {
            if (_waveIn != null)
            {
                _waveIn.DataAvailable -= WaveIn_DataAvailable;
                _waveIn.RecordingStopped -= WaveIn_RecordingStopped;
                _waveIn.Dispose();
                _waveIn = null;
            }
        }

        /// <summary>
        /// Bir .wav ses dosyasını metne dönüştürür. Dosya farklı örnekleme hızında veya
        /// stereo ise otomatik olarak 16 kHz mono'ya çevrilir. Her tanınan cümle için
        /// SpeechRecognized olayı tetiklenir. Uzun dosyalarda arayüz donmasın diye arka planda çalışır.
        /// </summary>
        /// <returns>Tanınan cümle sayısı</returns>
        public Task<int> RecognizeWaveFileAsync(string filePath)
        {
            if (IsListening)
            {
                throw new InvalidOperationException("Mikrofon dinlenirken dosyadan tanıma yapılamaz. Önce dinlemeyi durdurun.");
            }

            return Task.Run(() =>
            {
                EnsureModelLoaded();

                using var reader = new WaveFileReader(filePath);
                ISampleProvider samples = reader.ToSampleProvider();

                if (samples.WaveFormat.Channels == 2)
                {
                    samples = new StereoToMonoSampleProvider(samples);
                }
                else if (samples.WaveFormat.Channels > 2)
                {
                    throw new NotSupportedException("Yalnızca mono veya stereo .wav dosyaları desteklenmektedir.");
                }

                if (samples.WaveFormat.SampleRate != SampleRate)
                {
                    samples = new WdlResamplingSampleProvider(samples, SampleRate);
                }

                var pcm16 = new SampleToWaveProvider16(samples);

                using var recognizer = new VoskRecognizer(_model!, SampleRate);
                recognizer.SetWords(true);

                int count = 0;
                byte[] buffer = new byte[8000];
                int bytesRead;
                while ((bytesRead = pcm16.Read(buffer, 0, buffer.Length)) > 0)
                {
                    if (recognizer.AcceptWaveform(buffer, bytesRead) && RaiseFinalResult(recognizer.Result()))
                    {
                        count++;
                    }
                }

                if (RaiseFinalResult(recognizer.FinalResult()))
                {
                    count++;
                }

                return count;
            });
        }

        /// <summary>
        /// Vosk'un JSON sonucunu okur; metin boş değilse SpeechRecognized olayını tetikler.
        /// Örnek sonuç: {"result":[{"conf":0.98,"word":"merhaba",...}], "text":"merhaba dünya"}
        /// Güven skoru, kelimelerin güven değerlerinin ortalamasıdır.
        /// </summary>
        private bool RaiseFinalResult(string json)
        {
            using var doc = JsonDocument.Parse(json);
            string text = doc.RootElement.TryGetProperty("text", out var textElement) ? textElement.GetString() ?? "" : "";
            if (string.IsNullOrWhiteSpace(text)) return false;

            float confidence = 1f;
            if (doc.RootElement.TryGetProperty("result", out var words) && words.GetArrayLength() > 0)
            {
                confidence = (float)words.EnumerateArray().Average(w => w.GetProperty("conf").GetDouble());
            }

            SpeechRecognized?.Invoke(new SpeechRecognitionLog(text, confidence));
            return true;
        }

        private static string ReadJsonString(string json, string property)
        {
            using var doc = JsonDocument.Parse(json);
            return doc.RootElement.TryGetProperty(property, out var value) ? value.GetString() ?? "" : "";
        }

        public void Dispose()
        {
            StopListening();
            CleanupMicrophone();
            lock (_recognizerLock)
            {
                _recognizer?.Dispose();
                _recognizer = null;
            }
            _model?.Dispose();
            _model = null;
        }
    }
}
