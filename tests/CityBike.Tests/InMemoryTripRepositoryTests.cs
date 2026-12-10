using CityBike.Core;
using Xunit;

namespace CityBike.Tests;

public class InMemoryTripRepositoryTests
{
    private readonly InMemoryTripRepository _repository = new();

    [Fact]
    public void Add_NullTrip_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => _repository.Add(null!));
    }

    [Fact]
    public void Save_NullTrip_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => _repository.Save(null!));
    }

    [Fact]
    public void GetById_AfterAdd_ReturnsSameTrip()
    {
        var trip = new Trip { Id = 3, BikeId = 7, CustomerId = 42 };

        _repository.Add(trip);

        Assert.Same(trip, _repository.GetById(3));
    }
}
