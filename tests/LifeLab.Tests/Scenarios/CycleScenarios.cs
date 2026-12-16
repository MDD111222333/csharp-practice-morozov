using LifeLab.Core;

namespace LifeLab.Tests.Scenarios;

public class CycleScenarios
{
    private static readonly Rule LifeRule = Rule.Parse("B3/S23");
    private readonly CycleAnalyzer _analyzer = new();

    [Fact]
    [Trait("Story", "US-05")]
    [Trait("TestStory", "TS-13")]
    public void TS13_Blinker_DetectedAsCycleWithPeriod2()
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
    [Trait("Story", "US-05")]
    [Trait("TestStory", "TS-14")]
    public void TS14_BlockIsStable_SingleCellBecomesExtinct()
    {
        Board block = Board.FromCells(5, 5, Topology.Bounded, new[]
        {
            new Cell(1, 1), new Cell(2, 1),
            new Cell(1, 2), new Cell(2, 2)
        });

        CycleAnalysisResult stable = _analyzer.Analyze(block, LifeRule, 10);

        Assert.Equal(CycleOutcome.Stable, stable.Outcome);
        Assert.Equal(1, stable.Period);
        Assert.Equal(1, stable.RepeatGeneration);
        Assert.Equal(1, stable.GenerationsChecked);

        Board single = Board.FromCells(5, 5, Topology.Bounded, new[] { new Cell(2, 2) });

        CycleAnalysisResult extinct = _analyzer.Analyze(single, LifeRule, 10);

        Assert.Equal(CycleOutcome.Extinct, extinct.Outcome);
        Assert.Null(extinct.Period);
        Assert.Equal(1, extinct.GenerationsChecked);
    }

    [Fact]
    [Trait("Story", "US-05")]
    [Trait("TestStory", "TS-15")]
    public void TS15_GliderWithin10Generations_ReturnsUndetermined()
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
}
