using System.Text;

namespace LifeLab.Core;

public sealed class RleFigureFormat : IFigureFormat
{
    public Board Load(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            throw new InvalidFigureFormatException("Ошибка RLE: пустое содержимое.");
        }

        using var reader = new StringReader(text);
        string? header = ReadHeader(reader);
        if (header is null)
        {
            throw new InvalidFigureFormatException("Ошибка RLE: нет строки заголовка x = ..., y = ....");
        }

        (int width, int height) = ParseHeader(header);
        var cells = new List<Cell>();
        int x = 0;
        int y = 0;
        int count = 0;
        bool hasCount = false;
        bool ended = false;

        while (!ended && reader.ReadLine() is { } line)
        {
            foreach (char symbol in line)
            {
                if (char.IsWhiteSpace(symbol))
                {
                    continue;
                }

                if (char.IsDigit(symbol))
                {
                    hasCount = true;
                    count = count * 10 + (symbol - '0');
                    continue;
                }

                int run = hasCount ? count : 1;
                if (run <= 0)
                {
                    throw new InvalidFigureFormatException("Ошибка RLE: длина серии должна быть положительной.");
                }

                hasCount = false;
                count = 0;

                switch (char.ToLowerInvariant(symbol))
                {
                    case 'o':
                        PlaceCells(cells, ref x, y, run, width, height);
                        break;
                    case 'b':
                        AdvanceDead(ref x, run, y, width, height);
                        break;
                    case '$':
                        x = 0;
                        y += run;
                        if (y > height)
                        {
                            throw new InvalidFigureFormatException(
                                $"Ошибка RLE: строк больше, чем задано y = {height}.");
                        }

                        break;
                    case '!':
                        ended = true;
                        break;
                    default:
                        throw new InvalidFigureFormatException(
                            $"Ошибка RLE: недопустимый символ '{symbol}'.");
                }

                if (ended)
                {
                    break;
                }
            }
        }

        if (!ended)
        {
            throw new InvalidFigureFormatException("Ошибка RLE: нет завершающего символа '!'.");
        }

        return Board.FromCells(width, height, Topology.Bounded, cells);
    }

    public string Save(Board board)
    {
        ArgumentNullException.ThrowIfNull(board);

        var body = new StringBuilder();
        for (int y = 0; y < board.Height; y++)
        {
            int x = 0;
            while (x < board.Width)
            {
                bool alive = board.IsAlive(x, y);
                int run = 1;
                while (x + run < board.Width && board.IsAlive(x + run, y) == alive)
                {
                    run++;
                }

                if (run > 1)
                {
                    body.Append(run);
                }

                body.Append(alive ? 'o' : 'b');
                x += run;
            }

            if (y < board.Height - 1)
            {
                body.Append('$');
            }
        }

        body.Append('!');
        return $"x = {board.Width}, y = {board.Height}\n{body}";
    }

    private static string? ReadHeader(StringReader reader)
    {
        while (reader.ReadLine() is { } line)
        {
            string trimmed = line.Trim();
            if (trimmed.Length > 0 && !trimmed.StartsWith('#'))
            {
                return trimmed;
            }
        }

        return null;
    }

    private static (int Width, int Height) ParseHeader(string header)
    {
        int width = 0;
        int height = 0;

        foreach (string part in header.Split(','))
        {
            string[] pair = part.Split('=');
            if (pair.Length != 2)
            {
                throw new InvalidFigureFormatException(
                    $"Ошибка RLE: некорректное поле заголовка \"{part.Trim()}\".");
            }

            string key = pair[0].Trim();
            string value = pair[1].Trim();
            if (key.Equals("x", StringComparison.OrdinalIgnoreCase))
            {
                width = ParsePositiveInt(value, "x");
            }
            else if (key.Equals("y", StringComparison.OrdinalIgnoreCase))
            {
                height = ParsePositiveInt(value, "y");
            }
            else if (!key.Equals("rule", StringComparison.OrdinalIgnoreCase) || value.Length == 0)
            {
                throw new InvalidFigureFormatException(
                    $"Ошибка RLE: неизвестное или пустое поле заголовка \"{key}\".");
            }
        }

        if (width <= 0 || height <= 0)
        {
            throw new InvalidFigureFormatException(
                "Ошибка RLE: в заголовке должны быть положительные x и y.");
        }

        return (width, height);
    }

    private static int ParsePositiveInt(string value, string name)
    {
        if (!int.TryParse(value, out int result) || result <= 0)
        {
            throw new InvalidFigureFormatException(
                $"Ошибка RLE: поле {name} должно быть положительным целым числом.");
        }

        return result;
    }

    private static void PlaceCells(List<Cell> cells, ref int x, int y, int run, int width, int height)
    {
        EnsureRow(rowLength: x + run, x: x, y: y, width: width, height: height);
        for (int index = 0; index < run; index++)
        {
            cells.Add(new Cell(x, y));
            x++;
        }
    }

    private static void AdvanceDead(ref int x, int run, int y, int width, int height)
    {
        EnsureRow(x + run, x, y, width, height);
        x += run;
    }

    private static void EnsureRow(int rowLength, int x, int y, int width, int height)
    {
        if (y >= height)
        {
            throw new InvalidFigureFormatException($"Ошибка RLE: строка {y} выходит за высоту {height}.");
        }

        if (rowLength > width)
        {
            throw new InvalidFigureFormatException($"Ошибка RLE: строка {y} выходит за ширину {width}.");
        }
    }
}
