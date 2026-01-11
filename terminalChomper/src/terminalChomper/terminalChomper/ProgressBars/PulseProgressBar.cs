using System;
using System.Text;
using TerminalChomper.Core;

namespace TerminalChomper.ProgressBars
{
    /// <summary>
    /// Barra de progresso com pulso/heartbeat animado
    /// [♥‿♥‿♥‿♥‿♥‿♥         ] 45%
    /// </summary>
    public class PulseProgressBar : ProgressBarBase
    {
        private static readonly char[] PulseChars = { '♥', '♡', '❤', '❥' };
        private readonly char _emptyChar;
        private readonly bool _animate;

        public PulseProgressBar(
            int width = 30,
            char emptyChar = ' ',
            int frameDelayMs = 120,
            ConsoleColor? barColor = ConsoleColor.Red,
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
                    // Efeito de pulso
                    bool isPulse = ((frameNumber / 2) + i) % 4 == 0;
                    bar.Append(isPulse ? PulseChars[frameNumber % PulseChars.Length] : '‿');
                }
                else
                {
                    bar.Append(i % 2 == 0 ? '♥' : '‿');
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
