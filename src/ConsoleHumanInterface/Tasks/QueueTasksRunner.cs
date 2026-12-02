using DataStructures;
using Queue;

namespace ConsoleHumanInterface.Tasks;

internal static class QueueTasksRunner
{
    public static void RunSimulator()
    {
        if (!ConsoleInput.TryReadUInt("Введите ёмкость кольцевого буфера: ", out uint capacity) ||
            !ConsoleInput.TryReadUInt("Введите общее количество задач для генерации: ", out uint total))
        {
            Console.WriteLine("Неверное число.");
            return;
        }

        BufferSimulator.Simulate(capacity, total);
    }

    public static void RunDeque()
    {
        MyArray<int> values = ConsoleInput.ReadIntArray("Введите элементы дека через пробел: ");
        BufferDeQueue<int> deque = new();

        foreach (int value in values)
            deque.PushBack(value);

        Console.WriteLine($"Размер дека: {deque.Size}");

        if (!deque.IsEmpty())
        {
            Console.WriteLine($"Передний элемент: {deque.PeekFront()}");
            Console.WriteLine($"Задний элемент: {deque.PeekBack()}");
        }

        Console.Write("Извлечение с двух концов: ");

        while (!deque.IsEmpty())
        {
            Console.Write(deque.PopFront());

            if (!deque.IsEmpty())
                Console.Write(", " + deque.PopBack());

            if (!deque.IsEmpty())
                Console.Write(", ");
        }

        Console.WriteLine();
    }

    public static void RunDistribution()
    {
        MyArray<int> values = ConsoleInput.ReadIntArray("Введите элементы через пробел: ");

        (List<int> even, List<int> odd) = QueueTasks.DistributeByCondition(values, value => value % 2 == 0);

        Console.WriteLine($"Чётные: [{string.Join(", ", even)}]");
        Console.WriteLine($"Нечётные: [{string.Join(", ", odd)}]");
    }

    public static void RunSlidingWindow()
    {
        MyArray<int> values = ConsoleInput.ReadIntArray("Введите элементы через пробел: ");

        if (!ConsoleInput.TryReadInt("Введите размер окна: ", out int windowSize))
        {
            Console.WriteLine("Размер окна должен быть целым числом.");
            return;
        }

        SlidingWindow.FindMinMaxSlidingWindow(values.ToArray(), windowSize, out int[] minima, out int[] maxima);

        if (minima.Length == 0)
        {
            Console.WriteLine("Некорректный размер окна.");
            return;
        }

        Console.WriteLine($"Минимумы по окнам: [{string.Join(", ", minima)}]");
        Console.WriteLine($"Максимумы по окнам: [{string.Join(", ", maxima)}]");
    }
}
