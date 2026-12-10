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
    public void Describe_NameWithSpaces_TrimsNameAndSavesLastMessage()
    {
        string result = _logger.Describe("  Anna  ", 90);

        Assert.Equal("Anna cyklade i 90 sekunder", result);
        Assert.Equal(result, _logger.LastMessage);
    }

    [Theory]
    [InlineData("0", 0)]
    [InlineData("90", 90)]
    [InlineData("1080", 1080)]
    public void ParseSeconds_ValidNumber_ReturnsNumber(string text, int expected)
    {
        int result = _logger.ParseSeconds(text);

        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("")]
    [InlineData("abc")]
    [InlineData("1,5")]
    [InlineData("99999999999")]
    public void ParseSeconds_InvalidText_ReturnsZero(string text)
    {
        int result = _logger.ParseSeconds(text);

        Assert.Equal(0, result);
    }

    [Fact]
    public void Fail_Always_ThrowsInvalidOperationException()
    {
        Assert.Throws<InvalidOperationException>(() => _logger.Fail());
    }
}
