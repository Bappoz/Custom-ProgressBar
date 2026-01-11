using System;
using System.ComponentModel;
using System.Text;

//Bibliotecas para gerenciar atrasos e evitar travamentos do programa
using System.Threading;
using System.Threading.Tasks;
using TerminalChomper.Core;


namespace TerminalChomper
{
    public class EaterProgressBar : IProgressBar
    {
        // Váriaveis Internas
        private readonly int _width; // Quantidade de caracteres da barra
        private readonly char _dotChar; // variavel char para preencher o vazio
        private readonly int _frameDelaysMs; // Determina o tempo entre um frame e o outro
        private readonly ConsoleColor? _barColor; // Seletor de uma cor para a barra de progresso
        private bool _disposed; // hecar se o objeto foi limpado
        private readonly char _munchOpen; // Boca aberta
        private readonly char _munchClosed; // Boca fechada
        private int _currentProgress = 0; // Guarda a porcentagem do progresso
        private static readonly object _consoleLock = new object(); // Evitar conflito entre duas barras

        public EaterProgressBar(int width = 30,
                                char dotChar = '•',
                                int frameDelayMs = 80,
                                ConsoleColor? barColor = ConsoleColor.Yellow,
                                char munchOpen = 'ᗧ',
                                char munchClosed = '○')
        {
            if (width < 5) throw new ArgumentOutOfRangeException(nameof(width), "Width must be greater then 5");

            _width = width;
            _dotChar = dotChar;
            _frameDelaysMs = Math.Max(10, frameDelayMs);
            _barColor = barColor;
            _munchOpen = munchOpen;
            _munchClosed = munchClosed;
        }

        // Facilita o uso desse projeto em diversos cenários sem o usuário precisar saber as especificações internas;
            // IProgres<int> => biblioteca padrão .NET que reporta o progresso
            // AsProgress() => Função que permite integração com API's que aceitam um IProgress<int>
            // Progress<int>(Report) => Chama o report interno
        public IProgress<int> AsProgress() => new Progress<int>(Report);

        public void Report(int percent)
        {
            if (percent < 0) percent = 0;
            if (percent > 100) percent = 100;
            _currentProgress = percent;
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
                    DrawFrame(frame);

                    if (_currentProgress >= 100)
                    {
                        DrawFrame(int.MaxValue, final: true);
                        break;
                    }

                    try
                    {
                        await Task.Delay(_frameDelaysMs, cancellationToken);
                    }
                    catch (TaskCanceledException)
                    {
                        break;
                    }
                }
                if (_currentProgress >= 100 && !cancellationToken.IsCancellationRequested)
                {
                    await Task.Delay(200);
                }
            }
            finally
            {
                lock (_consoleLock)
                {
                    Console.ResetColor();
                    Console.CursorVisible = true;
                    Console.WriteLine();
                }
            }
        }

        private void DrawFrame(int frameNumber, bool final = false)
        {
            int filled = (_currentProgress * _width) / 100; // Porcentagem preenchida dentro da progress bar
            int remaining = _width - filled; // A porcentagem de blocos que falta para o 100%

            char munch = (frameNumber % 2 == 0) ? _munchOpen : _munchClosed;
            if (final) munch = _munchClosed;

            var bar = new StringBuilder();
            bar.Append(new string('▒', filled)); // Desenha uma barra de preenchido 
            bar.Append(munch); // Desenha o personagem logo em seguida das barras 'filled'

            // Preenche o restante da porcentagem não concluída com _dotChar => '.' usando o valor de 'remaining'.
            if (remaining > 0) bar.Append(new String(_dotChar, Math.Max(0, remaining - 1)));

            // Escreve a porcentagem
            bar.Append(' ');
            bar.Append(_currentProgress.ToString().PadLeft(3));
            bar.Append('%');


            lock (_consoleLock)
            {
                var oldColor = Console.ForegroundColor;
                if (_barColor.HasValue) Console.ForegroundColor = _barColor.Value;
                Console.Write('\r' + bar.ToString()); // Lógica para retorna o cursor para o ínicio da linha
                Console.ForegroundColor = oldColor;
            }
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;

            lock (_consoleLock)
            {
                // Restaura estado do Console
                Console.ResetColor();
                Console.CursorVisible = true;
            }
        }
    }  
}
