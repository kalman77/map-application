using MapApp.Domain.Exceptions;

namespace MapApp.Domain.ValueObjects;

/// <summary>
/// An immutable geographic position in WGS84 degrees.
/// Equality is by value, so two points with the same coordinates are equal.
/// </summary>
public sealed record GeoPoint
{
    /// <summary>Smallest allowed latitude.</summary>
    public const double MinLatitude = -90;

    /// <summary>Largest allowed latitude.</summary>
    public const double MaxLatitude = 90;

    /// <summary>Smallest allowed longitude.</summary>
    public const double MinLongitude = -180;

    /// <summary>Largest allowed longitude.</summary>
    public const double MaxLongitude = 180;

    /// <summary>Creates a point, validating that both coordinates are finite and in range.</summary>
    /// <exception cref="DomainValidationException">A coordinate is out of range or not a number.</exception>
    public GeoPoint(double latitude, double longitude)
    {
        if (!double.IsFinite(latitude) || latitude is < MinLatitude or > MaxLatitude)
        {
            throw new DomainValidationException(
                $"Latitude must be between {MinLatitude} and {MaxLatitude}, got {latitude}.");
        }

        if (!double.IsFinite(longitude) || longitude is < MinLongitude or > MaxLongitude)
        {
            throw new DomainValidationException(
                $"Longitude must be between {MinLongitude} and {MaxLongitude}, got {longitude}.");
        }

        Latitude = latitude;
        Longitude = longitude;
    }

    /// <summary>Latitude in degrees, in [-90, 90].</summary>
    public double Latitude { get; }

    /// <summary>Longitude in degrees, in [-180, 180].</summary>
    public double Longitude { get; }
}
