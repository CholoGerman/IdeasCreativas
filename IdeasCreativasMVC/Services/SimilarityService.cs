using IdeasCreativasMVC.Models;
using IdeasCreativasMVC.Services.Analyzer;

namespace IdeasCreativasMVC.Services;

public class SimilarityService
{
    private readonly DataService _data;
    private readonly ITextNormalizer _normalizer;
    private readonly IStopWordsProvider _stopWordsProvider;
    private readonly List<ISimilarityAlgorithm> _algorithms;

    public SimilarityService(DataService data, ITextNormalizer normalizer, IStopWordsProvider stopWordsProvider, IEnumerable<ISimilarityAlgorithm> algorithms)
    {
        _data = data;
        _normalizer = normalizer;
        _stopWordsProvider = stopWordsProvider;
        _algorithms = algorithms.ToList();
    }

    /// <summary>
    /// Get similar ideas for a specific idea, excluding ideas from the same team.
    /// Returns ensemble-averaged scores sorted by Score DESC, then Fecha DESC.
    /// </summary>
    public List<SimilarityMatch> GetSimilarIdeas(int ideaId, double threshold = 0.05, int? excludeTeamId = null)
    {
        List<Idea> allIdeas = _data.GetIdeas();
        Idea? sourceIdea = allIdeas.FirstOrDefault(i => i.Id == ideaId);
        if (sourceIdea is null || _algorithms.Count == 0) return [];

        // Exclude own team's ideas
        List<Idea> candidates = excludeTeamId.HasValue
            ? allIdeas.Where(i => i.IdEquipo != excludeTeamId.Value).ToList()
            : allIdeas.Where(i => i.Id != ideaId).ToList();

        if (candidates.Count == 0) return [];

        string sourceText = sourceIdea.Descripcion;
        List<string> candidateTexts = candidates.Select(i => i.Descripcion).ToList();
        List<int> candidateIds = candidates.Select(i => i.Id).ToList();

        HashSet<string> stopWords = _stopWordsProvider.GetStopWords();

        // Ensemble: run all algorithms and average scores
        Dictionary<int, EnsembleAccumulator> accumulators = new();

        foreach (ISimilarityAlgorithm algo in _algorithms)
        {
            List<SimilarityResult> results = algo.CompareOneAgainstAll(sourceText, ideaId, candidateTexts, candidateIds, _normalizer, stopWords);

            foreach (SimilarityResult result in results)
            {
                if (!accumulators.ContainsKey(result.Idea2Id))
                {
                    accumulators[result.Idea2Id] = new EnsembleAccumulator
                    {
                        TotalScore = 0,
                        CommonWords = new HashSet<string>(result.CommonWords)
                    };
                }
                accumulators[result.Idea2Id].TotalScore += result.Score;
                accumulators[result.Idea2Id].CommonWords.UnionWith(result.CommonWords);
            }
        }

        int algorithmCount = _algorithms.Count;
        List<SimilarityMatch> matches = [];

        foreach (KeyValuePair<int, EnsembleAccumulator> kvp in accumulators)
        {
            double avgScore = kvp.Value.TotalScore / algorithmCount;
            if (avgScore < threshold) continue;

            Idea? matchedIdea = candidates.FirstOrDefault(i => i.Id == kvp.Key);
            if (matchedIdea is null) continue;

            Equipo? equipo = _data.GetEquipoById(matchedIdea.IdEquipo);

            matches.Add(new SimilarityMatch
            {
                IdeaId = matchedIdea.Id,
                Titulo = matchedIdea.Titulo,
                Descripcion = matchedIdea.Descripcion,
                EquipoNombre = equipo?.Nombre ?? "—",
                Fecha = matchedIdea.Fecha,
                Score = avgScore,
                CommonWords = kvp.Value.CommonWords.Where(w => !w.Contains('_')).ToList() // Filter out bigrams for display
            });
        }

        // Sort by Score DESC, then Fecha DESC
        return matches.OrderByDescending(m => m.Score).ThenByDescending(m => m.Fecha).ToList();
    }

    /// <summary>
    /// Calculate full NxN similarity matrix for heatmap (professor view).
    /// </summary>
    public HeatmapData GetHeatmapData()
    {
        List<Idea> allIdeas = _data.GetIdeas();
        if (allIdeas.Count == 0 || _algorithms.Count == 0) return new HeatmapData();

        List<string> texts = allIdeas.Select(i => i.Descripcion).ToList();
        List<int> ids = allIdeas.Select(i => i.Id).ToList();
        HashSet<string> stopWords = _stopWordsProvider.GetStopWords();

        // Get all pair results from all algorithms
        Dictionary<(int, int), double> pairScores = new();
        int algorithmCount = _algorithms.Count;

        foreach (ISimilarityAlgorithm algo in _algorithms)
        {
            List<SimilarityResult> results = algo.CalculateAllPairs(texts, ids, _normalizer, stopWords);
            foreach (SimilarityResult result in results)
            {
                var key = (Math.Min(result.Idea1Id, result.Idea2Id), Math.Max(result.Idea1Id, result.Idea2Id));
                if (!pairScores.ContainsKey(key))
                    pairScores[key] = 0;
                pairScores[key] += result.Score;
            }
        }

        // Build matrix
        List<HeatmapLabel> labels = allIdeas.Select(i =>
        {
            Equipo? equipo = _data.GetEquipoById(i.IdEquipo);
            return new HeatmapLabel
            {
                Id = i.Id,
                ShortTitle = i.Titulo.Length > 25 ? i.Titulo[..25] + "…" : i.Titulo,
                EquipoNombre = equipo?.Nombre ?? "—"
            };
        }).ToList();

        List<HeatmapCell> cells = [];
        for (int i = 0; i < ids.Count; i++)
        {
            for (int j = 0; j < ids.Count; j++)
            {
                double score = 0;
                if (i == j)
                {
                    score = 1.0; // Self-similarity
                }
                else
                {
                    var key = (Math.Min(ids[i], ids[j]), Math.Max(ids[i], ids[j]));
                    if (pairScores.TryGetValue(key, out double rawScore))
                        score = rawScore / algorithmCount;
                }

                cells.Add(new HeatmapCell { Row = i, Col = j, Score = score });
            }
        }

        return new HeatmapData { Labels = labels, Cells = cells };
    }

    private class EnsembleAccumulator
    {
        public double TotalScore { get; set; }
        public HashSet<string> CommonWords { get; set; } = [];
    }
}

// ── DTOs for JSON responses ──────────────────────────────────────
public class SimilarityMatch
{
    public int IdeaId { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public string EquipoNombre { get; set; } = string.Empty;
    public DateTime Fecha { get; set; }
    public double Score { get; set; }
    public List<string> CommonWords { get; set; } = [];
}

public class HeatmapData
{
    public List<HeatmapLabel> Labels { get; set; } = [];
    public List<HeatmapCell> Cells { get; set; } = [];
}

public class HeatmapLabel
{
    public int Id { get; set; }
    public string ShortTitle { get; set; } = string.Empty;
    public string EquipoNombre { get; set; } = string.Empty;
}

public class HeatmapCell
{
    public int Row { get; set; }
    public int Col { get; set; }
    public double Score { get; set; }
}
