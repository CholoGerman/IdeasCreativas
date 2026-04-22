using System;
using System.Collections.Generic;
using System.Linq;
using ProfessionalAnalyzer.Interfaces;
using ProfessionalAnalyzer.Models;

namespace ProfessionalAnalyzer.Algorithms
{
    public abstract class BaseSimilarityAlgorithm : ISimilarityAlgorithm
    {
        public abstract string Name { get; }
        
        public abstract List<SimilarityResult> CalculateSimilarities(List<string> ideas, ITextNormalizer normalizer, HashSet<string> stopWords);
        
        public List<SimilarityResult> CompareNewIdea(string newIdea, List<string> ideas, ITextNormalizer normalizer, HashSet<string> stopWords)
        {
            var results = new List<SimilarityResult>();
            var newIdeaWords = normalizer.TokenizeAndFilter(normalizer.Normalize(newIdea), stopWords, generateBigrams: true);

            for (int i = 0; i < ideas.Count; i++)
            {
                var ideaWords = normalizer.TokenizeAndFilter(normalizer.Normalize(ideas[i]), stopWords, generateBigrams: true);
                var common = newIdeaWords.Intersect(ideaWords).ToList();
                double score = CalculateScore(newIdeaWords, ideaWords, common);
                
                results.Add(new SimilarityResult
                {
                    Idea1Id = 0,
                    Idea1Text = newIdea,
                    Idea2Id = i + 1,
                    Idea2Text = ideas[i],
                    CommonWordCount = common.Count,
                    CommonWords = common,
                    Score = score
                });
            }

            return results.OrderByDescending(r => r.Score).ToList();
        }

        protected abstract double CalculateScore(HashSet<string> set1, HashSet<string> set2, List<string> intersect);

        protected List<SimilarityResult> GeneratePairs(List<string> ideas, ITextNormalizer normalizer, HashSet<string> stopWords)
        {
            var ideaWords = new Dictionary<int, HashSet<string>>();
            
            for (int i = 0; i < ideas.Count; i++)
            {
                ideaWords[i + 1] = normalizer.TokenizeAndFilter(normalizer.Normalize(ideas[i]), stopWords, generateBigrams: true);
            }

            var similarities = new List<SimilarityResult>();

            for (int i = 1; i <= ideas.Count; i++)
            {
                for (int j = i + 1; j <= ideas.Count; j++)
                {
                    var set1 = ideaWords[i];
                    var set2 = ideaWords[j];
                    var common = set1.Intersect(set2).ToList();
                    
                    double score = CalculateScore(set1, set2, common);

                    similarities.Add(new SimilarityResult
                    {
                        Idea1Id = i,
                        Idea1Text = ideas[i - 1],
                        Idea2Id = j,
                        Idea2Text = ideas[j - 1],
                        CommonWordCount = common.Count,
                        CommonWords = common,
                        Score = score
                    });
                }
            }

            return similarities.OrderByDescending(s => s.Score).ToList();
        }
    }

    public class JaccardSimilarity : BaseSimilarityAlgorithm
    {
        public override string Name => "Similitud de Jaccard";

        public override List<SimilarityResult> CalculateSimilarities(List<string> ideas, ITextNormalizer normalizer, HashSet<string> stopWords)
        {
            return GeneratePairs(ideas, normalizer, stopWords);
        }

        protected override double CalculateScore(HashSet<string> set1, HashSet<string> set2, List<string> intersect)
        {
            if (set1.Count == 0 && set2.Count == 0) return 0;
            return (double)intersect.Count / (set1.Count + set2.Count - intersect.Count);
        }
    }

    public class DiceSimilarity : BaseSimilarityAlgorithm
    {
        public override string Name => "Coeficiente de Dice";

        public override List<SimilarityResult> CalculateSimilarities(List<string> ideas, ITextNormalizer normalizer, HashSet<string> stopWords)
        {
            return GeneratePairs(ideas, normalizer, stopWords);
        }

        protected override double CalculateScore(HashSet<string> set1, HashSet<string> set2, List<string> intersect)
        {
            if (set1.Count == 0 && set2.Count == 0) return 0;
            return (2.0 * intersect.Count) / (set1.Count + set2.Count);
        }
    }

    public class OverlapSimilarity : BaseSimilarityAlgorithm
    {
        public override string Name => "Superposición (Overlap)";

        public override List<SimilarityResult> CalculateSimilarities(List<string> ideas, ITextNormalizer normalizer, HashSet<string> stopWords)
        {
            return GeneratePairs(ideas, normalizer, stopWords);
        }

        protected override double CalculateScore(HashSet<string> set1, HashSet<string> set2, List<string> intersect)
        {
            int minLen = Math.Min(set1.Count, set2.Count);
            if (minLen == 0) return 0;
            return (double)intersect.Count / minLen;
        }
    }
}
