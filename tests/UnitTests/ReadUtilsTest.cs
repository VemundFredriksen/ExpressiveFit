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

    private static Activity WriteAndRead(params Mesg[] messages)
    {
        var filePath = Path.GetTempFileName();
        try
        {
            using (var stream = new FileStream(filePath, FileMode.Create, FileAccess.ReadWrite))
            {
                var encoder = new Encode(ProtocolVersion.V20);
                encoder.Open(stream);

                foreach (var message in messages)
                    encoder.Write(message);

                var record = new RecordMesg();
                record.SetTimestamp(new Dynastream.Fit.DateTime(1_000_000_000));
                encoder.Write(record);
                encoder.Close();
            }

            return ReadUtils.ReadFile(filePath);
        }
        finally
        {
            System.IO.File.Delete(filePath);
        }
    }
}
