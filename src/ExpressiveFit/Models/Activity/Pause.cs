namespace ExpressiveFit.Models.Activities;

/// <summary>
/// A period where the timer was stopped.
/// </summary>
public record Pause(DateTimeOffset Start, DateTimeOffset End)
{
    public TimeSpan Duration => End - Start;

    internal static TimeSpan TotalBetween(List<Pause>? pauses, DateTimeOffset start, DateTimeOffset end)
    {
        var total = TimeSpan.Zero;
        foreach (var pause in pauses ?? [])
        {
            var overlapStart = pause.Start > start ? pause.Start : start;
            var overlapEnd = pause.End < end ? pause.End : end;
            if (overlapEnd > overlapStart)
                total += overlapEnd - overlapStart;
        }

        return total;
    }
}
