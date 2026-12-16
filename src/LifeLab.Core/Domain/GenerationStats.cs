namespace LifeLab.Core;

public sealed record GenerationStats(
    int Generation,
    int Population,
    int Births,
    int Deaths,
    double Density,
    BoundingBox? Bounds);
