using System;
using System.Text;
using TerminalChomper.Core;

namespace TerminalChomper.ProgressBars
{
    /// <summary>
    /// Barra de progresso com setas animadas
    /// >>>>>>>>>>>>>>>>>>>>---------- 65%
    /// </summary>
    public class ArrowProgressBar : ProgressBarBase
    {
        private static readonly char[] ArrowFrames = { '>', '»', '›', '»' };
        private readonly char _emptyChar;
        private readonly bool _animate;

        public ArrowProgressBar(
            int width = 35,
            char emptyChar = '-',
            int frameDelayMs = 80,
            ConsoleColor? barColor = ConsoleColor.Yellow,
            bool animate = true)
            : base(width, frameDelayMs, barColor)
        {
            _emptyChar = emptyChar;
            _animate = animate;
        }

        protected override void DrawFrame(int frameNumber, bool final)
        {
            int filled = (CurrentProgress * Width) / 100;
            int empty = Width - filled;

            var bar = new StringBuilder();
            bar.Append('[');

            for (int i = 0; i < filled; i++)
            {
                if (_animate && !final)
                {
                    int arrowIndex = (frameNumber + i) % ArrowFrames.Length;
                    bar.Append(ArrowFrames[arrowIndex]);
                }
                else
                {
                    bar.Append('>');
                }
            }

            bar.Append(new string(_emptyChar, empty));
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
