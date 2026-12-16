namespace LifeLab.Core;

public sealed class Board : IEquatable<Board>
{
    private readonly HashSet<Cell> _alive;

    private Board(int width, int height, Topology topology, HashSet<Cell> alive)
    {
        Width = width;
        Height = height;
        Topology = topology;
        _alive = alive;
    }

    public int Width { get; }

    public int Height { get; }

    public Topology Topology { get; }

    public IReadOnlySet<Cell> Alive => _alive;

    public int Population => _alive.Count;

    public static Board FromCells(int width, int height, Topology topology, IEnumerable<Cell> cells)
    {
        ArgumentNullException.ThrowIfNull(cells);

        if (width <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(width), width, "Ширина поля должна быть положительной.");
        }

        if (height <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(height), height, "Высота поля должна быть положительной.");
        }

        if (!Enum.IsDefined(topology))
        {
            throw new ArgumentOutOfRangeException(nameof(topology), topology, "Неизвестная топология поля.");
        }

        var alive = new HashSet<Cell>();
        foreach (Cell cell in cells)
        {
            ArgumentNullException.ThrowIfNull(cell);
            if (cell.X < 0 || cell.X >= width || cell.Y < 0 || cell.Y >= height)
            {
                throw new ArgumentOutOfRangeException(nameof(cells), cell, "Координаты клетки вне поля.");
            }

            alive.Add(cell);
        }

        return new Board(width, height, topology, alive);
    }

    public bool IsAlive(int x, int y)
    {
        return _alive.Contains(new Cell(x, y));
    }

    public Board Next(Rule rule)
    {
        ArgumentNullException.ThrowIfNull(rule);

        var nextAlive = new HashSet<Cell>();
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                int liveNeighbors = CountLiveNeighbors(x, y);
                if (rule.NextState(IsAlive(x, y), liveNeighbors))
                {
                    nextAlive.Add(new Cell(x, y));
                }
            }
        }

        return new Board(Width, Height, Topology, nextAlive);
    }

    public bool Equals(Board? other)
    {
        return other is not null
            && (ReferenceEquals(this, other)
                || (Width == other.Width
                    && Height == other.Height
                    && Topology == other.Topology
                    && _alive.SetEquals(other._alive)));
    }

    public override bool Equals(object? obj)
    {
        return Equals(obj as Board);
    }

    public override int GetHashCode()
    {
        int cellsHash = 0;
        foreach (Cell cell in _alive)
        {
            cellsHash ^= cell.GetHashCode();
        }

        return HashCode.Combine(Width, Height, Topology, cellsHash);
    }

    private int CountLiveNeighbors(int x, int y)
    {
        int count = 0;
        for (int dy = -1; dy <= 1; dy++)
        {
            for (int dx = -1; dx <= 1; dx++)
            {
                if (dx == 0 && dy == 0)
                {
                    continue;
                }

                int neighborX = x + dx;
                int neighborY = y + dy;

                if (Topology == LifeLab.Core.Topology.Torus)
                {
                    neighborX = (neighborX + Width) % Width;
                    neighborY = (neighborY + Height) % Height;
                }
                else if (neighborX < 0 || neighborX >= Width || neighborY < 0 || neighborY >= Height)
                {
                    continue;
                }

                if (IsAlive(neighborX, neighborY))
                {
                    count++;
                }
            }
        }

        return count;
    }
}
