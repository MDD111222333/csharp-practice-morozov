using LifeLab.Core;

namespace LifeLab.Tests;

public class CycleAnalyzerTests
{
    private static readonly Rule LifeRule = Rule.Parse("B3/S23");
    private readonly CycleAnalyzer _analyzer = new();

    [Fact]
    public void Analyze_Blinker_ReturnsCycleWithFirstRepeat()
    {
        Board blinker = Board.FromCells(5, 5, Topology.Bounded, new[]
        {
            new Cell(1, 2), new Cell(2, 2), new Cell(3, 2)
        });

        CycleAnalysisResult result = _analyzer.Analyze(blinker, LifeRule, 10);

        Assert.Equal(CycleOutcome.Cycle, result.Outcome);
        Assert.Equal(2, result.Period);
        Assert.Equal(2, result.RepeatGeneration);
        Assert.Equal(2, result.GenerationsChecked);
    }

    [Fact]
    public void Analyze_Block_ReturnsStableWithPeriodOne()
    {
        Board block = Board.FromCells(5, 5, Topology.Bounded, new[]
        {
            new Cell(1, 1), new Cell(2, 1),
            new Cell(1, 2), new Cell(2, 2)
        });

        CycleAnalysisResult result = _analyzer.Analyze(block, LifeRule, 10);

        Assert.Equal(CycleOutcome.Stable, result.Outcome);
        Assert.Equal(1, result.Period);
        Assert.Equal(1, result.RepeatGeneration);
        Assert.Equal(1, result.GenerationsChecked);
    }

    [Fact]
    public void Analyze_SingleCell_BecomesExtinctAtGenerationOne()
    {
        Board single = Board.FromCells(5, 5, Topology.Bounded, new[] { new Cell(2, 2) });

        CycleAnalysisResult result = _analyzer.Analyze(single, LifeRule, 10);

        Assert.Equal(CycleOutcome.Extinct, result.Outcome);
        Assert.Null(result.Period);
        Assert.Null(result.RepeatGeneration);
        Assert.Equal(1, result.GenerationsChecked);
    }

    [Fact]
    public void Analyze_EmptyInitialBoard_IsExtinctAtGenerationZero()
    {
        Board empty = Board.FromCells(5, 5, Topology.Bounded, Array.Empty<Cell>());

        CycleAnalysisResult result = _analyzer.Analyze(empty, LifeRule, 10);

        Assert.Equal(CycleOutcome.Extinct, result.Outcome);
        Assert.Equal(0, result.GenerationsChecked);
    }

    [Fact]
    public void Analyze_Glider_ReturnsUndeterminedWhenLimitReached()
    {
        Board glider = Board.FromCells(10, 10, Topology.Bounded, new[]
        {
            new Cell(3, 2), new Cell(4, 3),
            new Cell(2, 4), new Cell(3, 4), new Cell(4, 4)
        });

        CycleAnalysisResult result = _analyzer.Analyze(glider, LifeRule, 10);

        Assert.Equal(CycleOutcome.Undetermined, result.Outcome);
        Assert.Null(result.Period);
        Assert.Null(result.RepeatGeneration);
        Assert.Equal(10, result.GenerationsChecked);
    }

    [Fact]
    public void Analyze_BlinkerWithLimitOne_ReturnsUndetermined()
    {
        Board blinker = Board.FromCells(5, 5, Topology.Bounded, new[]
        {
            new Cell(1, 2), new Cell(2, 2), new Cell(3, 2)
        });

        CycleAnalysisResult result = _analyzer.Analyze(blinker, LifeRule, 1);

        Assert.Equal(CycleOutcome.Undetermined, result.Outcome);
        Assert.Equal(1, result.GenerationsChecked);
    }

    [Fact]
    public void Analyze_NullArguments_ThrowArgumentNullException()
    {
        Board board = Board.FromCells(3, 3, Topology.Bounded, Array.Empty<Cell>());

        Assert.Throws<ArgumentNullException>(() => _analyzer.Analyze(null!, LifeRule, 10));
        Assert.Throws<ArgumentNullException>(() => _analyzer.Analyze(board, null!, 10));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Analyze_NonPositiveLimit_ThrowsArgumentOutOfRangeException(int maxGenerations)
    {
        Board board = Board.FromCells(3, 3, Topology.Bounded, new[] { new Cell(1, 1) });

        Assert.Throws<ArgumentOutOfRangeException>(() => _analyzer.Analyze(board, LifeRule, maxGenerations));
    }
}
