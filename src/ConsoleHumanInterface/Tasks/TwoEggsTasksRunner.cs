using TwoBalls;

namespace ConsoleHumanInterface.Tasks;

internal static class TwoEggsTasksRunner
{
    public static void Run()
    {
        if (
            !ConsoleInput.TryReadInt("Введите общее количество этажей: ", out int floors) ||
            !ConsoleInput.TryReadInt("Введите критический этаж (этаж, с которого шарик разбивается): ", out int critical))
        {
            Console.WriteLine("Неверное число.");
            return;
        }

        int steps = TwoEggsProblem.FindMinSteps(floors);
        int foundFloor = TwoEggsProblem.FindCriticalFloor(floors, critical);
        Console.WriteLine($"Минимальное количество бросков в худшем случае: {steps}");
        Console.WriteLine($"Найденный критический этаж при поиске: {foundFloor}");
    }
}
