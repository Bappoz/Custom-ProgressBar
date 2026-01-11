using System;
using System.Text;
using TerminalChomper.Core;

namespace TerminalChomper.ProgressBars
{
    /// <summary>
    /// Barra de progresso com onda animada
    /// ≋≋≋≋≋≋≋≈≈≈~~ 55%
    /// </summary>
    public class WaveProgressBar : ProgressBarBase
    {
        private static readonly char[] WaveFrames = { '~', '≈', '≋', '≈' };
        private readonly bool _animate;

        public WaveProgressBar(
            int width = 30,
            int frameDelayMs = 100,
            ConsoleColor? barColor = ConsoleColor.Blue,
            bool animate = true)
            : base(width, frameDelayMs, barColor)
        {
            _animate = animate;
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
                    if (_animate && !final)
                    {
                        int waveIndex = (frameNumber + i) % WaveFrames.Length;
                        bar.Append(WaveFrames[waveIndex]);
                    }
                    else
                    {
                        bar.Append('≋');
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
