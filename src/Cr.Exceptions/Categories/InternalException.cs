namespace Cr.Exceptions;

public class InternalException : CrException
{
    protected const string DefaultMessage = "An unexpected internal error occurred.";

    public InternalException(ImmutableArray<CrError> errors = default, string? message = null, Exception? innerException = null)
        : base(errors, message ?? DefaultMessage, innerException) { }
}