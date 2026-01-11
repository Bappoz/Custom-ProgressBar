using System;
using System.Text;
using TerminalChomper.Core;

namespace TerminalChomper.ProgressBars
{
    /// <summary>
    /// Barra de progresso com blocos verticais de altura variável
    /// ▁▂▃▄▅▆▇█████████▁▁▁▁▁▁ 60%
    /// </summary>
    public class VerticalBlockProgressBar : ProgressBarBase
    {
        private static readonly char[] BlockChars = { '▁', '▂', '▃', '▄', '▅', '▆', '▇', '█' };
        private readonly bool _wavyEffect;

        public VerticalBlockProgressBar(
            int width = 30,
            int frameDelayMs = 80,
            ConsoleColor? barColor = ConsoleColor.DarkCyan,
            bool wavyEffect = true)
            : base(width, frameDelayMs, barColor)
        {
            _wavyEffect = wavyEffect;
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
                    if (_wavyEffect && !final)
                    {
                        // Cria um efeito de onda nos blocos
                        int waveOffset = (int)(Math.Sin((frameNumber + i) * 0.5) * 2);
                        int blockIndex = BlockChars.Length - 1 + waveOffset;
                        blockIndex = Math.Clamp(blockIndex, 0, BlockChars.Length - 1);
                        bar.Append(BlockChars[blockIndex]);
                    }
                    else
                    {
                        bar.Append(BlockChars[^1]); // Bloco completo
                    }
                }
                else
                {
                    bar.Append(BlockChars[0]); // Bloco mínimo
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
