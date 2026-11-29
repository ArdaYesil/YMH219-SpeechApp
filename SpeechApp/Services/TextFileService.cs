using System.Text;

namespace SpeechApp.Services;

/// <summary>Dönüştürülen metni .txt dosyasına kaydeder.</summary>
public static class TextFileService
{
    /// <summary>
    /// Metni ve zaman damgalı cümle listesini UTF-8 olarak yazar.
    /// Yazma hatasında IOException / UnauthorizedAccessException fırlatır; form kullanıcıya gösterir.
    /// </summary>
    public static void Save(string path, string text, IEnumerable<string> timestampedLines)
    {
        using var writer = new StreamWriter(path, append: false, Encoding.UTF8);
        writer.WriteLine("YMH219 - Speech-to-Text sonucu");
        writer.WriteLine($"Kaydedilme: {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
        writer.WriteLine(new string('-', 60));
        writer.WriteLine(text.Trim());
        writer.WriteLine();
        writer.WriteLine("Zaman damgalı cümleler:");
        foreach (string line in timestampedLines)
        {
            writer.WriteLine(line);
        }
    }
}
