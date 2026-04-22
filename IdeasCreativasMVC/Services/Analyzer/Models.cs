namespace IdeasCreativasMVC.Services.Analyzer;

public class SimilarityResult
{
    public int Idea1Id { get; set; }
    public string Idea1Text { get; set; } = string.Empty;
    public int Idea2Id { get; set; }
    public string Idea2Text { get; set; } = string.Empty;
    public int CommonWordCount { get; set; }
    public List<string> CommonWords { get; set; } = [];
    public double Score { get; set; }
}
