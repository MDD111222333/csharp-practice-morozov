using LifeLab.Core;

namespace LifeLab.Tests.Scenarios;

public class HistoryScenarios
{
    private static readonly Rule LifeRule = Rule.Parse("B3/S23");

    private static Board CreateGlider()
    {
        return Board.FromCells(10, 10, Topology.Bounded, new[]
        {
            new Cell(3, 2), new Cell(4, 3),
            new Cell(2, 4), new Cell(3, 4), new Cell(4, 4)
        });
    }

    [Fact]
    [Trait("Story", "US-06")]
    [Trait("TestStory", "TS-16")]
    public void TS16_RollbackByTwoFromGeneration5_RestoresGeneration3()
    {
        Board initial = CreateGlider();
        var simulation = new Simulation(initial, LifeRule);
        for (int step = 0; step < 5; step++)
        {
            simulation.Step();
        }

        Board expected = simulation.History[3];
        simulation.Rollback(2);

        Assert.Equal(3, simulation.Generation);
        Assert.Equal(expected, simulation.Current);
        Assert.Equal(4, simulation.History.Count);
        Assert.Equal(initial, simulation.History[0]);
        Assert.Equal(expected, simulation.History[3]);
    }

    [Fact]
    [Trait("Story", "US-06")]
    [Trait("TestStory", "TS-17")]
    public void TS17_RollbackAtGeneration0_ThrowsCannotRollbackException()
    {
        Board initial = Board.FromCells(5, 5, Topology.Bounded, new[]
        {
            new Cell(1, 2), new Cell(2, 2), new Cell(3, 2)
        });
        var simulation = new Simulation(initial, LifeRule);

        Assert.Throws<CannotRollbackException>(() => simulation.Rollback(1));

        Assert.Equal(0, simulation.Generation);
        Assert.Equal(initial, simulation.Current);
    }

    [Fact]
    [Trait("Story", "US-06")]
    [Trait("TestStory", "TS-18")]
    public void TS18_RollbackToStartAndNewStep_TrimsFuture()
    {
        Board initial = CreateGlider();
        var simulation = new Simulation(initial, LifeRule);
        for (int step = 0; step < 4; step++)
        {
            simulation.Step();
        }

        simulation.Rollback(4);
        Assert.Equal(0, simulation.Generation);
        Assert.Equal(initial, simulation.Current);

        Assert.Throws<CannotRollbackException>(() => simulation.Rollback(1));
        Assert.Equal(0, simulation.Generation);
        Assert.Equal(initial, simulation.Current);

        simulation.Step();
        Assert.Equal(1, simulation.Generation);
        Assert.Equal(2, simulation.History.Count);
        Assert.Equal(initial, simulation.History[0]);
        Assert.Equal(initial.Next(LifeRule), simulation.Current);
    }
}
