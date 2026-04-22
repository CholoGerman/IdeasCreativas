using System.Collections.Generic;

namespace ProfessionalAnalyzer.Models
{
    public class SimilarityResult
    {
        public int Idea1Id { get; set; }
        public string Idea1Text { get; set; } = string.Empty;
        public int Idea2Id { get; set; }
        public string Idea2Text { get; set; } = string.Empty;
        public int CommonWordCount { get; set; }
        public List<string> CommonWords { get; set; } = new List<string>();
        public double Score { get; set; }
    }

    public class WordIndexResult
    {
        public string Word { get; set; } = string.Empty;
        public List<int> IdeaIds { get; set; } = new List<int>();
    }
}
