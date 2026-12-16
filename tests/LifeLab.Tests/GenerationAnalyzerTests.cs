using LifeLab.Core;

namespace LifeLab.Tests;

public class GenerationAnalyzerTests
{
    private readonly GenerationAnalyzer _analyzer = new();

    [Fact]
    public void AnalyzeInitial_ReturnsGenerationZeroWithStatsAndBounds()
    {
        Board board = Board.FromCells(10, 5, Topology.Bounded, new[]
        {
            new Cell(1, 1), new Cell(3, 4)
        });

        GenerationStats stats = _analyzer.AnalyzeInitial(board);

        Assert.Equal(0, stats.Generation);
        Assert.Equal(2, stats.Population);
        Assert.Equal(0, stats.Births);
        Assert.Equal(0, stats.Deaths);
        Assert.Equal(0.04, stats.Density, 10);
        Assert.Equal(new BoundingBox(1, 1, 3, 4), stats.Bounds);
    }

    [Fact]
    public void AnalyzeInitial_EmptyBoard_HasZeroDensityAndNoBounds()
    {
        Board board = Board.FromCells(4, 4, Topology.Torus, Array.Empty<Cell>());

        GenerationStats stats = _analyzer.AnalyzeInitial(board);

        Assert.Equal(0, stats.Population);
        Assert.Equal(0.0, stats.Density);
        Assert.Null(stats.Bounds);
    }

    [Fact]
    public void AnalyzeInitial_NullBoard_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => _analyzer.AnalyzeInitial(null!));
    }

    [Fact]
    public void AnalyzeStep_CountsBirthsDeathsAndBoundsOfCurrentBoard()
    {
        Board previous = Board.FromCells(10, 10, Topology.Bounded, new[]
        {
            new Cell(4, 5), new Cell(5, 5), new Cell(6, 5)
        });
        Board current = previous.Next(Rule.Parse("B3/S23"));

        GenerationStats stats = _analyzer.AnalyzeStep(previous, current, 1);

        Assert.Equal(1, stats.Generation);
        Assert.Equal(3, stats.Population);
        Assert.Equal(2, stats.Births);
        Assert.Equal(2, stats.Deaths);
        Assert.Equal(0.03, stats.Density, 10);
        Assert.Equal(new BoundingBox(5, 4, 5, 6), stats.Bounds);
    }

    [Fact]
    public void AnalyzeStep_UnchangedBoard_HasZeroBirthsAndDeaths()
    {
        Board block = Board.FromCells(4, 4, Topology.Bounded, new[]
        {
            new Cell(1, 1), new Cell(2, 1),
            new Cell(1, 2), new Cell(2, 2)
        });
        Board next = block.Next(Rule.Parse("B3/S23"));

        GenerationStats stats = _analyzer.AnalyzeStep(block, next, 1);

        Assert.Equal(4, stats.Population);
        Assert.Equal(0, stats.Births);
        Assert.Equal(0, stats.Deaths);
        Assert.Equal(new BoundingBox(1, 1, 2, 2), stats.Bounds);
    }

    [Fact]
    public void AnalyzeStep_AllCellsDie_HasZeroPopulationDensityAndNoBounds()
    {
        Board previous = Board.FromCells(5, 5, Topology.Bounded, new[] { new Cell(2, 2) });
        Board current = Board.FromCells(5, 5, Topology.Bounded, Array.Empty<Cell>());

        GenerationStats stats = _analyzer.AnalyzeStep(previous, current, 1);

        Assert.Equal(0, stats.Population);
        Assert.Equal(0, stats.Births);
        Assert.Equal(1, stats.Deaths);
        Assert.Equal(0.0, stats.Density);
        Assert.Null(stats.Bounds);
    }

    [Fact]
    public void AnalyzeStep_NullArguments_ThrowArgumentNullException()
    {
        Board board = Board.FromCells(3, 3, Topology.Bounded, Array.Empty<Cell>());

        Assert.Throws<ArgumentNullException>(() => _analyzer.AnalyzeStep(null!, board, 1));
        Assert.Throws<ArgumentNullException>(() => _analyzer.AnalyzeStep(board, null!, 1));
    }
}
