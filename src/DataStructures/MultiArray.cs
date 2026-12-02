using System.Collections;
using System.Numerics;
using System.Text;

namespace DataStructures;

/// <summary>
/// Многомерный массив с собственным индексатором и поэлементной арифметикой
/// </summary>
public sealed class MultiArray<T> : IEnumerable<T> where T : INumber<T>
{
    private readonly int[] _lengths;
    private readonly int[] _strides;
    private readonly T[] _items;

    public MultiArray(params int[] lengths)
        : this(lengths, null)
    {
    }

    public MultiArray(int[] lengths, T[]? items)
    {
        ArgumentNullException.ThrowIfNull(lengths);

        if (lengths.Length == 0)
            throw new ArgumentException("Требуется хотя бы одно измерение.", nameof(lengths));

        _lengths = (int[])lengths.Clone();
        _strides = new int[_lengths.Length];

        int total = 1;

        for (int i = 0; i < _lengths.Length; i++)
        {
            if (_lengths[i] <= 0)
                throw new ArgumentOutOfRangeException(nameof(lengths), "Размеры измерений должны быть положительными.");

            total = checked(total * _lengths[i]);
        }

        for (int i = _lengths.Length - 1; i >= 0; i--)
        {
            _strides[i] = i == _lengths.Length - 1 ? 1 : _strides[i + 1] * _lengths[i + 1];
        }

        if (items is null)
        {
            _items = new T[total];
        }
        else
        {
            if (items.Length != total)
                throw new ArgumentException($"Ожидалось {total} элементов, получено {items.Length}.", nameof(items));

            _items = (T[])items.Clone();
        }
    }

    public int Rank => _lengths.Length;

    public int Length => _items.Length;

    public int GetLength(int dimension) => _lengths[ValidateDimension(dimension)];

    public int[] Lengths => (int[])_lengths.Clone();

    public T this[params int[] indices]
    {
        get => _items[Offset(indices)];
        set => _items[Offset(indices)] = value;
    }

    public static MultiArray<T> operator +(MultiArray<T> left, MultiArray<T> right) =>
        Zip(left, right, static (a, b) => a + b);

    public static MultiArray<T> operator -(MultiArray<T> left, MultiArray<T> right) =>
        Zip(left, right, static (a, b) => a - b);

    public static MultiArray<T> operator *(MultiArray<T> left, MultiArray<T> right) =>
        Zip(left, right, static (a, b) => a * b);

    public static MultiArray<T> operator *(MultiArray<T> array, T scalar) => Map(array, value => value * scalar);

    public static MultiArray<T> operator *(T scalar, MultiArray<T> array) => array * scalar;

    public static MultiArray<T> operator -(MultiArray<T> array) => Map(array, static value => -value);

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

    public override string ToString()
    {
        if (Rank == 1)
            return $"[{string.Join(", ", _items)}]";

        if (Rank == 2)
        {
            StringBuilder builder = new("[");
            int rows = _lengths[0];
            int columns = _lengths[1];

            for (int row = 0; row < rows; row++)
            {
                if (row > 0)
                    builder.Append("; ");

                builder.Append('[');

                for (int column = 0; column < columns; column++)
                {
                    if (column > 0)
                        builder.Append(", ");

                    builder.Append(_items[row * _strides[0] + column]);
                }

                builder.Append(']');
            }

            return builder.Append(']').ToString();
        }

        return $"MultiArray<{typeof(T).Name}>({string.Join('x', _lengths)}): [{string.Join(", ", _items)}]";
    }

    private int Offset(int[] indices)
    {
        if (indices.Length != Rank)
            throw new ArgumentException($"Ожидалось {Rank} индексов, получено {indices.Length}.", nameof(indices));

        int offset = 0;

        for (int i = 0; i < Rank; i++)
        {
            if ((uint)indices[i] >= (uint)_lengths[i])
                throw new IndexOutOfRangeException(
                    $"Индекс {indices[i]} выходит за границы измерения {i} длиной {_lengths[i]}.");

            offset += indices[i] * _strides[i];
        }

        return offset;
    }

    private int ValidateDimension(int dimension)
    {
        if ((uint)dimension >= (uint)Rank)
            throw new ArgumentOutOfRangeException(nameof(dimension), "Недопустимый номер измерения.");

        return dimension;
    }

    private static MultiArray<T> Zip(MultiArray<T> left, MultiArray<T> right, Func<T, T, T> operation)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        if (!left._lengths.SequenceEqual(right._lengths))
            throw new ArgumentException("Размерности массивов должны совпадать.");

        T[] result = new T[left._items.Length];

        for (int i = 0; i < result.Length; i++)
            result[i] = operation(left._items[i], right._items[i]);

        return new MultiArray<T>(left._lengths, result);
    }

    private static MultiArray<T> Map(MultiArray<T> array, Func<T, T> operation)
    {
        ArgumentNullException.ThrowIfNull(array);

        T[] result = new T[array._items.Length];

        for (int i = 0; i < result.Length; i++)
            result[i] = operation(array._items[i]);

        return new MultiArray<T>(array._lengths, result);
    }
}
