using FluentValidation;
using MapApp.Application.Contracts.GeoJson;

namespace MapApp.Application.Validation;

/// <summary>Validates a GeoJSON Point.</summary>
public sealed class GeoJsonPointDtoValidator : AbstractValidator<GeoJsonPointDto>
{
    /// <summary>Defines the rules.</summary>
    public GeoJsonPointDtoValidator()
    {
        // Stop a rule at its first failure, so later checks never run on a null value.
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(p => p.Type)
            .Equal(GeoJsonTypes.Point)
            .WithMessage($"Type must be '{GeoJsonTypes.Point}'.");

        RuleFor(p => p.Coordinates)
            .NotNull()
            .SetValidator(new PositionValidator()!);
    }
}
