using SpeechApp.Services;

namespace SpeechApp;

/// <summary>
/// Ana pencere: solda Text-to-Speech, sağda Speech-to-Text bölümü.
/// Ses işlerini servis sınıfları yapar; form yalnızca onların metotlarını ve olaylarını kullanır.
/// </summary>
public partial class MainForm : Form
{
    private readonly TextToSpeechService _tts = new();
    private readonly SpeechToTextService _stt = new();

    private bool _modelLoading;
    private string? _modelError;

    public MainForm()
    {
        InitializeComponent();

        // Renkli butonların asıl renklerini sakla (pasifken griye dönüp geri gelebilmek için)
        foreach (var button in new[] { btnSpeak, btnPause, btnStopSpeak, btnListen, btnStopListen })
        {
            button.Tag = button.BackColor;
        }

        // Servis olayları arka plan iş parçacığından gelebilir → RunOnUi
        _tts.StateChanged += (s, e) => RunOnUi(UpdateUi);
        _tts.PlaybackFailed += (s, msg) => RunOnUi(() => ShowError("Ses çalınamadı:\n" + msg));

        _stt.PartialResult += (s, text) => RunOnUi(() => lblPartial.Text = text.Length > 0 ? "Anlık: " + text + " ..." : "");
        _stt.FinalResult += (s, text) => RunOnUi(() => AddRecognizedText(text));
        _stt.LevelChanged += (s, level) => RunOnUi(() => pbLevel.Value = (int)(level * 100));
        _stt.ListeningStopped += (s, error) => RunOnUi(() => OnListeningStopped(error));

        rtbTtsText.Text = "Merhaba! Bu uygulama yazdığınız metni sesli okuyabilir " +
                          "ve mikrofondan söylediklerinizi yazıya çevirebilir.";
        LoadVoices();
        UpdateUi();
    }

    private async void MainForm_Shown(object? sender, EventArgs e)
    {
        // Model birkaç saniyede yüklenir; pencere bu sırada donmasın diye async
        await LoadModelAsync(SpeechToTextService.DefaultModelPath, showErrorDialog: false);
    }

    // ------------------------------------------------------------------
    // Text-to-Speech
    // ------------------------------------------------------------------

    private void LoadVoices()
    {
        var voices = TextToSpeechService.GetVoices();
        cmbVoice.Items.Clear();
        foreach (var voice in voices) cmbVoice.Items.Add(voice);

        if (voices.Count == 0)
        {
            lblTtsInfo.ForeColor = Color.Firebrick;
            lblTtsInfo.Text = "Bilgisayarda kurulu konuşma sesi bulunamadı. Ayarlar > Saat ve dil > " +
                              "Konuşma bölümünden bir ses ekleyin.";
            return;
        }

        // Varsa Türkçe sesi seç
        cmbVoice.SelectedItem = voices.FirstOrDefault(v => v.Language.StartsWith("tr", StringComparison.OrdinalIgnoreCase))
                                ?? voices[0];
        lblTtsInfo.Text = $"Kurulu ses sayısı: {voices.Count}. Okuma sırasında Duraklat / Devam kullanılabilir.";
    }

    private async void BtnSpeak_Click(object? sender, EventArgs e)
    {
        string text = rtbTtsText.Text.Trim();
        if (text.Length == 0)
        {
            MessageBox.Show("Okunacak bir metin yazın.", "Metin boş", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        if (cmbVoice.SelectedItem is not VoiceOption voice)
        {
            ShowError("Kurulu bir konuşma sesi olmadığı için metin okunamıyor.");
            return;
        }

        try
        {
            _tts.SetVoice(voice.Id);
            _tts.Rate = trkRate.Value / 10.0;
            btnSpeak.Enabled = false;
            await _tts.SpeakAsync(text);
        }
        catch (SpeechServiceException ex)
        {
            ShowError(ex.Message);
        }
        finally
        {
            UpdateUi();
        }
    }

    private void BtnPause_Click(object? sender, EventArgs e)
    {
        if (_tts.State == TtsState.Speaking) _tts.Pause();
        else if (_tts.State == TtsState.Paused) _tts.Resume();
    }

    private void BtnStopSpeak_Click(object? sender, EventArgs e) => _tts.Stop();

    private void BtnTtsClear_Click(object? sender, EventArgs e)
    {
        _tts.Stop();
        rtbTtsText.Clear();
        rtbTtsText.Focus();
    }

    private void TrkRate_ValueChanged(object? sender, EventArgs e) =>
        lblRate.Text = $"Hız: {trkRate.Value / 10.0:0.0}x";

    // ------------------------------------------------------------------
    // Speech-to-Text
    // ------------------------------------------------------------------

    private async Task LoadModelAsync(string path, bool showErrorDialog)
    {
        _modelLoading = true;
        _modelError = null;
        lblModel.ForeColor = Color.DimGray;
        lblModel.Text = "Model yükleniyor: " + Path.GetFileName(path);
        UpdateUi();

        try
        {
            await _stt.LoadModelAsync(path);
            lblModel.ForeColor = Color.FromArgb(46, 125, 50);
            lblModel.Text = "✔ Model hazır: " + Path.GetFileName(path);
        }
        catch (SpeechServiceException ex)
        {
            _modelError = ex.Message;
            lblModel.ForeColor = Color.Firebrick;
            lblModel.Text = "✖ Model yüklenemedi. 'Model Seç' ile klasörü gösterin.";
            if (showErrorDialog) ShowError(ex.Message);
        }
        finally
        {
            _modelLoading = false;
            UpdateUi();
        }
    }

    private async void BtnModel_Click(object? sender, EventArgs e)
    {
        using var dialog = new FolderBrowserDialog
        {
            Description = "Vosk model klasörünü seçin (içinde final.mdl bulunan klasör)",
            UseDescriptionForTitle = true
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        await LoadModelAsync(dialog.SelectedPath, showErrorDialog: true);
    }

    private void BtnListen_Click(object? sender, EventArgs e)
    {
        if (!_stt.IsModelLoaded)
        {
            ShowError(_modelError ?? "Konuşma modeli henüz yüklenmedi.");
            return;
        }

        try
        {
            _stt.StartListening();
            lblPartial.Text = "Dinleniyor... konuşmaya başlayabilirsiniz.";
        }
        catch (SpeechServiceException ex)
        {
            ShowError(ex.Message);
        }

        UpdateUi();
    }

    private void BtnStopListen_Click(object? sender, EventArgs e)
    {
        _stt.StopListening();
        btnStopListen.Enabled = false; // RecordingStopped gelince UpdateUi tekrar düzenler
    }

    private void OnListeningStopped(string? error)
    {
        lblPartial.Text = "";
        pbLevel.Value = 0;
        UpdateUi();
        if (error != null) ShowError(error);
    }

    /// <summary>Kesinleşen cümleyi metin alanına ve zaman damgalı listeye ekler.</summary>
    private void AddRecognizedText(string text)
    {
        if (txtSttResult.TextLength > 0 && !txtSttResult.Text.EndsWith(' ')) txtSttResult.AppendText(" ");
        txtSttResult.AppendText(text);

        lstResults.Items.Add($"[{DateTime.Now:HH:mm:ss}] {text}");
        lstResults.TopIndex = lstResults.Items.Count - 1;
        lblPartial.Text = _stt.IsListening ? "Dinleniyor..." : "";
    }

    private void BtnSttClear_Click(object? sender, EventArgs e)
    {
        txtSttResult.Clear();
        lstResults.Items.Clear();
        lblPartial.Text = _stt.IsListening ? "Dinleniyor..." : "";
    }

    private void BtnSttSave_Click(object? sender, EventArgs e)
    {
        if (txtSttResult.TextLength == 0)
        {
            MessageBox.Show("Kaydedilecek metin yok.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Filter = "Metin dosyası (*.txt)|*.txt",
            FileName = $"konusma_{DateTime.Now:yyyyMMdd_HHmmss}.txt"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            TextFileService.Save(dialog.FileName, txtSttResult.Text, lstResults.Items.Cast<string>());
            MessageBox.Show("Metin kaydedildi:\n" + dialog.FileName, "Kaydedildi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            ShowError("Dosya kaydedilemedi:\n" + ex.Message);
        }
    }

    // ------------------------------------------------------------------
    // Arayüz
    // ------------------------------------------------------------------

    /// <summary>
    /// Hangi işlemin aktif olduğunu üstteki durum çubuğunda gösterir ve butonları buna göre açıp kapatır.
    /// Mikrofon hoparlörden çıkan sesi de duyacağı için okuma ve dinleme aynı anda yapılmaz.
    /// </summary>
    private void UpdateUi()
    {
        bool speaking = _tts.State == TtsState.Speaking;
        bool paused = _tts.State == TtsState.Paused;
        bool listening = _stt.IsListening;
        bool hasVoice = cmbVoice.Items.Count > 0;

        // Text-to-Speech
        btnSpeak.Enabled = hasVoice && !listening && !speaking;
        btnPause.Enabled = speaking || paused;
        btnPause.Text = paused ? "▶ Devam" : "❚❚ Duraklat";
        btnStopSpeak.Enabled = speaking || paused;
        cmbVoice.Enabled = trkRate.Enabled = !speaking && !paused;

        // Speech-to-Text
        btnListen.Enabled = !listening && !speaking && !paused && !_modelLoading;
        btnStopListen.Enabled = listening;
        btnModel.Enabled = !listening && !_modelLoading;

        foreach (var button in new[] { btnSpeak, btnPause, btnStopSpeak, btnListen, btnStopListen })
        {
            button.BackColor = button.Enabled ? (Color)button.Tag! : Color.Silver;
        }

        // Durum çubuğu
        (string text, Color color) = true switch
        {
            _ when listening => ("● DİNLENİYOR — mikrofona konuşun", Color.Firebrick),
            _ when speaking => ("🔊 METİN OKUNUYOR", Color.FromArgb(46, 125, 50)),
            _ when paused => ("❚❚ OKUMA DURAKLATILDI", Color.FromArgb(245, 124, 0)),
            _ when _modelLoading => ("⏳ Konuşma modeli yükleniyor...", Color.SteelBlue),
            _ => ("● Hazır", Color.DimGray)
        };
        lblStatus.Text = text;
        lblStatus.BackColor = color;
    }

    private void ShowError(string message) =>
        MessageBox.Show(this, message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);

    private void RunOnUi(Action action)
    {
        if (IsDisposed || !IsHandleCreated) return;
        if (InvokeRequired) BeginInvoke(action);
        else action();
    }

    private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        _tts.Dispose();
        _stt.Dispose();
    }
}
