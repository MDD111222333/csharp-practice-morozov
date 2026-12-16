using LifeLab.Core;

namespace LifeLab.Tests.Scenarios;

public class EvolutionScenarios
{
    private static readonly Rule LifeRule = Rule.Parse("B3/S23");

    [Fact]
    [Trait("Story", "US-02")]
    [Trait("TestStory", "TS-04")]
    public void TS04_Blinker_OscillatesWithPeriod2()
    {
        var board = Board.FromCells(5, 5, Topology.Bounded, new[]
        {
            new Cell(1, 2), new Cell(2, 2), new Cell(3, 2)
        });

        var vertical = board.Next(LifeRule);
        Assert.Equal(
            Order(new[] { new Cell(2, 1), new Cell(2, 2), new Cell(2, 3) }),
            Order(vertical.Alive));

        var horizontal = vertical.Next(LifeRule);
        Assert.Equal(
            Order(new[] { new Cell(1, 2), new Cell(2, 2), new Cell(3, 2) }),
            Order(horizontal.Alive));
    }

    [Fact]
    [Trait("Story", "US-02")]
    [Trait("TestStory", "TS-05")]
    public void TS05_Block_RemainsUnchanged()
    {
        var block = Board.FromCells(4, 4, Topology.Bounded, new[]
        {
            new Cell(1, 1), new Cell(2, 1),
            new Cell(1, 2), new Cell(2, 2)
        });

        Board next = block.Next(LifeRule);

        Assert.Equal(block, next);
        Assert.Equal(4, next.Population);
    }

    [Fact]
    [Trait("Story", "US-02")]
    [Trait("TestStory", "TS-06")]
    public void TS06_Glider_ShiftsByOneCellAfterFourGenerations()
    {
        var board = Board.FromCells(10, 10, Topology.Bounded, new[]
        {
            new Cell(3, 2), new Cell(4, 3),
            new Cell(2, 4), new Cell(3, 4), new Cell(4, 4)
        });

        for (int generation = 0; generation < 4; generation++)
        {
            board = board.Next(LifeRule);
        }

        var expected = new[]
        {
            new Cell(4, 3), new Cell(5, 4),
            new Cell(3, 5), new Cell(4, 5), new Cell(5, 5)
        };

        Assert.Equal(Order(expected), Order(board.Alive));
    }

    [Fact]
    [Trait("Story", "US-02")]
    [Trait("TestStory", "TS-07")]
    public void TS07_EdgeBlinker_DiffersBetweenLimitedAndTorus()
    {
        var cells = new[]
        {
            new Cell(4, 0), new Cell(5, 0), new Cell(6, 0)
        };

        Board bounded = Board.FromCells(8, 8, Topology.Bounded, cells).Next(LifeRule);
        Board torus = Board.FromCells(8, 8, Topology.Torus, cells).Next(LifeRule);

        Assert.Equal(2, bounded.Population);
        Assert.Equal(
            Order(new[] { new Cell(5, 0), new Cell(5, 1) }),
            Order(bounded.Alive));

        Assert.Equal(3, torus.Population);
        Assert.Equal(
            Order(new[] { new Cell(5, 0), new Cell(5, 1), new Cell(5, 7) }),
            Order(torus.Alive));
    }

    private static IEnumerable<Cell> Order(IEnumerable<Cell> cells)
    {
        return cells.OrderBy(cell => cell.Y).ThenBy(cell => cell.X);
    }
}
