namespace IdeasCreativasMVC.Services.Analyzer;

public class FileStopWordsProvider : IStopWordsProvider
{
    private readonly HashSet<string> _stopWords;

    public FileStopWordsProvider(IWebHostEnvironment env)
    {
        ITextNormalizer normalizer = new TextNormalizer();
        string filePath = Path.Combine(env.ContentRootPath, "Data", "stopwords.txt");
        _stopWords = [];

        if (File.Exists(filePath))
        {
            string[] lines = File.ReadAllLines(filePath);
            foreach (string line in lines)
            {
                if (!string.IsNullOrWhiteSpace(line))
                {
                    _stopWords.Add(normalizer.Normalize(line));
                }
            }
        }
    }

    public HashSet<string> GetStopWords() => _stopWords;
}
