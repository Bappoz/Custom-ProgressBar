using System;
using System.Text;
using TerminalChomper.Core;

namespace TerminalChomper.ProgressBars
{
    /// <summary>
    /// Barra de progresso com emojis e tema divertido
    /// 🚀▓▓▓▓▓▓▓▓▓░░░░░░░░░░🌟 55%
    /// </summary>
    public class EmojiProgressBar : ProgressBarBase
    {
        private readonly string _leadEmoji;
        private readonly string _trailEmoji;
        private readonly char _filledChar;
        private readonly char _emptyChar;
        private readonly string[] _progressEmojis;
        private readonly bool _animateEmoji;

        public EmojiProgressBar(
            int width = 25,
            string leadEmoji = "🚀",
            string trailEmoji = "🌟",
            char filledChar = '▓',
            char emptyChar = '░',
            int frameDelayMs = 100,
            bool animateEmoji = true)
            : base(width, frameDelayMs, null)
        {
            _leadEmoji = leadEmoji;
            _trailEmoji = trailEmoji;
            _filledChar = filledChar;
            _emptyChar = emptyChar;
            _animateEmoji = animateEmoji;
            _progressEmojis = new[] { "🚀", "🚁", "✈️", "🛸" };
        }

        protected override void DrawFrame(int frameNumber, bool final)
        {
            int filled = (CurrentProgress * Width) / 100;
            int empty = Width - filled;

            var bar = new StringBuilder();
            
            if (_animateEmoji && !final)
            {
                bar.Append(_progressEmojis[frameNumber % _progressEmojis.Length]);
            }
            else if (final)
            {
                bar.Append("✅");
            }
            else
            {
                bar.Append(_leadEmoji);
            }

            bar.Append(new string(_filledChar, filled));
            bar.Append(new string(_emptyChar, empty));
            bar.Append(_trailEmoji);
            bar.Append($" {CurrentProgress,3}%");

            lock (ConsoleLock)
            {
                Console.Write('\r' + bar.ToString());
            }
        }
    }
}
