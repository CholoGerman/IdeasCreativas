using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace IdeasCreativasMVC.Services.Analyzer;

public class TextNormalizer : ITextNormalizer
{
    public string Normalize(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) return string.Empty;

        string normalized = text.ToLowerInvariant();

        string normalizedString = normalized.Normalize(NormalizationForm.FormD);
        StringBuilder sb = new();

        foreach (char c in normalizedString)
        {
            UnicodeCategory unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(c);
            if (unicodeCategory != UnicodeCategory.NonSpacingMark)
            {
                sb.Append(c);
            }
        }

        normalized = sb.ToString().Normalize(NormalizationForm.FormC);
        normalized = normalized.Replace("-", " ").Replace("/", " ");
        normalized = Regex.Replace(normalized, @"[^\w\s]", "");
        return normalized.Trim();
    }

    public HashSet<string> TokenizeAndFilter(string normalizedText, HashSet<string> stopWords, bool generateBigrams = false)
    {
        List<string> rawWords = normalizedText.Split([' ', '\r', '\n', '\t'], StringSplitOptions.RemoveEmptyEntries).ToList();
        List<string> filteredWords = [];

        foreach (string w in rawWords)
        {
            string word = w;
            if (!stopWords.Contains(word) && word.Length > 2)
            {
                // Simple plural stemming for Spanish
                if (word.EndsWith("es") && word.Length > 4) word = word[..^2];
                else if (word.EndsWith("s") && word.Length > 3) word = word[..^1];

                filteredWords.Add(word);
            }
        }

        HashSet<string> finalSet = new(filteredWords);

        if (generateBigrams && filteredWords.Count > 1)
        {
            for (int i = 0; i < filteredWords.Count - 1; i++)
            {
                finalSet.Add($"{filteredWords[i]}_{filteredWords[i + 1]}");
            }
        }

        return finalSet;
    }
}
