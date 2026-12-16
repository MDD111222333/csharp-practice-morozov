namespace LifeLab.Core;

public sealed class Simulation
{
    private readonly List<Board> _history;
    private readonly GenerationAnalyzer _analyzer = new();

    public Simulation(Board initial, Rule rule)
    {
        ArgumentNullException.ThrowIfNull(initial);
        ArgumentNullException.ThrowIfNull(rule);

        Rule = rule;
        _history = new List<Board> { initial };
    }

    public Rule Rule { get; }

    public int Generation => _history.Count - 1;

    public Board Current => _history[^1];

    public IReadOnlyList<Board> History => _history;

    public Board Step()
    {
        Board next = Current.Next(Rule);
        _history.Add(next);
        return next;
    }

    public void Rollback(int steps)
    {
        if (steps <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(steps),
                steps,
                "Число шагов отката должно быть положительным.");
        }

        if (steps > Generation)
        {
            throw new CannotRollbackException(
                $"Нельзя откатиться на {steps} шагов: доступно {Generation}.");
        }

        _history.RemoveRange(_history.Count - steps, steps);
    }

    public GenerationStats GetStats()
    {
        return Generation == 0
            ? _analyzer.AnalyzeInitial(Current)
            : _analyzer.AnalyzeStep(_history[^2], Current, Generation);
    }
}
