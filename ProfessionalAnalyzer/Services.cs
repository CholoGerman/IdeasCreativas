using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Logging;
using ProfessionalAnalyzer.Interfaces;
using ProfessionalAnalyzer.Models;

namespace ProfessionalAnalyzer.Services
{
    public class FileIdeaProvider : IIdeaProvider
    {
        private readonly ILogger<FileIdeaProvider> _logger;
        private readonly string _filePath;

        public FileIdeaProvider(ILogger<FileIdeaProvider> logger, string filePath = "ideas.json")
        {
            _logger = logger;
            _filePath = filePath;
        }

        public List<string> GetIdeas()
        {
            try
            {
                if (!File.Exists(_filePath))
                {
                    _logger.LogWarning($"El archivo {_filePath} no fue encontrado.");
                    return new List<string>();
                }

                var content = File.ReadAllText(_filePath);
                var ideas = JsonSerializer.Deserialize<List<string>>(content) ?? new List<string>();
                var validIdeas = ideas.Where(i => !string.IsNullOrWhiteSpace(i)).Select(i => i.Trim()).ToList();
                _logger.LogInformation($"Se cargaron {validIdeas.Count} ideas desde JSON.");
                return validIdeas;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fatal al leer el archivo de ideas.");
                return new List<string>();
            }
        }
    }

    public class FileStopWordsProvider : IStopWordsProvider
    {
        private readonly ILogger<FileStopWordsProvider> _logger;
        private readonly ITextNormalizer _normalizer;
        private readonly string _filePath;

        public FileStopWordsProvider(ILogger<FileStopWordsProvider> logger, ITextNormalizer normalizer, string filePath = "stopwords.txt")
        {
            _logger = logger;
            _normalizer = normalizer;
            _filePath = filePath;
        }

        public HashSet<string> GetStopWords()
        {
            var stopWords = new HashSet<string>();
            try
            {
                if (!File.Exists(_filePath))
                {
                    _logger.LogWarning($"El archivo {_filePath} no fue encontrado.");
                    return stopWords;
                }

                var lines = File.ReadAllLines(_filePath);
                foreach (var line in lines)
                {
                    if (!string.IsNullOrWhiteSpace(line))
                    {
                        stopWords.Add(_normalizer.Normalize(line));
                    }
                }
                _logger.LogInformation($"Se cargaron {stopWords.Count} stop words.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al leer el archivo de stop words.");
            }
            return stopWords;
        }
    }

    public class TextNormalizer : ITextNormalizer
    {
        public string Normalize(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return string.Empty;

            string normalized = text.ToLowerInvariant();
            
            var normalizedString = normalized.Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder();

            foreach (var c in normalizedString)
            {
                var unicodeCategory = System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c);
                if (unicodeCategory != System.Globalization.UnicodeCategory.NonSpacingMark)
                {
                    sb.Append(c);
                }
            }

            normalized = sb.ToString().Normalize(NormalizationForm.FormC);
            // Replace hyphens with spaces
            normalized = normalized.Replace("-", " ").Replace("/", " ");
            // Remove punctuation and special characters natively keeping letters/digits
            normalized = Regex.Replace(normalized, @"[^\w\s]", "");
            return normalized.Trim();
        }

        public HashSet<string> TokenizeAndFilter(string normalizedText, HashSet<string> stopWords, bool generateBigrams = false)
        {
            var rawWords = normalizedText.Split(new[] { ' ', '\r', '\n', '\t' }, StringSplitOptions.RemoveEmptyEntries).ToList();
            var filteredWords = new List<string>();

            foreach (var w in rawWords)
            {
                var word = w;
                if (!stopWords.Contains(word) && word.Length > 2)
                {
                    // Plural stemmer muy simple
                    if (word.EndsWith("es") && word.Length > 4) word = word.Substring(0, word.Length - 2);
                    else if (word.EndsWith("s") && word.Length > 3) word = word.Substring(0, word.Length - 1);
                    
                    filteredWords.Add(word);
                }
            }

            var finalSet = new HashSet<string>(filteredWords);

            // N-Grams: Bigrams
            if (generateBigrams && filteredWords.Count > 1)
            {
                for (int i = 0; i < filteredWords.Count - 1; i++)
                {
                    finalSet.Add($"{filteredWords[i]}_{filteredWords[i+1]}");
                }
            }

            return finalSet;
        }
    }

    public class AnalyzerService : IAnalyzerService
    {
        private readonly ILogger<AnalyzerService> _logger;
        private readonly ITextNormalizer _normalizer;

        public AnalyzerService(ILogger<AnalyzerService> logger, ITextNormalizer normalizer)
        {
            _logger = logger;
            _normalizer = normalizer;
        }

        public Dictionary<string, List<int>> GenerateInvertedIndex(List<string> ideas, HashSet<string> stopWords)
        {
            _logger.LogInformation("Generando índice invertido de palabras clave.");
            var invertedIndex = new Dictionary<string, List<int>>();

            for (int i = 0; i < ideas.Count; i++)
            {
                var normalizedIdea = _normalizer.Normalize(ideas[i]);
                var uniqueWords = _normalizer.TokenizeAndFilter(normalizedIdea, stopWords, generateBigrams: false);

                foreach (var word in uniqueWords)
                {
                    if (!invertedIndex.ContainsKey(word))
                    {
                        invertedIndex[word] = new List<int>();
                    }
                    invertedIndex[word].Add(i + 1);
                }
            }

            return invertedIndex;
        }
    }
}
