using Windows.Media.Core;
using Windows.Media.Playback;
using Windows.Media.SpeechSynthesis;

namespace SpeechApp.Services;

/// <summary>Seslendirmenin o anki durumu.</summary>
public enum TtsState
{
    Idle,      // Boşta
    Speaking,  // Okunuyor
    Paused     // Duraklatıldı
}

/// <summary>Ses seçim listesinde gösterilen bir ses.</summary>
public record VoiceOption(string Id, string Name, string Language)
{
    public override string ToString() => $"{Name} ({Language})";
}

/// <summary>
/// Metni sesli okur (Text-to-Speech).
/// Windows'un konuşma sentezleyicisi (Windows.Media.SpeechSynthesis) metni bir ses akışına çevirir,
/// MediaPlayer bu akışı çalar. MediaPlayer kullanıldığı için Duraklat / Devam mümkündür.
/// </summary>
public sealed class TextToSpeechService : IDisposable
{
    private readonly SpeechSynthesizer _synthesizer = new();
    private readonly MediaPlayer _player = new();
    private SpeechSynthesisStream? _stream;

    public TtsState State { get; private set; } = TtsState.Idle;

    /// <summary>Durum değişti (Boşta / Okunuyor / Duraklatıldı).</summary>
    public event EventHandler? StateChanged;

    /// <summary>Çalma sırasında hata oluştu (parametre: hata mesajı).</summary>
    public event EventHandler<string>? PlaybackFailed;

    public TextToSpeechService()
    {
        // Bu olaylar arka plan iş parçacığından gelir; form RunOnUi ile karşılar
        _player.MediaEnded += (s, e) => SetState(TtsState.Idle);
        _player.MediaFailed += (s, e) =>
        {
            SetState(TtsState.Idle);
            PlaybackFailed?.Invoke(this, e.ErrorMessage);
        };
    }

    /// <summary>Bilgisayarda kurulu sesler.</summary>
    public static IReadOnlyList<VoiceOption> GetVoices()
    {
        try
        {
            return SpeechSynthesizer.AllVoices
                .Select(v => new VoiceOption(v.Id, v.DisplayName, v.Language))
                .ToList();
        }
        catch (Exception)
        {
            return Array.Empty<VoiceOption>(); // Konuşma servisi yoksa boş liste
        }
    }

    public void SetVoice(string voiceId)
    {
        VoiceInformation? voice = SpeechSynthesizer.AllVoices.FirstOrDefault(v => v.Id == voiceId);
        if (voice != null) _synthesizer.Voice = voice;
    }

    /// <summary>Konuşma hızı: 1.0 = normal, 0.5 = yarı hız, 2.0 = iki kat.</summary>
    public double Rate
    {
        get => _synthesizer.Options.SpeakingRate;
        set => _synthesizer.Options.SpeakingRate = Math.Clamp(value, 0.5, 3.0);
    }

    /// <summary>Metni ses akışına çevirir ve çalmaya başlar.</summary>
    public async Task SpeakAsync(string text)
    {
        Stop();

        try
        {
            _stream = await _synthesizer.SynthesizeTextToStreamAsync(text);
        }
        catch (Exception ex)
        {
            throw new SpeechServiceException(
                "Metin sese dönüştürülemedi. Windows konuşma servisine erişilemiyor olabilir.\n(" + ex.Message + ")", ex);
        }

        _player.Source = MediaSource.CreateFromStream(_stream, _stream.ContentType);
        _player.Play();
        SetState(TtsState.Speaking);
    }

    public void Pause()
    {
        if (State != TtsState.Speaking) return;
        _player.Pause();
        SetState(TtsState.Paused);
    }

    public void Resume()
    {
        if (State != TtsState.Paused) return;
        _player.Play();
        SetState(TtsState.Speaking);
    }

    /// <summary>Okumayı tamamen durdurur ve ses akışını serbest bırakır.</summary>
    public void Stop()
    {
        _player.Pause();
        _player.Source = null;
        _stream?.Dispose();
        _stream = null;
        SetState(TtsState.Idle);
    }

    private void SetState(TtsState state)
    {
        if (State == state) return;
        State = state;
        StateChanged?.Invoke(this, EventArgs.Empty);
    }

    public void Dispose()
    {
        Stop();
        _player.Dispose();
        _synthesizer.Dispose();
    }
}
