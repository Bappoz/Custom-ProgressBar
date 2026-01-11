using System;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace TerminalChomper.TextEffects
{
    /// <summary>
    /// Efeitos de texto animados para terminal
    /// </summary>
    public static class TextEffects
    {
        private static readonly Random Rng = new Random();
        private static readonly object ConsoleLock = new object();

        /// <summary>
        /// Escreve texto com efeito de máquina de escrever (Typewriter)
        /// </summary>
        public static async Task TypewriterAsync(
            string text,
            int charDelayMs = 50,
            ConsoleColor? color = null,
            bool addCursor = true,
            CancellationToken cancellationToken = default)
        {
            lock (ConsoleLock)
            {
                if (color.HasValue)
                    Console.ForegroundColor = color.Value;
            }

            foreach (char c in text)
            {
                if (cancellationToken.IsCancellationRequested) break;

                lock (ConsoleLock)
                {
                    Console.Write(c);
                }

                // Variação natural na velocidade
                int delay = charDelayMs + Rng.Next(-10, 20);
                if (c == '.' || c == ',' || c == '!' || c == '?')
                    delay += 100; // Pausa em pontuação

                try
                {
                    await Task.Delay(Math.Max(10, delay), cancellationToken);
                }
                catch (TaskCanceledException) { break; }
            }

            if (addCursor)
            {
                // Cursor piscando
                for (int i = 0; i < 3 && !cancellationToken.IsCancellationRequested; i++)
                {
                    lock (ConsoleLock) { Console.Write("▌"); }
                    await Task.Delay(300, cancellationToken);
                    lock (ConsoleLock) { Console.Write("\b "); }
                    await Task.Delay(300, cancellationToken);
                }
            }

            lock (ConsoleLock)
            {
                Console.ResetColor();
                Console.WriteLine();
            }
        }

        /// <summary>
        /// Escreve texto com cores rainbow animadas
        /// </summary>
        public static async Task RainbowAsync(
            string text,
            int cycleDelayMs = 100,
            int cycles = 5,
            CancellationToken cancellationToken = default)
        {
            ConsoleColor[] rainbow = {
                ConsoleColor.Red,
                ConsoleColor.DarkYellow,
                ConsoleColor.Yellow,
                ConsoleColor.Green,
                ConsoleColor.Cyan,
                ConsoleColor.Blue,
                ConsoleColor.Magenta
            };

            Console.CursorVisible = false;
            int startPos = Console.CursorLeft;

            for (int cycle = 0; cycle < cycles && !cancellationToken.IsCancellationRequested; cycle++)
            {
                lock (ConsoleLock)
                {
                    Console.CursorLeft = startPos;
                    for (int i = 0; i < text.Length; i++)
                    {
                        int colorIndex = (i + cycle) % rainbow.Length;
                        Console.ForegroundColor = rainbow[colorIndex];
                        Console.Write(text[i]);
                    }
                }

                try { await Task.Delay(cycleDelayMs, cancellationToken); }
                catch (TaskCanceledException) { break; }
            }

            lock (ConsoleLock)
            {
                Console.ResetColor();
                Console.CursorVisible = true;
                Console.WriteLine();
            }
        }

        /// <summary>
        /// Efeito Glitch/Matrix no texto
        /// </summary>
        public static async Task GlitchAsync(
            string text,
            int iterations = 10,
            int glitchDelayMs = 80,
            ConsoleColor? finalColor = ConsoleColor.Green,
            CancellationToken cancellationToken = default)
        {
            char[] glitchChars = "!@#$%^&*()_+-=[]{}|;':\",./<>?`~01".ToCharArray();
            Console.CursorVisible = false;
            int startPos = Console.CursorLeft;

            for (int iter = 0; iter < iterations && !cancellationToken.IsCancellationRequested; iter++)
            {
                lock (ConsoleLock)
                {
                    Console.CursorLeft = startPos;
                    Console.ForegroundColor = ConsoleColor.Green;

                    for (int i = 0; i < text.Length; i++)
                    {
                        // Quanto mais iterações, mais caracteres corretos
                        double revealChance = (double)iter / iterations;
                        if (Rng.NextDouble() < revealChance || iter == iterations - 1)
                        {
                            Console.Write(text[i]);
                        }
                        else
                        {
                            Console.Write(glitchChars[Rng.Next(glitchChars.Length)]);
                        }
                    }
                }

                try { await Task.Delay(glitchDelayMs, cancellationToken); }
                catch (TaskCanceledException) { break; }
            }

            // Mostrar texto final
            lock (ConsoleLock)
            {
                Console.CursorLeft = startPos;
                if (finalColor.HasValue)
                    Console.ForegroundColor = finalColor.Value;
                Console.Write(text);
                Console.ResetColor();
                Console.CursorVisible = true;
                Console.WriteLine();
            }
        }

        /// <summary>
        /// Texto que aparece letra por letra com fade
        /// </summary>
        public static async Task FadeInAsync(
            string text,
            int charDelayMs = 30,
            ConsoleColor color = ConsoleColor.White,
            CancellationToken cancellationToken = default)
        {
            ConsoleColor[] fadeColors = { ConsoleColor.DarkGray, ConsoleColor.Gray, color };

            Console.CursorVisible = false;
            int startPos = Console.CursorLeft;

            for (int i = 0; i < text.Length && !cancellationToken.IsCancellationRequested; i++)
            {
                // Fade in para cada caractere
                for (int f = 0; f < fadeColors.Length; f++)
                {
                    lock (ConsoleLock)
                    {
                        Console.CursorLeft = startPos + i;
                        Console.ForegroundColor = fadeColors[f];
                        Console.Write(text[i]);
                    }

                    try { await Task.Delay(charDelayMs / fadeColors.Length, cancellationToken); }
                    catch (TaskCanceledException) { break; }
                }
            }

            lock (ConsoleLock)
            {
                Console.ResetColor();
                Console.CursorVisible = true;
                Console.WriteLine();
            }
        }

        /// <summary>
        /// Texto com efeito de piscar
        /// </summary>
        public static async Task BlinkAsync(
            string text,
            int blinkCount = 5,
            int blinkDelayMs = 300,
            ConsoleColor color = ConsoleColor.Yellow,
            CancellationToken cancellationToken = default)
        {
            Console.CursorVisible = false;

            for (int i = 0; i < blinkCount && !cancellationToken.IsCancellationRequested; i++)
            {
                lock (ConsoleLock)
                {
                    Console.ForegroundColor = color;
                    Console.Write(text);
                }

                try { await Task.Delay(blinkDelayMs, cancellationToken); }
                catch (TaskCanceledException) { break; }

                lock (ConsoleLock)
                {
                    Console.Write(new string('\b', text.Length));
                    Console.Write(new string(' ', text.Length));
                    Console.Write(new string('\b', text.Length));
                }

                try { await Task.Delay(blinkDelayMs, cancellationToken); }
                catch (TaskCanceledException) { break; }
            }

            // Texto final visível
            lock (ConsoleLock)
            {
                Console.ForegroundColor = color;
                Console.Write(text);
                Console.ResetColor();
                Console.CursorVisible = true;
                Console.WriteLine();
            }
        }

        /// <summary>
        /// Texto que "cai" de cima para baixo
        /// </summary>
        public static async Task MatrixFallAsync(
            string text,
            int fallDelayMs = 50,
            ConsoleColor color = ConsoleColor.Green,
            CancellationToken cancellationToken = default)
        {
            char[] matrixChars = "アイウエオカキクケコサシスセソタチツテトナニヌネノ01".ToCharArray();
            int height = 5;
            int startTop = Console.CursorTop;
            int startLeft = Console.CursorLeft;

            // Verifica se há espaço suficiente no console
            if (startTop + height >= Console.BufferHeight)
            {
                // Se não houver espaço, apenas escreve o texto normalmente
                lock (ConsoleLock)
                {
                    Console.ForegroundColor = color;
                    Console.WriteLine(text);
                    Console.ResetColor();
                }
                return;
            }

            Console.CursorVisible = false;

            try
            {
                for (int col = 0; col < text.Length && !cancellationToken.IsCancellationRequested; col++)
                {
                    // Verifica se a coluna está dentro dos limites
                    if (startLeft + col >= Console.BufferWidth)
                        break;

                    for (int row = 0; row < height && !cancellationToken.IsCancellationRequested; row++)
                    {
                        int currentRow = startTop + row;
                        int prevRow = startTop + row - 1;

                        // Verifica se as posições estão dentro dos limites
                        if (currentRow >= Console.BufferHeight)
                            break;

                        lock (ConsoleLock)
                        {
                            try
                            {
                                // Limpa posição anterior
                                if (row > 0 && prevRow < Console.BufferHeight)
                                {
                                    Console.SetCursorPosition(startLeft + col, prevRow);
                                    Console.Write(' ');
                                }

                                // Desenha na nova posição
                                Console.SetCursorPosition(startLeft + col, currentRow);
                                Console.ForegroundColor = color;

                                if (row == height - 1)
                                    Console.Write(text[col]); // Caractere final
                                else
                                    Console.Write(matrixChars[Rng.Next(matrixChars.Length)]); // Caractere aleatório
                            }
                            catch
                            {
                                // Ignora erros de posicionamento
                            }
                        }

                        try { await Task.Delay(fallDelayMs, cancellationToken); }
                        catch (TaskCanceledException) { break; }
                    }
                }
            }
            finally
            {
                lock (ConsoleLock)
                {
                    try
                    {
                        int finalLine = startTop + height;
                        if (finalLine < Console.BufferHeight)
                        {
                            Console.SetCursorPosition(0, finalLine);
                        }
                        else
                        {
                            Console.WriteLine();
                        }
                    }
                    catch
                    {
                        // Se houver erro, apenas adiciona nova linha
                        try { Console.WriteLine(); } catch { }
                    }
                    Console.ResetColor();
                    Console.CursorVisible = true;
                }
            }
        }

        /// <summary>
        /// Banner com borda estilizada
        /// </summary>
        public static void Banner(
            string text,
            ConsoleColor borderColor = ConsoleColor.Cyan,
            ConsoleColor textColor = ConsoleColor.White,
            char borderChar = '═')
        {
            int padding = 4;
            int width = text.Length + padding * 2;

            lock (ConsoleLock)
            {
                Console.ForegroundColor = borderColor;
                Console.WriteLine("╔" + new string(borderChar, width) + "╗");
                Console.Write("║");
                Console.ForegroundColor = textColor;
                Console.Write(new string(' ', padding) + text + new string(' ', padding));
                Console.ForegroundColor = borderColor;
                Console.WriteLine("║");
                Console.WriteLine("╚" + new string(borderChar, width) + "╝");
                Console.ResetColor();
            }
        }

        /// <summary>
        /// Contagem regressiva animada
        /// </summary>
        public static async Task CountdownAsync(
            int from,
            string message = "Starting in",
            ConsoleColor color = ConsoleColor.Yellow,
            CancellationToken cancellationToken = default)
        {
            Console.CursorVisible = false;

            for (int i = from; i > 0 && !cancellationToken.IsCancellationRequested; i--)
            {
                lock (ConsoleLock)
                {
                    Console.ForegroundColor = color;
                    Console.Write($"\r{message} {i}...   ");
                }

                try { await Task.Delay(1000, cancellationToken); }
                catch (TaskCanceledException) { break; }
            }

            lock (ConsoleLock)
            {
                Console.Write("\r" + new string(' ', message.Length + 10) + "\r");
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("GO!");
                Console.ResetColor();
                Console.CursorVisible = true;
            }
        }
    }
}
