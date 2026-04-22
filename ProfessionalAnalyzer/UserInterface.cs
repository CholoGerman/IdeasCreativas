using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.Logging;
using ProfessionalAnalyzer.Algorithms;
using ProfessionalAnalyzer.Interfaces;
using ProfessionalAnalyzer.Models;
using Spectre.Console;

namespace ProfessionalAnalyzer.Services
{
    public class SpectreUserInterface : IUserInterface
    {
        private readonly ILogger<SpectreUserInterface> _logger;
        private readonly IIdeaProvider _ideaProvider;
        private readonly IStopWordsProvider _stopWordsProvider;
        private readonly IAnalyzerService _analyzerService;
        private readonly ITextNormalizer _normalizer;
        private readonly IEnumerable<ISimilarityAlgorithm> _algorithms;

        public SpectreUserInterface(
            ILogger<SpectreUserInterface> logger, 
            IIdeaProvider ideaProvider, 
            IStopWordsProvider stopWordsProvider, 
            IAnalyzerService analyzerService,
            ITextNormalizer normalizer,
            IEnumerable<ISimilarityAlgorithm> algorithms)
        {
            _logger = logger;
            _ideaProvider = ideaProvider;
            _stopWordsProvider = stopWordsProvider;
            _analyzerService = analyzerService;
            _normalizer = normalizer;
            _algorithms = algorithms;
        }

        public void RunApp()
        {
            AnsiConsole.Write(new FigletText("Advanced Analyzer").Centered().Color(Color.Green));

            var ideas = _ideaProvider.GetIdeas();
            if(!ideas.Any())
            {
                AnsiConsole.MarkupLine("[red]Error:[/] No se cargaron ideas.");
                return;
            }

            var stopWords = _stopWordsProvider.GetStopWords();
            var invertedIndex = _analyzerService.GenerateInvertedIndex(ideas, stopWords);

            bool exit = false;
            while (!exit)
            {
                var selection = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .Title("\n[yellow]MÓDULOS AVANZADOS DE SIMILITUD[/]")
                        .PageSize(10)
                        .AddChoices(new[] {
                            "1. Ver palabras e índice (N-Grams/Unigrams)",
                            "2. Buscar ideas por palabra clave",
                            "3. Ejecutar algoritmo matemático de Similitud Global (Ensemble)",
                            "4. Comparar una Nueva Idea (Referencia cruzada Global)",
                            "5. Salir"
                        }));

                switch (selection)
                {
                    case "1. Ver palabras e índice (N-Grams/Unigrams)":
                        ShowWordIndex(invertedIndex);
                        break;
                    case "2. Buscar ideas por palabra clave":
                        SearchWord(invertedIndex, ideas);
                        break;
                    case "3. Ejecutar algoritmo matemático de Similitud Global (Ensemble)":
                        ShowEnsembleSimilarities(ideas, stopWords);
                        break;
                    case "4. Comparar una Nueva Idea (Referencia cruzada Global)":
                        CompareNewIdeaEnsemble(ideas, stopWords);
                        break;
                    case "5. Salir":
                        exit = true;
                        break;
                }
            }
        }

        private void ShowWordIndex(Dictionary<string, List<int>> invertedIndex)
        {
            var table = new Table().Border(TableBorder.Rounded).Title("[blue]Índice N-Grams/Unigrams[/]");
            table.AddColumn("Token");
            table.AddColumn("IDs de Ideas");

            foreach (var kvp in invertedIndex.OrderBy(k => k.Key))
            {
                table.AddRow($"[cyan]{kvp.Key}[/]", string.Join(", ", kvp.Value));
            }

            AnsiConsole.Write(table);
        }

        private void SearchWord(Dictionary<string, List<int>> invertedIndex, List<string> ideas)
        {
            var input = AnsiConsole.Ask<string>("[green]Ingresa la palabra o frase a buscar:[/] ");
            var word = _normalizer.Normalize(input);
            
            var matchingKey = invertedIndex.Keys.FirstOrDefault(k => k.Equals(word, StringComparison.OrdinalIgnoreCase));
            
            if (matchingKey != null)
            {
                var ideaIds = invertedIndex[matchingKey];
                AnsiConsole.MarkupLine($"\nEl token [yellow]{matchingKey}[/] aparece en {ideaIds.Count} idea(s):");
                foreach (var id in ideaIds)
                {
                    AnsiConsole.MarkupLine($"- [bold]Idea {id}[/]: {ideas[id - 1]}");
                }
            }
            else
            {
                AnsiConsole.MarkupLine($"\n[red]El token '{word}' no se encontró o es ignorado.[/]");
            }
        }

        private void ShowEnsembleSimilarities(List<string> ideas, HashSet<string> stopWords)
        {
            if (!_algorithms.Any())
            {
                AnsiConsole.MarkupLine("[red]Error: Ningún algoritmo disponible.[/]");
                return;
            }

            var allResults = new Dictionary<(int, int), SimilarityResult>();
            int algorithmCount = _algorithms.Count();

            // Ejecutamos todos los algoritmos por debajo de la cuerda y sumamos puntajes
            foreach(var algo in _algorithms)
            {
                var sim = algo.CalculateSimilarities(ideas, _normalizer, stopWords);
                foreach(var result in sim)
                {
                    var key = (result.Idea1Id, result.Idea2Id);
                    if (!allResults.ContainsKey(key)) {
                        allResults[key] = result;
                    } else {
                        allResults[key].Score += result.Score;
                        // Acumulamos las palabras comunes raras (union) en caso que varien, aunque para los 3 metodos base suelen ser las mismas.
                    }
                }
            }

            // Calculamos promedio (Ensemble Score) y filtramos umbral basico > 0.1
            foreach(var v in allResults.Values) {
                v.Score /= algorithmCount;
            }

            var finalSorted = allResults.Values.Where(v => v.Score > 0.05).OrderByDescending(x => x.Score).ToList();

            var table = new Table().Border(TableBorder.DoubleEdge).Title($"[green]Similitud Global (Promedio de {algorithmCount} modelos)[/]");
            table.AddColumn("Idea 1");
            table.AddColumn("Idea 2");
            table.AddColumn("Score Ensemble");
            table.AddColumn("Tokens en Común");

            foreach (var sim in finalSorted.Take(20))
            {
                table.AddRow(
                    $"[blue]Idea {sim.Idea1Id}[/]",
                    $"[blue]Idea {sim.Idea2Id}[/]",
                    $"[green]{sim.Score:P1}[/]", // Formateado como Porcentaje
                    $"[yellow]{string.Join(", ", sim.CommonWords)}[/]"
                );
            }

            AnsiConsole.Write(table);
        }

        private void CompareNewIdeaEnsemble(List<string> ideas, HashSet<string> stopWords)
        {
            if (!_algorithms.Any()) return;

            var newIdea = AnsiConsole.Ask<string>("\n[green]Ingresa tu nueva idea:[/]");
            
            int algorithmCount = _algorithms.Count();
            var allResults = new Dictionary<int, SimilarityResult>();

            AnsiConsole.MarkupLine($"\nRevisando con los {algorithmCount} modelos en paralelo (Ensemble)...\n");

            foreach(var algo in _algorithms)
            {
                var sim = algo.CompareNewIdea(newIdea, ideas, _normalizer, stopWords);
                foreach(var result in sim)
                {
                    var key = result.Idea2Id;
                    if (!allResults.ContainsKey(key)) {
                        allResults[key] = result;
                    } else {
                        allResults[key].Score += result.Score;
                    }
                }
            }

            foreach(var v in allResults.Values) {
                v.Score /= algorithmCount;
            }

            var similarities = allResults.Values.Where(v => v.Score > 0.05).OrderByDescending(x => x.Score).ToList();

            if (!similarities.Any())
            {
                AnsiConsole.MarkupLine("[grey]Tu idea no comparte ningún ecosistema léxico con las existentes.[/]");
            }
            else
            {
                foreach (var match in similarities.Take(5))
                {
                    AnsiConsole.MarkupLine($"👉 Match ([green]{match.Score:P1}[/]) con [bold blue]Idea {match.Idea2Id}[/]: {match.Idea2Text}");
                    AnsiConsole.MarkupLine($"   [grey]Tokens: {string.Join(", ", match.CommonWords)}[/]\n");
                }
            }
        }
    }
}
