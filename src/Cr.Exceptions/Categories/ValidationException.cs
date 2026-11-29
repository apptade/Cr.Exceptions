namespace Cr.Exceptions;

public class ValidationException : CrException
{
    protected const string DefaultMessage = "The provided data is invalid.";

    public ValidationException(ImmutableArray<CrError> errors = default, string? message = null, Exception? innerException = null)
        : base(errors, message ?? DefaultMessage, innerException) { }
}