using System;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using TerminalChomper.Core;

namespace TerminalChomper.ProgressBars
{
    /// <summary>
    /// Barra de progresso com estatísticas detalhadas
    /// [████████░░░░░░░░░░░░] 45% | ETA: 00:02:35 | Speed: 125 items/s | 450/1000
    /// </summary>
    public class DetailedProgressBar : ProgressBarBase
    {
        private readonly char _filledChar;
        private readonly char _emptyChar;
        private readonly int _total;
        private int _current;
        private DateTime _startTime;
        private string _unit;
        private bool _showEta;
        private bool _showSpeed;
        private bool _showCount;

        public DetailedProgressBar(
            int total,
            int width = 30,
            char filledChar = '█',
            char emptyChar = '░',
            string unit = "items",
            int frameDelayMs = 100,
            ConsoleColor? barColor = ConsoleColor.Cyan,
            bool showEta = true,
            bool showSpeed = true,
            bool showCount = true)
            : base(width, frameDelayMs, barColor)
        {
            _total = total;
            _filledChar = filledChar;
            _emptyChar = emptyChar;
            _unit = unit;
            _showEta = showEta;
            _showSpeed = showSpeed;
            _showCount = showCount;
            _startTime = DateTime.Now;
        }

        /// <summary>
        /// Incrementa o progresso
        /// </summary>
        public void Increment(int amount = 1)
        {
            _current = Math.Min(_current + amount, _total);
            Report((_current * 100) / _total);
        }

        /// <summary>
        /// Define o valor atual
        /// </summary>
        public void SetValue(int value)
        {
            _current = Math.Clamp(value, 0, _total);
            Report((_current * 100) / _total);
        }

        protected override void DrawFrame(int frameNumber, bool final)
        {
            int filled = (CurrentProgress * Width) / 100;
            int empty = Width - filled;

            var bar = new StringBuilder();
            bar.Append('[');
            bar.Append(new string(_filledChar, filled));
            bar.Append(new string(_emptyChar, empty));
            bar.Append(']');
            bar.Append($" {CurrentProgress,3}%");

            // Estatísticas
            var elapsed = DateTime.Now - _startTime;

            if (_showEta && CurrentProgress > 0 && CurrentProgress < 100)
            {
                double remaining = elapsed.TotalSeconds * (100 - CurrentProgress) / CurrentProgress;
                var eta = TimeSpan.FromSeconds(remaining);
                bar.Append($" | ETA: {eta:mm\\:ss}");
            }

            if (_showSpeed && elapsed.TotalSeconds > 0)
            {
                double speed = _current / elapsed.TotalSeconds;
                bar.Append($" | {speed:F1} {_unit}/s");
            }

            if (_showCount)
            {
                bar.Append($" | {_current}/{_total}");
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
