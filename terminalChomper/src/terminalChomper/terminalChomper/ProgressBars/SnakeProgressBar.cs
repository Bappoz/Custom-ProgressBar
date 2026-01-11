using System;
using System.Text;
using TerminalChomper.Core;

namespace TerminalChomper.ProgressBars
{
    /// <summary>
    /// Barra de progresso estilo cobra/snake que se move
    /// ═══════════●═══════════════════ 45%
    /// </summary>
    public class SnakeProgressBar : ProgressBarBase
    {
        private readonly char _trackChar;
        private readonly char _headChar;
        private readonly char _bodyChar;
        private readonly int _snakeLength;

        public SnakeProgressBar(
            int width = 35,
            char trackChar = '═',
            char headChar = '●',
            char bodyChar = '○',
            int snakeLength = 3,
            int frameDelayMs = 50,
            ConsoleColor? barColor = ConsoleColor.Magenta)
            : base(width, frameDelayMs, barColor)
        {
            _trackChar = trackChar;
            _headChar = headChar;
            _bodyChar = bodyChar;
            _snakeLength = Math.Max(1, snakeLength);
        }

        protected override void DrawFrame(int frameNumber, bool final)
        {
            int headPos = (CurrentProgress * Width) / 100;
            headPos = Math.Min(headPos, Width - 1);

            var bar = new StringBuilder();
            bar.Append('[');

            for (int i = 0; i < Width; i++)
            {
                if (i == headPos && !final)
                {
                    bar.Append(_headChar);
                }
                else if (i >= headPos - _snakeLength && i < headPos && !final)
                {
                    bar.Append(_bodyChar);
                }
                else if (i < headPos)
                {
                    bar.Append(_trackChar);
                }
                else if (final && i <= headPos)
                {
                    bar.Append(_trackChar);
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
