using MapApp.Domain.Exceptions;

namespace MapApp.Domain.Rules;

/// <summary>Validation and normalization shared by every named entity.</summary>
public static class NameRules
{
    /// <summary>Longest name an entity may have.</summary>
    public const int MaxLength = 100;

    /// <summary>Trims the name and checks that it is non-empty and not too long.</summary>
    /// <exception cref="DomainValidationException">The name is empty or longer than <see cref="MaxLength"/>.</exception>
    public static string Normalize(string? name)
    {
        var trimmed = name?.Trim();

        if (string.IsNullOrEmpty(trimmed))
        {
            throw new DomainValidationException("Name must not be empty.");
        }

        if (trimmed.Length > MaxLength)
        {
            throw new DomainValidationException($"Name must be at most {MaxLength} characters.");
        }

        return trimmed;
    }
}
