using System;
using System.Text;
using TerminalChomper.Core;

namespace TerminalChomper.ProgressBars
{
    /// <summary>
    /// Barra de progresso estilo Matrix/Hacker com caracteres aleatórios
    /// [01001100101010010101] 55%
    /// </summary>
    public class MatrixProgressBar : ProgressBarBase
    {
        private static readonly Random Rng = new Random();
        private static readonly char[] MatrixChars = "01アイウエオカキクケコサシスセソタチツテトナニヌネノ".ToCharArray();
        private readonly bool _binaryOnly;

        public MatrixProgressBar(
            int width = 30,
            int frameDelayMs = 50,
            ConsoleColor? barColor = ConsoleColor.Green,
            bool binaryOnly = false)
            : base(width, frameDelayMs, barColor)
        {
            _binaryOnly = binaryOnly;
        }

        protected override void DrawFrame(int frameNumber, bool final)
        {
            int filled = (CurrentProgress * Width) / 100;

            var bar = new StringBuilder();
            bar.Append('[');

            for (int i = 0; i < Width; i++)
            {
                if (i < filled)
                {
                    if (!final)
                    {
                        if (_binaryOnly)
                        {
                            bar.Append(Rng.Next(2) == 0 ? '0' : '1');
                        }
                        else
                        {
                            bar.Append(MatrixChars[Rng.Next(MatrixChars.Length)]);
                        }
                    }
                    else
                    {
                        bar.Append('█');
                    }
                }
                else
                {
                    bar.Append(' ');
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
