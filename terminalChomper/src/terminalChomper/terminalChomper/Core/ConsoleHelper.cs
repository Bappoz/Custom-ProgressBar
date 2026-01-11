using System;
using System.Text;

namespace TerminalChomper.Core
{
    /// <summary>
    /// Utilitários para manipulação segura do console
    /// </summary>
    public static class ConsoleHelper
    {
        private static readonly object ConsoleLock = new object();

        /// <summary>
        /// Escreve texto com cor específica
        /// </summary>
        public static void WriteColored(string text, ConsoleColor color)
        {
            lock (ConsoleLock)
            {
                var oldColor = Console.ForegroundColor;
                Console.ForegroundColor = color;
                Console.Write(text);
                Console.ForegroundColor = oldColor;
            }
        }

        /// <summary>
        /// Escreve linha com cor específica
        /// </summary>
        public static void WriteLineColored(string text, ConsoleColor color)
        {
            WriteColored(text + Environment.NewLine, color);
        }

        /// <summary>
        /// Escreve na mesma linha (útil para animações)
        /// </summary>
        public static void WriteInPlace(string text)
        {
            lock (ConsoleLock)
            {
                Console.Write('\r' + text);
            }
        }

        /// <summary>
        /// Escreve na mesma linha com cor
        /// </summary>
        public static void WriteInPlaceColored(string text, ConsoleColor color)
        {
            lock (ConsoleLock)
            {
                var oldColor = Console.ForegroundColor;
                Console.ForegroundColor = color;
                Console.Write('\r' + text);
                Console.ForegroundColor = oldColor;
            }
        }

        /// <summary>
        /// Limpa a linha atual
        /// </summary>
        public static void ClearCurrentLine()
        {
            lock (ConsoleLock)
            {
                Console.Write('\r' + new string(' ', Console.WindowWidth - 1) + '\r');
            }
        }

        /// <summary>
        /// Esconde o cursor durante uma operação
        /// </summary>
        public static IDisposable HideCursor() => new CursorHider();

        private class CursorHider : IDisposable
        {
            public CursorHider()
            {
                try { Console.CursorVisible = false; }
                catch { /* Ignora em terminais que não suportam */ }
            }

            public void Dispose()
            {
                try { Console.CursorVisible = true; }
                catch { /* Ignora em terminais que não suportam */ }
            }
        }
    }
}
