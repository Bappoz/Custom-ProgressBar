using System;
using System.Threading;
using System.Threading.Tasks;

namespace TerminalChomper.Core
{
    /// <summary>
    /// Classe base abstrata para barras de progresso
    /// </summary>
    public abstract class ProgressBarBase : IProgressBar
    {
        protected readonly int Width;
        protected readonly int FrameDelayMs;
        protected readonly ConsoleColor? BarColor;
        protected int CurrentProgress = 0;
        protected bool Disposed = false;
        protected static readonly object ConsoleLock = new object();

        protected ProgressBarBase(int width = 30, int frameDelayMs = 80, ConsoleColor? barColor = null)
        {
            if (width < 5) throw new ArgumentOutOfRangeException(nameof(width), "Width must be at least 5");
            
            Width = width;
            FrameDelayMs = Math.Max(10, frameDelayMs);
            BarColor = barColor;
        }

        public IProgress<int> AsProgress() => new Progress<int>(Report);

        public void Report(int percent)
        {
            CurrentProgress = Math.Clamp(percent, 0, 100);
        }

        public async Task RunAsync(CancellationToken cancellationToken = default)
        {
            int frame = 0;
            try
            {
                Console.CursorVisible = false;

                while (!cancellationToken.IsCancellationRequested)
                {
                    frame++;
                    DrawFrame(frame, false);

                    if (CurrentProgress >= 100)
                    {
                        DrawFrame(frame, true);
                        break;
                    }

                    try
                    {
                        await Task.Delay(FrameDelayMs, cancellationToken);
                    }
                    catch (TaskCanceledException)
                    {
                        break;
                    }
                }

                if (CurrentProgress >= 100 && !cancellationToken.IsCancellationRequested)
                {
                    await Task.Delay(200);
                }
            }
            finally
            {
                lock (ConsoleLock)
                {
                    Console.ResetColor();
                    Console.CursorVisible = true;
                    Console.WriteLine();
                }
            }
        }

        /// <summary>
        /// Método abstrato que cada barra de progresso implementa para desenhar seu frame
        /// </summary>
        protected abstract void DrawFrame(int frameNumber, bool final);

        public virtual void Dispose()
        {
            if (Disposed) return;
            Disposed = true;

            lock (ConsoleLock)
            {
                Console.ResetColor();
                Console.CursorVisible = true;
            }
        }
    }
}
