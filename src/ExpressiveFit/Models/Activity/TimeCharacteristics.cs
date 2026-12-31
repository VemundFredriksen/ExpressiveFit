namespace ExpressiveFit.Models.Activities;

public record TimeCharacteristics
{
    public List<DateTimeOffset> Series { get; init; }
    public DateTimeOffset Start { get; init; }
    public DateTimeOffset End { get; init; }
    public TimeSpan Duration { get; init; }
    /// <summary>The duration without pauses.</summary>
    public TimeSpan ActiveDuration { get; init; }

    public TimeCharacteristics(List<Tick> ticks, List<Pause>? pauses = null)
    {
        Series = ticks.Select(t => t.Timestamp).ToList();
        Start = ticks.OrderBy(t => t.Timestamp).First().Timestamp;
        End = ticks.OrderBy(t => t.Timestamp).Last().Timestamp;
        Duration = End - Start;
        ActiveDuration = Duration - Pause.TotalBetween(pauses, Start, End);
    }
}
