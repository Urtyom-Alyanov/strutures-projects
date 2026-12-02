namespace TfIdf.Matrix;

public sealed class SparseVector
{
    private const double Epsilon = 1e-12;

    private readonly SortedDictionary<uint, double> _items = [];

    public SparseVector(uint size)
    {
        Size = size;
    }

    public uint Size { get; }

    public int NonZeros => _items.Count;

    public IReadOnlyDictionary<uint, double> NonZeroValues => _items;

    public double this[uint index]
    {
        get
        {
            return _items.GetValueOrDefault(index);
        }
        set
        {
            if (index >= Size)
                throw new IndexOutOfRangeException($"Индекс {index} выходит за границы вектора длиной {Size}.");

            if (Math.Abs(value) < Epsilon)
                _items.Remove(index);
            else
                _items[index] = value;
        }
    }

    public static SparseVector FromDense(IReadOnlyList<double> values)
    {
        ArgumentNullException.ThrowIfNull(values);
        SparseVector vector = new((uint)values.Count);

        for (int i = 0; i < values.Count; i++)
        {
            if (Math.Abs(values[i]) >= Epsilon)
                vector._items[(uint)i] = values[i];
        }

        return vector;
    }

    public double Dot(SparseVector other)
    {
        ArgumentNullException.ThrowIfNull(other);

        if (Size != other.Size)
            throw new ArgumentException($"Размерности векторов должны совпадать: {Size} и {other.Size}.");

        SparseVector smaller = _items.Count <= other._items.Count ? this : other;
        SparseVector larger = ReferenceEquals(smaller, this) ? other : this;
        double result = 0.0;

        foreach ((uint index, double value) in smaller._items)
        {
            if (larger._items.TryGetValue(index, out double otherValue))
                result += value * otherValue;
        }

        return result;
    }

    public double Norm()
    {
        double sum = 0.0;

        foreach (double value in _items.Values)
            sum += value * value;

        return Math.Sqrt(sum);
    }

    public double CosineSimilarity(SparseVector other)
    {
        double leftNorm = Norm();
        double rightNorm = other.Norm();

        if (leftNorm < Epsilon || rightNorm < Epsilon)
            return 0.0;

        return Dot(other) / (leftNorm * rightNorm);
    }

    public static SparseVector operator +(SparseVector left, SparseVector right) =>
        Combine(left, right, static (a, b) => a + b);

    public static SparseVector operator -(SparseVector left, SparseVector right) =>
        Combine(left, right, static (a, b) => a - b);

    public static SparseVector operator -(SparseVector value) => Scale(value, -1.0);

    public static SparseVector operator *(SparseVector value, double scalar) => Scale(value, scalar);

    public static SparseVector operator *(double scalar, SparseVector value) => Scale(value, scalar);

    public SparseVector Hadamard(SparseVector other)
    {
        ArgumentNullException.ThrowIfNull(other);

        if (Size != other.Size)
            throw new ArgumentException($"Размерности векторов должны совпадать: {Size} и {other.Size}.");

        SparseVector smaller = _items.Count <= other._items.Count ? this : other;
        SparseVector larger = ReferenceEquals(smaller, this) ? other : this;
        SparseVector result = new(Size);

        foreach ((uint index, double value) in smaller._items)
        {
            if (larger._items.TryGetValue(index, out double otherValue))
                result[index] = value * otherValue;
        }

        return result;
    }

    public (uint[] Indices, double[] Values) ToCompressed()
    {
        uint[] indices = new uint[_items.Count];
        double[] values = new double[_items.Count];
        int position = 0;

        foreach ((uint index, double value) in _items)
        {
            indices[position] = index;
            values[position] = value;
            position++;
        }

        return (indices, values);
    }

    public double[] ToDense()
    {
        double[] dense = new double[Size];

        foreach ((uint index, double value) in _items)
            dense[index] = value;

        return dense;
    }

    private static SparseVector Combine(SparseVector left, SparseVector right, Func<double, double, double> operation)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        if (left.Size != right.Size)
            throw new ArgumentException($"Размерности векторов должны совпадать: {left.Size} и {right.Size}.");

        SparseVector result = new(left.Size);

        foreach ((uint index, double value) in left._items)
            result[index] = operation(value, right._items.GetValueOrDefault(index));

        foreach ((uint index, double value) in right._items)
        {
            if (!left._items.ContainsKey(index))
                result[index] = operation(0.0, value);
        }

        return result;
    }

    private static SparseVector Scale(SparseVector value, double scalar)
    {
        ArgumentNullException.ThrowIfNull(value);
        SparseVector result = new(value.Size);

        foreach ((uint index, double item) in value._items)
            result[index] = item * scalar;

        return result;
    }

    public override string ToString() =>
        $"SparseVector (Size: {Size}, NNZ: {NonZeros})";
}
