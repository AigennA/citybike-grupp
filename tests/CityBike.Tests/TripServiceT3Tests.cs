using CityBike.Core;
using Moq;
using Xunit;

namespace CityBike.Tests;

public class TripServiceT3Tests : TripServiceTestBase
{
    public TripServiceT3Tests()
    {
        Payments.Setup(p => p.Charge(It.IsAny<int>(), It.IsAny<decimal>())).Returns(true);
    }

    [Theory]
    [InlineData(0, 10.0)]
    [InlineData(59, 12.5)]
    [InlineData(60, 12.5)]
    [InlineData(61, 15.0)]
    [InlineData(1080, 55.0)]
    [InlineData(5760, 250.0)]
    [InlineData(5761, 250.0)]
    public void EndTrip_Duration_ChargesExpectedPrice(int seconds, double expectedPrice)
    {
        GivenTrip();
        GivenNow(TimeSpan.FromSeconds(seconds));

        Service.EndTrip(1);

        Payments.Verify(p => p.Charge(42, (decimal)expectedPrice), Times.Once());
    }

    [Theory(Skip = "Bugg 1: sekundbråk räknas inte som påbörjad minut, se docs/fynd.md")]
    [InlineData(500, 12.5)]
    [InlineData(60_001, 15.0)]
    [InlineData(60_500, 15.0)]
    public void EndTrip_PartOfSecondIntoNewMinute_ChargesNextMinute(int milliseconds, double expectedPrice)
    {
        GivenTrip();
        GivenNow(TimeSpan.FromMilliseconds(milliseconds));

        Service.EndTrip(1);

        Payments.Verify(p => p.Charge(42, (decimal)expectedPrice), Times.Once());
    }
}
