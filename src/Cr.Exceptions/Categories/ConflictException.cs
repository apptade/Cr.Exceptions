namespace Cr.Exceptions;

public class ConflictException : CrException
{
    protected const string DefaultMessage = "The requested operation could not be completed due to a conflict.";

    public ConflictException(ImmutableArray<CrError> errors = default, string? message = null, Exception? innerException = null)
        : base(errors, message ?? DefaultMessage, innerException) { }
}