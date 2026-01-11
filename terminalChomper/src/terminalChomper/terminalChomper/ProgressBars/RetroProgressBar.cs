using System;
using System.Text;
using TerminalChomper.Core;

namespace TerminalChomper.ProgressBars
{
    /// <summary>
    /// Barra de progresso estilo retro/pixel com bordas temáticas
    /// ╔══════════════════════════╗
    /// ║████████████░░░░░░░░░░░░░░║ 50%
    /// ╚══════════════════════════╝
    /// </summary>
    public class RetroProgressBar : ProgressBarBase
    {
        private readonly string _title;
        private readonly char _filledChar;
        private readonly char _emptyChar;
        private bool _headerDrawn = false;

        public RetroProgressBar(
            int width = 30,
            string title = "LOADING",
            char filledChar = '█',
            char emptyChar = '░',
            int frameDelayMs = 80,
            ConsoleColor? barColor = ConsoleColor.DarkYellow)
            : base(width, frameDelayMs, barColor)
        {
            _title = title;
            _filledChar = filledChar;
            _emptyChar = emptyChar;
        }

        protected override void DrawFrame(int frameNumber, bool final)
        {
            lock (ConsoleLock)
            {
                var oldColor = Console.ForegroundColor;
                if (BarColor.HasValue) Console.ForegroundColor = BarColor.Value;

                if (!_headerDrawn)
                {
                    // Desenha a caixa retro
                    string top = "╔" + new string('═', Width + 2) + "╗";
                    string titleLine = "║ " + _title.PadRight(Width) + " ║";
                    string separator = "╠" + new string('═', Width + 2) + "╣";
                    
                    Console.WriteLine(top);
                    Console.WriteLine(titleLine);
                    Console.WriteLine(separator);
                    _headerDrawn = true;
                }

                int filled = (CurrentProgress * Width) / 100;
                int empty = Width - filled;

                var bar = new StringBuilder();
                bar.Append("║ ");
                bar.Append(new string(_filledChar, filled));
                bar.Append(new string(_emptyChar, empty));
                bar.Append(" ║");
                bar.Append($" {CurrentProgress,3}%");

                Console.Write('\r' + bar.ToString());

                if (final)
                {
                    Console.WriteLine();
                    string bottom = "╚" + new string('═', Width + 2) + "╝";
                    Console.WriteLine(bottom);
                }

                Console.ForegroundColor = oldColor;
            }
        }
    }
}
