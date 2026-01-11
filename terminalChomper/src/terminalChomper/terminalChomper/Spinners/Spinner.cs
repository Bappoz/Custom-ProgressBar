using System;
using System.Threading;
using System.Threading.Tasks;
using TerminalChomper.Core;

namespace TerminalChomper.Spinners
{
    /// <summary>
    /// Tipos de spinners pré-definidos
    /// </summary>
    public enum SpinnerType
    {
        Classic,        // |/-\
        Dots,           // ⠋⠙⠹⠸⠼⠴⠦⠧⠇⠏
        Arrows,         // ←↖↑↗→↘↓↙
        Clock,          // 🕐🕑🕒...
        Moon,           // 🌑🌒🌓🌔🌕🌖🌗🌘
        Earth,          // 🌍🌎🌏
        Hearts,         // 💗💖💕💓💞
        Bounce,         // ⣾⣽⣻⢿⡿⣟⣯⣷
        Box,            // ▖▘▝▗
        BouncingBall,   // ( ●    ) -> (    ● )
        Growing,        // ▁▃▄▅▆▇█▇▆▅▄▃
        Shark,          // ▐|\\____________|▌ -> ▐|____><_______|▌
        Weather,        // ☀️🌤️⛅🌥️☁️🌧️
        Nyan,           // ≋≋≋≋≋🐱
        Loading         // Loading... Loadig.. Loading.
    }

    /// <summary>
    /// Spinner animado altamente customizável
    /// </summary>
    public class Spinner : IDisposable
    {
        private readonly string[] _frames;
        private readonly string _message;
        private readonly int _frameDelayMs;
        private readonly ConsoleColor? _spinnerColor;
        private readonly ConsoleColor? _textColor;
        private bool _isRunning;
        private bool _disposed;
        private CancellationTokenSource? _cts;
        private Task? _spinTask;
        private static readonly object ConsoleLock = new object();

        // Frames para cada tipo de spinner
        private static readonly Dictionary<SpinnerType, string[]> SpinnerFrames = new()
        {
            [SpinnerType.Classic] = new[] { "|", "/", "-", "\\" },
            [SpinnerType.Dots] = new[] { "⠋", "⠙", "⠹", "⠸", "⠼", "⠴", "⠦", "⠧", "⠇", "⠏" },
            [SpinnerType.Arrows] = new[] { "←", "↖", "↑", "↗", "→", "↘", "↓", "↙" },
            [SpinnerType.Clock] = new[] { "🕐", "🕑", "🕒", "🕓", "🕔", "🕕", "🕖", "🕗", "🕘", "🕙", "🕚", "🕛" },
            [SpinnerType.Moon] = new[] { "🌑", "🌒", "🌓", "🌔", "🌕", "🌖", "🌗", "🌘" },
            [SpinnerType.Earth] = new[] { "🌍", "🌎", "🌏" },
            [SpinnerType.Hearts] = new[] { "💗", "💖", "💕", "💓", "💞", "💝" },
            [SpinnerType.Bounce] = new[] { "⣾", "⣽", "⣻", "⢿", "⡿", "⣟", "⣯", "⣷" },
            [SpinnerType.Box] = new[] { "▖", "▘", "▝", "▗" },
            [SpinnerType.BouncingBall] = new[] { "(●     )", "( ●    )", "(  ●   )", "(   ●  )", "(    ● )", "(     ●)", "(    ● )", "(   ●  )", "(  ●   )", "( ●    )" },
            [SpinnerType.Growing] = new[] { "▁", "▃", "▄", "▅", "▆", "▇", "█", "▇", "▆", "▅", "▄", "▃" },
            [SpinnerType.Weather] = new[] { "☀️", "🌤️", "⛅", "🌥️", "☁️", "🌧️", "⛈️", "🌧️", "☁️", "🌥️", "⛅", "🌤️" },
            [SpinnerType.Nyan] = new[] { "≋≋≋≋≋🐱", "≋≋≋≋🐱≋", "≋≋≋🐱≋≋", "≋≋🐱≋≋≋", "≋🐱≋≋≋≋", "🐱≋≋≋≋≋" },
            [SpinnerType.Loading] = new[] { "Loading   ", "Loading.  ", "Loading.. ", "Loading..." },
            [SpinnerType.Shark] = new[] { 
                "▐|______________|▌",
                "▐|>_____________|▌",
                "▐|_>____________|▌",
                "▐|__>___________|▌",
                "▐|___><_________|▌",
                "▐|____><________|▌",
                "▐|_____><_______|▌",
                "▐|______><______|▌",
                "▐|_______><_____|▌",
                "▐|________><____|▌",
                "▐|_________><___|▌",
                "▐|__________><__|▌",
                "▐|___________><_|▌",
                "▐|____________><|▌"
            }
        };

        public Spinner(
            SpinnerType type = SpinnerType.Dots,
            string message = "Loading",
            int frameDelayMs = 100,
            ConsoleColor? spinnerColor = ConsoleColor.Cyan,
            ConsoleColor? textColor = null)
        {
            _frames = SpinnerFrames[type];
            _message = message;
            _frameDelayMs = Math.Max(10, frameDelayMs);
            _spinnerColor = spinnerColor;
            _textColor = textColor;
        }

        /// <summary>
        /// Construtor para frames customizados
        /// </summary>
        public Spinner(
            string[] customFrames,
            string message = "Loading",
            int frameDelayMs = 100,
            ConsoleColor? spinnerColor = ConsoleColor.Cyan,
            ConsoleColor? textColor = null)
        {
            if (customFrames == null || customFrames.Length == 0)
                throw new ArgumentException("Custom frames cannot be empty", nameof(customFrames));

            _frames = customFrames;
            _message = message;
            _frameDelayMs = Math.Max(10, frameDelayMs);
            _spinnerColor = spinnerColor;
            _textColor = textColor;
        }

        /// <summary>
        /// Inicia o spinner
        /// </summary>
        public void Start()
        {
            if (_isRunning) return;

            _isRunning = true;
            _cts = new CancellationTokenSource();
            _spinTask = RunSpinnerAsync(_cts.Token);
        }

        /// <summary>
        /// Para o spinner
        /// </summary>
        public void Stop(string? finalMessage = null, ConsoleColor? finalColor = ConsoleColor.Green)
        {
            if (!_isRunning) return;

            _cts?.Cancel();
            _spinTask?.Wait();
            _isRunning = false;

            lock (ConsoleLock)
            {
                ConsoleHelper.ClearCurrentLine();
                if (finalMessage != null)
                {
                    if (finalColor.HasValue)
                        ConsoleHelper.WriteLineColored($"✓ {finalMessage}", finalColor.Value);
                    else
                        Console.WriteLine($"✓ {finalMessage}");
                }
                Console.CursorVisible = true;
            }
        }

        /// <summary>
        /// Executa uma ação enquanto mostra o spinner
        /// </summary>
        public async Task<T> RunAsync<T>(Func<Task<T>> action, string? successMessage = null)
        {
            Start();
            try
            {
                var result = await action();
                Stop(successMessage ?? "Done!");
                return result;
            }
            catch
            {
                Stop("Error!", ConsoleColor.Red);
                throw;
            }
        }

        /// <summary>
        /// Executa uma ação enquanto mostra o spinner
        /// </summary>
        public async Task RunAsync(Func<Task> action, string? successMessage = null)
        {
            Start();
            try
            {
                await action();
                Stop(successMessage ?? "Done!");
            }
            catch
            {
                Stop("Error!", ConsoleColor.Red);
                throw;
            }
        }

        private async Task RunSpinnerAsync(CancellationToken cancellationToken)
        {
            int frame = 0;
            Console.CursorVisible = false;

            while (!cancellationToken.IsCancellationRequested)
            {
                DrawFrame(frame);
                frame = (frame + 1) % _frames.Length;

                try
                {
                    await Task.Delay(_frameDelayMs, cancellationToken);
                }
                catch (TaskCanceledException)
                {
                    break;
                }
            }
        }

        private void DrawFrame(int frameIndex)
        {
            lock (ConsoleLock)
            {
                var oldColor = Console.ForegroundColor;

                Console.Write('\r');

                if (_spinnerColor.HasValue)
                    Console.ForegroundColor = _spinnerColor.Value;
                Console.Write(_frames[frameIndex]);

                Console.ForegroundColor = _textColor ?? oldColor;
                Console.Write($" {_message}");

                Console.ForegroundColor = oldColor;
            }
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;

            Stop();
            _cts?.Dispose();
        }
    }
}
