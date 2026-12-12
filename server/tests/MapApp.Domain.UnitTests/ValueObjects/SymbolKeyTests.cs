using MapApp.Domain.Exceptions;
using MapApp.Domain.ValueObjects;

namespace MapApp.Domain.UnitTests.ValueObjects;

public class SymbolKeyTests
{
    [Theory]
    [InlineData("marker")]
    [InlineData("jeep")]
    [InlineData("mdi:truck")]
    [InlineData("mdi:truck-delivery")]
    [InlineData("mdi:numeric-1-box")]
    public void Accepts_well_formed_keys(string value)
    {
        Assert.Equal(value, new SymbolKey(value).Value);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("Jeep")]
    [InlineData("mdi:")]
    [InlineData(":truck")]
    [InlineData("mdi:truck--x")]
    [InlineData("mdi:truck delivery")]
    [InlineData("a:b:c")]
    [InlineData("<script>")]
    public void Rejects_malformed_keys(string? value)
    {
        Assert.False(SymbolKey.IsValid(value));
        Assert.Throws<DomainValidationException>(() => new SymbolKey(value));
    }

    [Fact]
    public void Rejects_keys_that_are_too_long()
    {
        Assert.False(SymbolKey.IsValid("mdi:" + new string('a', SymbolKey.MaxLength)));
    }

    [Theory]
    [InlineData("jeep", "Jeep")]
    [InlineData("mdi:truck-delivery", "Truck delivery")]
    public void DisplayName_is_readable(string value, string expected)
    {
        Assert.Equal(expected, new SymbolKey(value).DisplayName());
    }

    [Fact]
    public void Keys_with_same_value_are_equal()
    {
        Assert.Equal(new SymbolKey("mdi:truck"), new SymbolKey("mdi:truck"));
    }
}
