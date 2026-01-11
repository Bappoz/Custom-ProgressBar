using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace TerminalChomper.UI
{
    /// <summary>
    /// Menu interativo para terminal
    /// </summary>
    public class Menu
    {
        private readonly string _title;
        private readonly List<(string Label, Action? Action)> _options = new();
        private int _selectedIndex = 0;

        public ConsoleColor TitleColor { get; set; } = ConsoleColor.Cyan;
        public ConsoleColor SelectedColor { get; set; } = ConsoleColor.Green;
        public ConsoleColor UnselectedColor { get; set; } = ConsoleColor.Gray;
        public string Cursor { get; set; } = "► ";
        public string Indent { get; set; } = "  ";

        public Menu(string title = "")
        {
            _title = title;
        }

        /// <summary>
        /// Adiciona uma opção ao menu
        /// </summary>
        public Menu AddOption(string label, Action? action = null)
        {
            _options.Add((label, action));
            return this;
        }

        /// <summary>
        /// Mostra o menu e retorna o índice selecionado
        /// </summary>
        public int Show()
        {
            Console.CursorVisible = false;
            int startTop = Console.CursorTop;

            while (true)
            {
                Console.SetCursorPosition(0, startTop);
                Draw();

                var key = Console.ReadKey(true);

                switch (key.Key)
                {
                    case ConsoleKey.UpArrow:
                        _selectedIndex = (_selectedIndex - 1 + _options.Count) % _options.Count;
                        break;

                    case ConsoleKey.DownArrow:
                        _selectedIndex = (_selectedIndex + 1) % _options.Count;
                        break;

                    case ConsoleKey.Enter:
                        Console.CursorVisible = true;
                        Console.SetCursorPosition(0, startTop + GetHeight());
                        
                        // Executa a ação se existir
                        _options[_selectedIndex].Action?.Invoke();
                        
                        return _selectedIndex;

                    case ConsoleKey.Escape:
                        Console.CursorVisible = true;
                        return -1;
                }
            }
        }

        private void Draw()
        {
            var oldColor = Console.ForegroundColor;

            // Título
            if (!string.IsNullOrEmpty(_title))
            {
                Console.ForegroundColor = TitleColor;
                Console.WriteLine(_title);
                Console.WriteLine();
            }

            // Opções
            for (int i = 0; i < _options.Count; i++)
            {
                if (i == _selectedIndex)
                {
                    Console.ForegroundColor = SelectedColor;
                    Console.WriteLine($"{Cursor}{_options[i].Label}   ");
                }
                else
                {
                    Console.ForegroundColor = UnselectedColor;
                    Console.WriteLine($"{Indent}{_options[i].Label}   ");
                }
            }

            Console.ForegroundColor = oldColor;
        }

        private int GetHeight()
        {
            int height = _options.Count;
            if (!string.IsNullOrEmpty(_title)) height += 2;
            return height;
        }
    }
}
