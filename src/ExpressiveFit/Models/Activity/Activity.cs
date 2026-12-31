using ExpressiveFit.Models.Devices;

namespace ExpressiveFit.Models.Activities;

public class Activity
{
    public ActivityType Type { get; init; }
    public List<Device> Devices { get; init; }
    public List<Tick> Ticks { get; init; }
    public List<Lap> Laps { get; set; }
    public List<Pause> Pauses { get; init; }
    public TimeCharacteristics TimeCharacteristics { get; init; }
    public CourseCharacteristics CourseCharacteristics { get; init; }
    public HeartRateCharacteristics? HeartRateCharacteristics { get; init; }
    public CadenceCharacteristics? CadenceCharacteristics { get; init; }
    public PowerCharacteristics? PowerCharacteristics { get; init; }
    public PaceCharacteristics? PaceCharacteristics { get; set; }


    public Activity(ActivityType type, List<Device> devices, List<Tick> ticks, List<DateTimeOffset> laps, List<Pause>? pauses = null)
    {
        Type = type;
        if (ticks.Count == 0)
            throw new ArgumentException("Tick list cannot be empty.", nameof(ticks));

        Devices = devices;
        Pauses = pauses ?? [];
        Ticks = [.. ticks.OrderBy(t => t.Timestamp)];

        TimeCharacteristics = new TimeCharacteristics(ticks, pauses);
        CourseCharacteristics = new CourseCharacteristics(ticks);

        if (ticks.Exists(t => t.HeartRate != null))
            HeartRateCharacteristics = new HeartRateCharacteristics(ticks);

        if (ticks.Exists(t => t.Cadence != null))
            CadenceCharacteristics = new CadenceCharacteristics(ticks, type.Type);

        if (ticks.Exists(t => t.Power != null))
            PowerCharacteristics = new PowerCharacteristics(ticks, pauses);

        if(ticks.Exists(t => t.EnhancedSpeed != null))
            PaceCharacteristics = new PaceCharacteristics(ticks, pauses);

        Laps = [];
        var remainingTicks = Ticks;
        foreach (var lap in laps.OrderBy(l => l))
        {
            var lapTicks = remainingTicks.Where(t => t.Timestamp <= lap).ToList();
            if (lapTicks.Count == 0)
                continue;

            Laps.Add(new Lap(lapTicks, type.Type, pauses));
            remainingTicks = remainingTicks.Where(t => t.Timestamp >= lap).ToList();
        }
    }
}