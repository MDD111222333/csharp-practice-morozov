using LifeLab.Core;

namespace LifeLab.Tests;

public class SimulationTests
{
    private static readonly Rule LifeRule = Rule.Parse("B3/S23");

    private static Board CreateBlinker()
    {
        return Board.FromCells(10, 10, Topology.Bounded, new[]
        {
            new Cell(4, 5), new Cell(5, 5), new Cell(6, 5)
        });
    }

    [Fact]
    public void Constructor_StartsAtGenerationZeroWithInitialBoard()
    {
        Board initial = CreateBlinker();

        var simulation = new Simulation(initial, LifeRule);

        Assert.Same(LifeRule, simulation.Rule);
        Assert.Equal(0, simulation.Generation);
        Assert.Equal(initial, simulation.Current);
        Assert.Single(simulation.History);
        Assert.Equal(initial, simulation.History[0]);
    }

    [Fact]
    public void Constructor_NullArguments_ThrowArgumentNullException()
    {
        Board initial = CreateBlinker();

        Assert.Throws<ArgumentNullException>(() => new Simulation(null!, LifeRule));
        Assert.Throws<ArgumentNullException>(() => new Simulation(initial, null!));
    }

    [Fact]
    public void Step_AdvancesGenerationAndAppendsHistory()
    {
        Board initial = CreateBlinker();
        var simulation = new Simulation(initial, LifeRule);

        Board first = simulation.Step();
        Board second = simulation.Step();

        Assert.Equal(2, simulation.Generation);
        Assert.Equal(3, simulation.History.Count);
        Assert.Equal(initial, simulation.History[0]);
        Assert.Equal(first, simulation.History[1]);
        Assert.Equal(second, simulation.History[2]);
        Assert.Equal(initial.Next(LifeRule), first);
        Assert.Equal(first.Next(LifeRule), second);
        Assert.Equal(second, simulation.Current);
    }

    [Fact]
    public void GetStats_AtGenerationZero_ReturnsInitialStats()
    {
        Board initial = CreateBlinker();
        var simulation = new Simulation(initial, LifeRule);

        GenerationStats stats = simulation.GetStats();

        Assert.Equal(0, stats.Generation);
        Assert.Equal(3, stats.Population);
        Assert.Equal(0, stats.Births);
        Assert.Equal(0, stats.Deaths);
        Assert.Equal(0.03, stats.Density, 10);
        Assert.Equal(new BoundingBox(4, 5, 6, 5), stats.Bounds);
    }

    [Fact]
    public void GetStats_AfterStepAndRollback_ReturnsStatsOfCurrentGeneration()
    {
        Board initial = CreateBlinker();
        var simulation = new Simulation(initial, LifeRule);
        simulation.Step();

        GenerationStats first = simulation.GetStats();
        Assert.Equal(1, first.Generation);
        Assert.Equal(3, first.Population);
        Assert.Equal(2, first.Births);
        Assert.Equal(2, first.Deaths);
        Assert.Equal(new BoundingBox(5, 4, 5, 6), first.Bounds);

        simulation.Step();
        simulation.Rollback(1);

        GenerationStats restored = simulation.GetStats();
        Assert.Equal(1, restored.Generation);
        Assert.Equal(first.Population, restored.Population);
        Assert.Equal(first.Births, restored.Births);
        Assert.Equal(first.Deaths, restored.Deaths);
        Assert.Equal(first.Bounds, restored.Bounds);
    }

    [Fact]
    public void Rollback_BySteps_RestoresEarlierBoardAndTrimsHistory()
    {
        var simulation = new Simulation(CreateBlinker(), LifeRule);
        for (int step = 0; step < 5; step++)
        {
            simulation.Step();
        }

        Board expected = simulation.History[3];
        simulation.Rollback(2);

        Assert.Equal(3, simulation.Generation);
        Assert.Equal(expected, simulation.Current);
        Assert.Equal(4, simulation.History.Count);
        Assert.Equal(expected, simulation.History[3]);
    }

    [Fact]
    public void Rollback_ToGenerationZero_RestoresInitialBoard()
    {
        Board initial = CreateBlinker();
        var simulation = new Simulation(initial, LifeRule);
        for (int step = 0; step < 4; step++)
        {
            simulation.Step();
        }

        simulation.Rollback(4);

        Assert.Equal(0, simulation.Generation);
        Assert.Equal(initial, simulation.Current);
        Assert.Single(simulation.History);
    }

    [Fact]
    public void Rollback_BeyondStart_ThrowsCannotRollbackExceptionAndKeepsState()
    {
        var simulation = new Simulation(CreateBlinker(), LifeRule);
        simulation.Step();
        simulation.Step();
        Board before = simulation.Current;

        var exception = Assert.Throws<CannotRollbackException>(() => simulation.Rollback(3));

        Assert.Contains("3", exception.Message);
        Assert.Contains("2", exception.Message);
        Assert.Equal(2, simulation.Generation);
        Assert.Equal(before, simulation.Current);
        Assert.Equal(3, simulation.History.Count);
    }

    [Fact]
    public void Rollback_AtGenerationZero_ThrowsCannotRollbackException()
    {
        var simulation = new Simulation(CreateBlinker(), LifeRule);

        Assert.Throws<CannotRollbackException>(() => simulation.Rollback(1));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-2)]
    public void Rollback_NonPositiveSteps_ThrowsArgumentOutOfRangeException(int steps)
    {
        var simulation = new Simulation(CreateBlinker(), LifeRule);
        simulation.Step();

        Assert.Throws<ArgumentOutOfRangeException>(() => simulation.Rollback(steps));
        Assert.Equal(1, simulation.Generation);
    }
}
