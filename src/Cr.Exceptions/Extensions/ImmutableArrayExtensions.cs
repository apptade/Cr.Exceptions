using System.Runtime.CompilerServices;

namespace Cr.Exceptions;

public static class ImmutableArrayExtensions
{
    extension<TSource>(ImmutableArray<TSource> source)
    {
        public void ThrowIfContainsNull([CallerArgumentExpression(nameof(source))] string? paramName = null)
        {
            for (var i = 0; i < source.Length; i++)
            {
                if (source[i] is null)
                {
                    throw new ArgumentNullException(paramName, $"The array element[{i}] is null.");
                }
            }
        }
    }
}