using System.Text.RegularExpressions;
using MapApp.Domain.Exceptions;

namespace MapApp.Domain.ValueObjects;

/// <summary>
/// Identifies how a map object is drawn: a built-in symbol (<c>marker</c>, <c>jeep</c>) or an icon from a
/// library, written as <c>library:icon-name</c> (for example <c>mdi:truck</c>).
/// <para>
/// The server checks only the format: the icon catalog belongs to the client, and a client that does not
/// know a key falls back to the standard marker.
/// </para>
/// </summary>
public sealed partial record SymbolKey
{
    /// <summary>Longest allowed key.</summary>
    public const int MaxLength = 64;

    /// <summary>The standard map pin.</summary>
    public static readonly SymbolKey Marker = new("marker");

    /// <summary>Creates a key after checking its format.</summary>
    /// <exception cref="DomainValidationException">The value is empty, too long, or not lowercase kebab-case.</exception>
    public SymbolKey(string? value)
    {
        if (!IsValid(value))
        {
            throw new DomainValidationException(
                $"'{value}' is not a valid symbol. Use lowercase kebab-case with an optional library prefix, for example 'jeep' or 'mdi:truck'.");
        }

        Value = value!;
    }

    /// <summary>The key, for example <c>mdi:truck-delivery</c>.</summary>
    public string Value { get; }

    /// <summary>True if <paramref name="value"/> is a well-formed key.</summary>
    public static bool IsValid(string? value) =>
        !string.IsNullOrEmpty(value) && value.Length <= MaxLength && Pattern().IsMatch(value);

    /// <summary>A readable name derived from the key: <c>mdi:truck-delivery</c> becomes "Truck delivery".</summary>
    public string DisplayName()
    {
        var name = Value[(Value.IndexOf(':', StringComparison.Ordinal) + 1)..].Replace('-', ' ');
        return char.ToUpperInvariant(name[0]) + name[1..];
    }

    /// <inheritdoc />
    public override string ToString() => Value;

    [GeneratedRegex("^(?:[a-z0-9]+:)?[a-z0-9]+(?:-[a-z0-9]+)*$", RegexOptions.CultureInvariant)]
    private static partial Regex Pattern();
}
