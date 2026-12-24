using System.Collections;
using System.Collections.Immutable;

namespace Exhaustive;

/// <summary>
/// A list with value equality, so that the generator can tell when its input hasn't changed.
/// </summary>
internal readonly struct ListWrapper<T> : IReadOnlyList<T>, IEquatable<ListWrapper<T>>
{
    private readonly ImmutableList<T> _wrapped = ImmutableList.Create<T>();

    private ListWrapper(ImmutableList<T> wrapped)
    {
        _wrapped = wrapped;
    }

    public static implicit operator ListWrapper<T>(ImmutableList<T> array) => new(array);
    public static implicit operator ImmutableList<T>(ListWrapper<T> list) => list._wrapped;

    public int Count => _wrapped.Count;
    public T this[int index] => _wrapped[index];

    public IEnumerator<T> GetEnumerator() => _wrapped.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public bool Equals(ListWrapper<T> other)
    {
        var otherWrapped = other._wrapped;

        if (ReferenceEquals(_wrapped, otherWrapped))
        {
            return true;
        }

        if (_wrapped.Count != otherWrapped.Count)
        {
            return false;
        }

        for (var i = 0; i < _wrapped.Count; i++)
        {
            var left = _wrapped[i];
            var right = otherWrapped[i];

            if (!Equals(left, right))
            {
                return false;
            }
        }

        return true;
    }

    public override bool Equals(object? obj)
    {
        return obj is ListWrapper<T> other && Equals(other);
    }

    public override int GetHashCode()
    {
        HashCode hashCode = new();
        foreach (var element in _wrapped)
        {
            hashCode.Add(element);
        }

        return hashCode.ToHashCode();
    }
}