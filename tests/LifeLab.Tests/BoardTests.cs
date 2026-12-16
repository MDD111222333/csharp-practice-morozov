using LifeLab.Core;

namespace LifeLab.Tests;

public class BoardTests
{
    private static readonly Rule LifeRule = Rule.Parse("B3/S23");

    [Fact]
    public void FromCells_CreatesSnapshotWithExpectedState()
    {
        var cells = new List<Cell> { new(1, 1), new(2, 2), new(1, 1) };

        Board board = Board.FromCells(4, 3, Topology.Torus, cells);
        cells.Add(new Cell(3, 2));

        Assert.Equal(4, board.Width);
        Assert.Equal(3, board.Height);
        Assert.Equal(Topology.Torus, board.Topology);
        Assert.Equal(2, board.Population);
        Assert.True(board.IsAlive(1, 1));
        Assert.True(board.IsAlive(2, 2));
        Assert.False(board.IsAlive(3, 2));
        Assert.False(board.IsAlive(-1, 0));
    }

    [Theory]
    [InlineData(0, 5)]
    [InlineData(-2, 5)]
    [InlineData(5, 0)]
    [InlineData(5, -2)]
    public void FromCells_NonPositiveSize_ThrowsArgumentOutOfRangeException(int width, int height)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            Board.FromCells(width, height, Topology.Bounded, Array.Empty<Cell>()));
    }

    [Theory]
    [InlineData(-1, 0)]
    [InlineData(5, 0)]
    [InlineData(0, -1)]
    [InlineData(0, 5)]
    public void FromCells_CellOutsideBoard_ThrowsArgumentOutOfRangeException(int x, int y)
    {
        var cells = new[] { new Cell(x, y) };

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            Board.FromCells(5, 5, Topology.Bounded, cells));
    }

    [Fact]
    public void FromCells_UnknownTopology_ThrowsArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            Board.FromCells(5, 5, (Topology)99, Array.Empty<Cell>()));
    }

    [Fact]
    public void Next_EmptyBoard_RemainsEmpty()
    {
        Board board = Board.FromCells(3, 3, Topology.Bounded, Array.Empty<Cell>());

        Board next = board.Next(LifeRule);

        Assert.Equal(0, next.Population);
        Assert.Equal(board, next);
    }

    [Fact]
    public void Next_SingleCell_Dies()
    {
        Board board = Board.FromCells(3, 3, Topology.Bounded, new[] { new Cell(1, 1) });

        Board next = board.Next(LifeRule);

        Assert.Empty(next.Alive);
    }

    [Fact]
    public void Next_DoesNotMutateOriginalBoard()
    {
        Board board = Board.FromCells(3, 3, Topology.Bounded, new[]
        {
            new Cell(0, 1), new Cell(1, 1), new Cell(2, 1)
        });
        Cell[] before = board.Alive.ToArray();

        Board next = board.Next(LifeRule);

        Assert.True(board.Alive.SetEquals(before));
        Assert.Equal(3, board.Population);
        Assert.NotEqual(board, next);
    }

    [Fact]
    public void Next_WithB2S_CreatesCellsWithExactlyTwoNeighbors()
    {
        Rule seeds = Rule.Parse("B2/S");
        Board board = Board.FromCells(5, 5, Topology.Bounded, new[]
        {
            new Cell(1, 2), new Cell(2, 2)
        });

        Board next = board.Next(seeds);

        Assert.Equal(4, next.Population);
        Assert.True(next.IsAlive(1, 1));
        Assert.True(next.IsAlive(2, 1));
        Assert.True(next.IsAlive(1, 3));
        Assert.True(next.IsAlive(2, 3));
    }

    [Fact]
    public void Equals_SameSizeTopologyAndCells_IgnoresOrderAndMatchesHash()
    {
        Board first = Board.FromCells(4, 4, Topology.Torus, new[]
        {
            new Cell(1, 1), new Cell(2, 2)
        });
        Board second = Board.FromCells(4, 4, Topology.Torus, new[]
        {
            new Cell(2, 2), new Cell(1, 1)
        });

        Assert.Equal(first, second);
        Assert.True(first.Equals(second));
        Assert.Equal(first.GetHashCode(), second.GetHashCode());
    }

    [Fact]
    public void Equals_DifferentCellSizeOrTopology_AreNotEqual()
    {
        Board origin = Board.FromCells(4, 4, Topology.Bounded, new[] { new Cell(1, 1) });
        Board otherCell = Board.FromCells(4, 4, Topology.Bounded, new[] { new Cell(1, 2) });
        Board otherSize = Board.FromCells(5, 4, Topology.Bounded, new[] { new Cell(1, 1) });
        Board otherTopology = Board.FromCells(4, 4, Topology.Torus, new[] { new Cell(1, 1) });

        Assert.NotEqual(origin, otherCell);
        Assert.NotEqual(origin, otherSize);
        Assert.NotEqual(origin, otherTopology);
    }

}
