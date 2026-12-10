using CityBike.Core;
using Moq;
using Xunit;

namespace CityBike.Tests;

public class TripServiceT4T5Tests : TripServiceTestBase
{
    private static readonly TimeSpan Duration = TimeSpan.FromMinutes(18);
    private const decimal PriceFor18Minutes = 55m;

    private void GivenPaymentSucceeds(bool succeeds)
    {
        Payments.Setup(p => p.Charge(It.IsAny<int>(), It.IsAny<decimal>())).Returns(succeeds);
    }

    [Fact]
    public void EndTrip_PaymentSucceeds_ReturnsCompleted()
    {
        GivenTrip();
        GivenNow(Duration);
        GivenPaymentSucceeds(true);

        EndTripResult result = Service.EndTrip(1);

        Assert.Equal(EndTripResult.Completed, result);
    }

    [Fact]
    public void EndTrip_PaymentSucceeds_SavesEndTimeAndPrice()
    {
        GivenTrip();
        GivenNow(Duration);
        GivenPaymentSucceeds(true);

        Service.EndTrip(1);

        Trips.Verify(r => r.Save(It.Is<Trip>(t =>
            t.Id == 1 &&
            t.EndedAtUtc == Start + Duration &&
            t.Price == PriceFor18Minutes)), Times.Once());
    }

    [Fact]
    public void EndTrip_PaymentSucceeds_ChargesCustomerExactlyOnce()
    {
        GivenTrip();
        GivenNow(Duration);
        GivenPaymentSucceeds(true);

        Service.EndTrip(1);

        Payments.Verify(p => p.Charge(42, PriceFor18Minutes), Times.Once());
        Payments.Verify(p => p.Charge(It.IsAny<int>(), It.IsAny<decimal>()), Times.Once());
    }

    [Fact]
    public void EndTrip_PaymentFails_ReturnsPaymentFailed()
    {
        GivenTrip();
        GivenNow(Duration);
        GivenPaymentSucceeds(false);

        EndTripResult result = Service.EndTrip(1);

        Assert.Equal(EndTripResult.PaymentFailed, result);
    }

    [Fact(Skip = "Bugg 2: misslyckad betalning sparar resan som avslutad, se docs/fynd.md")]
    public void EndTrip_PaymentFails_DoesNotSaveTripAsEnded()
    {
        GivenTrip();
        GivenNow(Duration);
        GivenPaymentSucceeds(false);

        Service.EndTrip(1);

        Trips.Verify(r => r.Save(It.Is<Trip>(t => t.EndedAtUtc != null)), Times.Never());
    }

    [Fact(Skip = "Bugg 2: misslyckad betalning sparar resan som avslutad, se docs/fynd.md")]
    public void EndTrip_PaymentFails_LeavesTripOpen()
    {
        Trip trip = GivenTrip();
        GivenNow(Duration);
        GivenPaymentSucceeds(false);

        Service.EndTrip(1);

        Assert.Null(trip.EndedAtUtc);
    }
}
