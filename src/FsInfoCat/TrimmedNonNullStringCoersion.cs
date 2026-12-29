using System.Collections.Generic;

namespace FsInfoCat;

/// <summary>
/// Coerces to a whitespace-normalized, trimmed string value.
/// </summary>
/// <param name="comparer">The string equality comparer to use.</param>
public class TrimmedNonNullStringCoersion(IEqualityComparer<string> comparer) : NonNullStringCoersion(comparer)
{
    /// <summary>
    /// Gets the default <see cref="TrimmedNonNullStringCoersion"/> instance.
    /// </summary>
    public static new readonly TrimmedNonNullStringCoersion Default = new(null);

    /// <summary>
    /// Normalizes the specified value.
    /// </summary>
    /// <param name="obj">The value to normalize.</param>
    /// <returns>The normalized value.</returns>
    public override string Normalize(string obj) => base.Normalize(obj).Trim();
}
