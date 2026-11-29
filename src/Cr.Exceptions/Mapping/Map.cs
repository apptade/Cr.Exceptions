using System.Diagnostics.CodeAnalysis;

namespace Cr.Exceptions;

public abstract class Map<TKey, TValue> where TKey : notnull
{
    protected Map(FrozenDictionary<TKey, TValue> frozenDictionary)
    {
        ArgumentNullException.ThrowIfNull(frozenDictionary);

        FrozenDictionary = frozenDictionary;
    }

    public FrozenDictionary<TKey, TValue> FrozenDictionary { get; }

    protected bool TryGetValue(TKey key, [MaybeNullWhen(false)] out TValue value) =>
        FrozenDictionary.TryGetValue(key, out value);
}