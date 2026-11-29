namespace Cr.Exceptions;

public class UnauthorizedException : CrException
{
    protected const string DefaultMessage = "Authentication is required to access this resource.";

    public UnauthorizedException(ImmutableArray<CrError> errors = default, string? message = null, Exception? innerException = null)
        : base(errors, message ?? DefaultMessage, innerException) { }
}