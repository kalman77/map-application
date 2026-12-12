using MapApp.Domain.Rules;

namespace MapApp.Domain.UnitTests.Rules;

public class TimestampRulesTests
{
    private static readonly DateTime WholeMillisecond = new(2026, 1, 1, 12, 0, 0, 123, DateTimeKind.Utc);

    [Fact]
    public void Normalize_drops_ticks_below_a_millisecond()
    {
        var precise = WholeMillisecond.AddTicks(4_567); // 0.4567 ms

        Assert.Equal(WholeMillisecond, TimestampRules.Normalize(precise));
    }

    [Fact]
    public void Normalize_keeps_a_whole_millisecond_and_the_kind()
    {
        var normalized = TimestampRules.Normalize(WholeMillisecond);

        Assert.Equal(WholeMillisecond, normalized);
        Assert.Equal(DateTimeKind.Utc, normalized.Kind);
    }
}
