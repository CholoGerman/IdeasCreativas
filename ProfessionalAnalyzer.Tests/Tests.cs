using System;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Moq;
using ProfessionalAnalyzer.Interfaces;
using ProfessionalAnalyzer.Models;
using ProfessionalAnalyzer.Services;
using Xunit;

namespace ProfessionalAnalyzer.Tests
{
    public class TextNormalizerTests
    {
        [Fact]
        public void Normalize_ShouldRemoveDiacriticsAndPunctuation()
        {
            // Arrange
            var normalizer = new TextNormalizer();
            string input = "¡Música, gráfico y acción!";

            // Act
            var result = normalizer.Normalize(input);

            // Assert
            Assert.Equal("musica grafico y accion", result);
        }

        [Fact]
        public void TokenizeAndFilter_ShouldRemoveStopWords()
        {
            // Arrange
            var normalizer = new TextNormalizer();
            var text = "listar las canciones de mis amigos";
            var stopWords = new HashSet<string> { "las", "de", "mis" };

            // Act
            var result = normalizer.TokenizeAndFilter(text, stopWords);

            // Assert
            Assert.Contains("listar", result);
            Assert.Contains("canciones", result);
            Assert.Contains("amigos", result);
            Assert.DoesNotContain("las", result);
        }
    }

    public class AnalyzerServiceTests
    {
        [Fact]
        public void CalculateSimilarities_ShouldReturnCorrectCount()
        {
            // Arrange
            var mockLogger = new Mock<ILogger<AnalyzerService>>();
            var mockNormalizer = new Mock<ITextNormalizer>();
            
            // Setup el servicio con mocks o instancias reales si no tienen dependencias externas complejas
            // En este caso, para el esqueleto usamos el real ya que TextNormalizer no requiere dependencias.
            var service = new AnalyzerService(mockLogger.Object, new TextNormalizer());

            var ideas = new List<string>
            {
                "idea de prueba uno",
                "idea de prueba dos",
                "totalmente distinto"
            };

            var stopWords = new HashSet<string> { "de" };

            // Act
            var index = service.GenerateInvertedIndex(ideas, stopWords);
            var similarities = service.CalculateSimilarities(index, ideas);

            // Assert
            Assert.NotEmpty(similarities);
            Assert.Contains(similarities, s => s.Idea1Id == 1 && s.Idea2Id == 2 && s.CommonWordCount == 2); // "idea", "prueba"
        }
    }

    public class FileIdeaProviderTests
    {
        [Fact]
        public void GetIdeas_ShouldReturnEmptyList_WhenFileDoesNotExist()
        {
            // Arrange
            var mockLogger = new Mock<ILogger<FileIdeaProvider>>();
            var provider = new FileIdeaProvider(mockLogger.Object, "inexistente.json");

            // Act
            var ideas = provider.GetIdeas();

            // Assert
            Assert.Empty(ideas);
        }
    }
}
