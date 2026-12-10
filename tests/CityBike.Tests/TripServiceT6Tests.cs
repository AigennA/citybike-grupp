using CityBike.Core;
using Moq;
using Xunit;

namespace CityBike.Tests;

public class TripServiceT6Tests : TripServiceTestBase
{
    [Theory]
    [InlineData(-1)]
    [InlineData(-600)]
    public void EndTrip_EndTimeBeforeStart_ReturnsInvalidTripAndDoesNotCharge(int secondsAfterStart)
    {
        GivenTrip();
        GivenNow(TimeSpan.FromSeconds(secondsAfterStart));

        EndTripResult result = Service.EndTrip(1);

        Assert.Equal(EndTripResult.InvalidTrip, result);
        Payments.Verify(p => p.Charge(It.IsAny<int>(), It.IsAny<decimal>()), Times.Never());
    }
}
