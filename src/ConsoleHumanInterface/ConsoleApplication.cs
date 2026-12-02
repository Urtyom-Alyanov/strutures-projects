using ConsoleHumanInterface.Tasks;

namespace ConsoleHumanInterface;

internal sealed class ConsoleApplication
{
    private readonly MenuItem[] _menuItems =
    [
        new("Стек: проверка палиндрома", StackTasksRunner.RunPalindrome),
        new("Стек: вычисление выражения в ОПЗ (RPN)", StackTasksRunner.RunRpn),
        new("Задача о двух стеклянных шариках", TwoEggsTasksRunner.Run),
        new("Очередь: симулятор кольцевого буфера", QueueTasksRunner.RunSimulator),
        new("Сортировки и поиск (тест производительности)", SortsSearchTasksRunner.RunBenchmark),
        new("TF-IDF поиск по документам", TfIdfTasksRunner.RunSearch),
        new("Массив: арифметические операции", ArrayTasksRunner.RunArithmetic),
        new("Односвязный список: k-й элемент с конца", LinkedListTasksRunner.RunKthFromEnd),
        new("Большие целые числа: умножение", BigIntegerTasksRunner.RunMultiplication),
        new("Многочлен: арифметика и деление", PolynomialTasksRunner.RunArithmetic)
    ];

    public void Run()
    {
        while (true)
        {
            Console.Clear();
            PrintMenu();
            Console.Write("\nВыберите пункт: ");

            string? choice = Console.ReadLine();
            Console.WriteLine();

            if (choice == "0")
                return;

            if (!int.TryParse(choice, out int index) || index < 1 || index > _menuItems.Length)
            {
                Console.WriteLine("Неверный выбор.");
            }
            else
            {
                try
                {
                    _menuItems[index - 1].Run();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }
            }

            Console.WriteLine("\nНажмите любую клавишу для возврата в меню...");
            Console.ReadKey();
        }
    }

    private void PrintMenu()
    {
        Console.WriteLine("=== Меню ===");

        for (int i = 0; i < _menuItems.Length; i++)
            Console.WriteLine($"{i + 1}) {_menuItems[i].Title}");

        Console.WriteLine("0) Выход");
    }
}
