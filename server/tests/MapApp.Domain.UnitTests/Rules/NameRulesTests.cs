using MapApp.Domain.Exceptions;
using MapApp.Domain.Rules;

namespace MapApp.Domain.UnitTests.Rules;

public class NameRulesTests
{
    [Fact]
    public void Normalize_trims_whitespace()
    {
        Assert.Equal("Jeep 1", NameRules.Normalize("  Jeep 1 "));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Normalize_rejects_empty_names(string? name)
    {
        Assert.Throws<DomainValidationException>(() => NameRules.Normalize(name));
    }

    [Fact]
    public void Normalize_rejects_names_that_are_too_long()
    {
        Assert.Throws<DomainValidationException>(() => NameRules.Normalize(new string('a', NameRules.MaxLength + 1)));
    }
}
