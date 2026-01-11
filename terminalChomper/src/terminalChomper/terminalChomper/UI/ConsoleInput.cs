using System;
using System.Collections.Generic;

namespace TerminalChomper.UI
{
    /// <summary>
    /// Input helpers para terminal com validação
    /// </summary>
    public static class ConsoleInput
    {
        /// <summary>
        /// Solicita uma string com prompt colorido
        /// </summary>
        public static string AskString(
            string prompt,
            string? defaultValue = null,
            ConsoleColor promptColor = ConsoleColor.Yellow)
        {
            var oldColor = Console.ForegroundColor;
            Console.ForegroundColor = promptColor;
            
            if (defaultValue != null)
                Console.Write($"{prompt} [{defaultValue}]: ");
            else
                Console.Write($"{prompt}: ");
            
            Console.ForegroundColor = ConsoleColor.White;
            string? input = Console.ReadLine();
            Console.ForegroundColor = oldColor;

            if (string.IsNullOrWhiteSpace(input) && defaultValue != null)
                return defaultValue;

            return input ?? "";
        }

        /// <summary>
        /// Solicita um número inteiro com validação
        /// </summary>
        public static int AskInt(
            string prompt,
            int? defaultValue = null,
            int? min = null,
            int? max = null,
            ConsoleColor promptColor = ConsoleColor.Yellow)
        {
            while (true)
            {
                string input = AskString(prompt, defaultValue?.ToString(), promptColor);

                if (int.TryParse(input, out int result))
                {
                    if (min.HasValue && result < min.Value)
                    {
                        WriteError($"Value must be at least {min.Value}");
                        continue;
                    }
                    if (max.HasValue && result > max.Value)
                    {
                        WriteError($"Value must be at most {max.Value}");
                        continue;
                    }
                    return result;
                }

                WriteError("Please enter a valid number");
            }
        }

        /// <summary>
        /// Solicita confirmação (sim/não)
        /// </summary>
        public static bool AskConfirm(
            string prompt,
            bool defaultValue = true,
            ConsoleColor promptColor = ConsoleColor.Yellow)
        {
            string defaultText = defaultValue ? "Y/n" : "y/N";
            string input = AskString($"{prompt} ({defaultText})", null, promptColor);

            if (string.IsNullOrWhiteSpace(input))
                return defaultValue;

            return input.Trim().ToLowerInvariant() switch
            {
                "y" or "yes" or "s" or "sim" => true,
                "n" or "no" or "nao" or "não" => false,
                _ => defaultValue
            };
        }

        /// <summary>
        /// Solicita uma senha (texto oculto)
        /// </summary>
        public static string AskPassword(
            string prompt = "Password",
            char maskChar = '*',
            ConsoleColor promptColor = ConsoleColor.Yellow)
        {
            var oldColor = Console.ForegroundColor;
            Console.ForegroundColor = promptColor;
            Console.Write($"{prompt}: ");
            Console.ForegroundColor = ConsoleColor.White;

            var password = new System.Text.StringBuilder();

            while (true)
            {
                var keyInfo = Console.ReadKey(true);

                if (keyInfo.Key == ConsoleKey.Enter)
                {
                    Console.WriteLine();
                    break;
                }
                else if (keyInfo.Key == ConsoleKey.Backspace && password.Length > 0)
                {
                    password.Remove(password.Length - 1, 1);
                    Console.Write("\b \b");
                }
                else if (!char.IsControl(keyInfo.KeyChar))
                {
                    password.Append(keyInfo.KeyChar);
                    Console.Write(maskChar);
                }
            }

            Console.ForegroundColor = oldColor;
            return password.ToString();
        }

        /// <summary>
        /// Solicita seleção de uma lista de opções
        /// </summary>
        public static T AskChoice<T>(
            string prompt,
            IList<T> options,
            ConsoleColor promptColor = ConsoleColor.Yellow)
        {
            var oldColor = Console.ForegroundColor;
            Console.ForegroundColor = promptColor;
            Console.WriteLine(prompt);
            Console.ForegroundColor = oldColor;

            for (int i = 0; i < options.Count; i++)
            {
                Console.WriteLine($"  {i + 1}. {options[i]}");
            }

            while (true)
            {
                int index = AskInt("Choose option", null, 1, options.Count);
                return options[index - 1];
            }
        }

        /// <summary>
        /// Pausa e espera o usuário pressionar uma tecla
        /// </summary>
        public static void WaitForKey(
            string message = "Press any key to continue...",
            ConsoleColor color = ConsoleColor.Gray)
        {
            var oldColor = Console.ForegroundColor;
            Console.ForegroundColor = color;
            Console.Write(message);
            Console.ForegroundColor = oldColor;
            Console.ReadKey(true);
            Console.WriteLine();
        }

        private static void WriteError(string message)
        {
            var oldColor = Console.ForegroundColor;
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"  ✗ {message}");
            Console.ForegroundColor = oldColor;
        }
    }
}
