namespace LifeLab.Core;

public sealed class GenerationAnalyzer
{
    public GenerationStats AnalyzeInitial(Board current)
    {
        ArgumentNullException.ThrowIfNull(current);

        return CreateStats(current, 0, 0, 0);
    }

    public GenerationStats AnalyzeStep(Board previous, Board current, int generation)
    {
        ArgumentNullException.ThrowIfNull(previous);
        ArgumentNullException.ThrowIfNull(current);

        int births = current.Alive.Count(cell => !previous.Alive.Contains(cell));
        int deaths = previous.Alive.Count(cell => !current.Alive.Contains(cell));

        return CreateStats(current, generation, births, deaths);
    }

    private static GenerationStats CreateStats(Board current, int generation, int births, int deaths)
    {
        double density = (double)current.Population / (current.Width * current.Height);
        BoundingBox? bounds = current.Population == 0
            ? null
            : new BoundingBox(
                current.Alive.Min(cell => cell.X),
                current.Alive.Min(cell => cell.Y),
                current.Alive.Max(cell => cell.X),
                current.Alive.Max(cell => cell.Y));

        return new GenerationStats(
            generation,
            current.Population,
            births,
            deaths,
            density,
            bounds);
    }
}
