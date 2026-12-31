namespace ExpressiveFit.Models.Activities;

/// <summary>
/// Steps per minute for sports on foot, otherwise revolutions or strokes per minute.
/// </summary>
public record CadenceCharacteristics
{
    public List<TickTuple<int>> Series { get; init; }
    public int Max { get; init; }
    public int Min { get; init; }
    public double Average { get; init; }

    public CadenceCharacteristics(List<Tick> ticks, SportsType sport)
    {
        if (!ticks.Exists(t => t.Cadence != null))
            throw new ArgumentException("The list of ticks is missing cadence data!", nameof(ticks));

        // .FIT-files count one leg only, so sports on foot are doubled to get steps per minute
        var factor = IsOnFoot(sport) ? 2 : 1;

        Series = ticks.Where(t => t.Cadence is not null).Select(t => new TickTuple<int>(t.Timestamp, t.Cadence!.Value * factor)).ToList();
        Max = factor * ticks.Max(t => t.Cadence)!.Value;
        Min = factor * ticks.Min(t => t.Cadence)!.Value;
        Average = factor * ticks.Average(t => t.Cadence)!.Value;
    }

    private static bool IsOnFoot(SportsType sport) => sport
        is SportsType.Running
        or SportsType.Walking
        or SportsType.Hiking
        or SportsType.Mountaineering
        or SportsType.Snowshoeing;
}
