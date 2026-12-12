using FluentValidation;
using MapApp.Application.Contracts.Polygons;
using MapApp.Domain.Rules;

namespace MapApp.Application.Validation;

/// <summary>Validates <see cref="CreatePolygonRequest"/>.</summary>
public sealed class CreatePolygonRequestValidator : AbstractValidator<CreatePolygonRequest>
{
    /// <summary>Defines the rules.</summary>
    public CreatePolygonRequestValidator()
    {
        // Stop a rule at its first failure, so later checks never run on a null value.
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(r => r.Name).MaximumLength(NameRules.MaxLength);

        RuleFor(r => r.Geometry)
            .NotNull()
            .SetValidator(new GeoJsonPolygonDtoValidator()!);
    }
}
