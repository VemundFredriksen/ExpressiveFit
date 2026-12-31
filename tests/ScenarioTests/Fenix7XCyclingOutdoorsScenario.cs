using ExpressiveFit.Models.Activities;
using ExpressiveFit.Models.Devices;
using ExpressiveFit.Utils;
using FluentAssertions;
using FluentAssertions.Execution;

namespace ScenarioTests;

public class Fenix7XCyclingOutdoorsScenario
{
    private const string FilePath = "./Samples/fenix7x_cycling_outdoor.fit";

    [Fact]
    public void ReadFile_Fenix7XOutdoorsCycling_ValidateType()
    {
        // Act
        var activity = ReadUtils.ReadFile(FilePath);

        // Assert
        activity.Type.Should().Be(new ActivityType(SportsType.Cycling, SubSportsType.Generic));
    }

    [Fact]
    public void ReadFile_Fenix7XOutdoorsCycling_ValidateDevices()
    {
        // Act
        var activity = ReadUtils.ReadFile(FilePath);

        // Assert
        using (new AssertionScope())
        {
            activity.Devices.Should().Contain(new Watch(ModelType.Fenix7x));
            activity.Devices.Should().Contain(new HeartRateSensor(ModelType.HrmProPlus));
        }
    }

    [Fact]
    public void ReadFile_Fenix7XOutdoorsCycling_ValidateTimeCharacteristics()
    {
        // Act
        var activity = ReadUtils.ReadFile(FilePath);

        // Assert
        var timeCharacteristics = activity.TimeCharacteristics;
        using (new AssertionScope())
        {
            timeCharacteristics.Start.Should().BeCloseTo(new DateTimeOffset(2026, 7, 15, 17, 8, 45, TimeSpan.Zero), TimeSpan.FromSeconds(1));
            timeCharacteristics.End.Should().BeCloseTo(new DateTimeOffset(2026, 7, 15, 19, 29, 39, TimeSpan.Zero), TimeSpan.FromSeconds(1));

            // Elapsed time, including two pauses of about six minutes each
            timeCharacteristics.Duration.Should().BeCloseTo(new TimeSpan(2, 20, 54), TimeSpan.FromSeconds(1));
        }
    }

    [Fact]
    public void ReadFile_Fenix7XOutdoorsCycling_ValidatePaceCharacteristics()
    {
        // Act
        var activity = ReadUtils.ReadFile(FilePath);

        // Assert
        var paceCharacteristics = activity.PaceCharacteristics;
        using (new AssertionScope())
        {
            paceCharacteristics!.Slowest.KilometersPerHour.Should().Be(0);
            paceCharacteristics.Fastest.KilometersPerHour.Should().BeApproximately(57.91, 0.01);
            paceCharacteristics.Average.KilometersPerHour.Should().BeApproximately(26.44, 0.01);

            // The watch reports 28.92 km/h when the pauses are excluded
            paceCharacteristics.MovingAverage.KilometersPerHour.Should().BeApproximately(28.92, 0.2);
        }
    }

    [Fact]
    public void ReadFile_Fenix7XOutdoorsCycling_ValidateHeartRateCharacteristics()
    {
        // Act
        var activity = ReadUtils.ReadFile(FilePath);

        // Assert
        var heartRateCharacteristics = activity.HeartRateCharacteristics;
        using (new AssertionScope())
        {
            heartRateCharacteristics!.Min.Should().Be(102);
            heartRateCharacteristics.Max.Should().Be(167);
            heartRateCharacteristics.Average.Should().BeApproximately(148, 1);
            heartRateCharacteristics.SeriesIsComplete.Should().BeTrue();
        }
    }

    [Fact]
    public void ReadFile_Fenix7XOutdoorsCycling_ValidateCourseCharacteristics()
    {
        // Act
        var activity = ReadUtils.ReadFile(FilePath);

        // Assert
        var courseCharacteristics = activity.CourseCharacteristics;
        using (new AssertionScope())
        {
            courseCharacteristics.TotalDistance.Kilometers.Should().BeApproximately(62.09, 0.01);
            courseCharacteristics.MinAltitude.Should().BeApproximately(5.2f, 0.1f);
            courseCharacteristics.MaxAltitude.Should().BeApproximately(68.8f, 0.1f);
            courseCharacteristics.TotalClimb.Should().BeApproximately(451, 10);
            courseCharacteristics.TotalFall.Should().BeApproximately(449, 10);
            courseCharacteristics.NetAltitudeChange.Should().BeApproximately(1.2f, 0.1f);
            courseCharacteristics.CoordinateSeries.Should().HaveCount(activity.Ticks.Count);
        }
    }

    [Fact]
    public void ReadFile_Fenix7XOutdoorsCycling_ValidatePauses()
    {
        // Timer time per lap as reported by the watch
        double[] expectedSeconds = [731, 607, 590, 592, 599, 646, 648, 515, 766, 529, 523, 718, 266];

        // Act
        var activity = ReadUtils.ReadFile(FilePath);

        // Assert
        using (new AssertionScope())
        {
            activity.Pauses.Select(p => p.Duration.TotalSeconds).Should().Equal(355, 370);

            // The watch reports a timer time of 7729 seconds and an average of 28.92 km/h
            activity.TimeCharacteristics.ActiveDuration.TotalSeconds.Should().BeApproximately(7729, 1);
            activity.PaceCharacteristics!.ActiveAverage.KilometersPerHour.Should().BeApproximately(28.92, 0.02);

            activity.Laps.Should().HaveCount(expectedSeconds.Length);
            foreach (var (lap, expected) in activity.Laps.Zip(expectedSeconds))
                lap.TimeCharacteristics.ActiveDuration.TotalSeconds.Should().BeApproximately(expected, 2);
        }
    }

    [Fact]
    public void ReadFile_Fenix7XOutdoorsCycling_ValidateLaps()
    {
        // Elapsed time per lap as reported by the watch, including pauses in lap 7 and 9
        double[] expectedSeconds = [731, 607, 590, 592, 599, 646, 1003, 515, 1136, 529, 523, 718, 266];

        // Act
        var activity = ReadUtils.ReadFile(FilePath);

        // Assert
        activity.Laps.Should().HaveCount(13);
        using (new AssertionScope())
        {
            for (var i = 0; i < activity.Laps.Count; i++)
            {
                // The watch starts a new lap every 5 km
                var expectedMeters = i < 12 ? 5000 : 2095;
                var lap = activity.Laps[i];
                lap.CourseCharacteristics.TotalDistance.Meters.Should().BeApproximately(expectedMeters, 20, "of lap {0}", i + 1);
                lap.TimeCharacteristics.Duration.TotalSeconds.Should().BeApproximately(expectedSeconds[i], 2, "of lap {0}", i + 1);
            }
        }
    }

    [Fact]
    public void ReadFile_Fenix7XOutdoorsCyclingWithoutBikeSensors_CadenceAndPowerAreNull()
    {
        // Act
        var activity = ReadUtils.ReadFile(FilePath);

        // Assert
        using (new AssertionScope())
        {
            activity.CadenceCharacteristics.Should().BeNull();
            activity.PowerCharacteristics.Should().BeNull();
        }
    }
}
