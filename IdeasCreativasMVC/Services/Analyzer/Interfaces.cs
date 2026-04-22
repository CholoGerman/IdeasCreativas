namespace IdeasCreativasMVC.Services.Analyzer;

public interface ITextNormalizer
{
    string Normalize(string text);
    HashSet<string> TokenizeAndFilter(string normalizedText, HashSet<string> stopWords, bool generateBigrams = false);
}

public interface IStopWordsProvider
{
    HashSet<string> GetStopWords();
}

public interface ISimilarityAlgorithm
{
    string Name { get; }
    List<SimilarityResult> CalculateAllPairs(List<string> texts, List<int> ids, ITextNormalizer normalizer, HashSet<string> stopWords);
    List<SimilarityResult> CompareOneAgainstAll(string sourceText, int sourceId, List<string> texts, List<int> ids, ITextNormalizer normalizer, HashSet<string> stopWords);
}
