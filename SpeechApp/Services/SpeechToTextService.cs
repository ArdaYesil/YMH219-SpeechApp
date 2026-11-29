using System.Text.Json;
using NAudio;
using NAudio.Wave;
using Vosk;

namespace SpeechApp.Services;

/// <summary>
/// Mikrofondan alınan konuşmayı metne çevirir (Speech-to-Text).
/// NAudio mikrofonu 16 kHz / 16 bit / mono olarak kaydeder; her 100 ms'lik ses parçası
/// Vosk tanıyıcısına verilir. Vosk çevrimdışı çalışır, Türkçe model dosyasını kullanır.
/// </summary>
public sealed class SpeechToTextService : IDisposable
{
    public const int SampleRate = 16000;
    public const string DefaultModelName = "vosk-model-small-tr-0.3";

    // Ses parçaları arka plan iş parçacığından gelir; tanıyıcıya erişim kilitle korunur
    private readonly object _lock = new();
    private Model? _model;
    private VoskRecognizer? _recognizer;
    private WaveInEvent? _waveIn;

    public bool IsModelLoaded => _model != null;
    public bool IsListening => _waveIn != null;
    public string? LoadedModelPath { get; private set; }

    /// <summary>Konuşma devam ederken anlık (kesinleşmemiş) tahmin.</summary>
    public event EventHandler<string>? PartialResult;

    /// <summary>Bir cümle tamamlandı (kesin sonuç).</summary>
    public event EventHandler<string>? FinalResult;

    /// <summary>Mikrofon ses seviyesi (0.0 - 1.0).</summary>
    public event EventHandler<float>? LevelChanged;

    /// <summary>Dinleme durdu (kullanıcı durdurdu ya da cihaz hatası).</summary>
    public event EventHandler<string?>? ListeningStopped;

    /// <summary>Uygulama klasöründeki varsayılan model yolu.</summary>
    public static string DefaultModelPath =>
        Path.Combine(AppContext.BaseDirectory, "Models", DefaultModelName);

    /// <summary>Klasör geçerli bir Vosk modeli mi? Geçerliyse null, değilse hata mesajı döner.</summary>
    public static string? ValidateModelFolder(string path)
    {
        if (!Directory.Exists(path))
            return "Konuşma modeli bulunamadı:\n" + path +
                   "\n\nREADME'deki adımlarla Türkçe modeli indirip bu klasöre çıkarın ya da 'Model Seç' ile klasörü gösterin.";

        bool hasModel = File.Exists(Path.Combine(path, "final.mdl")) ||
                        File.Exists(Path.Combine(path, "am", "final.mdl"));
        return hasModel ? null : "Seçilen klasör geçerli bir Vosk modeli değil (final.mdl dosyası yok):\n" + path;
    }

    // ------------------------------------------------------------------
    // Model
    // ------------------------------------------------------------------

    /// <summary>Modeli arka planda yükler (birkaç saniye sürebilir).</summary>
    public async Task LoadModelAsync(string path)
    {
        string? error = ValidateModelFolder(path);
        if (error != null) throw new SpeechServiceException(error);

        try
        {
            Vosk.Vosk.SetLogLevel(-1); // Vosk'un konsol çıktısını kapat
            Model model = await Task.Run(() => new Model(path));

            lock (_lock)
            {
                _model?.Dispose();
                _model = model;
            }
            LoadedModelPath = path;
        }
        catch (DllNotFoundException ex)
        {
            throw new SpeechServiceException("Vosk kütüphanesi (libvosk.dll) yüklenemedi. Uygulama 64 bit Windows gerektirir.", ex);
        }
        catch (Exception ex) when (ex is not SpeechServiceException)
        {
            throw new SpeechServiceException("Konuşma modeli yüklenemedi: " + ex.Message, ex);
        }
    }

    // ------------------------------------------------------------------
    // Mikrofon
    // ------------------------------------------------------------------

    /// <summary>Mikrofonu açar ve dinlemeye başlar.</summary>
    public void StartListening()
    {
        if (IsListening) return;
        if (!IsModelLoaded)
            throw new SpeechServiceException("Konuşma modeli yüklenmedi. Önce geçerli bir model seçin.");

        if (WaveInEvent.DeviceCount == 0)
            throw new SpeechServiceException("Bilgisayarda mikrofon bulunamadı. Bir mikrofon bağlayıp tekrar deneyin.");

        BeginSession();

        var waveIn = new WaveInEvent
        {
            WaveFormat = new WaveFormat(SampleRate, 16, 1), // Vosk'un beklediği biçim
            BufferMilliseconds = 100
        };
        waveIn.DataAvailable += WaveIn_DataAvailable;
        waveIn.RecordingStopped += WaveIn_RecordingStopped;

        try
        {
            waveIn.StartRecording();
        }
        catch (MmException ex)
        {
            waveIn.Dispose();
            throw new SpeechServiceException(
                "Mikrofona erişilemedi. Mikrofonun bağlı olduğunu ve Windows Ayarlar > Gizlilik ve güvenlik > " +
                "Mikrofon bölümünde masaüstü uygulamalarına izin verildiğini kontrol edin.\n(" + ex.Message + ")", ex);
        }

        _waveIn = waveIn;
    }

    /// <summary>Dinlemeyi durdurur. Son cümle RecordingStopped içinde tamamlanır.</summary>
    public void StopListening() => _waveIn?.StopRecording();

    private void WaveIn_DataAvailable(object? sender, WaveInEventArgs e)
    {
        LevelChanged?.Invoke(this, CalculateLevel(e.Buffer, e.BytesRecorded));
        ProcessAudio(e.Buffer, e.BytesRecorded);
    }

    private void WaveIn_RecordingStopped(object? sender, StoppedEventArgs e)
    {
        WaveInEvent? waveIn = _waveIn;
        _waveIn = null;
        waveIn?.Dispose();

        EndSession();
        LevelChanged?.Invoke(this, 0f);

        string? error = e.Exception == null ? null : "Mikrofon kaydı beklenmedik şekilde durdu: " + e.Exception.Message;
        ListeningStopped?.Invoke(this, error);
    }

    // ------------------------------------------------------------------
    // Tanıma oturumu (mikrofondan ya da dosyadan gelen sesle çalışır)
    // ------------------------------------------------------------------

    /// <summary>Yeni bir tanıma oturumu başlatır.</summary>
    public void BeginSession()
    {
        lock (_lock)
        {
            if (_model == null) throw new SpeechServiceException("Konuşma modeli yüklenmedi.");
            _recognizer?.Dispose();
            _recognizer = new VoskRecognizer(_model, SampleRate);
        }
    }

    /// <summary>
    /// 16 kHz / 16 bit / mono PCM ses parçasını tanıyıcıya verir.
    /// Vosk bir cümlenin bittiğine karar verirse FinalResult, vermezse PartialResult tetiklenir.
    /// </summary>
    public void ProcessAudio(byte[] buffer, int count)
    {
        string? final = null, partial = null;

        lock (_lock)
        {
            if (_recognizer == null) return;

            if (_recognizer.AcceptWaveform(buffer, count))
                final = ReadJsonText(_recognizer.Result(), "text");
            else
                partial = ReadJsonText(_recognizer.PartialResult(), "partial");
        }

        if (!string.IsNullOrEmpty(final)) FinalResult?.Invoke(this, final);
        else if (partial != null) PartialResult?.Invoke(this, partial);
    }

    /// <summary>Oturumu bitirir; yarım kalan son cümleyi de sonuç olarak verir.</summary>
    public void EndSession()
    {
        string final = "";
        lock (_lock)
        {
            if (_recognizer == null) return;
            final = ReadJsonText(_recognizer.FinalResult(), "text");
            _recognizer.Dispose();
            _recognizer = null;
        }

        if (final.Length > 0) FinalResult?.Invoke(this, final);
    }

    // ------------------------------------------------------------------

    /// <summary>Vosk sonucu JSON döndürür: {"text": "..."} veya {"partial": "..."}.</summary>
    private static string ReadJsonText(string json, string property)
    {
        try
        {
            using JsonDocument doc = JsonDocument.Parse(json);
            return doc.RootElement.TryGetProperty(property, out JsonElement value)
                ? value.GetString()?.Trim() ?? ""
                : "";
        }
        catch (JsonException)
        {
            return "";
        }
    }

    /// <summary>16 bitlik örneklerin en yüksek genliğinden 0-1 arası seviye hesaplar.</summary>
    private static float CalculateLevel(byte[] buffer, int count)
    {
        int peak = 0;
        for (int i = 0; i + 1 < count; i += 2)
        {
            int sample = Math.Abs((int)BitConverter.ToInt16(buffer, i));
            if (sample > peak) peak = sample;
        }
        return Math.Min(1f, peak / 32768f);
    }

    public void Dispose()
    {
        if (_waveIn != null)
        {
            _waveIn.DataAvailable -= WaveIn_DataAvailable;
            _waveIn.RecordingStopped -= WaveIn_RecordingStopped;
            _waveIn.StopRecording();
            _waveIn.Dispose();
            _waveIn = null;
        }

        lock (_lock)
        {
            _recognizer?.Dispose();
            _recognizer = null;
            _model?.Dispose();
            _model = null;
        }
    }
}
