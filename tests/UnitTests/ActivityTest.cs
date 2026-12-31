using ExpressiveFit.Models.Activities;
using FluentAssertions;

namespace UnitTests;

public class ActivityTest
{
    private static readonly DateTimeOffset Start = new(2024, 1, 1, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Constructor_LapEndsBeforeFirstTick_LapIsSkipped()
    {
        // Act
        var activity = CreateActivity(tickSeconds: [10, 11, 12], lapSeconds: [5, 12]);

        // Assert
        activity.Laps.Should().ContainSingle()
            .Which.Ticks.Should().Equal(activity.Ticks);
    }

    [Fact]
    public void Constructor_LapWithoutTicksBetweenOtherLaps_LapIsSkipped()
    {
        // Act
        var activity = CreateActivity(tickSeconds: [0, 1, 20, 21], lapSeconds: [5, 10, 21]);

        // Assert
        activity.Laps.Should().HaveCount(2);
        activity.Laps[0].Ticks.Should().Equal(activity.Ticks.Take(2));
        activity.Laps[1].Ticks.Should().Equal(activity.Ticks.Skip(2));
    }

    [Fact]
    public void Constructor_LapEndsAfterLastTick_LapIsSkipped()
    {
        // Act
        var activity = CreateActivity(tickSeconds: [0, 1, 2], lapSeconds: [5, 10]);

        // Assert
        activity.Laps.Should().ContainSingle()
            .Which.Ticks.Should().Equal(activity.Ticks);
    }

    [Theory]
    [InlineData(SportsType.Running, 180)]
    [InlineData(SportsType.Walking, 180)]
    [InlineData(SportsType.Hiking, 180)]
    [InlineData(SportsType.Cycling, 90)]
    [InlineData(SportsType.Rowing, 90)]
    [InlineData(SportsType.Generic, 90)]
    public void Constructor_Cadence_IsOnlyDoubledForSportsOnFoot(SportsType sport, int expected)
    {
        // Act
        var activity = CreateActivity(tickSeconds: [0, 1, 2], lapSeconds: [2], sport);

        // Assert
        foreach (var cadence in new[] { activity.CadenceCharacteristics!, activity.Laps[0].CadenceCharacteristics! })
        {
            cadence.Max.Should().Be(expected);
            cadence.Min.Should().Be(expected);
            cadence.Average.Should().Be(expected);
            cadence.Series.Should().OnlyContain(t => t.Value == expected);
        }
    }

    [Fact]
    public void Constructor_NoPauses_ActiveValuesEqualTotalValues()
    {
        // Act
        var activity = CreateActivity(tickSeconds: [0, 1, 2], lapSeconds: []);

        // Assert
        activity.Pauses.Should().BeEmpty();
        activity.TimeCharacteristics.ActiveDuration.Should().Be(activity.TimeCharacteristics.Duration);
        activity.PaceCharacteristics!.ActiveAverage.Should().Be(activity.PaceCharacteristics.Average);
    }

    [Fact]
    public void Constructor_Pause_IsOnlyExcludedFromActiveValuesAndWork()
    {
        // Act
        var activity = CreateActivity(tickSeconds: [0, 10, 30, 40], lapSeconds: [], pauses: CreatePause(10, 30));

        // Assert
        activity.Ticks.Should().HaveCount(4);
        activity.TimeCharacteristics.Duration.TotalSeconds.Should().Be(40);
        activity.TimeCharacteristics.ActiveDuration.TotalSeconds.Should().Be(20);
        activity.PaceCharacteristics!.Average.MetersPerSecond.Should().Be(3);
        activity.PaceCharacteristics.ActiveAverage.MetersPerSecond.Should().Be(6);
        activity.HeartRateCharacteristics!.TotalBeats.Should().Be(80);
        activity.PowerCharacteristics!.TotalPower.Joules.Should().BeApproximately(200 * 20, 0.001);
    }

    [Fact]
    public void Constructor_PauseAcrossLapBoundary_IsSplitBetweenLaps()
    {
        // Act
        var activity = CreateActivity(tickSeconds: [0, 10, 20, 30, 40], lapSeconds: [20, 40], pauses: CreatePause(15, 30));

        // Assert
        activity.Laps.Select(l => l.TimeCharacteristics.ActiveDuration.TotalSeconds).Should().Equal(15, 10);
    }

    private static Pause CreatePause(int start, int end) => new(Start.AddSeconds(start), Start.AddSeconds(end));

    private static Activity CreateActivity(int[] tickSeconds, int[] lapSeconds, SportsType sport = SportsType.Running, params Pause[] pauses)
    {
        var type = new ActivityType(sport, SubSportsType.Generic);
        var ticks = tickSeconds.Select(CreateTick).ToList();
        var laps = lapSeconds.Select(s => Start.AddSeconds(s)).ToList();

        return new Activity(type, [], ticks, laps, [.. pauses]);
    }

    private static Tick CreateTick(int second) => new(
        Start.AddSeconds(second),
        Latitude: null,
        Longitude: null,
        Distance: second * 3,
        EnhancedSpeed: 3,
        Altitude: null,
        HeartRate: 120,
        Cadence: 90,
        FractionalCadence: null,
        AccumulatedPower: null,
        Power: 200,
        VerticalOscillation: null,
        VerticalRatio: null,
        StanceTimePercent: null,
        StanceTime: null,
        StanceTimeBalance: null,
        StepLength: null
    );
}
