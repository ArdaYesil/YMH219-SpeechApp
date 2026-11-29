namespace SpeechApp.Services;

/// <summary>
/// Ses servisleriyle ilgili, kullanıcıya doğrudan gösterilebilecek anlaşılır hata.
/// Teknik istisnalar (MmException, DllNotFoundException, COMException...) bu sınıfa çevrilir.
/// </summary>
public class SpeechServiceException : Exception
{
    public SpeechServiceException(string message, Exception? inner = null)
        : base(message, inner)
    {
    }
}
