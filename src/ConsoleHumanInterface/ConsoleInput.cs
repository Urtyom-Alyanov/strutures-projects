using DataStructures;

namespace ConsoleHumanInterface;

internal static class ConsoleInput
{
    public static string ReadLine(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine() ?? string.Empty;
    }

    public static bool TryReadInt(string prompt, out int value)
    {
        Console.Write(prompt);
        return int.TryParse(Console.ReadLine(), out value);
    }

    public static bool TryReadUInt(string prompt, out uint value)
    {
        Console.Write(prompt);
        return uint.TryParse(Console.ReadLine(), out value);
    }

    public static MyArray<int> ReadIntArray(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? line = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(line))
                return new MyArray<int>();

            string[] parts = line.Split([' ', ',', ';'], StringSplitOptions.RemoveEmptyEntries);
            int[] values = new int[parts.Length];
            bool parsed = true;

            for (int i = 0; i < parts.Length; i++)
            {
                if (!int.TryParse(parts[i], out values[i]))
                {
                    parsed = false;
                    break;
                }
            }

            if (parsed)
                return new MyArray<int>(values);

            Console.WriteLine("Все элементы должны быть целыми числами. Повторите ввод.");
        }
    }
}
