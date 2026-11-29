namespace Cr.Exceptions;

public class ForbiddenException : CrException
{
    protected const string DefaultMessage = "You do not have permission to perform this operation.";

    public ForbiddenException(ImmutableArray<CrError> errors = default, string? message = null, Exception? innerException = null)
        : base(errors, message ?? DefaultMessage, innerException) { }
}