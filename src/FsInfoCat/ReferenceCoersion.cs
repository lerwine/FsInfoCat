using System.Collections.Generic;

namespace FsInfoCat;

internal class ReferenceCoersion<T> : Coersion<T>
    where T : class
{
    private static readonly EqualityComparer<T> _comparer = EqualityComparer<T>.Default;

    public override bool Equals(T x, T y)
    {
        x = Normalize(x);
        y = Normalize(y);
        return (x is null) ? y is null : (y is not null && _comparer.Equals(x, y));
    }

    public override int GetHashCode(T obj)
    {
        obj = Normalize(obj);
        return (obj is null) ? 0 : _comparer.GetHashCode(obj);
    }

    public override bool TryCast(object obj, out T result)
    {
        if (obj is null)
            result = Normalize(null);
        else if (obj is T t)
            result = Normalize(t);
        else
        {
            result = null;
            return false;
        }
        return true;
    }
}
