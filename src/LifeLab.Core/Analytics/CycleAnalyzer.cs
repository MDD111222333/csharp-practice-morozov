namespace LifeLab.Core;

public sealed class CycleAnalyzer
{
    public CycleAnalysisResult Analyze(Board initial, Rule rule, int maxGenerations)
    {
        ArgumentNullException.ThrowIfNull(initial);
        ArgumentNullException.ThrowIfNull(rule);

        if (maxGenerations <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(maxGenerations),
                maxGenerations,
                "Лимит поколений должен быть положительным.");
        }

        if (initial.Population == 0)
        {
            return new CycleAnalysisResult(CycleOutcome.Extinct, null, null, 0);
        }

        var seenAt = new Dictionary<Board, int> { [initial] = 0 };
        Board current = initial;

        for (int generation = 1; generation <= maxGenerations; generation++)
        {
            current = current.Next(rule);

            if (current.Population == 0)
            {
                return new CycleAnalysisResult(CycleOutcome.Extinct, null, null, generation);
            }

            if (seenAt.TryGetValue(current, out int firstGeneration))
            {
                int period = generation - firstGeneration;
                CycleOutcome outcome = period == 1 ? CycleOutcome.Stable : CycleOutcome.Cycle;
                return new CycleAnalysisResult(outcome, period, generation, generation);
            }

            seenAt[current] = generation;
        }

        return new CycleAnalysisResult(CycleOutcome.Undetermined, null, null, maxGenerations);
    }
}
