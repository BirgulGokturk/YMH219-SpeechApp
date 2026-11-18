namespace YMH219_SpeechApp.Models
{
    /// <summary>
    /// Mikrofon üzerinden tanınan her konuşma sonucunun detaylarını saklayan model sınıfı.
    /// </summary>
    public class SpeechRecognitionLog
    {
        public DateTime Timestamp { get; set; } = DateTime.Now;
        public string RecognizedText { get; set; } = string.Empty;
        public float Confidence { get; set; } // Güven skoru (0.00 - 1.00)

        public SpeechRecognitionLog() { }

        public SpeechRecognitionLog(string text, float confidence)
        {
            Timestamp = DateTime.Now;
            RecognizedText = text;
            Confidence = confidence;
        }

        public string ToFormattedString()
        {
            return $"[{Timestamp:HH:mm:ss}] (Güven: %{(Confidence * 100):0.0}) {RecognizedText}";
        }

        public override string ToString()
        {
            return ToFormattedString();
        }
    }
}
