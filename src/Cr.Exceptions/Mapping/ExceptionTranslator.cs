using System.Diagnostics.CodeAnalysis;

namespace Cr.Exceptions;

public class ExceptionTranslator : TypeMap<Func<Exception, CrException>>
{
    internal ExceptionTranslator(FrozenDictionary<Type, Func<Exception, CrException>> frozenDictionary) : base(frozenDictionary) { }

    public bool TryTranslate(Exception exception, [MaybeNullWhen(false)] out CrException translated)
    {
        ArgumentNullException.ThrowIfNull(exception);

        return (translated = TryGetByHierarchy(exception.GetType(), out var translator) ? ExecuteTranslator(exception, translator) : null) != null;
    }

    private static CrException ExecuteTranslator(Exception innerException, Func<Exception, CrException> translator) =>
        translator(innerException) ?? throw new InvalidOperationException($"The exception translator '{translator.Method}' returned null.");
}