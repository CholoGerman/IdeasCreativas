using System.Collections.Generic;

namespace IdeaAnalyzer
{
    public static class StopWords
    {
        public static readonly HashSet<string> List;

        static StopWords()
        {
            var rawStopWords = new string[] {
                "a", "al", "algo", "algunas", "algunos", "ante", "antes", "como", "con", "contra", 
                "cual", "cuando", "de", "del", "desde", "donde", "durante", "e", "el", "ella", 
                "ellas", "ellos", "en", "entre", "era", "erais", "eran", "eras", "eres", "es", 
                "esa", "esas", "ese", "eso", "esos", "esta", "estas", "este", "esto", "estos", 
                "fue", "fui", "ha", "han", "has", "hasta", "hay", "he", "la", "las", "le", "les", 
                "lo", "los", "me", "mi", "mis", "mucho", "muchos", "muy", "mas", "nada", "ni", 
                "no", "nos", "nosotras", "nosotros", "nuestra", "nuestras", "nuestro", "nuestros", 
                "o", "os", "otra", "otras", "otro", "otros", "para", "pero", "poco", "por", 
                "porque", "que", "quien", "quienes", "se", "sea", "sean", "sin", "sobre", "sois", 
                "somos", "son", "soy", "su", "sus", "si", "tambien", "tanto", "te", "tiene", "tienen", 
                "todo", "todos", "tu", "tus", "un", "una", "uno", "unos", "unas", "ya", "y", "sus",
                // Palabras adicionales
                "mediante", "distintos", "distintas", "cierto", "cierta", "cada", "dar",
                "hacia", "segun", "tras"
            };

            List = new HashSet<string>();
            foreach(var sw in rawStopWords)
            {
                // Nos aseguramos que las stop words estén normalizadas también (sin tildes, en minúsculas)
                List.Add(IdeaProcessor.Normalize(sw));
            }
        }
    }
}
