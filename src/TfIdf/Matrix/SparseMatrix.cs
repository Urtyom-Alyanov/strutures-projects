namespace TfIdf.Matrix;

/// <summary>
/// Формат разреженной матрицы COO
/// </summary>
public record SparseMatrixCOO
{
    public uint[] RowIdx;
    public uint[] ColIdx;
    public double[] Values;
    public uint Rows;
    public uint Cols;
}

/// <summary>
/// Разреженная матрица, хранящаяся в формате сжатых строк (CSR)
/// </summary>
public class SparseMatrix
{
    public double[] Values { get; }
    public uint[] ColIndices { get; }
    public uint[] RowPtr { get; }
    public uint Rows { get; }
    public uint Cols { get; }
    public uint NonZeros => (uint)Values.Length;
    
    public SparseMatrix(double[] values, uint[] colIndices, uint[] rowPtr, uint rows, uint cols)
    {
        Values = values ?? throw new ArgumentNullException(nameof(values));
        ColIndices = colIndices ?? throw new ArgumentNullException(nameof(colIndices));
        RowPtr = rowPtr ?? throw new ArgumentNullException(nameof(rowPtr));
        Rows = rows;
        Cols = cols;
    }
    
    /// <summary>
    /// Преобразовать формат плотной матрицы в разреженную
    /// </summary>
    /// <param name="matrix">Плотная матрица</param>
    /// <returns>Разреженная</returns>
    public static SparseMatrix FromDense(double[,] matrix)
    {
        uint rows = (uint)matrix.GetLength(0);
        uint cols = (uint)matrix.GetLength(1);

        var values = new System.Collections.Generic.List<double>();
        var colIndices = new System.Collections.Generic.List<uint>();
        var rowPtr = new uint[rows + 1];

        for (uint i = 0; i < rows; i++)
        {
            for (uint j = 0; j < cols; j++)
            {
                double val = matrix[i, j];
                if (val != 0.0)
                {
                    values.Add(val);
                    colIndices.Add(j);
                }
            }
            rowPtr[i + 1] = (uint)values.Count;
        }

        return new SparseMatrix(values.ToArray(), colIndices.ToArray(), rowPtr, rows, cols);
    }
    
    /// <summary>
    /// Преобразовать разреженную матрицу из формата COO в CSR
    /// </summary>
    /// <param name="coo">Матрица формата COO</param>
    /// <returns>Матрица формата CSR</returns>
    public static SparseMatrix FromCoo(SparseMatrixCOO coo)
    {
        int nnz = coo.Values.Length;
        var triplets = new (uint Row, uint Col, double Val)[nnz];
        
        for (int i = 0; i < nnz; i++)
        {
            triplets[i] = (coo.RowIdx[i], coo.ColIdx[i], coo.Values[i]);
        }

        Array.Sort(triplets, (a, b) => 
        {
            int cmp = a.Row.CompareTo(b.Row);
            return cmp != 0 ? cmp : a.Col.CompareTo(b.Col);
        });

        var csrValues = new double[nnz];
        var csrCols = new uint[nnz];
        var rowPtr = new uint[coo.Rows + 1];

        for (int i = 0; i < nnz; i++)
        {
            rowPtr[triplets[i].Row + 1]++;
            csrValues[i] = triplets[i].Val;
            csrCols[i] = triplets[i].Col;
        }

        for (int i = 0; i < coo.Rows; i++)
        {
            rowPtr[i + 1] += rowPtr[i];
        }

        return new SparseMatrix(csrValues, csrCols, rowPtr, coo.Rows, coo.Cols);
    }
    
    public static SparseMatrix operator +(SparseMatrix left, SparseMatrix right) =>
        Combine(left, right, static (a, b) => a + b);

    public static SparseMatrix operator -(SparseMatrix left, SparseMatrix right) =>
        Combine(left, right, static (a, b) => a - b);

    public static SparseMatrix operator -(SparseMatrix value) => Scale(value, -1.0);

    public static SparseMatrix operator *(SparseMatrix value, double scalar) => Scale(value, scalar);

    public static SparseMatrix operator *(double scalar, SparseMatrix value) => Scale(value, scalar);

    public static SparseMatrix operator *(SparseMatrix left, SparseMatrix right) => Multiply(left, right);

    /// <summary>
    /// Транспонирование разреженной матрицы
    /// </summary>
    /// <returns>Транспонированная матрица</returns>
    public SparseMatrix Transpose()
    {
        uint[] columnCounts = new uint[Cols];

        foreach (uint column in ColIndices)
            columnCounts[column]++;

        uint[] rowPtr = new uint[Cols + 1];

        for (uint i = 0; i < Cols; i++)
            rowPtr[i + 1] = rowPtr[i] + columnCounts[i];

        uint[] next = (uint[])rowPtr.Clone();
        double[] values = new double[Values.Length];
        uint[] colIndices = new uint[Values.Length];

        for (uint row = 0; row < Rows; row++)
        {
            for (uint i = RowPtr[row]; i < RowPtr[row + 1]; i++)
            {
                uint column = ColIndices[i];
                uint position = next[column]++;
                values[position] = Values[i];
                colIndices[position] = row;
            }
        }

        return new SparseMatrix(values, colIndices, rowPtr, Cols, Rows);
    }

    public static SparseMatrix Multiply(SparseMatrix left, SparseMatrix right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        if (left.Cols != right.Rows)
            throw new ArgumentException(
                $"Число столбцов левой матрицы ({left.Cols}) должно совпадать с числом строк правой ({right.Rows}).");

        List<(uint Row, uint Col, double Value)> entries = [];

        for (uint row = 0; row < left.Rows; row++)
        {
            Dictionary<uint, double> accumulator = [];

            for (uint i = left.RowPtr[row]; i < left.RowPtr[row + 1]; i++)
            {
                uint shared = left.ColIndices[i];

                for (uint j = right.RowPtr[shared]; j < right.RowPtr[shared + 1]; j++)
                {
                    uint column = right.ColIndices[j];
                    accumulator[column] = accumulator.GetValueOrDefault(column) + left.Values[i] * right.Values[j];
                }
            }

            foreach ((uint column, double value) in accumulator)
                entries.Add((row, column, value));
        }

        return Build(left.Rows, right.Cols, entries);
    }

    /// <summary>
    /// Доступ к элементу матрицы по индексам <paramref name="row"/> и <paramref name="col"/>
    /// </summary>
    /// <param name="row">Строка</param>
    /// <param name="col">Столбец</param>
    /// <exception cref="IndexOutOfRangeException">Индекс за пределами матрицы</exception>
    public double this[uint row, uint col]
    {
        get
        {
            if (row >= Rows || col >= Cols)
                throw new IndexOutOfRangeException("Индекс за пределами матрицы.");

            uint start = RowPtr[row];
            uint end = RowPtr[row + 1];

            for (uint i = start; i < end; i++)
            {
                if (ColIndices[i] == col)
                    return Values[i];
            }
            return 0.0;
        }
    }
    
    /// <summary>
    /// Умножение матрицы на вектор <paramref name="x"/>
    /// </summary>
    /// <param name="x">Вектор</param>
    /// <returns>Результат умножения</returns>
    /// <exception cref="ArgumentException">Длина вектора <paramref name="x"/> должна совпадать с количеством столбцов матрицы.</exception>
    public double[] Multiply(double[] x)
    {
        if (x.Length != Cols)
            throw new ArgumentException($"Длина вектора ({x.Length}) должна совпадать с количеством столбцов матрицы ({Cols}).");

        var y = new double[Rows];
        for (int i = 0; i < Rows; i++)
        {
            uint start = RowPtr[i];
            uint end = RowPtr[i + 1];
            double sum = 0.0;

            for (uint j = start; j < end; j++)
            {
                sum += Values[j] * x[ColIndices[j]];
            }
            y[i] = sum;
        }
        return y;
    }
    
    /// <summary>
    /// Возвращает строку матрицы как разреженный вектор
    /// </summary>
    /// <param name="row">Индекс строки</param>
    /// <returns>Разреженный вектор</returns>
    public SparseVector GetRow(uint row)
    {
        if (row >= Rows)
            throw new IndexOutOfRangeException("Индекс строки за пределами матрицы.");

        SparseVector result = new(Cols);
        uint start = RowPtr[row];
        uint end = RowPtr[row + 1];

        for (uint i = start; i < end; i++)
            result[ColIndices[i]] = Values[i];

        return result;
    }

    /// <summary>
    /// Преобразует матрицу в "плотную"
    /// </summary>
    /// <returns>Плотный формат матрицы</returns>
    public double[,] ToDense()
    {
        var dense = new double[Rows, Cols];
        for (int i = 0; i < Rows; i++)
        {   
            uint start = RowPtr[i];
            uint end = RowPtr[i + 1];
            for (uint j = start; j < end; j++)
            {
                dense[i, ColIndices[j]] = Values[j];
            }
        }
        return dense;
    }
    
    private static SparseMatrix Combine(
        SparseMatrix left,
        SparseMatrix right,
        Func<double, double, double> operation)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        if (left.Rows != right.Rows || left.Cols != right.Cols)
            throw new ArgumentException("Размерности матриц должны совпадать.");

        Dictionary<(uint Row, uint Col), double> accumulator = [];

        for (uint row = 0; row < left.Rows; row++)
        {
            for (uint i = left.RowPtr[row]; i < left.RowPtr[row + 1]; i++)
            {
                var key = (row, left.ColIndices[i]);
                accumulator[key] = operation(left.Values[i], accumulator.GetValueOrDefault(key));
            }
        }

        for (uint row = 0; row < right.Rows; row++)
        {
            for (uint i = right.RowPtr[row]; i < right.RowPtr[row + 1]; i++)
            {
                var key = (row, right.ColIndices[i]);
                accumulator[key] = operation(accumulator.GetValueOrDefault(key), right.Values[i]);
            }
        }

        List<(uint Row, uint Col, double Value)> entries =
            accumulator.Select(item => (item.Key.Row, item.Key.Col, item.Value)).ToList();

        return Build(left.Rows, left.Cols, entries);
    }

    private static SparseMatrix Scale(SparseMatrix value, double scalar)
    {
        ArgumentNullException.ThrowIfNull(value);
        double[] values = new double[value.Values.Length];

        for (int i = 0; i < values.Length; i++)
            values[i] = value.Values[i] * scalar;

        return new SparseMatrix(values, (uint[])value.ColIndices.Clone(), (uint[])value.RowPtr.Clone(), value.Rows, value.Cols);
    }

    private static SparseMatrix Build(
        uint rows,
        uint cols,
        IEnumerable<(uint Row, uint Col, double Value)> entries)
    {
        const double epsilon = 1e-12;

        List<(uint Row, uint Col, double Value)> sorted = entries
            .Where(entry => Math.Abs(entry.Value) >= epsilon)
            .OrderBy(entry => entry.Row)
            .ThenBy(entry => entry.Col)
            .ToList();

        double[] values = new double[sorted.Count];
        uint[] colIndices = new uint[sorted.Count];
        uint[] rowPtr = new uint[rows + 1];

        for (int i = 0; i < sorted.Count; i++)
        {
            values[i] = sorted[i].Value;
            colIndices[i] = sorted[i].Col;
            rowPtr[sorted[i].Row + 1]++;
        }

        for (uint i = 0; i < rows; i++)
            rowPtr[i + 1] += rowPtr[i];

        return new SparseMatrix(values, colIndices, rowPtr, rows, cols);
    }

    public override string ToString()
    {
        return $"SparseMatrix (Rows: {Rows}, Cols: {Cols}, NNZ: {NonZeros})\n" +
               $"  Values:      [{string.Join(", ", Values)}]\n" +
               $"  ColIndices:  [{string.Join(", ", ColIndices)}]\n" +
               $"  RowPtr:      [{string.Join(", ", RowPtr)}]";
    }
}