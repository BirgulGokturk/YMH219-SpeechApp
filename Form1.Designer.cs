namespace YMH219_SpeechApp;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;

    private System.Windows.Forms.TabControl tabControl;
    private System.Windows.Forms.TabPage tabTts;
    private System.Windows.Forms.TabPage tabStt;

    // --- TTS Bileşenleri ---
    private System.Windows.Forms.Panel pnlTtsTop;
    private System.Windows.Forms.Label lblTtsStatus;
    private System.Windows.Forms.RichTextBox rtbTtsInput;
    private System.Windows.Forms.Panel pnlTtsControls;
    private System.Windows.Forms.Button btnSpeak;
    private System.Windows.Forms.Button btnPause;
    private System.Windows.Forms.Button btnResume;
    private System.Windows.Forms.Button btnStop;
    private System.Windows.Forms.Button btnClearTts;
    private System.Windows.Forms.Button btnLoadText;

    private System.Windows.Forms.GroupBox grpTtsSettings;
    private System.Windows.Forms.Label lblVoice;
    private System.Windows.Forms.ComboBox cmbVoices;
    private System.Windows.Forms.Label lblRate;
    private System.Windows.Forms.TrackBar tbRate;
    private System.Windows.Forms.Label lblRateVal;
    private System.Windows.Forms.Label lblVolume;
    private System.Windows.Forms.TrackBar tbVolume;
    private System.Windows.Forms.Label lblVolumeVal;

    // --- STT Bileşenleri ---
    private System.Windows.Forms.Panel pnlSttTop;
    private System.Windows.Forms.FlowLayoutPanel flowSttButtons;
    private System.Windows.Forms.Button btnRecognizeFile;
    private System.Windows.Forms.Button btnStartListening;
    private System.Windows.Forms.Button btnStopListening;
    private System.Windows.Forms.Button btnClearStt;
    private System.Windows.Forms.Button btnSaveStt;
    private System.Windows.Forms.Label lblSttStatus;

    private System.Windows.Forms.SplitContainer splitStt;
    private System.Windows.Forms.GroupBox grpSttText;
    private System.Windows.Forms.RichTextBox rtbSttOutput;
    private System.Windows.Forms.Label lblLiveHypothesis;

    private System.Windows.Forms.GroupBox grpSttHistory;
    private System.Windows.Forms.ListView lvwSttHistory;
    private System.Windows.Forms.ColumnHeader colSttTime;
    private System.Windows.Forms.ColumnHeader colSttConfidence;
    private System.Windows.Forms.ColumnHeader colSttText;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        tabControl = new System.Windows.Forms.TabControl();
        tabTts = new System.Windows.Forms.TabPage();
        tabStt = new System.Windows.Forms.TabPage();

        // TTS
        pnlTtsTop = new System.Windows.Forms.Panel();
        lblTtsStatus = new System.Windows.Forms.Label();
        rtbTtsInput = new System.Windows.Forms.RichTextBox();
        pnlTtsControls = new System.Windows.Forms.Panel();
        btnSpeak = new System.Windows.Forms.Button();
        btnPause = new System.Windows.Forms.Button();
        btnResume = new System.Windows.Forms.Button();
        btnStop = new System.Windows.Forms.Button();
        btnClearTts = new System.Windows.Forms.Button();
        btnLoadText = new System.Windows.Forms.Button();

        grpTtsSettings = new System.Windows.Forms.GroupBox();
        lblVoice = new System.Windows.Forms.Label();
        cmbVoices = new System.Windows.Forms.ComboBox();
        lblRate = new System.Windows.Forms.Label();
        tbRate = new System.Windows.Forms.TrackBar();
        lblRateVal = new System.Windows.Forms.Label();
        lblVolume = new System.Windows.Forms.Label();
        tbVolume = new System.Windows.Forms.TrackBar();
        lblVolumeVal = new System.Windows.Forms.Label();

        // STT
        pnlSttTop = new System.Windows.Forms.Panel();
        flowSttButtons = new System.Windows.Forms.FlowLayoutPanel();
        btnRecognizeFile = new System.Windows.Forms.Button();
        btnStartListening = new System.Windows.Forms.Button();
        btnStopListening = new System.Windows.Forms.Button();
        btnClearStt = new System.Windows.Forms.Button();
        btnSaveStt = new System.Windows.Forms.Button();
        lblSttStatus = new System.Windows.Forms.Label();

        splitStt = new System.Windows.Forms.SplitContainer();
        grpSttText = new System.Windows.Forms.GroupBox();
        rtbSttOutput = new System.Windows.Forms.RichTextBox();
        lblLiveHypothesis = new System.Windows.Forms.Label();

        grpSttHistory = new System.Windows.Forms.GroupBox();
        lvwSttHistory = new System.Windows.Forms.ListView();
        colSttTime = new System.Windows.Forms.ColumnHeader();
        colSttConfidence = new System.Windows.Forms.ColumnHeader();
        colSttText = new System.Windows.Forms.ColumnHeader();

        tabControl.SuspendLayout();
        tabTts.SuspendLayout();
        pnlTtsTop.SuspendLayout();
        pnlTtsControls.SuspendLayout();
        grpTtsSettings.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)tbRate).BeginInit();
        ((System.ComponentModel.ISupportInitialize)tbVolume).BeginInit();

        tabStt.SuspendLayout();
        pnlSttTop.SuspendLayout();
        flowSttButtons.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)splitStt).BeginInit();
        splitStt.Panel1.SuspendLayout();
        splitStt.Panel2.SuspendLayout();
        splitStt.SuspendLayout();
        grpSttText.SuspendLayout();
        grpSttHistory.SuspendLayout();
        SuspendLayout();

        // 
        // tabControl
        // 
        tabControl.Controls.Add(tabTts);
        tabControl.Controls.Add(tabStt);
        tabControl.Dock = DockStyle.Fill;
        tabControl.Font = new Font("Segoe UI", 9.5F);
        tabControl.Location = new Point(0, 0);
        tabControl.Name = "tabControl";
        tabControl.SelectedIndex = 0;
        tabControl.Size = new Size(884, 581);
        tabControl.TabIndex = 0;

        // ==========================================
        // TAB 1: METİN OKUMA (TEXT-TO-SPEECH)
        // ==========================================
        tabTts.Controls.Add(rtbTtsInput);
        tabTts.Controls.Add(grpTtsSettings);
        tabTts.Controls.Add(pnlTtsControls);
        tabTts.Controls.Add(pnlTtsTop);
        tabTts.Location = new Point(4, 25);
        tabTts.Name = "tabTts";
        tabTts.Padding = new Padding(6);
        tabTts.Size = new Size(876, 552);
        tabTts.Text = "🗣️ Metin Okuma (Text-to-Speech)";
        tabTts.UseVisualStyleBackColor = true;

        // pnlTtsTop
        pnlTtsTop.BackColor = Color.FromArgb(245, 248, 250);
        pnlTtsTop.BorderStyle = BorderStyle.FixedSingle;
        pnlTtsTop.Controls.Add(lblTtsStatus);
        pnlTtsTop.Dock = DockStyle.Top;
        pnlTtsTop.Location = new Point(6, 6);
        pnlTtsTop.Name = "pnlTtsTop";
        pnlTtsTop.Size = new Size(864, 40);

        lblTtsStatus.Dock = DockStyle.Fill;
        lblTtsStatus.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblTtsStatus.ForeColor = Color.DarkSlateGray;
        lblTtsStatus.Location = new Point(0, 0);
        lblTtsStatus.Name = "lblTtsStatus";
        lblTtsStatus.Padding = new Padding(8, 0, 0, 0);
        lblTtsStatus.Size = new Size(862, 38);
        lblTtsStatus.Text = "Durum: Beklemede (Okunacak metni giriniz)";
        lblTtsStatus.TextAlign = ContentAlignment.MiddleLeft;

        // rtbTtsInput
        rtbTtsInput.BackColor = Color.White;
        rtbTtsInput.Dock = DockStyle.Fill;
        rtbTtsInput.Font = new Font("Segoe UI", 10.5F);
        rtbTtsInput.Location = new Point(6, 46);
        rtbTtsInput.Name = "rtbTtsInput";
        rtbTtsInput.ScrollBars = RichTextBoxScrollBars.Vertical;
        rtbTtsInput.Size = new Size(864, 336);
        rtbTtsInput.Text = "Merhaba! Bu uygulama Nesne Tabanlı Programlama dersi için geliştirilmiş Text-to-Speech ve Speech-to-Text uygulamasıdır.";

        // grpTtsSettings
        grpTtsSettings.BackColor = Color.FromArgb(250, 250, 250);
        grpTtsSettings.Controls.Add(lblVoice);
        grpTtsSettings.Controls.Add(cmbVoices);
        grpTtsSettings.Controls.Add(lblRate);
        grpTtsSettings.Controls.Add(tbRate);
        grpTtsSettings.Controls.Add(lblRateVal);
        grpTtsSettings.Controls.Add(lblVolume);
        grpTtsSettings.Controls.Add(tbVolume);
        grpTtsSettings.Controls.Add(lblVolumeVal);
        grpTtsSettings.Dock = DockStyle.Bottom;
        grpTtsSettings.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        grpTtsSettings.Location = new Point(6, 382);
        grpTtsSettings.Name = "grpTtsSettings";
        grpTtsSettings.Size = new Size(864, 110);
        grpTtsSettings.Text = "⚙️ Ses Ayarları (Ses Tonu, Hız ve Düzey)";

        // Kontroller, etiketler ekran ölçeği büyüdüğünde (%125) kesilmesin diye etiketlerden biraz uzağa yerleştirildi
        lblVoice.AutoSize = true;
        lblVoice.Location = new Point(15, 28);
        lblVoice.Name = "lblVoice";
        lblVoice.Size = new Size(65, 15);
        lblVoice.Text = "Sistem Sesi:";

        cmbVoices.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbVoices.Font = new Font("Segoe UI", 9F);
        cmbVoices.Location = new Point(110, 25);
        cmbVoices.Name = "cmbVoices";
        cmbVoices.Size = new Size(215, 23);
        cmbVoices.SelectedIndexChanged += CmbVoices_SelectedIndexChanged;

        lblRate.AutoSize = true;
        lblRate.Location = new Point(345, 28);
        lblRate.Name = "lblRate";
        lblRate.Size = new Size(68, 15);
        lblRate.Text = "Okuma Hızı:";

        tbRate.LargeChange = 2;
        tbRate.Location = new Point(440, 22);
        tbRate.Maximum = 10;
        tbRate.Minimum = -10;
        tbRate.Name = "tbRate";
        tbRate.Size = new Size(150, 45);
        tbRate.Value = 0;
        tbRate.Scroll += TbRate_Scroll;

        lblRateVal.AutoSize = true;
        lblRateVal.Font = new Font("Segoe UI", 9F);
        lblRateVal.Location = new Point(595, 28);
        lblRateVal.Name = "lblRateVal";
        lblRateVal.Size = new Size(42, 15);
        lblRateVal.Text = "Normal";

        lblVolume.AutoSize = true;
        lblVolume.Location = new Point(15, 70);
        lblVolume.Name = "lblVolume";
        lblVolume.Size = new Size(67, 15);
        lblVolume.Text = "Ses Seviyesi:";

        tbVolume.LargeChange = 10;
        tbVolume.Location = new Point(110, 65);
        tbVolume.Maximum = 100;
        tbVolume.Name = "tbVolume";
        tbVolume.Size = new Size(215, 45);
        tbVolume.TickFrequency = 10;
        tbVolume.Value = 100;
        tbVolume.Scroll += TbVolume_Scroll;

        lblVolumeVal.AutoSize = true;
        lblVolumeVal.Font = new Font("Segoe UI", 9F);
        lblVolumeVal.Location = new Point(330, 70);
        lblVolumeVal.Name = "lblVolumeVal";
        lblVolumeVal.Size = new Size(35, 15);
        lblVolumeVal.Text = "%100";

        // pnlTtsControls
        pnlTtsControls.BackColor = Color.FromArgb(245, 248, 250);
        pnlTtsControls.BorderStyle = BorderStyle.FixedSingle;
        pnlTtsControls.Controls.Add(btnSpeak);
        pnlTtsControls.Controls.Add(btnPause);
        pnlTtsControls.Controls.Add(btnResume);
        pnlTtsControls.Controls.Add(btnStop);
        pnlTtsControls.Controls.Add(btnClearTts);
        pnlTtsControls.Controls.Add(btnLoadText);
        pnlTtsControls.Dock = DockStyle.Bottom;
        pnlTtsControls.Location = new Point(6, 492);
        pnlTtsControls.Name = "pnlTtsControls";
        pnlTtsControls.Size = new Size(864, 54);

        btnSpeak.BackColor = Color.FromArgb(46, 139, 87);
        btnSpeak.FlatStyle = FlatStyle.Flat;
        btnSpeak.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnSpeak.ForeColor = Color.White;
        btnSpeak.Location = new Point(12, 10);
        btnSpeak.Name = "btnSpeak";
        btnSpeak.Size = new Size(110, 32);
        btnSpeak.Text = "▶ Seslendir";
        btnSpeak.UseVisualStyleBackColor = false;
        btnSpeak.Click += BtnSpeak_Click;

        btnPause.BackColor = Color.FromArgb(218, 165, 32);
        btnPause.Enabled = false;
        btnPause.FlatStyle = FlatStyle.Flat;
        btnPause.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnPause.ForeColor = Color.White;
        btnPause.Location = new Point(128, 10);
        btnPause.Name = "btnPause";
        btnPause.Size = new Size(95, 32);
        btnPause.Text = "⏸ Duraklat";
        btnPause.UseVisualStyleBackColor = false;
        btnPause.Click += BtnPause_Click;

        btnResume.BackColor = Color.FromArgb(70, 130, 180);
        btnResume.Enabled = false;
        btnResume.FlatStyle = FlatStyle.Flat;
        btnResume.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnResume.ForeColor = Color.White;
        btnResume.Location = new Point(229, 10);
        btnResume.Name = "btnResume";
        btnResume.Size = new Size(95, 32);
        btnResume.Text = "▶ Devam Et";
        btnResume.UseVisualStyleBackColor = false;
        btnResume.Click += BtnResume_Click;

        btnStop.BackColor = Color.FromArgb(205, 92, 92);
        btnStop.Enabled = false;
        btnStop.FlatStyle = FlatStyle.Flat;
        btnStop.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnStop.ForeColor = Color.White;
        btnStop.Location = new Point(330, 10);
        btnStop.Name = "btnStop";
        btnStop.Size = new Size(90, 32);
        btnStop.Text = "⏹ Durdur";
        btnStop.UseVisualStyleBackColor = false;
        btnStop.Click += BtnStop_Click;

        btnClearTts.BackColor = Color.FromArgb(240, 240, 240);
        btnClearTts.FlatStyle = FlatStyle.Flat;
        btnClearTts.Font = new Font("Segoe UI", 9F);
        btnClearTts.Location = new Point(426, 10);
        btnClearTts.Name = "btnClearTts";
        btnClearTts.Size = new Size(90, 32);
        btnClearTts.Text = "🗑 Temizle";
        btnClearTts.UseVisualStyleBackColor = true;
        btnClearTts.Click += BtnClearTts_Click;

        btnLoadText.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnLoadText.BackColor = Color.FromArgb(240, 240, 240);
        btnLoadText.FlatStyle = FlatStyle.Flat;
        btnLoadText.Font = new Font("Segoe UI", 9F);
        btnLoadText.Location = new Point(695, 10);
        btnLoadText.Name = "btnLoadText";
        btnLoadText.Size = new Size(155, 32);
        btnLoadText.Text = "📂 Dosyadan Yükle (.txt)";
        btnLoadText.UseVisualStyleBackColor = true;
        btnLoadText.Click += BtnLoadText_Click;

        // ==========================================
        // TAB 2: KONUŞMA TANIMA (SPEECH-TO-TEXT)
        // ==========================================
        tabStt.Controls.Add(splitStt);
        tabStt.Controls.Add(pnlSttTop);
        tabStt.Location = new Point(4, 25);
        tabStt.Name = "tabStt";
        tabStt.Padding = new Padding(6);
        tabStt.Size = new Size(876, 552);
        tabStt.Text = "🎙️ Konuşma Tanıma (Speech-to-Text)";
        tabStt.UseVisualStyleBackColor = true;

        // pnlSttTop
        pnlSttTop.BackColor = Color.FromArgb(245, 248, 250);
        pnlSttTop.BorderStyle = BorderStyle.FixedSingle;
        // Butonlar FlowLayoutPanel içinde soldan sağa dizilir, durum etiketi sağa yaslanır;
        // ekran ölçeği büyüse de etiket butonların üzerine binmez.
        pnlSttTop.Controls.Add(flowSttButtons);
        pnlSttTop.Controls.Add(lblSttStatus);
        pnlSttTop.Dock = DockStyle.Top;
        pnlSttTop.Location = new Point(6, 6);
        pnlSttTop.Name = "pnlSttTop";
        pnlSttTop.Padding = new Padding(8, 8, 8, 8);
        pnlSttTop.Size = new Size(864, 48);

        flowSttButtons.Controls.Add(btnStartListening);
        flowSttButtons.Controls.Add(btnStopListening);
        flowSttButtons.Controls.Add(btnRecognizeFile);
        flowSttButtons.Controls.Add(btnClearStt);
        flowSttButtons.Controls.Add(btnSaveStt);
        flowSttButtons.Dock = DockStyle.Fill;
        flowSttButtons.Name = "flowSttButtons";
        flowSttButtons.WrapContents = false;

        btnStartListening.BackColor = Color.FromArgb(46, 139, 87);
        btnStartListening.FlatStyle = FlatStyle.Flat;
        btnStartListening.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnStartListening.ForeColor = Color.White;
        btnStartListening.AutoSize = true;
        btnStartListening.Margin = new Padding(0, 0, 6, 0);
        btnStartListening.Name = "btnStartListening";
        btnStartListening.Size = new Size(145, 30);
        btnStartListening.Text = "🎙️ Dinlemeyi Başlat";
        btnStartListening.UseVisualStyleBackColor = false;
        btnStartListening.Click += BtnStartListening_Click;

        btnStopListening.BackColor = Color.FromArgb(205, 92, 92);
        btnStopListening.Enabled = false;
        btnStopListening.FlatStyle = FlatStyle.Flat;
        btnStopListening.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnStopListening.ForeColor = Color.White;
        btnStopListening.AutoSize = true;
        btnStopListening.Margin = new Padding(0, 0, 6, 0);
        btnStopListening.Name = "btnStopListening";
        btnStopListening.Size = new Size(90, 30);
        btnStopListening.Text = "⏹ Durdur";
        btnStopListening.UseVisualStyleBackColor = false;
        btnStopListening.Click += BtnStopListening_Click;

        btnRecognizeFile.AutoSize = true;
        btnRecognizeFile.BackColor = Color.FromArgb(106, 90, 205);
        btnRecognizeFile.FlatStyle = FlatStyle.Flat;
        btnRecognizeFile.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnRecognizeFile.ForeColor = Color.White;
        btnRecognizeFile.Margin = new Padding(0, 0, 6, 0);
        btnRecognizeFile.Name = "btnRecognizeFile";
        btnRecognizeFile.Size = new Size(130, 30);
        btnRecognizeFile.Text = "📂 .wav'dan Tanı";
        btnRecognizeFile.UseVisualStyleBackColor = false;
        btnRecognizeFile.Click += BtnRecognizeFile_Click;

        btnClearStt.BackColor = Color.FromArgb(240, 240, 240);
        btnClearStt.FlatStyle = FlatStyle.Flat;
        btnClearStt.Font = new Font("Segoe UI", 9F);
        btnClearStt.AutoSize = true;
        btnClearStt.Margin = new Padding(0, 0, 6, 0);
        btnClearStt.Name = "btnClearStt";
        btnClearStt.Size = new Size(90, 30);
        btnClearStt.Text = "🗑 Temizle";
        btnClearStt.UseVisualStyleBackColor = true;
        btnClearStt.Click += BtnClearStt_Click;

        btnSaveStt.BackColor = Color.FromArgb(70, 130, 180);
        btnSaveStt.FlatStyle = FlatStyle.Flat;
        btnSaveStt.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnSaveStt.ForeColor = Color.White;
        btnSaveStt.AutoSize = true;
        btnSaveStt.Margin = new Padding(0, 0, 6, 0);
        btnSaveStt.Name = "btnSaveStt";
        btnSaveStt.Size = new Size(115, 30);
        btnSaveStt.Text = "💾 Kaydet (.txt)";
        btnSaveStt.UseVisualStyleBackColor = false;
        btnSaveStt.Click += BtnSaveStt_Click;

        lblSttStatus.AutoEllipsis = true;
        lblSttStatus.BackColor = Color.FromArgb(235, 235, 235);
        lblSttStatus.BorderStyle = BorderStyle.FixedSingle;
        lblSttStatus.Dock = DockStyle.Right;
        lblSttStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblSttStatus.ForeColor = Color.DimGray;
        lblSttStatus.Name = "lblSttStatus";
        lblSttStatus.Size = new Size(210, 30);
        lblSttStatus.Text = "○ MİKROFON KAPALI";
        lblSttStatus.TextAlign = ContentAlignment.MiddleCenter;

        // splitStt
        splitStt.Dock = DockStyle.Fill;
        splitStt.Location = new Point(6, 54);
        splitStt.Name = "splitStt";
        splitStt.Orientation = Orientation.Horizontal;
        splitStt.Panel1.Controls.Add(grpSttText);
        splitStt.Panel1.Padding = new Padding(2);
        splitStt.Panel2.Controls.Add(grpSttHistory);
        splitStt.Panel2.Padding = new Padding(2);
        splitStt.Size = new Size(864, 492);
        splitStt.SplitterDistance = 250;

        // grpSttText
        grpSttText.Controls.Add(rtbSttOutput);
        grpSttText.Controls.Add(lblLiveHypothesis);
        grpSttText.Dock = DockStyle.Fill;
        grpSttText.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        grpSttText.Location = new Point(2, 2);
        grpSttText.Name = "grpSttText";
        grpSttText.Size = new Size(860, 246);
        grpSttText.Text = "📝 Dönüştürülen Metin";

        rtbSttOutput.BackColor = Color.White;
        rtbSttOutput.Dock = DockStyle.Fill;
        rtbSttOutput.Font = new Font("Segoe UI", 11F);
        rtbSttOutput.Location = new Point(3, 19);
        rtbSttOutput.Name = "rtbSttOutput";
        rtbSttOutput.ScrollBars = RichTextBoxScrollBars.Vertical;
        rtbSttOutput.Size = new Size(854, 199);

        lblLiveHypothesis.BackColor = Color.FromArgb(240, 245, 250);
        lblLiveHypothesis.Dock = DockStyle.Bottom;
        lblLiveHypothesis.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
        lblLiveHypothesis.ForeColor = Color.DarkSlateBlue;
        lblLiveHypothesis.Location = new Point(3, 218);
        lblLiveHypothesis.Name = "lblLiveHypothesis";
        lblLiveHypothesis.Padding = new Padding(4);
        lblLiveHypothesis.Size = new Size(854, 25);
        lblLiveHypothesis.Text = "Anlık ses tahmini: (Mikrofon dinlemeye başladığında burada görünecektir)";

        // grpSttHistory
        grpSttHistory.Controls.Add(lvwSttHistory);
        grpSttHistory.Dock = DockStyle.Fill;
        grpSttHistory.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        grpSttHistory.Location = new Point(2, 2);
        grpSttHistory.Name = "grpSttHistory";
        grpSttHistory.Size = new Size(860, 234);
        grpSttHistory.Text = "⏱️ Konuşma Tanıma Geçmişi (Zaman ve Güven Skoru)";

        lvwSttHistory.Columns.AddRange(new ColumnHeader[] {
            colSttTime,
            colSttConfidence,
            colSttText
        });
        lvwSttHistory.Dock = DockStyle.Fill;
        lvwSttHistory.Font = new Font("Segoe UI", 9F);
        lvwSttHistory.FullRowSelect = true;
        lvwSttHistory.GridLines = true;
        lvwSttHistory.Location = new Point(3, 19);
        lvwSttHistory.Name = "lvwSttHistory";
        lvwSttHistory.Size = new Size(854, 212);
        lvwSttHistory.View = View.Details;

        colSttTime.Text = "Saat";
        colSttTime.Width = 100;
        colSttConfidence.Text = "Güven Skoru";
        colSttConfidence.Width = 110;
        colSttText.Text = "Algılanan Cümle / Metin";
        colSttText.Width = 620;

        // Form1
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(884, 581);
        Controls.Add(tabControl);
        MinimumSize = new Size(760, 520);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH219 - Speech-to-Text & Text-to-Speech Uygulaması";
        FormClosing += Form1_FormClosing;

        tabControl.ResumeLayout(false);
        tabTts.ResumeLayout(false);
        pnlTtsTop.ResumeLayout(false);
        pnlTtsControls.ResumeLayout(false);
        grpTtsSettings.ResumeLayout(false);
        grpTtsSettings.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)tbRate).EndInit();
        ((System.ComponentModel.ISupportInitialize)tbVolume).EndInit();

        tabStt.ResumeLayout(false);
        flowSttButtons.ResumeLayout(false);
        flowSttButtons.PerformLayout();
        pnlSttTop.ResumeLayout(false);
        splitStt.Panel1.ResumeLayout(false);
        splitStt.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitStt).EndInit();
        splitStt.ResumeLayout(false);
        grpSttText.ResumeLayout(false);
        grpSttHistory.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion
}
