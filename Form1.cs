using System.Speech.Synthesis;
using YMH219_SpeechApp.Models;
using YMH219_SpeechApp.Services;

namespace YMH219_SpeechApp;

public partial class Form1 : Form
{
    private readonly TextToSpeechService _tts = new();
    private readonly SpeechToTextService _stt = new();
    private readonly List<SpeechRecognitionLog> _sttLogs = new();

    public Form1()
    {
        InitializeComponent();

        SetupTtsEvents();
        SetupSttEvents();
        LoadInstalledVoices();
    }

    #region Text-to-Speech (TTS) Mantığı

    private void SetupTtsEvents()
    {
        _tts.SpeakStarted += (s, e) =>
        {
            if (IsDisposed) return;
            BeginInvoke(() =>
            {
                lblTtsStatus.Text = "Durum: ● Metin seslendiriliyor...";
                lblTtsStatus.ForeColor = Color.DarkGreen;
                btnSpeak.Enabled = false;
                btnPause.Enabled = true;
                btnResume.Enabled = false;
                btnStop.Enabled = true;
            });
        };

        _tts.SpeakCompleted += (s, e) =>
        {
            if (IsDisposed) return;
            BeginInvoke(() =>
            {
                // Durdur ile iptal edilen seslendirme de bu olayı tetikler; o durumda "tamamlandı" yazılmaz
                if (e.Cancelled)
                {
                    lblTtsStatus.Text = "Durum: ⏹ Seslendirme durduruldu";
                    lblTtsStatus.ForeColor = Color.DarkRed;
                }
                else
                {
                    lblTtsStatus.Text = "Durum: ○ Seslendirme tamamlandı (Beklemede)";
                    lblTtsStatus.ForeColor = Color.DarkSlateGray;
                }
                btnSpeak.Enabled = true;
                btnPause.Enabled = false;
                btnResume.Enabled = false;
                btnStop.Enabled = false;
            });
        };

        _tts.StateChanged += (s, e) =>
        {
            if (IsDisposed) return;
            BeginInvoke(() =>
            {
                if (e.State == SynthesizerState.Paused)
                {
                    lblTtsStatus.Text = "Durum: ⏸ Seslendirme duraklatıldı";
                    lblTtsStatus.ForeColor = Color.DarkGoldenrod;
                    btnPause.Enabled = false;
                    btnResume.Enabled = true;
                }
                else if (e.State == SynthesizerState.Speaking)
                {
                    // "Devam Et" sonrası etiket "duraklatıldı" olarak kalıyordu
                    lblTtsStatus.Text = "Durum: ● Metin seslendiriliyor...";
                    lblTtsStatus.ForeColor = Color.DarkGreen;
                    btnPause.Enabled = true;
                    btnResume.Enabled = false;
                }
                else if (e.State == SynthesizerState.Ready)
                {
                    // Durum metnini SpeakCompleted yazar ("tamamlandı" veya "durduruldu"); burada yalnızca butonlar güncellenir
                    btnSpeak.Enabled = true;
                    btnPause.Enabled = false;
                    btnResume.Enabled = false;
                    btnStop.Enabled = false;
                }
            });
        };
    }

    private void LoadInstalledVoices()
    {
        try
        {
            var voices = _tts.GetInstalledVoices();
            cmbVoices.Items.Clear();
            foreach (var voice in voices)
            {
                cmbVoices.Items.Add(voice);
            }

            if (cmbVoices.Items.Count > 0)
            {
                cmbVoices.SelectedIndex = 0;
            }
        }
        catch (Exception ex)
        {
            lblTtsStatus.Text = $"Sesler yüklenirken uyarı: {ex.Message}";
        }
    }

    private void BtnSpeak_Click(object? sender, EventArgs e)
    {
        string text = rtbTtsInput.Text.Trim();
        if (string.IsNullOrEmpty(text))
        {
            MessageBox.Show("Lütfen seslendirilecek bir metin giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        _tts.SpeakAsync(text);
    }

    private void BtnPause_Click(object? sender, EventArgs e)
    {
        _tts.Pause();
    }

    private void BtnResume_Click(object? sender, EventArgs e)
    {
        _tts.Resume();
    }

    private void BtnStop_Click(object? sender, EventArgs e)
    {
        _tts.Stop();
        btnSpeak.Enabled = true;
        btnPause.Enabled = false;
        btnResume.Enabled = false;
        btnStop.Enabled = false;
        lblTtsStatus.Text = "Durum: ⏹ Seslendirme durduruldu";
        lblTtsStatus.ForeColor = Color.DarkRed;
    }

    private void BtnClearTts_Click(object? sender, EventArgs e)
    {
        _tts.Stop();
        rtbTtsInput.Clear();
    }

    private void BtnLoadText_Click(object? sender, EventArgs e)
    {
        using var ofd = new OpenFileDialog
        {
            Filter = "Metin Dosyaları (*.txt)|*.txt|Tüm Dosyalar (*.*)|*.*",
            Title = "Seslendirilecek Metin Dosyasını Seçin"
        };

        if (ofd.ShowDialog() == DialogResult.OK)
        {
            try
            {
                string content = File.ReadAllText(ofd.FileName);
                rtbTtsInput.Text = content;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Dosya okunamadı: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    private void CmbVoices_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (cmbVoices.SelectedItem is string voiceName)
        {
            try
            {
                _tts.SelectVoice(voiceName);
            }
            catch { }
        }
    }

    private void TbRate_Scroll(object? sender, EventArgs e)
    {
        _tts.SetRate(tbRate.Value);
        lblRateVal.Text = tbRate.Value switch
        {
            0 => "Normal",
            > 0 => $"+{tbRate.Value} (Hızlı)",
            _ => $"{tbRate.Value} (Yavaş)"
        };
    }

    private void TbVolume_Scroll(object? sender, EventArgs e)
    {
        _tts.SetVolume(tbVolume.Value);
        lblVolumeVal.Text = $"%{tbVolume.Value}";
    }

    #endregion

    #region Speech-to-Text (STT) Mantığı

    private void SetupSttEvents()
    {
        _stt.SpeechRecognized += log =>
        {
            if (IsDisposed) return;
            BeginInvoke(() =>
            {
                _sttLogs.Add(log);

                // Ana metin kutusuna ekle
                if (!string.IsNullOrWhiteSpace(rtbSttOutput.Text))
                {
                    rtbSttOutput.AppendText(" ");
                }
                rtbSttOutput.AppendText(log.RecognizedText);
                rtbSttOutput.ScrollToCaret();

                // Geçmiş tablosuna ekle
                var lvi = new ListViewItem(log.Timestamp.ToString("HH:mm:ss"));
                lvi.SubItems.Add($"%{(log.Confidence * 100):0.0}");
                lvi.SubItems.Add(log.RecognizedText);
                lvwSttHistory.Items.Insert(0, lvi);

                lblLiveHypothesis.Text = $"Son algılanan: \"{log.RecognizedText}\"";
            });
        };

        _stt.SpeechHypothesized += partial =>
        {
            if (IsDisposed) return;
            BeginInvoke(() =>
            {
                lblLiveHypothesis.Text = $"Algılanıyor (tahmin): \"{partial}\"...";
            });
        };

        _stt.ListeningStateChanged += isListening =>
        {
            if (IsDisposed) return;
            BeginInvoke(() =>
            {
                btnStartListening.Enabled = !isListening;
                btnStopListening.Enabled = isListening;
                btnRecognizeFile.Enabled = !isListening;

                if (isListening)
                {
                    lblSttStatus.Text = "🔴 DİNLENİYOR (Konuşun...)";
                    lblSttStatus.BackColor = Color.FromArgb(255, 235, 235);
                    lblSttStatus.ForeColor = Color.DarkRed;
                    lblLiveHypothesis.Text = "Dinleniyor, lütfen mikrofona doğru konuşun...";
                }
                else
                {
                    lblSttStatus.Text = "○ MİKROFON KAPALI";
                    lblSttStatus.BackColor = Color.FromArgb(235, 235, 235);
                    lblSttStatus.ForeColor = Color.DimGray;
                    lblLiveHypothesis.Text = "Dinleme durduruldu.";
                }
            });
        };

        _stt.ErrorOccurred += err =>
        {
            if (IsDisposed) return;
            BeginInvoke(() =>
            {
                MessageBox.Show(err, "Mikrofon / Konuşma Tanıma Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            });
        };
    }

    private void BtnStartListening_Click(object? sender, EventArgs e)
    {
        // Türkçe model ilk kullanımda belleğe yüklenir; bu birkaç saniye sürebilir
        ShowModelLoadingHint();
        _stt.StartListening();
        Cursor = Cursors.Default;
    }

    private void BtnStopListening_Click(object? sender, EventArgs e)
    {
        _stt.StopListening();
    }

    /// <summary>
    /// Seçilen .wav ses dosyasını metne dönüştürür. Tanınan cümleler mikrofonla tanımadaki gibi
    /// metin alanına ve geçmiş tablosuna eklenir (SpeechRecognized olayı üzerinden).
    /// </summary>
    private async void BtnRecognizeFile_Click(object? sender, EventArgs e)
    {
        using var ofd = new OpenFileDialog
        {
            Filter = "WAV Ses Dosyası (*.wav)|*.wav",
            Title = "Metne Dönüştürülecek Ses Dosyasını Seçin"
        };

        if (ofd.ShowDialog() != DialogResult.OK) return;

        string fileName = Path.GetFileName(ofd.FileName);
        SetFileRecognitionState(true, fileName);
        ShowModelLoadingHint();

        try
        {
            int count = await _stt.RecognizeWaveFileAsync(ofd.FileName);
            lblLiveHypothesis.Text = count > 0
                ? $"'{fileName}' dosyasından {count} cümle tanındı."
                : $"'{fileName}' dosyasında tanınabilen bir konuşma bulunamadı.";
        }
        catch (Exception ex)
        {
            lblLiveHypothesis.Text = "Dosya işlenemedi.";
            MessageBox.Show(
                $"Ses dosyası metne dönüştürülemedi:\n{ex.Message}\n\nDosyanın geçerli bir .wav (PCM) ses dosyası olduğundan emin olun.",
                "Dosyadan Tanıma Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        finally
        {
            Cursor = Cursors.Default;
            SetFileRecognitionState(false);
        }
    }

    private void SetFileRecognitionState(bool isBusy, string fileName = "")
    {
        btnRecognizeFile.Enabled = !isBusy;
        btnStartListening.Enabled = !isBusy;

        if (isBusy)
        {
            lblSttStatus.Text = "📂 DOSYA İŞLENİYOR...";
            lblSttStatus.BackColor = Color.FromArgb(235, 232, 255);
            lblSttStatus.ForeColor = Color.SlateBlue;
            lblLiveHypothesis.Text = $"'{fileName}' metne dönüştürülüyor...";
        }
        else
        {
            lblSttStatus.Text = "○ MİKROFON KAPALI";
            lblSttStatus.BackColor = Color.FromArgb(235, 235, 235);
            lblSttStatus.ForeColor = Color.DimGray;
        }
    }

    private void ShowModelLoadingHint()
    {
        Cursor = Cursors.WaitCursor;
        if (!lblSttStatus.Text.StartsWith("📂"))
        {
            lblSttStatus.Text = "⏳ Model hazırlanıyor...";
        }
        lblSttStatus.Refresh();
    }

    private void BtnClearStt_Click(object? sender, EventArgs e)
    {
        rtbSttOutput.Clear();
        lvwSttHistory.Items.Clear();
        _sttLogs.Clear();
        lblLiveHypothesis.Text = "Metin temizlendi.";
    }

    private void BtnSaveStt_Click(object? sender, EventArgs e)
    {
        string text = rtbSttOutput.Text.Trim();
        if (string.IsNullOrEmpty(text))
        {
            MessageBox.Show("Kaydedilecek herhangi bir konuşma metni bulunmamaktadır.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var sfd = new SaveFileDialog
        {
            Filter = "Metin Dosyası (*.txt)|*.txt|Tüm Dosyalar (*.*)|*.*",
            FileName = $"KonusmaMetni_{DateTime.Now:yyyyMMdd_HHmmss}.txt",
            Title = "Dönüştürülen Konuşma Metnini Kaydet"
        };

        if (sfd.ShowDialog() == DialogResult.OK)
        {
            try
            {
                File.WriteAllText(sfd.FileName, text);
                MessageBox.Show($"Metin başarıyla kaydedildi:\n{sfd.FileName}", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Dosya kaydedilemedi: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    #endregion

    private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
    {
        _tts.Dispose();
        _stt.Dispose();
    }
}
