namespace MapApp.Infrastructure.Persistence;

/// <summary>MongoDB server error codes the repositories handle.</summary>
public static class MongoErrorCodes
{
    /// <summary>"Can't extract geo keys": the geometry was rejected by a 2dsphere index (for example, a self-intersecting polygon).</summary>
    public const int CannotExtractGeoKeys = 16755;
}
