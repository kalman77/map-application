namespace MapApp.Domain.Rules;

/// <summary>Normalization shared by every timestamp an entity keeps.</summary>
public static class TimestampRules
{
    /// <summary>
    /// Drops everything below a millisecond. Storage (MongoDB's BSON date) keeps milliseconds only,
    /// so a value kept at full precision would differ between the object returned after a save
    /// and the same object read back later.
    /// </summary>
    public static DateTime Normalize(DateTime value) =>
        new(value.Ticks - (value.Ticks % TimeSpan.TicksPerMillisecond), value.Kind);
}
