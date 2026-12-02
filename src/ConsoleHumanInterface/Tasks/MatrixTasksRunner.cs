using System.Globalization;
using DataStructures;
using DataStructures.Matrices;

namespace ConsoleHumanInterface.Tasks;

internal static class MatrixTasksRunner
{
    public static void RunArithmetic()
    {
        DenseMatrix left = ReadMatrix("первой");
        DenseMatrix right = ReadMatrix("второй");

        Console.WriteLine($"\nA =\n{left}");

        if (left.Rows == right.Rows && left.Columns == right.Columns)
        {
            Console.WriteLine($"\nB =\n{right}");
            Console.WriteLine($"\nA + B =\n{left + right}");
            Console.WriteLine($"\nA - B =\n{left - right}");
        }
        else
        {
            Console.WriteLine("\nРазмеры матриц не совпадают, сложение и вычитание недоступны.");
        }

        if (left.Columns == right.Rows)
            Console.WriteLine($"\nA * B =\n{left * right}");
        else
            Console.WriteLine("\nПроизведение A * B недоступно: число столбцов A должно равняться числу строк B.");
    }

    public static void RunTranspose()
    {
        DenseMatrix matrix = ReadMatrix("матрицы");
        Console.WriteLine($"\nA =\n{matrix}");
        Console.WriteLine($"\nТранспонированная A^T =\n{matrix.Transpose()}");
    }

    public static void RunDeterminant()
    {
        while (true)
        {
            DenseMatrix matrix = ReadMatrix("квадратной матрицы");

            if (!matrix.IsSquare)
            {
                Console.WriteLine("Матрица должна быть квадратной. Повторите ввод.");
                continue;
            }

            Console.WriteLine($"\nA =\n{matrix}");
            Console.WriteLine($"\nОпределитель = {matrix.Determinant():0.####}");
            return;
        }
    }

    public static void RunCosine()
    {
        MyArray<int> left = ConsoleInput.ReadIntArray("Введите первый вектор через пробел: ");
        MyArray<int> right = ConsoleInput.ReadIntArray("Введите второй вектор через пробел: ");

        if (left.Length != right.Length)
        {
            Console.WriteLine("Размерности векторов должны совпадать.");
            return;
        }

        double cosine = DenseMatrix.CosineSimilarity(
            left.Select(value => (double)value).ToArray(),
            right.Select(value => (double)value).ToArray());

        Console.WriteLine($"Косинусное сходство: {cosine:F6}");
    }

    private static DenseMatrix ReadMatrix(string name)
    {
        int rows = ReadPositiveInt($"Введите число строк {name} матрицы: ");
        int columns = ReadPositiveInt($"Введите число столбцов {name} матрицы: ");

        while (true)
        {
            Console.Write($"Введите {rows * columns} элементов {name} матрицы (по строкам, через пробел): ");
            string line = Console.ReadLine() ?? string.Empty;
            string[] parts = line.Split([' ', ',', ';'], StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length != rows * columns)
            {
                Console.WriteLine($"Нужно ровно {rows * columns} чисел.");
                continue;
            }

            double[,] data = new double[rows, columns];
            bool parsed = true;

            for (int i = 0; i < parts.Length; i++)
            {
                if (!double.TryParse(parts[i], NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
                {
                    parsed = false;
                    break;
                }

                data[i / columns, i % columns] = value;
            }

            if (parsed)
                return new DenseMatrix(data);

            Console.WriteLine("Все элементы должны быть числами (разделитель - точка).");
        }
    }

    private static int ReadPositiveInt(string prompt)
    {
        while (true)
        {
            if (ConsoleInput.TryReadInt(prompt, out int value) && value > 0)
                return value;

            Console.WriteLine("Введите положительное целое число.");
        }
    }
}
