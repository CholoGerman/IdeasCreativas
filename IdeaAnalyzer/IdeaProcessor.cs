using System.Text;
using System.Text.RegularExpressions;

namespace IdeaAnalyzer
{
    public class IdeaProcessor
    {
        public static string Normalize(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return string.Empty;

            // Convertir a minúsculas
            string normalized = input.ToLowerInvariant();

            // Eliminar tildes/acentos
            normalized = RemoveDiacritics(normalized);

            // Eliminar signos de puntuación (mantiene letras y números)
            normalized = Regex.Replace(normalized, @"\p{P}", "");

            return normalized.Trim();
        }

        private static string RemoveDiacritics(string text)
        {
            var normalizedString = text.Normalize(NormalizationForm.FormD);
            var stringBuilder = new StringBuilder();

            foreach (var c in normalizedString)
            {
                var unicodeCategory = System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c);
                if (unicodeCategory != System.Globalization.UnicodeCategory.NonSpacingMark)
                {
                    stringBuilder.Append(c);
                }
            }

            return stringBuilder.ToString().Normalize(NormalizationForm.FormC);
        }

        public static HashSet<string> TokenizeAndFilter(string normalizedIdea)
        {
            // Separar por espacios y saltos de línea
            var words = normalizedIdea.Split(new[] { ' ', '\r', '\n', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            var filteredWords = new HashSet<string>();

            foreach (var word in words)
            {
                if (!StopWords.List.Contains(word) && string.IsNullOrWhiteSpace(word) == false)
                {
                    filteredWords.Add(word); // HashSet evita duplicados automáticamente dentro de la misma idea
                }
            }

            return filteredWords;
        }
    }
}
