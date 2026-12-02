using Stacking;

namespace ConsoleHumanInterface.Tasks;

internal static class StackTasksRunner
{
    public static void RunPalindrome()
    {
        string text = ConsoleInput.ReadLine("Введите строку для проверки: ");
        bool result = StackTasks.IsPalindrome(text);
        Console.WriteLine(result ? "Это палиндром." : "Это не палиндром.");
    }

    public static void RunRpn()
    {
        Console.WriteLine("Введите выражение в обратной польской записи (числа и операторы + - * / через пробел).");
        string expr = ConsoleInput.ReadLine("Пример: 3 4 + 2 *: ");
        double result = StackTasks.EvaluateRPN(expr);
        Console.WriteLine($"Результат: {result}");
    }
}
