namespace Cr.Exceptions;

public class CrException : Exception
{
    public CrException(string? message = null, Exception? innerException = null) : base(message, innerException) { }

    public CrException(ImmutableArray<CrError> errors, string? message = null, Exception? innerException = null) : base(message, innerException)
    {
        if (!errors.IsDefaultOrEmpty)
        {
            errors.ThrowIfContainsNull();
        }

        Errors = errors;
    }

    public ImmutableArray<CrError> Errors { get; }
}