using Dynastream.Fit;
using ExpressiveFit.Models.Activities;
using ExpressiveFit.Models.Devices;
using ExpressiveFit.Utils;
using FluentAssertions;
using Activity = ExpressiveFit.Models.Activities.Activity;
using ActivityType = ExpressiveFit.Models.Activities.ActivityType;

namespace UnitTests;

public class ReadUtilsTest
{
    private const uint FirstTick = 1_000_000_000;

    [Fact]
    public void ReadFile_SportWithoutSubSport_SubTypeIsGeneric()
    {
        // Arrange
        var sport = new SportMesg();
        sport.SetSport(Sport.Cycling);

        // Act
        var activity = WriteAndRead(sport);

        // Assert
        activity.Type.Should().Be(new ActivityType(SportsType.Cycling, SubSportsType.Generic));
    }

    [Fact]
    public void ReadFile_NoSportMessage_TypeIsGeneric()
    {
        // Act
        var activity = WriteAndRead();

        // Assert
        activity.Type.Should().Be(new ActivityType(SportsType.Generic, SubSportsType.Generic));
    }

    [Fact]
    public void ReadFile_SportOnlyInSession_TypeIsReadFromSession()
    {
        // Arrange
        var session = new SessionMesg();
        session.SetSport(Sport.Running);
        session.SetSubSport(SubSport.Trail);

        // Act
        var activity = WriteAndRead(session);

        // Assert
        activity.Type.Should().Be(new ActivityType(SportsType.Running, SubSportsType.Trail));
    }

    [Fact]
    public void ReadFile_SportAndSession_SportMessageTakesPrecedence()
    {
        // Arrange
        var session = new SessionMesg();
        session.SetSport(Sport.Running);
        var sport = new SportMesg();
        sport.SetSport(Sport.Cycling);

        // Act
        var activity = WriteAndRead(session, sport);

        // Assert
        activity.Type.Type.Should().Be(SportsType.Cycling);
    }

    [Fact]
    public void ReadFile_DeviceWithoutProduct_DeviceIsIncluded()
    {
        // Arrange
        var thirdPartyDevice = new DeviceInfoMesg();
        thirdPartyDevice.SetManufacturer((ushort)ManufacturerType.WahooFitness);
        var garminDevice = new DeviceInfoMesg();
        garminDevice.SetManufacturer((ushort)ManufacturerType.Garmin);

        // Act
        var activity = WriteAndRead(thirdPartyDevice, garminDevice);

        // Assert
        activity.Devices.Should().BeEquivalentTo(new Device[]
        {
            new(ManufacturerType.WahooFitness),
            new GarminDevice(ModelType.Unknown)
        });
    }

    [Fact]
    public async Task ReadFiles_MultipleFiles_ReturnsAllActivitiesInInputOrder()
    {
        // Arrange
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            var tickCounts = Enumerable.Range(1, 50).Reverse().Select(i => i * 100).ToList();
            var filePaths = new List<string>();
            foreach (var tickCount in tickCounts)
            {
                var filePath = Path.Combine(directory.FullName, $"{tickCount}.fit");
                WriteFile(filePath, tickCount);
                filePaths.Add(filePath);
            }

            // Act
            var activities = await ReadUtils.ReadFiles(filePaths);

            // Assert
            activities.Select(a => a.Ticks.Count).Should().Equal(tickCounts);
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }

    [Fact]
    public async Task ReadFile_ReadOnlyFile_IsRead()
    {
        // Arrange
        var filePath = Path.GetTempFileName();
        try
        {
            WriteFile(filePath, 1);
            System.IO.File.SetAttributes(filePath, FileAttributes.ReadOnly);

            // Act
            var activity = ReadUtils.ReadFile(filePath);
            var activities = await ReadUtils.ReadFiles([filePath]);

            // Assert
            activity.Ticks.Should().ContainSingle();
            activities.Should().ContainSingle();
        }
        finally
        {
            System.IO.File.SetAttributes(filePath, FileAttributes.Normal);
            System.IO.File.Delete(filePath);
        }
    }

    [Fact]
    public void ReadFile_LapTimestampIsActivityStart_LapEndIsReadFromElapsedTime()
    {
        // Arrange
        var firstLap = CreateLap(timestamp: 0, start: 0, elapsedSeconds: 4.2f);
        var secondLap = CreateLap(timestamp: 0, start: 4, elapsedSeconds: 5.9f);

        // Act
        var activity = WriteAndRead(tickCount: 11, firstLap, secondLap);

        // Assert
        activity.Laps.Select(l => l.TimeCharacteristics.Duration.TotalSeconds).Should().Equal(4, 6);
    }

    [Fact]
    public void ReadFile_LapTimestampIsLapEnd_LapEndIsReadFromTimestamp()
    {
        // Arrange
        var firstLap = CreateLap(timestamp: 4, start: 0, elapsedSeconds: 3);
        var secondLap = CreateLap(timestamp: 10, start: 4, elapsedSeconds: 5);

        // Act
        var activity = WriteAndRead(tickCount: 11, firstLap, secondLap);

        // Assert
        activity.Laps.Select(l => l.TimeCharacteristics.Duration.TotalSeconds).Should().Equal(4, 6);
    }

    [Fact]
    public void ReadFile_TimerStoppedAndStarted_IsReadAsPause()
    {
        // Act
        var activity = WriteAndRead(
            tickCount: 11,
            CreateTimerEvent(0, EventType.Start),
            CreateTimerEvent(3, EventType.StopAll),
            CreateTimerEvent(7, EventType.Start),
            CreateTimerEvent(10, EventType.StopAll));

        // Assert
        var pause = activity.Pauses.Should().ContainSingle().Subject;
        pause.Start.Should().Be(activity.Ticks[3].Timestamp);
        pause.End.Should().Be(activity.Ticks[7].Timestamp);
        activity.Ticks.Should().HaveCount(11);
    }

    [Fact]
    public void ReadFile_TimerStoppedWithoutNewStart_IsNotAPause()
    {
        // Act
        var activity = WriteAndRead(
            tickCount: 11,
            CreateTimerEvent(0, EventType.Start),
            CreateTimerEvent(8, EventType.StopAll));

        // Assert
        activity.Pauses.Should().BeEmpty();
    }

    private static EventMesg CreateTimerEvent(uint second, EventType type)
    {
        var timerEvent = new EventMesg();
        timerEvent.SetTimestamp(new Dynastream.Fit.DateTime(FirstTick + second));
        timerEvent.SetEvent(Event.Timer);
        timerEvent.SetEventType(type);
        return timerEvent;
    }

    private static LapMesg CreateLap(uint timestamp, uint start, float elapsedSeconds)
    {
        var lap = new LapMesg();
        lap.SetTimestamp(new Dynastream.Fit.DateTime(FirstTick + timestamp));
        lap.SetStartTime(new Dynastream.Fit.DateTime(FirstTick + start));
        lap.SetTotalElapsedTime(elapsedSeconds);
        return lap;
    }

    private static Activity WriteAndRead(params Mesg[] messages) => WriteAndRead(tickCount: 1, messages);

    private static Activity WriteAndRead(int tickCount, params Mesg[] messages)
    {
        var filePath = Path.GetTempFileName();
        try
        {
            WriteFile(filePath, tickCount, messages);
            return ReadUtils.ReadFile(filePath);
        }
        finally
        {
            System.IO.File.Delete(filePath);
        }
    }

    private static void WriteFile(string filePath, int tickCount, params Mesg[] messages)
    {
        using var stream = new FileStream(filePath, FileMode.Create, FileAccess.ReadWrite);
        var encoder = new Encode(ProtocolVersion.V20);
        encoder.Open(stream);

        foreach (var message in messages)
            encoder.Write(message);

        for (var i = 0; i < tickCount; i++)
        {
            var record = new RecordMesg();
            record.SetTimestamp(new Dynastream.Fit.DateTime((uint)(FirstTick + i)));
            encoder.Write(record);
        }

        encoder.Close();
    }
}
