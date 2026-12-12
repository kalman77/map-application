namespace MapApp.Application.Exceptions;

/// <summary>
/// Thrown by application services when a request is malformed.
/// The API layer turns it into a 400 response listing <see cref="Errors"/> per field.
/// </summary>
public sealed class RequestValidationException : Exception
{
    /// <summary>Creates the exception from field errors (field path to messages).</summary>
    public RequestValidationException(IReadOnlyDictionary<string, string[]> errors)
        : base("One or more validation errors occurred.")
    {
        Errors = errors;
    }

    /// <summary>Creates the exception without field errors.</summary>
    public RequestValidationException()
        : this(new Dictionary<string, string[]>())
    {
    }

    /// <summary>Creates the exception with a single general message.</summary>
    public RequestValidationException(string message)
        : base(message)
    {
        Errors = new Dictionary<string, string[]>();
    }

    /// <summary>Creates the exception with a message and an inner exception.</summary>
    public RequestValidationException(string message, Exception innerException)
        : base(message, innerException)
    {
        Errors = new Dictionary<string, string[]>();
    }

    /// <summary>Field path (for example <c>[0].Geometry.Coordinates</c>) to its error messages.</summary>
    public IReadOnlyDictionary<string, string[]> Errors { get; }
}
