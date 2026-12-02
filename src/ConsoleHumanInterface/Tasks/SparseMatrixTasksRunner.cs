using System.Globalization;
using TfIdf.Matrix;

namespace ConsoleHumanInterface.Tasks;

internal static class SparseMatrixTasksRunner
{
    public static void RunArithmetic()
    {
        SparseMatrix left = SparseMatrix.FromDense(new double[,]
        {
            { 1, 0, 2 },
            { 0, 0, 3 },
            { 4, 5, 0 }
        });

        SparseMatrix right = SparseMatrix.FromDense(new double[,]
        {
            { 0, 1, 0 },
            { 2, 0, 0 },
            { 0, 0, 6 }
        });

        Console.WriteLine($"A =\n{ToText(left)}");
        Console.WriteLine($"B =\n{ToText(right)}");
        Console.WriteLine($"\nA + B =\n{ToText(left + right)}");
        Console.WriteLine($"\nA - B =\n{ToText(left - right)}");
        Console.WriteLine($"\nA * B =\n{ToText(left * right)}");
        Console.WriteLine($"\nA^T =\n{ToText(left.Transpose())}");
        Console.WriteLine($"\n2 * A =\n{ToText(left * 2)}");

        SymmetricSparseMatrix symmetricLeft = SymmetricSparseMatrix.FromDense(new double[,]
        {
            { 1, 2, 0 },
            { 2, 3, 0 },
            { 0, 0, 4 }
        });

        SymmetricSparseMatrix symmetricRight = SymmetricSparseMatrix.FromDense(new double[,]
        {
            { 0, 1, 0 },
            { 1, 0, 0 },
            { 0, 0, 2 }
        });

        Console.WriteLine($"\nСимметричная A + B =\n{ToText((symmetricLeft + symmetricRight).ToDense())}");
        Console.WriteLine($"\nСимметричная A * B =\n{ToText((symmetricLeft * symmetricRight).ToDense())}");

        SparseVector vectorLeft = SparseVector.FromDense([1, 0, 3, 0]);
        SparseVector vectorRight = SparseVector.FromDense([0, 2, 3, 4]);

        Console.WriteLine($"\nВектор a: {vectorLeft}");
        Console.WriteLine($"Вектор b: {vectorRight}");
        Console.WriteLine($"a + b: {vectorLeft + vectorRight}");
        Console.WriteLine($"a - b: {vectorLeft - vectorRight}");
        Console.WriteLine($"a * b (поэлементно): {vectorLeft.Hadamard(vectorRight)}");
        Console.WriteLine($"2 * a: {vectorLeft * 2}");
        Console.WriteLine($"Скалярное произведение: {vectorLeft.Dot(vectorRight)}");
        Console.WriteLine($"Косинусное сходство: {vectorLeft.CosineSimilarity(vectorRight):F6}");
        Console.WriteLine($"CSR-вектор a: значения [{string.Join(", ", vectorLeft.ToCompressed().Values)}], " +
                          $"индексы [{string.Join(", ", vectorLeft.ToCompressed().Indices)}]");
    }

    private static string ToText(SparseMatrix matrix) => ToText(matrix.ToDense());

    private static string ToText(double[,] matrix)
    {
        int rows = matrix.GetLength(0);
        int columns = matrix.GetLength(1);
        string[] lines = new string[rows];

        for (int i = 0; i < rows; i++)
        {
            string[] values = new string[columns];

            for (int j = 0; j < columns; j++)
                values[j] = matrix[i, j].ToString("0.##", CultureInfo.InvariantCulture);

            lines[i] = $"[{string.Join(", ", values)}]";
        }

        return string.Join(Environment.NewLine, lines);
    }
}
