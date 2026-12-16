using LifeLab.Core;

namespace LifeLab.Tests.Scenarios;

public class AnalyticsScenarios
{
    [Fact]
    [Trait("Story", "US-04")]
    [Trait("TestStory", "TS-11")]
    public void TS11_BlinkerAfterOneStep_ReturnsExpectedStats()
    {
        Rule rule = Rule.Parse("B3/S23");
        Board initial = Board.FromCells(10, 10, Topology.Bounded, new[]
        {
            new Cell(4, 5), new Cell(5, 5), new Cell(6, 5)
        });
        var analyzer = new GenerationAnalyzer();

        Board next = initial.Next(rule);
        GenerationStats stats = analyzer.AnalyzeStep(initial, next, 1);

        Assert.Equal(1, stats.Generation);
        Assert.Equal(3, stats.Population);
        Assert.Equal(2, stats.Births);
        Assert.Equal(2, stats.Deaths);
        Assert.Equal(0.03, stats.Density, 10);
        Assert.Equal(new BoundingBox(5, 4, 5, 6), stats.Bounds);
    }

    [Fact]
    [Trait("Story", "US-04")]
    [Trait("TestStory", "TS-12")]
    public void TS12_Generation0AndEmptyBoard_ReturnZeroStatsAndNoBoundingBox()
    {
        var analyzer = new GenerationAnalyzer();
        Board initial = Board.FromCells(10, 10, Topology.Bounded, new[]
        {
            new Cell(4, 5), new Cell(5, 5), new Cell(6, 5)
        });

        GenerationStats generationZero = analyzer.AnalyzeInitial(initial);
        Assert.Equal(0, generationZero.Generation);
        Assert.Equal(0, generationZero.Births);
        Assert.Equal(0, generationZero.Deaths);

        Board empty = Board.FromCells(10, 10, Topology.Bounded, Array.Empty<Cell>());
        GenerationStats emptyStats = analyzer.AnalyzeInitial(empty);
        Assert.Equal(0, emptyStats.Population);
        Assert.Equal(0.0, emptyStats.Density);
        Assert.Null(emptyStats.Bounds);
        Assert.Equal(0, emptyStats.Births);
        Assert.Equal(0, emptyStats.Deaths);
    }
}
