using ExpressiveFit.Models.Activities;
using FluentAssertions;

namespace UnitTests;

public class CourseCharacteristicsTest
{
    [Fact]
    public void Constructor_AltitudeNoiseOnFlatCourse_IsNotCounted()
    {
        // Act
        var course = CreateCourse(10, 10.4f, 9.8f, 10.6f, 10, 10.8f, 10.2f);

        // Assert
        course.TotalClimb.Should().Be(0);
        course.TotalFall.Should().Be(0);
        course.NetAltitudeChange.Should().BeApproximately(0.2f, 0.001f);
    }

    [Fact]
    public void Constructor_GradualClimbAndFall_IsCounted()
    {
        // Arrange
        var climb = Enumerable.Range(0, 101).Select(i => i * 0.2f);
        var fall = Enumerable.Range(0, 51).Select(i => 20 - i * 0.2f);

        // Act
        var course = CreateCourse([.. climb, .. fall]);

        // Assert
        // The noise filter can miss up to 1.5 m at each end of a climb or fall
        course.TotalClimb.Should().BeApproximately(20, 3);
        course.TotalFall.Should().BeApproximately(10, 3);
        course.NetAltitudeChange.Should().BeApproximately(10, 0.001f);
    }

    private static CourseCharacteristics CreateCourse(params float[] altitudes)
    {
        var start = new DateTimeOffset(2024, 1, 1, 12, 0, 0, TimeSpan.Zero);
        var ticks = altitudes.Select((altitude, second) => new Tick(
            start.AddSeconds(second),
            Latitude: null,
            Longitude: null,
            Distance: null,
            EnhancedSpeed: null,
            Altitude: altitude,
            HeartRate: null,
            Cadence: null,
            FractionalCadence: null,
            AccumulatedPower: null,
            Power: null,
            VerticalOscillation: null,
            VerticalRatio: null,
            StanceTimePercent: null,
            StanceTime: null,
            StanceTimeBalance: null,
            StepLength: null
        )).ToList();

        return new CourseCharacteristics(ticks);
    }
}
