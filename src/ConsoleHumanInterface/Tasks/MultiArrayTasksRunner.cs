using DataStructures;

namespace ConsoleHumanInterface.Tasks;

internal static class MultiArrayTasksRunner
{
    public static void RunArithmetic()
    {
        string dimensionsLine = ConsoleInput.ReadLine("Введите размеры массива через пробел (например, 2 3): ");
        int[] lengths = ParseLengths(dimensionsLine);

        if (lengths.Length == 0)
        {
            Console.WriteLine("Нужны положительные размеры через пробел.");
            return;
        }

        int total = lengths.Aggregate(1, (acc, value) => acc * value);
        int[] leftValues = ReadValues("первого", total);
        int[] rightValues = ReadValues("второго", total);

        MultiArray<int> left = new(lengths, leftValues);
        MultiArray<int> right = new(lengths, rightValues);

        Console.WriteLine($"\nA = {left}");
        Console.WriteLine($"B = {right}");
        Console.WriteLine($"\nA + B = {left + right}");
        Console.WriteLine($"A - B = {left - right}");
        Console.WriteLine($"A * B (поэлементно) = {left * right}");
        Console.WriteLine($"A * 2 = {left * 2}");
        Console.WriteLine($"Сумма элементов A = {left.Sum()}");
    }

    private static int[] ParseLengths(string line)
    {
        string[] parts = line.Split([' ', ',', ';', 'x', '*'], StringSplitOptions.RemoveEmptyEntries);
        int[] lengths = new int[parts.Length];

        for (int i = 0; i < parts.Length; i++)
        {
            if (!int.TryParse(parts[i], out lengths[i]) || lengths[i] <= 0)
                return [];
        }

        return lengths;
    }

    private static int[] ReadValues(string name, int total)
    {
        while (true)
        {
            Console.Write($"Введите {total} элементов {name} массива через пробел: ");
            string line = Console.ReadLine() ?? string.Empty;
            string[] parts = line.Split([' ', ',', ';'], StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length != total)
            {
                Console.WriteLine($"Нужно ровно {total} чисел.");
                continue;
            }

            int[] values = new int[total];
            bool parsed = true;

            for (int i = 0; i < total; i++)
            {
                if (!int.TryParse(parts[i], out values[i]))
                {
                    parsed = false;
                    break;
                }
            }

            if (parsed)
                return values;

            Console.WriteLine("Все элементы должны быть целыми числами.");
        }
    }
}
