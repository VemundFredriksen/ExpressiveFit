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

    private static Activity CreateActivity(int[] tickSeconds, int[] lapSeconds, SportsType sport = SportsType.Running)
    {
        var type = new ActivityType(sport, SubSportsType.Generic);
        var ticks = tickSeconds.Select(CreateTick).ToList();
        var laps = lapSeconds.Select(s => Start.AddSeconds(s)).ToList();

        return new Activity(type, [], ticks, laps);
    }

    private static Tick CreateTick(int second) => new(
        Start.AddSeconds(second),
        Latitude: null,
        Longitude: null,
        Distance: null,
        EnhancedSpeed: null,
        Altitude: null,
        HeartRate: null,
        Cadence: 90,
        FractionalCadence: null,
        AccumulatedPower: null,
        Power: null,
        VerticalOscillation: null,
        VerticalRatio: null,
        StanceTimePercent: null,
        StanceTime: null,
        StanceTimeBalance: null,
        StepLength: null
    );
}
