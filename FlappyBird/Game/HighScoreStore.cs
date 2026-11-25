namespace FlappyBird.Game;

/// <summary>
/// En yüksek skoru yerel metin dosyasında saklar.
/// </summary>
public sealed class HighScoreStore
{
    private readonly string _filePath;

    public HighScoreStore(string? filePath = null)
    {
        _filePath = filePath ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "YMH219-FlappyBird",
            "highscore.txt");
    }

    public int Load()
    {
        try
        {
            if (!File.Exists(_filePath))
            {
                return 0;
            }

            return int.TryParse(File.ReadAllText(_filePath).Trim(), out int value)
                ? Math.Max(0, value)
                : 0;
        }
        catch
        {
            return 0;
        }
    }

    public void Save(int score)
    {
        try
        {
            string? directory = Path.GetDirectoryName(_filePath);
            if (!string.IsNullOrWhiteSpace(directory))
            {
                Directory.CreateDirectory(directory);
            }

            File.WriteAllText(_filePath, score.ToString());
        }
        catch
        {
            // Dosya yazılamazsa oyunu durdurma.
        }
    }
}
