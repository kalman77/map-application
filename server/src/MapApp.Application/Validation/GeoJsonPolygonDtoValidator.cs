using FluentValidation;
using MapApp.Application.Contracts.GeoJson;
using MapApp.Domain.Entities;

namespace MapApp.Application.Validation;

/// <summary>
/// Validates the shape of a GeoJSON Polygon: one ring with enough valid positions.
/// Rules about the geometry itself (duplicate vertices and so on) are enforced by <see cref="Polygon"/>.
/// </summary>
public sealed class GeoJsonPolygonDtoValidator : AbstractValidator<GeoJsonPolygonDto>
{
    /// <summary>Defines the rules.</summary>
    public GeoJsonPolygonDtoValidator()
    {
        // Stop a rule at its first failure, so later checks never run on a null value.
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(p => p.Type)
            .Equal(GeoJsonTypes.Polygon)
            .WithMessage($"Type must be '{GeoJsonTypes.Polygon}'.");

        RuleFor(p => p.Coordinates)
            .NotNull()
            .Must(rings => rings!.Count == 1)
            .WithMessage("Exactly one ring is required (holes are not supported).");

        When(p => p.Coordinates is { Count: 1 }, () =>
        {
            // +1 because a closed ring repeats its first position.
            RuleFor(p => p.Coordinates![0])
                .NotNull()
                .Must(ring => ring.Count is >= Polygon.MinVertexCount and <= Polygon.MaxVertexCount + 1)
                .WithMessage($"The ring must have between {Polygon.MinVertexCount} and {Polygon.MaxVertexCount} vertices.")
                .OverridePropertyName("Coordinates[0]");

            RuleForEach(p => p.Coordinates![0])
                .NotNull()
                .SetValidator(new PositionValidator())
                .OverridePropertyName("Coordinates[0]");
        });
    }
}
