namespace SpanSupport;

/// <summary>
/// Extension methods for ReadOnlySpan<T> demonstrating C# 14's first-class span support.
/// These methods can be called directly on arrays, spans, or any type that implicitly
/// converts to ReadOnlySpan<T>.
/// </summary>
public static class SpanExtensions
{
    /// <summary>
    /// Checks if the span ends with a zero value.
    /// Demonstrates how extension methods on ReadOnlySpan<T> work with implicit conversions.
    /// </summary>
    /// <param name="span">The span to check (can be an array, span, etc.)</param>
    /// <returns>True if the span has at least one element and the last element is zero.</returns>
    public static bool EndsWithZero(this ReadOnlySpan<int> span)
        => span.Length > 0 && span[^1] == 0;

    /// <summary>
    /// Counts the number of occurrences of a specific value in the span.
    /// </summary>
    /// <typeparam name="T">The type of elements in the span.</typeparam>
    /// <param name="span">The span to search.</param>
    /// <param name="value">The value to count.</param>
    /// <returns>The number of times the value appears in the span.</returns>
    public static int CountOccurrences<T>(this ReadOnlySpan<T> span, T value) where T : IEquatable<T>
    {
        int count = 0;
        foreach (var item in span)
        {
            if (item.Equals(value))
                count++;
        }
        return count;
    }

    /// <summary>
    /// Checks if the span contains only whitespace characters.
    /// </summary>
    /// <param name="span">The character span to check.</param>
    /// <returns>True if the span is empty or contains only whitespace.</returns>
    public static bool IsWhiteSpace(this ReadOnlySpan<char> span)
    {
        foreach (var c in span)
        {
            if (!char.IsWhiteSpace(c))
                return false;
        }
        return true;
    }

    /// <summary>
    /// Reverses the elements in a span in-place.
    /// </summary>
    /// <typeparam name="T">The type of elements in the span.</typeparam>
    /// <param name="span">The mutable span to reverse.</param>
    public static void ReverseInPlace<T>(this Span<T> span)
    {
        for (int i = 0; i < span.Length / 2; i++)
        {
            (span[i], span[^(i + 1)]) = (span[^(i + 1)], span[i]);
        }
    }
}
