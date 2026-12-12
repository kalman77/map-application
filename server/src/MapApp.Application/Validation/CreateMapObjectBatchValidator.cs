using FluentValidation;
using MapApp.Application.Contracts.MapObjects;

namespace MapApp.Application.Validation;

/// <summary>Validates the list sent to <c>POST /api/objects</c>. Errors are reported per item (<c>items[2].Symbol</c>).</summary>
public sealed class CreateMapObjectBatchValidator : AbstractValidator<IReadOnlyList<CreateMapObjectRequest>>
{
    /// <summary>Largest number of objects one request may create.</summary>
    public const int MaxBatchSize = 500;

    /// <summary>Defines the rules.</summary>
    public CreateMapObjectBatchValidator()
    {
        // Stop a rule at its first failure, so later checks never run on a null value.
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(items => items.Count)
            .InclusiveBetween(1, MaxBatchSize)
            .WithMessage($"Send between 1 and {MaxBatchSize} objects.")
            .OverridePropertyName("items");

        RuleForEach(items => items)
            .NotNull()
            .SetValidator(new CreateMapObjectRequestValidator())
            .OverridePropertyName("items");
    }
}
