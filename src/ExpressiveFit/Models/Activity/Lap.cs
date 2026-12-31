namespace ExpressiveFit.Models.Activities;

public class Lap
{
    public List<Tick> Ticks { get; init; }
    public TimeCharacteristics TimeCharacteristics { get; init; }
    public CourseCharacteristics CourseCharacteristics { get; init; }
    public HeartRateCharacteristics? HeartRateCharacteristics { get; init; }
    public CadenceCharacteristics? CadenceCharacteristics { get; init; }
    public PowerCharacteristics? PowerCharacteristics { get; init; }
    public PaceCharacteristics? PaceCharacteristics { get; set; }

    public Lap(List<Tick> ticks, SportsType sport, List<Pause>? pauses = null)
    {
        if (ticks.Count == 0)
            throw new ArgumentException("Tick list cannot be empty.", nameof(ticks));

        Ticks = [.. ticks.OrderBy(t => t.Timestamp)];

        TimeCharacteristics = new TimeCharacteristics(ticks, pauses);
        CourseCharacteristics = new CourseCharacteristics(ticks);

        if (ticks.Exists(t => t.HeartRate != null))
            HeartRateCharacteristics = new HeartRateCharacteristics(ticks);

        if (ticks.Exists(t => t.Cadence != null))
            CadenceCharacteristics = new CadenceCharacteristics(ticks, sport);

        if (ticks.Exists(t => t.Power != null))
            PowerCharacteristics = new PowerCharacteristics(ticks, pauses);

        if (ticks.Exists(t => t.EnhancedSpeed != null))
            PaceCharacteristics = new PaceCharacteristics(ticks, pauses);
    }
}
