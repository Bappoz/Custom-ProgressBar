using System;
using System.Text;

namespace TerminalChomper.UI
{
    /// <summary>
    /// Gera ASCII Art e figlets simples
    /// </summary>
    public static class AsciiArt
    {
        /// <summary>
        /// Desenha texto grande em estilo bloco
        /// </summary>
        public static void BigText(string text, ConsoleColor color = ConsoleColor.White)
        {
            // Fonte simples estilo banner
            var letters = GetBlockLetters();
            string upper = text.ToUpperInvariant();
            
            var oldColor = Console.ForegroundColor;
            Console.ForegroundColor = color;

            for (int row = 0; row < 5; row++)
            {
                var sb = new StringBuilder();
                foreach (char c in upper)
                {
                    if (letters.ContainsKey(c))
                        sb.Append(letters[c][row]);
                    else
                        sb.Append("     "); // Espaço para caracteres não suportados
                    
                    sb.Append(" "); // Espaço entre letras
                }
                Console.WriteLine(sb.ToString());
            }

            Console.ForegroundColor = oldColor;
        }

        /// <summary>
        /// Desenha uma linha separadora estilizada
        /// </summary>
        public static void Separator(
            int width = 50,
            char character = '═',
            ConsoleColor color = ConsoleColor.Gray,
            string? centerText = null)
        {
            var oldColor = Console.ForegroundColor;
            Console.ForegroundColor = color;

            if (string.IsNullOrEmpty(centerText))
            {
                Console.WriteLine(new string(character, width));
            }
            else
            {
                int textLen = centerText.Length + 2;
                int sideLen = (width - textLen) / 2;
                Console.WriteLine(
                    new string(character, sideLen) +
                    $" {centerText} " +
                    new string(character, width - sideLen - textLen));
            }

            Console.ForegroundColor = oldColor;
        }

        /// <summary>
        /// Desenha um gradiente horizontal
        /// </summary>
        public static void GradientLine(int width = 50)
        {
            char[] gradientChars = { ' ', '░', '▒', '▓', '█', '▓', '▒', '░', ' ' };

            for (int i = 0; i < width; i++)
            {
                int index = (i * gradientChars.Length) / width;
                Console.Write(gradientChars[index]);
            }
            Console.WriteLine();
        }

        /// <summary>
        /// Imprime um logo/icone de sucesso
        /// </summary>
        public static void Success(string message = "SUCCESS")
        {
            var oldColor = Console.ForegroundColor;
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(@"
  ╔═══════════════════════════╗
  ║   ✓ ✓ ✓   SUCCESS   ✓ ✓ ✓   ║
  ╚═══════════════════════════╝");
            Console.WriteLine($"  {message}");
            Console.ForegroundColor = oldColor;
        }

        /// <summary>
        /// Imprime um logo/icone de erro
        /// </summary>
        public static void Error(string message = "ERROR")
        {
            var oldColor = Console.ForegroundColor;
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(@"
  ╔═══════════════════════════╗
  ║   ✗ ✗ ✗    ERROR    ✗ ✗ ✗   ║
  ╚═══════════════════════════╝");
            Console.WriteLine($"  {message}");
            Console.ForegroundColor = oldColor;
        }

        /// <summary>
        /// Imprime um logo/icone de warning
        /// </summary>
        public static void Warning(string message = "WARNING")
        {
            var oldColor = Console.ForegroundColor;
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(@"
  ╔═══════════════════════════╗
  ║   ⚠ ⚠ ⚠   WARNING   ⚠ ⚠ ⚠   ║
  ╚═══════════════════════════╝");
            Console.WriteLine($"  {message}");
            Console.ForegroundColor = oldColor;
        }

        /// <summary>
        /// Imprime um logo/icone informativo
        /// </summary>
        public static void Info(string message = "INFO")
        {
            var oldColor = Console.ForegroundColor;
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(@"
  ╔═══════════════════════════╗
  ║   ℹ ℹ ℹ     INFO     ℹ ℹ ℹ   ║
  ╚═══════════════════════════╝");
            Console.WriteLine($"  {message}");
            Console.ForegroundColor = oldColor;
        }

        private static System.Collections.Generic.Dictionary<char, string[]> GetBlockLetters()
        {
            return new()
            {
                ['A'] = new[] { " ███ ", "█   █", "█████", "█   █", "█   █" },
                ['B'] = new[] { "████ ", "█   █", "████ ", "█   █", "████ " },
                ['C'] = new[] { " ████", "█    ", "█    ", "█    ", " ████" },
                ['D'] = new[] { "████ ", "█   █", "█   █", "█   █", "████ " },
                ['E'] = new[] { "█████", "█    ", "████ ", "█    ", "█████" },
                ['F'] = new[] { "█████", "█    ", "████ ", "█    ", "█    " },
                ['G'] = new[] { " ████", "█    ", "█  ██", "█   █", " ████" },
                ['H'] = new[] { "█   █", "█   █", "█████", "█   █", "█   █" },
                ['I'] = new[] { "█████", "  █  ", "  █  ", "  █  ", "█████" },
                ['J'] = new[] { "█████", "   █ ", "   █ ", "█  █ ", " ██  " },
                ['K'] = new[] { "█   █", "█  █ ", "███  ", "█  █ ", "█   █" },
                ['L'] = new[] { "█    ", "█    ", "█    ", "█    ", "█████" },
                ['M'] = new[] { "█   █", "██ ██", "█ █ █", "█   █", "█   █" },
                ['N'] = new[] { "█   █", "██  █", "█ █ █", "█  ██", "█   █" },
                ['O'] = new[] { " ███ ", "█   █", "█   █", "█   █", " ███ " },
                ['P'] = new[] { "████ ", "█   █", "████ ", "█    ", "█    " },
                ['Q'] = new[] { " ███ ", "█   █", "█ █ █", "█  █ ", " ██ █" },
                ['R'] = new[] { "████ ", "█   █", "████ ", "█  █ ", "█   █" },
                ['S'] = new[] { " ████", "█    ", " ███ ", "    █", "████ " },
                ['T'] = new[] { "█████", "  █  ", "  █  ", "  █  ", "  █  " },
                ['U'] = new[] { "█   █", "█   █", "█   █", "█   █", " ███ " },
                ['V'] = new[] { "█   █", "█   █", "█   █", " █ █ ", "  █  " },
                ['W'] = new[] { "█   █", "█   █", "█ █ █", "██ ██", "█   █" },
                ['X'] = new[] { "█   █", " █ █ ", "  █  ", " █ █ ", "█   █" },
                ['Y'] = new[] { "█   █", " █ █ ", "  █  ", "  █  ", "  █  " },
                ['Z'] = new[] { "█████", "   █ ", "  █  ", " █   ", "█████" },
                ['0'] = new[] { " ███ ", "█  ██", "█ █ █", "██  █", " ███ " },
                ['1'] = new[] { " ██  ", "  █  ", "  █  ", "  █  ", "█████" },
                ['2'] = new[] { " ███ ", "█   █", "  ██ ", " █   ", "█████" },
                ['3'] = new[] { "████ ", "    █", " ███ ", "    █", "████ " },
                ['4'] = new[] { "█   █", "█   █", "█████", "    █", "    █" },
                ['5'] = new[] { "█████", "█    ", "████ ", "    █", "████ " },
                ['6'] = new[] { " ████", "█    ", "████ ", "█   █", " ███ " },
                ['7'] = new[] { "█████", "    █", "   █ ", "  █  ", " █   " },
                ['8'] = new[] { " ███ ", "█   █", " ███ ", "█   █", " ███ " },
                ['9'] = new[] { " ███ ", "█   █", " ████", "    █", "████ " },
                [' '] = new[] { "     ", "     ", "     ", "     ", "     " },
                ['!'] = new[] { "  █  ", "  █  ", "  █  ", "     ", "  █  " },
                ['?'] = new[] { " ███ ", "█   █", "  ██ ", "     ", "  █  " },
                ['.'] = new[] { "     ", "     ", "     ", "     ", "  █  " },
            };
        }
    }
}
