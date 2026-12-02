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

    public static void RunBrackets()
    {
        string text = ConsoleInput.ReadLine("Введите строку со скобками: ");
        bool result = StackTasks.AreBracketsBalanced(text);
        Console.WriteLine(result ? "Скобки расставлены корректно." : "Скобки расставлены некорректно.");
    }

    public static void RunPrefix()
    {
        Console.WriteLine("Введите выражение в префиксной записи (операторы и числа через пробел).");
        string expr = ConsoleInput.ReadLine("Пример: + 3 * 4 2: ");
        double result = StackTasks.EvaluatePrefix(expr);
        Console.WriteLine($"Результат: {result}");
    }

    public static void RunInfixToPostfix()
    {
        string expr = ConsoleInput.ReadLine("Введите инфиксное выражение: ");
        Console.WriteLine($"Постфиксная запись: {StackTasks.InfixToPostfix(expr)}");
    }

    public static void RunInfixEvaluation()
    {
        string expr = ConsoleInput.ReadLine("Введите инфиксное выражение: ");
        double result = StackTasks.EvaluateInfix(expr);
        Console.WriteLine($"Результат: {result}");
    }
}
