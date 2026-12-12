namespace MapApp.Domain.Exceptions;

/// <summary>
/// Thrown when an operation would put a domain object into an invalid state
/// (for example a polygon with fewer than three vertices, or a latitude outside [-90, 90]).
/// </summary>
public sealed class DomainValidationException : Exception
{
    /// <summary>Creates the exception with a human-readable description of the broken rule.</summary>
    public DomainValidationException(string message)
        : base(message)
    {
    }

    /// <summary>Creates the exception without a message.</summary>
    public DomainValidationException()
    {
    }

    /// <summary>Creates the exception wrapping an inner exception.</summary>
    public DomainValidationException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
