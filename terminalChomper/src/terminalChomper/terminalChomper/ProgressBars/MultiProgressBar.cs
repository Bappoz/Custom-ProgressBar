using System;
using System.Text;
using TerminalChomper.Core;

namespace TerminalChomper.ProgressBars
{
    /// <summary>
    /// Barra de progresso com múltiplas tarefas simultâneas
    /// [Task 1] ████████░░░░░░ 55%
    /// [Task 2] ██████████████ 100%
    /// [Task 3] ███░░░░░░░░░░░ 20%
    /// </summary>
    public class MultiProgressBar : IDisposable
    {
        private readonly (string Name, int Progress)[] _tasks;
        private readonly int _width;
        private readonly ConsoleColor _barColor;
        private readonly char _filledChar;
        private readonly char _emptyChar;
        private int _startTop;
        private bool _disposed;
        private static readonly object ConsoleLock = new object();

        public MultiProgressBar(
            string[] taskNames,
            int width = 25,
            ConsoleColor barColor = ConsoleColor.Green,
            char filledChar = '█',
            char emptyChar = '░')
        {
            _width = width;
            _barColor = barColor;
            _filledChar = filledChar;
            _emptyChar = emptyChar;
            _tasks = new (string, int)[taskNames.Length];

            for (int i = 0; i < taskNames.Length; i++)
            {
                _tasks[i] = (taskNames[i], 0);
            }

            try
            {
                _startTop = Console.CursorTop;
                Console.CursorVisible = false;

                // Reserva espaço para as barras, mas verifica se há espaço suficiente
                int linesToReserve = Math.Min(_tasks.Length, Console.BufferHeight - _startTop - 1);
                for (int i = 0; i < linesToReserve; i++)
                {
                    Console.WriteLine();
                }
            }
            catch
            {
                // Se houver erro, apenas continua
                _startTop = 0;
            }
        }

        /// <summary>
        /// Atualiza o progresso de uma tarefa específica
        /// </summary>
        public void UpdateProgress(int taskIndex, int percent)
        {
            if (taskIndex < 0 || taskIndex >= _tasks.Length) return;

            _tasks[taskIndex] = (_tasks[taskIndex].Name, Math.Clamp(percent, 0, 100));
            Render();
        }

        /// <summary>
        /// Atualiza o progresso de uma tarefa pelo nome
        /// </summary>
        public void UpdateProgress(string taskName, int percent)
        {
            for (int i = 0; i < _tasks.Length; i++)
            {
                if (_tasks[i].Name == taskName)
                {
                    UpdateProgress(i, percent);
                    return;
                }
            }
        }

        private void Render()
        {
            lock (ConsoleLock)
            {
                try
                {
                    var oldColor = Console.ForegroundColor;
                    int oldTop = Console.CursorTop;
                    int oldLeft = Console.CursorLeft;

                    int maxNameLen = 0;
                    foreach (var task in _tasks)
                        maxNameLen = Math.Max(maxNameLen, task.Name.Length);

                    for (int i = 0; i < _tasks.Length; i++)
                    {
                        int targetLine = _startTop + i;
                        
                        // Verifica se a linha está dentro dos limites do console
                        if (targetLine >= Console.BufferHeight)
                        {
                            // Se não couber, para de renderizar
                            break;
                        }

                        Console.SetCursorPosition(0, targetLine);

                        var (name, progress) = _tasks[i];
                        int filled = (progress * _width) / 100;
                        int empty = _width - filled;

                        var bar = new StringBuilder();
                        bar.Append($"[{name.PadRight(maxNameLen)}] ");

                        // Escolhe cor baseado no progresso
                        ConsoleColor color = progress >= 100 ? ConsoleColor.Green :
                                             progress >= 50 ? _barColor : ConsoleColor.Yellow;

                        Console.ForegroundColor = color;
                        bar.Append(new string(_filledChar, filled));
                        bar.Append(new string(_emptyChar, empty));
                        bar.Append($" {progress,3}%");

                        if (progress >= 100)
                            bar.Append(" ✓");

                        Console.Write(bar.ToString() + "   ");
                    }

                    // Só restaura a posição se estiver dentro dos limites
                    if (oldTop < Console.BufferHeight && oldLeft < Console.BufferWidth)
                    {
                        Console.SetCursorPosition(oldLeft, oldTop);
                    }
                    Console.ForegroundColor = oldColor;
                }
                catch
                {
                    // Se houver qualquer erro de console, apenas ignora
                }
            }
        }

        /// <summary>
        /// Verifica se todas as tarefas foram concluídas
        /// </summary>
        public bool AllCompleted()
        {
            foreach (var task in _tasks)
            {
                if (task.Progress < 100) return false;
            }
            return true;
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;

            lock (ConsoleLock)
            {
                try
                {
                    int targetLine = _startTop + _tasks.Length;
                    // Verifica se a posição está dentro dos limites do console
                    if (targetLine < Console.BufferHeight)
                    {
                        Console.SetCursorPosition(0, targetLine);
                    }
                    else
                    {
                        // Se não couber, apenas vai para a próxima linha disponível
                        Console.WriteLine();
                    }
                }
                catch
                {
                    // Se houver qualquer erro, apenas adiciona uma nova linha
                    try { Console.WriteLine(); } catch { }
                }
                
                Console.CursorVisible = true;
                Console.ResetColor();
            }
        }
    }
}
