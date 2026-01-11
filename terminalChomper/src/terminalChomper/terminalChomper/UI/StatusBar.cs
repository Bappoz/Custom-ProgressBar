using System;
using System.Collections.Generic;

namespace TerminalChomper.UI
{
    /// <summary>
    /// Barra de status para exibir informações no rodapé do terminal
    /// </summary>
    public class StatusBar : IDisposable
    {
        private readonly Dictionary<string, string> _sections = new();
        private readonly int _originalTop;
        private bool _disposed;
        private ConsoleColor _backgroundColor = ConsoleColor.DarkBlue;
        private ConsoleColor _textColor = ConsoleColor.White;

        public StatusBar()
        {
            _originalTop = Console.CursorTop;
        }

        /// <summary>
        /// Define a cor de fundo
        /// </summary>
        public StatusBar SetBackgroundColor(ConsoleColor color)
        {
            _backgroundColor = color;
            return this;
        }

        /// <summary>
        /// Define a cor do texto
        /// </summary>
        public StatusBar SetTextColor(ConsoleColor color)
        {
            _textColor = color;
            return this;
        }

        /// <summary>
        /// Define ou atualiza uma seção
        /// </summary>
        public StatusBar SetSection(string key, string value)
        {
            _sections[key] = value;
            return this;
        }

        /// <summary>
        /// Remove uma seção
        /// </summary>
        public StatusBar RemoveSection(string key)
        {
            _sections.Remove(key);
            return this;
        }

        /// <summary>
        /// Renderiza a barra de status na parte inferior
        /// </summary>
        public void Render()
        {
            var oldBg = Console.BackgroundColor;
            var oldFg = Console.ForegroundColor;
            var oldTop = Console.CursorTop;
            var oldLeft = Console.CursorLeft;

            try
            {
                int statusLine = Console.WindowHeight - 1;
                Console.SetCursorPosition(0, statusLine);

                Console.BackgroundColor = _backgroundColor;
                Console.ForegroundColor = _textColor;

                var content = new System.Text.StringBuilder();
                foreach (var section in _sections)
                {
                    content.Append($" {section.Key}: {section.Value} │");
                }

                string statusText = content.ToString().TrimEnd('│');
                statusText = statusText.PadRight(Console.WindowWidth);

                Console.Write(statusText);
            }
            finally
            {
                Console.BackgroundColor = oldBg;
                Console.ForegroundColor = oldFg;
                Console.SetCursorPosition(oldLeft, oldTop);
            }
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;

            // Limpa a linha de status
            try
            {
                var oldBg = Console.BackgroundColor;
                Console.SetCursorPosition(0, Console.WindowHeight - 1);
                Console.BackgroundColor = ConsoleColor.Black;
                Console.Write(new string(' ', Console.WindowWidth));
                Console.BackgroundColor = oldBg;
                Console.SetCursorPosition(0, _originalTop);
            }
            catch { /* Ignora erros ao limpar */ }
        }
    }
}
