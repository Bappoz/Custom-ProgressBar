using System;
using System.Text;
using TerminalChomper.Core;

namespace TerminalChomper.ProgressBars
{
    /// <summary>
    /// Barra de progresso clássica com blocos sólidos
    /// ████████████░░░░░░░░░░ 55%
    /// </summary>
    public class BlockProgressBar : ProgressBarBase
    {
        private readonly char _filledChar;
        private readonly char _emptyChar;
        private readonly string _prefix;
        private readonly string _suffix;

        public BlockProgressBar(
            int width = 30,
            char filledChar = '█',
            char emptyChar = '░',
            int frameDelayMs = 80,
            ConsoleColor? barColor = ConsoleColor.Green,
            string prefix = "[",
            string suffix = "]")
            : base(width, frameDelayMs, barColor)
        {
            _filledChar = filledChar;
            _emptyChar = emptyChar;
            _prefix = prefix;
            _suffix = suffix;
        }

        protected override void DrawFrame(int frameNumber, bool final)
        {
            int filled = (CurrentProgress * Width) / 100;
            int empty = Width - filled;

            var bar = new StringBuilder();
            bar.Append(_prefix);
            bar.Append(new string(_filledChar, filled));
            bar.Append(new string(_emptyChar, empty));
            bar.Append(_suffix);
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
