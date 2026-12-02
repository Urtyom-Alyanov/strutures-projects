using System.Collections;
using System.Numerics;

namespace DataStructures;

public sealed class MyArray<T> : IEnumerable<T> where T : INumber<T>
{
    private readonly T[] _items;

    public MyArray(int length)
    {
        if (length < 0)
            throw new ArgumentOutOfRangeException(nameof(length), "Длина массива не может быть отрицательной.");

        _items = new T[length];
    }

    public MyArray(params T[] items)
    {
        ArgumentNullException.ThrowIfNull(items);
        _items = (T[])items.Clone();
    }

    public MyArray(IEnumerable<T> items)
    {
        ArgumentNullException.ThrowIfNull(items);
        _items = items.ToArray();
    }

    public int Length => _items.Length;

    public int Count => _items.Length;

    public bool IsEmpty => _items.Length == 0;

    public T this[int index]
    {
        get
        {
            ValidateIndex(index);
            return _items[index];
        }
        set
        {
            ValidateIndex(index);
            _items[index] = value;
        }
    }

    public T this[Index index]
    {
        get => _items[index];
        set => _items[index] = value;
    }

    public MyArray<T> this[Range range]
    {
        get
        {
            (int offset, int length) = range.GetOffsetAndLength(_items.Length);
            T[] slice = new T[length];
            System.Array.Copy(_items, offset, slice, 0, length);
            return new MyArray<T>(slice);
        }
    }

    public static MyArray<T> operator +(MyArray<T> left, MyArray<T> right)
    {
        EnsureSameLength(left, right);
        MyArray<T> result = new(left.Length);

        for (int i = 0; i < left.Length; i++)
            result._items[i] = left._items[i] + right._items[i];

        return result;
    }

    public static MyArray<T> operator -(MyArray<T> left, MyArray<T> right)
    {
        EnsureSameLength(left, right);
        MyArray<T> result = new(left.Length);

        for (int i = 0; i < left.Length; i++)
            result._items[i] = left._items[i] - right._items[i];

        return result;
    }

    public static MyArray<T> operator *(MyArray<T> left, MyArray<T> right)
    {
        EnsureSameLength(left, right);
        MyArray<T> result = new(left.Length);

        for (int i = 0; i < left.Length; i++)
            result._items[i] = left._items[i] * right._items[i];

        return result;
    }

    public static MyArray<T> operator *(MyArray<T> array, T scalar)
    {
        ArgumentNullException.ThrowIfNull(array);
        MyArray<T> result = new(array.Length);

        for (int i = 0; i < array.Length; i++)
            result._items[i] = array._items[i] * scalar;

        return result;
    }

    public static MyArray<T> operator *(T scalar, MyArray<T> array) => array * scalar;

    public static MyArray<T> operator -(MyArray<T> array)
    {
        ArgumentNullException.ThrowIfNull(array);
        MyArray<T> result = new(array.Length);

        for (int i = 0; i < array.Length; i++)
            result._items[i] = -array._items[i];

        return result;
    }

    public T Sum()
    {
        T sum = T.Zero;
        foreach (T item in _items)
            sum += item;

        return sum;
    }

    public void Fill(T value) => System.Array.Fill(_items, value);

    public T[] ToArray() => (T[])_items.Clone();

    public IEnumerator<T> GetEnumerator() => ((IEnumerable<T>)_items).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public override string ToString() => $"[{string.Join(", ", _items)}]";

    private void ValidateIndex(int index)
    {
        if ((uint)index >= (uint)_items.Length)
            throw new IndexOutOfRangeException($"Индекс {index} выходит за границы массива длиной {_items.Length}.");
    }

    private static void EnsureSameLength(MyArray<T> left, MyArray<T> right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        if (left.Length != right.Length)
            throw new ArgumentException($"Длины массивов должны совпадать: {left.Length} и {right.Length}.");
    }
}
