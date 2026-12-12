using FluentValidation;
using MapApp.Domain.ValueObjects;

namespace MapApp.Application.Validation;

/// <summary>Validates one GeoJSON position: exactly <c>[longitude, latitude]</c>, both in range.</summary>
public sealed class PositionValidator : AbstractValidator<IReadOnlyList<double>>
{
    /// <summary>Defines the rules.</summary>
    public PositionValidator()
    {
        // Stop a rule at its first failure, so later checks never run on a null value.
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(p => p.Count)
            .Equal(2)
            .WithMessage("A position must be [longitude, latitude].");

        When(p => p.Count == 2, () =>
        {
            RuleFor(p => p[0])
                .Must(double.IsFinite)
                .InclusiveBetween(GeoPoint.MinLongitude, GeoPoint.MaxLongitude)
                .OverridePropertyName("Longitude");

            RuleFor(p => p[1])
                .Must(double.IsFinite)
                .InclusiveBetween(GeoPoint.MinLatitude, GeoPoint.MaxLatitude)
                .OverridePropertyName("Latitude");
        });
    }
}
