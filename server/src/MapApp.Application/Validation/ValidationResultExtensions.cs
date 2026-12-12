using FluentValidation.Results;
using MapApp.Application.Exceptions;

namespace MapApp.Application.Validation;

/// <summary>Helpers for turning FluentValidation results into application exceptions.</summary>
public static class ValidationResultExtensions
{
    /// <summary>Throws <see cref="RequestValidationException"/> if the result has errors.</summary>
    public static void ThrowIfInvalid(this ValidationResult result)
    {
        ArgumentNullException.ThrowIfNull(result);

        if (result.IsValid)
        {
            return;
        }

        var errors = result.Errors
            .GroupBy(e => e.PropertyName)
            .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).Distinct().ToArray());

        throw new RequestValidationException(errors);
    }
}
