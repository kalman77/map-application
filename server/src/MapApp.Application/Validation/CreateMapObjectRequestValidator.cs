using FluentValidation;
using MapApp.Application.Contracts.MapObjects;
using MapApp.Domain.Rules;
using MapApp.Domain.ValueObjects;

namespace MapApp.Application.Validation;

/// <summary>Validates one <see cref="CreateMapObjectRequest"/>.</summary>
public sealed class CreateMapObjectRequestValidator : AbstractValidator<CreateMapObjectRequest>
{
    /// <summary>Defines the rules.</summary>
    public CreateMapObjectRequestValidator()
    {
        // Stop a rule at its first failure, so later checks never run on a null value.
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(r => r.Name).MaximumLength(NameRules.MaxLength);

        RuleFor(r => r.Symbol)
            .NotEmpty()
            .Must(SymbolKey.IsValid)
            .WithMessage(r => $"'{r.Symbol}' is not a valid symbol. Use 'marker', 'jeep' or an icon key such as 'mdi:truck'.");

        RuleFor(r => r.Geometry)
            .NotNull()
            .SetValidator(new GeoJsonPointDtoValidator()!);
    }
}
