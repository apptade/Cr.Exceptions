namespace Cr.Exceptions;

public class NotFoundException : CrException
{
    protected const string DefaultMessage = "The requested resource was not found.";

    public NotFoundException(ImmutableArray<CrError> errors = default, string? message = null, Exception? innerException = null)
        : base(errors, message ?? DefaultMessage, innerException) { }
}