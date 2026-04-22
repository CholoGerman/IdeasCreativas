namespace IdeasCreativasMVC.Services.Analyzer;

public abstract class BaseSimilarityAlgorithm : ISimilarityAlgorithm
{
    public abstract string Name { get; }

    public List<SimilarityResult> CalculateAllPairs(List<string> texts, List<int> ids, ITextNormalizer normalizer, HashSet<string> stopWords)
    {
        Dictionary<int, HashSet<string>> tokenCache = new();
        Dictionary<int, string> textMap = new();

        for (int i = 0; i < texts.Count; i++)
        {
            tokenCache[ids[i]] = normalizer.TokenizeAndFilter(normalizer.Normalize(texts[i]), stopWords, generateBigrams: true);
            textMap[ids[i]] = texts[i];
        }

        List<SimilarityResult> results = [];

        for (int i = 0; i < ids.Count; i++)
        {
            for (int j = i + 1; j < ids.Count; j++)
            {
                HashSet<string> set1 = tokenCache[ids[i]];
                HashSet<string> set2 = tokenCache[ids[j]];
                List<string> common = set1.Intersect(set2).ToList();
                double score = CalculateScore(set1, set2, common);

                results.Add(new SimilarityResult
                {
                    Idea1Id = ids[i],
                    Idea1Text = textMap[ids[i]],
                    Idea2Id = ids[j],
                    Idea2Text = textMap[ids[j]],
                    CommonWordCount = common.Count,
                    CommonWords = common,
                    Score = score
                });
            }
        }

        return results.OrderByDescending(s => s.Score).ToList();
    }

    public List<SimilarityResult> CompareOneAgainstAll(string sourceText, int sourceId, List<string> texts, List<int> ids, ITextNormalizer normalizer, HashSet<string> stopWords)
    {
        HashSet<string> sourceTokens = normalizer.TokenizeAndFilter(normalizer.Normalize(sourceText), stopWords, generateBigrams: true);
        List<SimilarityResult> results = [];

        for (int i = 0; i < texts.Count; i++)
        {
            if (ids[i] == sourceId) continue;

            HashSet<string> targetTokens = normalizer.TokenizeAndFilter(normalizer.Normalize(texts[i]), stopWords, generateBigrams: true);
            List<string> common = sourceTokens.Intersect(targetTokens).ToList();
            double score = CalculateScore(sourceTokens, targetTokens, common);

            results.Add(new SimilarityResult
            {
                Idea1Id = sourceId,
                Idea1Text = sourceText,
                Idea2Id = ids[i],
                Idea2Text = texts[i],
                CommonWordCount = common.Count,
                CommonWords = common,
                Score = score
            });
        }

        return results.OrderByDescending(r => r.Score).ToList();
    }

    protected abstract double CalculateScore(HashSet<string> set1, HashSet<string> set2, List<string> intersect);
}

public class JaccardSimilarity : BaseSimilarityAlgorithm
{
    public override string Name => "Jaccard";

    protected override double CalculateScore(HashSet<string> set1, HashSet<string> set2, List<string> intersect)
    {
        if (set1.Count == 0 && set2.Count == 0) return 0;
        return (double)intersect.Count / (set1.Count + set2.Count - intersect.Count);
    }
}

public class DiceSimilarity : BaseSimilarityAlgorithm
{
    public override string Name => "Dice";

    protected override double CalculateScore(HashSet<string> set1, HashSet<string> set2, List<string> intersect)
    {
        if (set1.Count == 0 && set2.Count == 0) return 0;
        return (2.0 * intersect.Count) / (set1.Count + set2.Count);
    }
}

public class OverlapSimilarity : BaseSimilarityAlgorithm
{
    public override string Name => "Overlap";

    protected override double CalculateScore(HashSet<string> set1, HashSet<string> set2, List<string> intersect)
    {
        int minLen = Math.Min(set1.Count, set2.Count);
        if (minLen == 0) return 0;
        return (double)intersect.Count / minLen;
    }
}
