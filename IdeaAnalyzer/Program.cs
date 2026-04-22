using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace IdeaAnalyzer
{
    class Program
    {
        static void Main(string[] args)
        {
            // Try different paths for the 'ideas' file depending on how the app is executed
            string ideasFilePath = "ideas";
            if (!File.Exists(ideasFilePath))
            {
                if (File.Exists("../ideas")) ideasFilePath = "../ideas";
                else if (File.Exists("../../ideas")) ideasFilePath = "../../ideas";
                else if (File.Exists("../../../ideas")) ideasFilePath = "../../../ideas";
                else if (File.Exists(@"c:\Users\admin\Documents\FrancoGerman\Nueva carpeta (3)\ideas")) ideasFilePath = @"c:\Users\admin\Documents\FrancoGerman\Nueva carpeta (3)\ideas";
            }

            if (!File.Exists(ideasFilePath))
            {
                Console.WriteLine($"Error: No se encontró el archivo de ideas.");
                Console.WriteLine($"Asegúrate de que exista en la ruta de trabajo.");
                return;
            }

            Console.WriteLine($"Leyendo archivo: {Path.GetFullPath(ideasFilePath)}");

            var lines = File.ReadAllLines(ideasFilePath);
            var ideas = new List<string>();

            // Limpiar ideas en blanco y asignar a la lista
            foreach (var line in lines)
            {
                if (!string.IsNullOrWhiteSpace(line))
                {
                    ideas.Add(line.Trim());
                }
            }

            if (ideas.Count == 0)
            {
                Console.WriteLine("El archivo de ideas está vacío.");
                return;
            }

            // Índice invertido: Palabra -> Lista de IDs de idea (1-indexed)
            var invertedIndex = new Dictionary<string, List<int>>();

            for (int i = 0; i < ideas.Count; i++)
            {
                string normalizedIdea = IdeaProcessor.Normalize(ideas[i]);
                HashSet<string> uniqueWordsInIdea = IdeaProcessor.TokenizeAndFilter(normalizedIdea);

                foreach (var word in uniqueWordsInIdea)
                {
                    if (!invertedIndex.ContainsKey(word))
                    {
                        invertedIndex[word] = new List<int>();
                    }
                    invertedIndex[word].Add(i + 1); // +1 para que sea más legible (Idea 1, 2, ...)
                }
            }

            bool exit = false;

            while (!exit)
            {
                Console.WriteLine("\n=============================");
                Console.WriteLine("--- ANALIZADOR DE IDEAS ---");
                Console.WriteLine("=============================");
                Console.WriteLine("1. Ver listado completo de palabras e ideas");
                Console.WriteLine("2. Buscar una palabra");
                Console.WriteLine("3. Ver similitud entre ideas (Palabras en común)");
                Console.WriteLine("4. Salir");
                Console.Write("Seleccione una opción: ");
                
                var option = Console.ReadLine();
                Console.WriteLine();

                switch (option)
                {
                    case "1":
                        ShowCompleteList(invertedIndex);
                        break;
                    case "2":
                        SearchWord(invertedIndex, ideas);
                        break;
                    case "3":
                        ShowSimilarities(invertedIndex, ideas);
                        break;
                    case "4":
                        exit = true;
                        Console.WriteLine("Saliendo...");
                        break;
                    default:
                        Console.WriteLine("Opción no válida.");
                        break;
                }
            }
        }

        static void ShowCompleteList(Dictionary<string, List<int>> invertedIndex)
        {
            Console.WriteLine("--- LISTADO DE PALABRAS ---");
            
            // Ordenar alfabéticamente
            var sortedIndex = invertedIndex.OrderBy(x => x.Key);
            
            foreach (var kvp in sortedIndex)
            {
                Console.WriteLine($"- {kvp.Key}: aparece en idea(s) [{string.Join(", ", kvp.Value)}]");
            }
        }

        static void SearchWord(Dictionary<string, List<int>> invertedIndex, List<string> ideas)
        {
            Console.Write("Ingrese la palabra a buscar: ");
            string input = Console.ReadLine();
            
            if (string.IsNullOrWhiteSpace(input)) return;
            
            string searchWord = IdeaProcessor.Normalize(input);

            if (invertedIndex.TryGetValue(searchWord, out List<int> ideaIds))
            {
                Console.WriteLine($"\nLa palabra '{searchWord}' fue encontrada en {ideaIds.Count} idea(s):");
                foreach (int id in ideaIds)
                {
                    Console.WriteLine($"[Idea {id}] {ideas[id - 1]}");
                }
            }
            else
            {
                Console.WriteLine($"\nLa palabra '{searchWord}' no se encontró en ninguna idea.");
                
                // Tratar de buscar si es subcadena
                var submatches = invertedIndex.Keys.Where(k => k.Contains(searchWord)).ToList();
                if (submatches.Any())
                {
                    Console.WriteLine($"¿Quizás quisiste decir alguna de estas?: {string.Join(", ", submatches)}");
                }
            }
        }

        static void ShowSimilarities(Dictionary<string, List<int>> invertedIndex, List<string> ideas)
        {
            Console.WriteLine("--- SIMILITUD ENTRE IDEAS ---");
            
            // Mapear cada Idea ID al set de palabras que contiene
            var ideaWords = new Dictionary<int, HashSet<string>>();
            
            for (int i = 1; i <= ideas.Count; i++)
            {
                ideaWords[i] = new HashSet<string>();
            }

            foreach (var kvp in invertedIndex)
            {
                foreach (var ideaId in kvp.Value)
                {
                    ideaWords[ideaId].Add(kvp.Key);
                }
            }

            // Calcular intersecciones
            // Tupla: Idea1, Idea2, Cantidad_Comun, Lista_Palabras
            var similarities = new List<Tuple<int, int, int, List<string>>>(); 

            for (int i = 1; i <= ideas.Count; i++)
            {
                for (int j = i + 1; j <= ideas.Count; j++)
                {
                    var commonWords = ideaWords[i].Intersect(ideaWords[j]).ToList();
                    if (commonWords.Count > 0)
                    {
                        similarities.Add(new Tuple<int, int, int, List<string>>(i, j, commonWords.Count, commonWords));
                    }
                }
            }

            // Ordenar por cantidad de palabras en común descendente
            similarities = similarities.OrderByDescending(s => s.Item3).ToList();

            if (similarities.Count == 0)
            {
                Console.WriteLine("No se encontraron ideas con palabras en común.");
                return;
            }

            int topCount = Math.Min(20, similarities.Count); // Mostrar las 20 mejores afinidades
            foreach (var match in similarities.Take(topCount)) 
            {
                Console.WriteLine($"[Idea {match.Item1}] y [Idea {match.Item2}] comparten {match.Item3} palabra(s): {string.Join(", ", match.Item4)}");
            }
            
            if(similarities.Count > topCount)
            {
               Console.WriteLine($"... y {similarities.Count - topCount} pares de ideas más tienen coincidencia.");
            }
        }
    }
}
