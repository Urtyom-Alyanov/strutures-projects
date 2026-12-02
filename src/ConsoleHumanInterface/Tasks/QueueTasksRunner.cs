using Queue;

namespace ConsoleHumanInterface.Tasks;

internal static class QueueTasksRunner
{
    public static void RunSimulator()
    {
        if (!ConsoleInput.TryReadUInt("Введите ёмкость кольцевого буфера: ", out uint capacity))
        {
            Console.WriteLine("Неверное число.");
            return;
        }

        if (!ConsoleInput.TryReadUInt("Введите общее количество задач для генерации: ", out uint total))
        {
            Console.WriteLine("Неверное число.");
            return;
        }

        BufferSimulator.Simulate(capacity, total);
    }
}
