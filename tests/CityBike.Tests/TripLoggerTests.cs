using CityBike.Core;
using Xunit;

namespace CityBike.Tests;

public class TripLoggerTests
{
    private readonly TripLogger _logger = new();

    [Fact]
    public void Describe_NameIsNull_UsesUnknownCustomer()
    {
        string result = _logger.Describe(null, 30);

        Assert.Equal("okänd kund cyklade i 30 sekunder", result);
    }

    [Fact]
    public void Fail_Always_ThrowsInvalidOperationException()
    {
        Assert.Throws<InvalidOperationException>(() => _logger.Fail());
    }
}
