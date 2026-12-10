using CityBike.Core;
using Moq;
using Xunit;

namespace CityBike.Tests;

public class TripServiceT1T2Tests : TripServiceTestBase
{
    [Fact]
    public void EndTrip_UnknownTrip_ReturnsTripNotFoundAndDoesNotCharge()
    {
        Trips.Setup(r => r.GetById(99)).Returns((Trip?)null);

        EndTripResult result = Service.EndTrip(99);

        Assert.Equal(EndTripResult.TripNotFound, result);
        Payments.Verify(p => p.Charge(It.IsAny<int>(), It.IsAny<decimal>()), Times.Never());
    }

    [Fact]
    public void EndTrip_UnknownTrip_DoesNotSave()
    {
        Trips.Setup(r => r.GetById(99)).Returns((Trip?)null);

        Service.EndTrip(99);

        Trips.Verify(r => r.Save(It.IsAny<Trip>()), Times.Never());
    }

    [Fact]
    public void EndTrip_AlreadyEndedTrip_ReturnsAlreadyEndedAndDoesNotCharge()
    {
        Trip trip = GivenTrip();
        trip.EndedAtUtc = Start.AddMinutes(10);
        trip.Price = 35m;
        GivenNow(TimeSpan.FromMinutes(20));

        EndTripResult result = Service.EndTrip(1);

        Assert.Equal(EndTripResult.AlreadyEnded, result);
        Payments.Verify(p => p.Charge(It.IsAny<int>(), It.IsAny<decimal>()), Times.Never());
    }

    [Fact]
    public void EndTrip_AlreadyEndedTrip_DoesNotSave()
    {
        Trip trip = GivenTrip();
        trip.EndedAtUtc = Start.AddMinutes(10);
        trip.Price = 35m;
        GivenNow(TimeSpan.FromMinutes(20));

        Service.EndTrip(1);

        Trips.Verify(r => r.Save(It.IsAny<Trip>()), Times.Never());
        Assert.Equal(Start.AddMinutes(10), trip.EndedAtUtc);
        Assert.Equal(35m, trip.Price);
    }
}
