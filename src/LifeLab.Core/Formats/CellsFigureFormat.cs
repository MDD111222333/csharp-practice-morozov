namespace LifeLab.Core;

public sealed class CellsFigureFormat : IFigureFormat
{
    public Board Load(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            throw new InvalidFigureFormatException("Ошибка файла .cells: нет ни одной строки поля.");
        }

        var fieldLines = new List<string>();
        using var reader = new StringReader(text);
        string? line;
        int lineNumber = 0;

        while ((line = reader.ReadLine()) is not null)
        {
            lineNumber++;
            if (line.Length == 0 || line.StartsWith('!'))
            {
                continue;
            }

            foreach (char symbol in line)
            {
                if (symbol != '.' && symbol != 'O')
                {
                    throw new InvalidFigureFormatException(
                        $"Ошибка файла .cells, строка {lineNumber}: недопустимый символ '{symbol}'.");
                }
            }

            fieldLines.Add(line);
        }

        if (fieldLines.Count == 0)
        {
            throw new InvalidFigureFormatException("Ошибка файла .cells: нет ни одной строки поля.");
        }

        int width = 0;
        foreach (string fieldLine in fieldLines)
        {
            width = Math.Max(width, fieldLine.Length);
        }

        var cells = new List<Cell>();
        for (int y = 0; y < fieldLines.Count; y++)
        {
            string fieldLine = fieldLines[y];
            for (int x = 0; x < fieldLine.Length; x++)
            {
                if (fieldLine[x] == 'O')
                {
                    cells.Add(new Cell(x, y));
                }
            }
        }

        return Board.FromCells(width, fieldLines.Count, Topology.Bounded, cells);
    }

    public string Save(Board board)
    {
        ArgumentNullException.ThrowIfNull(board);

        var rows = new List<string>(board.Height);
        for (int y = 0; y < board.Height; y++)
        {
            var row = new char[board.Width];
            for (int x = 0; x < board.Width; x++)
            {
                row[x] = board.IsAlive(x, y) ? 'O' : '.';
            }

            rows.Add(new string(row));
        }

        return string.Join("\n", rows);
    }
}
