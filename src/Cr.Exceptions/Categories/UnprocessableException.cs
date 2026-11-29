namespace Cr.Exceptions;

public class UnprocessableException : CrException
{
    protected const string DefaultMessage = "The request could not be processed.";

    public UnprocessableException(ImmutableArray<CrError> errors = default, string? message = null, Exception? innerException = null)
        : base(errors, message ?? DefaultMessage, innerException) { }
}