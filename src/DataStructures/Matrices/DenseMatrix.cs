using System.Globalization;
using System.Text;

namespace DataStructures.Matrices;

public sealed class DenseMatrix
{
    private const double Epsilon = 1e-12;

    private readonly double[,] _data;

    public DenseMatrix(int rows, int columns)
    {
        if (rows < 0)
            throw new ArgumentOutOfRangeException(nameof(rows));

        if (columns < 0)
            throw new ArgumentOutOfRangeException(nameof(columns));

        _data = new double[rows, columns];
    }

    public DenseMatrix(double[,] data)
    {
        ArgumentNullException.ThrowIfNull(data);
        _data = (double[,])data.Clone();
    }

    public int Rows => _data.GetLength(0);

    public int Columns => _data.GetLength(1);

    public bool IsSquare => Rows == Columns;

    public double this[int row, int column]
    {
        get
        {
            ValidateIndex(row, column);
            return _data[row, column];
        }
        set
        {
            ValidateIndex(row, column);
            _data[row, column] = value;
        }
    }

    public static DenseMatrix Identity(int size)
    {
        DenseMatrix identity = new(size, size);

        for (int i = 0; i < size; i++)
            identity._data[i, i] = 1.0;

        return identity;
    }

    public static DenseMatrix operator +(DenseMatrix left, DenseMatrix right)
    {
        EnsureSameShape(left, right);
        DenseMatrix result = new(left.Rows, left.Columns);

        for (int i = 0; i < left.Rows; i++)
        {
            for (int j = 0; j < left.Columns; j++)
                result._data[i, j] = left._data[i, j] + right._data[i, j];
        }

        return result;
    }

    public static DenseMatrix operator -(DenseMatrix left, DenseMatrix right)
    {
        EnsureSameShape(left, right);
        DenseMatrix result = new(left.Rows, left.Columns);

        for (int i = 0; i < left.Rows; i++)
        {
            for (int j = 0; j < left.Columns; j++)
                result._data[i, j] = left._data[i, j] - right._data[i, j];
        }

        return result;
    }

    public static DenseMatrix operator -(DenseMatrix value)
    {
        ArgumentNullException.ThrowIfNull(value);
        DenseMatrix result = new(value.Rows, value.Columns);

        for (int i = 0; i < value.Rows; i++)
        {
            for (int j = 0; j < value.Columns; j++)
                result._data[i, j] = -value._data[i, j];
        }

        return result;
    }

    public static DenseMatrix operator *(DenseMatrix left, DenseMatrix right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        if (left.Columns != right.Rows)
            throw new ArgumentException($"Число столбцов левой матрицы ({left.Columns}) должно совпадать с числом строк правой ({right.Rows}).");

        DenseMatrix result = new(left.Rows, right.Columns);

        for (int i = 0; i < left.Rows; i++)
        {
            for (int k = 0; k < left.Columns; k++)
            {
                double value = left._data[i, k];

                if (Math.Abs(value) < Epsilon)
                    continue;

                for (int j = 0; j < right.Columns; j++)
                    result._data[i, j] += value * right._data[k, j];
            }
        }

        return result;
    }

    public static DenseMatrix operator *(DenseMatrix matrix, double scalar)
    {
        ArgumentNullException.ThrowIfNull(matrix);
        DenseMatrix result = new(matrix.Rows, matrix.Columns);

        for (int i = 0; i < matrix.Rows; i++)
        {
            for (int j = 0; j < matrix.Columns; j++)
                result._data[i, j] = matrix._data[i, j] * scalar;
        }

        return result;
    }

    public static DenseMatrix operator *(double scalar, DenseMatrix matrix) => matrix * scalar;

    public DenseMatrix Transpose()
    {
        DenseMatrix result = new(Columns, Rows);

        for (int i = 0; i < Rows; i++)
        {
            for (int j = 0; j < Columns; j++)
                result._data[j, i] = _data[i, j];
        }

        return result;
    }

    public double Determinant()
    {
        if (!IsSquare)
            throw new InvalidOperationException("Определитель существует только для квадратной матрицы.");

        int n = Rows;

        if (n == 0)
            return 1.0;

        double[,] work = (double[,])_data.Clone();
        double determinant = 1.0;

        for (int column = 0; column < n; column++)
        {
            int pivotRow = column;

            for (int row = column + 1; row < n; row++)
            {
                if (Math.Abs(work[row, column]) > Math.Abs(work[pivotRow, column]))
                    pivotRow = row;
            }

            if (Math.Abs(work[pivotRow, column]) < Epsilon)
                return 0.0;

            if (pivotRow != column)
            {
                for (int k = 0; k < n; k++)
                    (work[column, k], work[pivotRow, k]) = (work[pivotRow, k], work[column, k]);

                determinant = -determinant;
            }

            double pivot = work[column, column];
            determinant *= pivot;

            for (int row = column + 1; row < n; row++)
            {
                double factor = work[row, column] / pivot;

                for (int k = column; k < n; k++)
                    work[row, k] -= factor * work[column, k];
            }
        }

        return determinant;
    }

    public static double CosineSimilarity(IReadOnlyList<double> left, IReadOnlyList<double> right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        if (left.Count != right.Count)
            throw new ArgumentException("Размерности векторов должны совпадать.");

        double dot = 0.0;
        double leftNorm = 0.0;
        double rightNorm = 0.0;

        for (int i = 0; i < left.Count; i++)
        {
            dot += left[i] * right[i];
            leftNorm += left[i] * left[i];
            rightNorm += right[i] * right[i];
        }

        if (leftNorm < Epsilon || rightNorm < Epsilon)
            return 0.0;

        return dot / (Math.Sqrt(leftNorm) * Math.Sqrt(rightNorm));
    }

    public double[,] ToArray() => (double[,])_data.Clone();

    public override string ToString()
    {
        StringBuilder builder = new();

        for (int i = 0; i < Rows; i++)
        {
            builder.Append('[');

            for (int j = 0; j < Columns; j++)
            {
                if (j > 0)
                    builder.Append(", ");

                builder.Append(_data[i, j].ToString("0.####", CultureInfo.InvariantCulture));
            }

            builder.Append(']');

            if (i < Rows - 1)
                builder.AppendLine();
        }

        return builder.ToString();
    }

    private void ValidateIndex(int row, int column)
    {
        if ((uint)row >= (uint)Rows)
            throw new IndexOutOfRangeException($"Индекс строки {row} выходит за границы ({Rows}).");

        if ((uint)column >= (uint)Columns)
            throw new IndexOutOfRangeException($"Индекс столбца {column} выходит за границы ({Columns}).");
    }

    private static void EnsureSameShape(DenseMatrix left, DenseMatrix right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        if (left.Rows != right.Rows || left.Columns != right.Columns)
            throw new ArgumentException($"Размеры матриц должны совпадать: {left.Rows}x{left.Columns} и {right.Rows}x{right.Columns}.");
    }
}
