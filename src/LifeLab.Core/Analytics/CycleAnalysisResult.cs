namespace LifeLab.Core;

public sealed record CycleAnalysisResult(
    CycleOutcome Outcome,
    int? Period,
    int? RepeatGeneration,
    int GenerationsChecked);
