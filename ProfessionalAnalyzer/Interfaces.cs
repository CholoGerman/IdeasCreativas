using System.Collections.Generic;
using ProfessionalAnalyzer.Models;

namespace ProfessionalAnalyzer.Interfaces
{
    public interface IIdeaProvider
    {
        List<string> GetIdeas();
    }

    public interface IStopWordsProvider
    {
        HashSet<string> GetStopWords();
    }

    public interface ITextNormalizer
    {
        string Normalize(string text);
        HashSet<string> TokenizeAndFilter(string normalizedText, HashSet<string> stopWords, bool generateBigrams = false);
    }

    public interface ISimilarityAlgorithm
    {
        string Name { get; }
        List<SimilarityResult> CalculateSimilarities(List<string> ideas, ITextNormalizer normalizer, HashSet<string> stopWords);
        List<SimilarityResult> CompareNewIdea(string newIdea, List<string> ideas, ITextNormalizer normalizer, HashSet<string> stopWords);
    }

    public interface IAnalyzerService
    {
        Dictionary<string, List<int>> GenerateInvertedIndex(List<string> ideas, HashSet<string> stopWords);
    }

    public interface IUserInterface
    {
        void RunApp();
    }
}
