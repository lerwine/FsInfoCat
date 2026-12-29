namespace FsInfoCat;

/// <summary>
/// Coerces to a non-empty array or null.
/// </summary>
/// <typeparam name="T">The coerced array element type.</typeparam>
/// <param name="coersion">The object for coercing individual elements.</param>
public class NotEmptyOrNullValueArrayCoersion<T>(ICoersion<T> coersion) : ArrayCoersion<T>(coersion)
{
    /// <summary>
    /// Intializes a new <see cref="NotEmptyOrNullValueArrayCoersion{T}"/> with default element coersion.
    /// </summary>
    public NotEmptyOrNullValueArrayCoersion() : this(null) { }

    /// <summary>
    /// Returns a null value if <see cref="System.Array"/> is empty.
    /// </summary>
    /// <param name="array"></param>
    /// <returns><paramref name="array"/> if <paramref name="array"/> is not empty; otherwise, returns <see langword="null"/>.</returns>
    public static T[] NullIfEmpty(T[] array) => (array is null || array.Length == 0) ? null : array;

    /// <summary>
    /// Normalizes the specified value.
    /// </summary>
    /// <param name="obj">The value to normalize.</param>
    /// <returns>The normalized value.</returns>
    public override T[] Normalize(T[] obj) => (obj is null || obj.Length == 0) ? null : base.Normalize(obj);
}
