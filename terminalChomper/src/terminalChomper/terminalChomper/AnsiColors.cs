using System;

namespace TerminalChomper
{
    /// <summary>
    /// Cores ANSI para terminais que suportam
    /// Permite cores mais ricas além das 16 cores do Console
    /// </summary>
    public static class AnsiColors
    {
        private const string Escape = "\x1b[";
        private const string Reset = "\x1b[0m";

        /// <summary>
        /// Verifica se o terminal suporta cores ANSI
        /// </summary>
        public static bool IsSupported
        {
            get
            {
                try
                {
                    string? term = Environment.GetEnvironmentVariable("TERM");
                    string? colorTerm = Environment.GetEnvironmentVariable("COLORTERM");
                    
                    // Windows Terminal e VSCode suportam
                    if (Environment.GetEnvironmentVariable("WT_SESSION") != null ||
                        Environment.GetEnvironmentVariable("VSCODE_INJECTION") != null)
                        return true;

                    return !string.IsNullOrEmpty(colorTerm) || 
                           (term != null && (term.Contains("color") || term.Contains("xterm")));
                }
                catch
                {
                    return false;
                }
            }
        }

        /// <summary>
        /// Habilita suporte ANSI no Windows
        /// </summary>
        public static void EnableWindowsAnsi()
        {
            if (OperatingSystem.IsWindows())
            {
                try
                {
                    // Tenta habilitar modo virtual terminal
                    Console.Write("\x1b[0m");
                }
                catch { }
            }
        }

        /// <summary>
        /// Reseta todas as formatações
        /// </summary>
        public static string ResetAll() => Reset;

        /// <summary>
        /// Aplica cor RGB ao texto (foreground)
        /// </summary>
        public static string Rgb(byte r, byte g, byte b) => $"{Escape}38;2;{r};{g};{b}m";

        /// <summary>
        /// Aplica cor RGB ao fundo (background)
        /// </summary>
        public static string BgRgb(byte r, byte g, byte b) => $"{Escape}48;2;{r};{g};{b}m";

        /// <summary>
        /// Texto em negrito
        /// </summary>
        public static string Bold => $"{Escape}1m";

        /// <summary>
        /// Texto sublinhado
        /// </summary>
        public static string Underline => $"{Escape}4m";

        /// <summary>
        /// Texto piscando (alguns terminais)
        /// </summary>
        public static string Blink => $"{Escape}5m";

        /// <summary>
        /// Inverte cores
        /// </summary>
        public static string Invert => $"{Escape}7m";

        /// <summary>
        /// Texto itálico
        /// </summary>
        public static string Italic => $"{Escape}3m";

        /// <summary>
        /// Texto riscado
        /// </summary>
        public static string Strikethrough => $"{Escape}9m";

        // Cores padrão
        public static string Black => $"{Escape}30m";
        public static string Red => $"{Escape}31m";
        public static string Green => $"{Escape}32m";
        public static string Yellow => $"{Escape}33m";
        public static string Blue => $"{Escape}34m";
        public static string Magenta => $"{Escape}35m";
        public static string Cyan => $"{Escape}36m";
        public static string White => $"{Escape}37m";

        // Cores brilhantes
        public static string BrightBlack => $"{Escape}90m";
        public static string BrightRed => $"{Escape}91m";
        public static string BrightGreen => $"{Escape}92m";
        public static string BrightYellow => $"{Escape}93m";
        public static string BrightBlue => $"{Escape}94m";
        public static string BrightMagenta => $"{Escape}95m";
        public static string BrightCyan => $"{Escape}96m";
        public static string BrightWhite => $"{Escape}97m";

        // Cores de fundo
        public static string BgBlack => $"{Escape}40m";
        public static string BgRed => $"{Escape}41m";
        public static string BgGreen => $"{Escape}42m";
        public static string BgYellow => $"{Escape}43m";
        public static string BgBlue => $"{Escape}44m";
        public static string BgMagenta => $"{Escape}45m";
        public static string BgCyan => $"{Escape}46m";
        public static string BgWhite => $"{Escape}47m";

        /// <summary>
        /// Colore uma string e reseta no final
        /// </summary>
        public static string Colorize(string text, byte r, byte g, byte b)
            => $"{Rgb(r, g, b)}{text}{Reset}";

        /// <summary>
        /// Cria um gradiente de cores em um texto
        /// </summary>
        public static string GradientText(string text, (byte r, byte g, byte b) from, (byte r, byte g, byte b) to)
        {
            var sb = new System.Text.StringBuilder();
            
            for (int i = 0; i < text.Length; i++)
            {
                float t = (float)i / Math.Max(1, text.Length - 1);
                
                byte r = (byte)(from.r + (to.r - from.r) * t);
                byte g = (byte)(from.g + (to.g - from.g) * t);
                byte b = (byte)(from.b + (to.b - from.b) * t);

                sb.Append(Rgb(r, g, b));
                sb.Append(text[i]);
            }

            sb.Append(Reset);
            return sb.ToString();
        }

        /// <summary>
        /// Escreve texto com gradiente no console
        /// </summary>
        public static void WriteGradient(string text, (byte r, byte g, byte b) from, (byte r, byte g, byte b) to)
        {
            Console.Write(GradientText(text, from, to));
        }

        /// <summary>
        /// Escreve linha com gradiente no console
        /// </summary>
        public static void WriteLineGradient(string text, (byte r, byte g, byte b) from, (byte r, byte g, byte b) to)
        {
            Console.WriteLine(GradientText(text, from, to));
        }
    }
}
