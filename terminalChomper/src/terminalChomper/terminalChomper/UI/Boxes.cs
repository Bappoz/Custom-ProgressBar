using System;
using System.Collections.Generic;
using System.Text;

namespace TerminalChomper.UI
{
    /// <summary>
    /// Cria caixas e bordas no terminal
    /// </summary>
    public static class Boxes
    {
        /// <summary>
        /// Estilos de bordas disponíveis
        /// </summary>
        public enum BorderStyle
        {
            Single,     // ┌─┐│└┘
            Double,     // ╔═╗║╚╝
            Rounded,    // ╭─╮│╰╯
            Heavy,      // ┏━┓┃┗┛
            Ascii       // +-+|+-+
        }

        private static readonly Dictionary<BorderStyle, (char TL, char TR, char BL, char BR, char H, char V)> BorderChars = new()
        {
            [BorderStyle.Single] = ('┌', '┐', '└', '┘', '─', '│'),
            [BorderStyle.Double] = ('╔', '╗', '╚', '╝', '═', '║'),
            [BorderStyle.Rounded] = ('╭', '╮', '╰', '╯', '─', '│'),
            [BorderStyle.Heavy] = ('┏', '┓', '┗', '┛', '━', '┃'),
            [BorderStyle.Ascii] = ('+', '+', '+', '+', '-', '|')
        };

        /// <summary>
        /// Desenha uma caixa com texto
        /// </summary>
        public static void DrawBox(
            string text,
            BorderStyle style = BorderStyle.Double,
            ConsoleColor borderColor = ConsoleColor.White,
            ConsoleColor textColor = ConsoleColor.White,
            int padding = 2,
            bool center = false)
        {
            var (tl, tr, bl, br, h, v) = BorderChars[style];
            var lines = text.Split('\n');
            int maxWidth = 0;
            foreach (var line in lines)
                maxWidth = Math.Max(maxWidth, line.Length);

            int innerWidth = maxWidth + padding * 2;

            var oldColor = Console.ForegroundColor;

            // Top border
            Console.ForegroundColor = borderColor;
            Console.WriteLine($"{tl}{new string(h, innerWidth)}{tr}");

            // Content lines
            foreach (var line in lines)
            {
                Console.ForegroundColor = borderColor;
                Console.Write(v);
                
                string paddedLine = center 
                    ? line.PadLeft((innerWidth + line.Length) / 2).PadRight(innerWidth)
                    : new string(' ', padding) + line.PadRight(maxWidth) + new string(' ', padding);

                Console.ForegroundColor = textColor;
                Console.Write(paddedLine);

                Console.ForegroundColor = borderColor;
                Console.WriteLine(v);
            }

            // Bottom border
            Console.ForegroundColor = borderColor;
            Console.WriteLine($"{bl}{new string(h, innerWidth)}{br}");

            Console.ForegroundColor = oldColor;
        }

        /// <summary>
        /// Desenha uma caixa com título
        /// </summary>
        public static void DrawBoxWithTitle(
            string title,
            string content,
            BorderStyle style = BorderStyle.Double,
            ConsoleColor borderColor = ConsoleColor.Cyan,
            ConsoleColor titleColor = ConsoleColor.Yellow,
            ConsoleColor textColor = ConsoleColor.White,
            int padding = 2)
        {
            var (tl, tr, bl, br, h, v) = BorderChars[style];
            var lines = content.Split('\n');
            int maxWidth = title.Length;
            foreach (var line in lines)
                maxWidth = Math.Max(maxWidth, line.Length);

            int innerWidth = maxWidth + padding * 2;

            var oldColor = Console.ForegroundColor;

            // Top border with title
            Console.ForegroundColor = borderColor;
            Console.Write(tl);
            Console.Write(h);
            Console.ForegroundColor = titleColor;
            Console.Write($" {title} ");
            Console.ForegroundColor = borderColor;
            Console.WriteLine(new string(h, innerWidth - title.Length - 3) + tr);

            // Content lines
            foreach (var line in lines)
            {
                Console.ForegroundColor = borderColor;
                Console.Write(v);
                Console.ForegroundColor = textColor;
                Console.Write(new string(' ', padding) + line.PadRight(maxWidth) + new string(' ', padding));
                Console.ForegroundColor = borderColor;
                Console.WriteLine(v);
            }

            // Bottom border
            Console.ForegroundColor = borderColor;
            Console.WriteLine($"{bl}{new string(h, innerWidth)}{br}");

            Console.ForegroundColor = oldColor;
        }
    }
}
