using System;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ProfessionalAnalyzer.Algorithms;
using ProfessionalAnalyzer.Interfaces;
using ProfessionalAnalyzer.Services;
using Spectre.Console;

namespace ProfessionalAnalyzer
{
    class Program
    {
        static void Main(string[] args)
        {
            var services = new ServiceCollection();

            // Configure Logging
            services.AddLogging(configure =>
            {
                configure.AddConsole();
                configure.SetMinimumLevel(LogLevel.Warning); // Warning to not clutter Spectre UI with Information logs
            });

            // Register Core Services
            services.AddSingleton<ITextNormalizer, TextNormalizer>();
            services.AddSingleton<IIdeaProvider, FileIdeaProvider>();
            services.AddSingleton<IStopWordsProvider, FileStopWordsProvider>();
            services.AddSingleton<IAnalyzerService, AnalyzerService>();
            
            // Register Mathematical Strategies
            services.AddSingleton<ISimilarityAlgorithm, JaccardSimilarity>();
            services.AddSingleton<ISimilarityAlgorithm, DiceSimilarity>();
            services.AddSingleton<ISimilarityAlgorithm, OverlapSimilarity>();

            // Register UI layer
            services.AddSingleton<IUserInterface, SpectreUserInterface>();

            var serviceProvider = services.BuildServiceProvider();

            try
            {
                var ui = serviceProvider.GetRequiredService<IUserInterface>();
                ui.RunApp();
            }
            catch(Exception ex)
            {
                AnsiConsole.WriteException(ex);
            }
        }
    }
}
