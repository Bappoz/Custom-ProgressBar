using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TerminalChomper.UI
{
    /// <summary>
    /// Cria tabelas formatadas no terminal
    /// </summary>
    public class Table
    {
        private readonly List<string> _headers = new();
        private readonly List<List<string>> _rows = new();
        private readonly List<int> _columnWidths = new();

        public ConsoleColor BorderColor { get; set; } = ConsoleColor.Gray;
        public ConsoleColor HeaderColor { get; set; } = ConsoleColor.Cyan;
        public ConsoleColor RowColor { get; set; } = ConsoleColor.White;
        public ConsoleColor AlternateRowColor { get; set; } = ConsoleColor.DarkGray;
        public bool AlternateRowColors { get; set; } = true;
        public Boxes.BorderStyle BorderStyle { get; set; } = Boxes.BorderStyle.Single;

        /// <summary>
        /// Define os cabeçalhos da tabela
        /// </summary>
        public Table SetHeaders(params string[] headers)
        {
            _headers.Clear();
            _headers.AddRange(headers);
            
            _columnWidths.Clear();
            foreach (var header in headers)
                _columnWidths.Add(header.Length);

            return this;
        }

        /// <summary>
        /// Adiciona uma linha à tabela
        /// </summary>
        public Table AddRow(params string[] values)
        {
            var row = values.ToList();
            
            // Ajusta larguras das colunas
            for (int i = 0; i < row.Count; i++)
            {
                if (i >= _columnWidths.Count)
                    _columnWidths.Add(row[i].Length);
                else
                    _columnWidths[i] = Math.Max(_columnWidths[i], row[i].Length);
            }

            _rows.Add(row);
            return this;
        }

        /// <summary>
        /// Desenha a tabela no console
        /// </summary>
        public void Draw()
        {
            var (tl, tr, bl, br, h, v) = GetBorderChars();
            var (cross, tJunction, bJunction, lJunction, rJunction) = GetJunctionChars();

            var oldColor = Console.ForegroundColor;
            Console.ForegroundColor = BorderColor;

            // Linha superior
            Console.WriteLine(BuildHorizontalLine(tl, tr, tJunction, h));

            // Headers
            if (_headers.Count > 0)
            {
                Console.ForegroundColor = BorderColor;
                Console.Write(v);
                for (int i = 0; i < _headers.Count; i++)
                {
                    Console.ForegroundColor = HeaderColor;
                    string cell = i < _headers.Count ? _headers[i] : "";
                    Console.Write($" {cell.PadRight(_columnWidths[i])} ");
                    Console.ForegroundColor = BorderColor;
                    Console.Write(v);
                }
                Console.WriteLine();

                // Separador após headers
                Console.WriteLine(BuildHorizontalLine(lJunction, rJunction, cross, h));
            }

            // Rows
            for (int r = 0; r < _rows.Count; r++)
            {
                Console.ForegroundColor = BorderColor;
                Console.Write(v);

                ConsoleColor rowColor = AlternateRowColors && r % 2 == 1 ? AlternateRowColor : RowColor;

                for (int c = 0; c < _columnWidths.Count; c++)
                {
                    Console.ForegroundColor = rowColor;
                    string cell = c < _rows[r].Count ? _rows[r][c] : "";
                    Console.Write($" {cell.PadRight(_columnWidths[c])} ");
                    Console.ForegroundColor = BorderColor;
                    Console.Write(v);
                }
                Console.WriteLine();
            }

            // Linha inferior
            Console.WriteLine(BuildHorizontalLine(bl, br, bJunction, h));
            Console.ForegroundColor = oldColor;
        }

        private string BuildHorizontalLine(char left, char right, char junction, char horizontal)
        {
            var sb = new StringBuilder();
            sb.Append(left);
            for (int i = 0; i < _columnWidths.Count; i++)
            {
                sb.Append(new string(horizontal, _columnWidths[i] + 2));
                sb.Append(i < _columnWidths.Count - 1 ? junction : right);
            }
            return sb.ToString();
        }

        private (char TL, char TR, char BL, char BR, char H, char V) GetBorderChars()
        {
            return BorderStyle switch
            {
                Boxes.BorderStyle.Single => ('┌', '┐', '└', '┘', '─', '│'),
                Boxes.BorderStyle.Double => ('╔', '╗', '╚', '╝', '═', '║'),
                Boxes.BorderStyle.Rounded => ('╭', '╮', '╰', '╯', '─', '│'),
                Boxes.BorderStyle.Heavy => ('┏', '┓', '┗', '┛', '━', '┃'),
                Boxes.BorderStyle.Ascii => ('+', '+', '+', '+', '-', '|'),
                _ => ('┌', '┐', '└', '┘', '─', '│')
            };
        }

        private (char Cross, char TJunction, char BJunction, char LJunction, char RJunction) GetJunctionChars()
        {
            return BorderStyle switch
            {
                Boxes.BorderStyle.Single => ('┼', '┬', '┴', '├', '┤'),
                Boxes.BorderStyle.Double => ('╬', '╦', '╩', '╠', '╣'),
                Boxes.BorderStyle.Rounded => ('┼', '┬', '┴', '├', '┤'),
                Boxes.BorderStyle.Heavy => ('╋', '┳', '┻', '┣', '┫'),
                Boxes.BorderStyle.Ascii => ('+', '+', '+', '+', '+'),
                _ => ('┼', '┬', '┴', '├', '┤')
            };
        }
    }
}
