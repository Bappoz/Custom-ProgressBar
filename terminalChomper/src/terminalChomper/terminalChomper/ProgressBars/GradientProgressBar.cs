using System;
using System.Text;
using TerminalChomper.Core;

namespace TerminalChomper.ProgressBars
{
    /// <summary>
    /// Barra de progresso com gradiente usando caracteres de diferentes densidades
    /// ████▓▓▒▒░░░░░░░░░░░░░░ 35%
    /// </summary>
    public class GradientProgressBar : ProgressBarBase
    {
        private static readonly char[] GradientChars = { '█', '▓', '▒', '░', ' ' };
        private readonly bool _smoothTransition;

        public GradientProgressBar(
            int width = 40,
            int frameDelayMs = 60,
            ConsoleColor? barColor = ConsoleColor.Cyan,
            bool smoothTransition = true)
            : base(width, frameDelayMs, barColor)
        {
            _smoothTransition = smoothTransition;
        }

        protected override void DrawFrame(int frameNumber, bool final)
        {
            var bar = new StringBuilder();
            bar.Append('[');

            double progressPerChar = 100.0 / Width;

            for (int i = 0; i < Width; i++)
            {
                double charProgress = (i + 1) * progressPerChar;
                
                if (CurrentProgress >= charProgress)
                {
                    bar.Append(GradientChars[0]); // Totalmente preenchido
                }
                else if (_smoothTransition && CurrentProgress > (i * progressPerChar))
                {
                    // Transição suave entre preenchido e vazio
                    double fillPercent = (CurrentProgress - (i * progressPerChar)) / progressPerChar;
                    int gradientIndex = (int)((1 - fillPercent) * (GradientChars.Length - 1));
                    gradientIndex = Math.Clamp(gradientIndex, 0, GradientChars.Length - 1);
                    bar.Append(GradientChars[gradientIndex]);
                }
                else
                {
                    bar.Append(GradientChars[^1]); // Vazio
                }
            }

            bar.Append(']');
            bar.Append($" {CurrentProgress,3}%");

            lock (ConsoleLock)
            {
                var oldColor = Console.ForegroundColor;
                if (BarColor.HasValue) Console.ForegroundColor = BarColor.Value;
                Console.Write('\r' + bar.ToString());
                Console.ForegroundColor = oldColor;
            }
        }
    }
}
