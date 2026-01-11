using System;
using System.Text;
using TerminalChomper.Core;

namespace TerminalChomper.ProgressBars
{
    /// <summary>
    /// Barra de progresso circular usando caracteres Unicode
    /// ◐ 25% Loading...
    /// ◓ 50% Loading...
    /// ◑ 75% Loading...
    /// ● 100% Complete!
    /// </summary>
    public class CircularProgressBar : ProgressBarBase
    {
        private static readonly char[] CircleFrames = { '◴', '◷', '◶', '◵' };
        private static readonly char[] PieChars = { '○', '◔', '◐', '◕', '●' };
        private readonly string _message;
        private readonly bool _showPie;

        public CircularProgressBar(
            string message = "Loading",
            int frameDelayMs = 150,
            ConsoleColor? barColor = ConsoleColor.Cyan,
            bool showPie = true)
            : base(10, frameDelayMs, barColor) // Width não usado aqui
        {
            _message = message;
            _showPie = showPie;
        }

        protected override void DrawFrame(int frameNumber, bool final)
        {
            var bar = new StringBuilder();

            if (_showPie)
            {
                // Mostra progresso como um círculo preenchendo
                int pieIndex = (CurrentProgress * (PieChars.Length - 1)) / 100;
                pieIndex = Math.Clamp(pieIndex, 0, PieChars.Length - 1);
                bar.Append(PieChars[pieIndex]);
            }
            else
            {
                // Mostra círculo girando
                bar.Append(CircleFrames[frameNumber % CircleFrames.Length]);
            }

            bar.Append($" {CurrentProgress,3}% {_message}");

            if (final)
            {
                bar.Clear();
                bar.Append($"● 100% {_message} - Complete!");
            }

            lock (ConsoleLock)
            {
                var oldColor = Console.ForegroundColor;
                if (BarColor.HasValue) Console.ForegroundColor = BarColor.Value;
                Console.Write('\r' + bar.ToString() + "    ");
                Console.ForegroundColor = oldColor;
            }
        }
    }
}
