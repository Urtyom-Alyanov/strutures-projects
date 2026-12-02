using DataStructures;

namespace ConsoleHumanInterface.Tasks;

internal static class ArrayTasksRunner
{
    public static void RunArithmetic()
    {
        MyArray<int> left = ConsoleInput.ReadIntArray("Введите первый массив через пробел: ");
        MyArray<int> right = ConsoleInput.ReadIntArray("Введите второй массив через пробел: ");

        Console.WriteLine($"A = {left}");
        Console.WriteLine($"B = {right}");

        if (left.Length == right.Length)
        {
            Console.WriteLine($"A + B = {left + right}");
            Console.WriteLine($"A - B = {left - right}");
            Console.WriteLine($"A * B = {left * right}");
        }
        else
        {
            Console.WriteLine("Для поэлементных операций длины массивов должны совпадать.");
        }

        Console.WriteLine(ConsoleInput.TryReadInt("Введите скаляр для умножения: ", out int scalar)
            ? $"A * {scalar} = {left * scalar}"
            : "Скаляр не является целым числом.");
    }
}
