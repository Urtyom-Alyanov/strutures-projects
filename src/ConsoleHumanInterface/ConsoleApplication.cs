using ConsoleHumanInterface.Tasks;

namespace ConsoleHumanInterface;

internal sealed class ConsoleApplication
{
    private readonly MenuItem[] _menuItems =
    [
        new("Стек: проверка палиндрома", StackTasksRunner.RunPalindrome),
        new("Стек: вычисление выражения в ОПЗ (RPN)", StackTasksRunner.RunRpn),
        new("Стек: проверка баланса скобок", StackTasksRunner.RunBrackets),
        new("Стек: вычисление префиксной записи", StackTasksRunner.RunPrefix),
        new("Стек: инфиксная запись в постфиксную", StackTasksRunner.RunInfixToPostfix),
        new("Стек: вычисление инфиксного выражения", StackTasksRunner.RunInfixEvaluation),
        new("Задача о двух стеклянных шариках", TwoEggsTasksRunner.Run),
        new("Очередь: симулятор кольцевого буфера", QueueTasksRunner.RunSimulator),
        new("Очередь: дек на массиве", QueueTasksRunner.RunDeque),
        new("Очередь: распределение по условию", QueueTasksRunner.RunDistribution),
        new("Очередь: минимум и максимум в скользящем окне", QueueTasksRunner.RunSlidingWindow),
        new("Сортировки и поиск (тест производительности)", SortsSearchTasksRunner.RunBenchmark),
        new("TF-IDF поиск по документам", TfIdfTasksRunner.RunSearch),
        new("TF-IDF: отчёт об эффективности", TfIdfTasksRunner.RunReport),
        new("Массив: арифметические операции", ArrayTasksRunner.RunArithmetic),
        new("Многомерный массив: арифметика", MultiArrayTasksRunner.RunArithmetic),
        new("Матрицы: сложение, вычитание, умножение", MatrixTasksRunner.RunArithmetic),
        new("Разреженные матрицы и векторы: арифметика", SparseMatrixTasksRunner.RunArithmetic),
        new("Матрица: транспонирование", MatrixTasksRunner.RunTranspose),
        new("Матрица: определитель", MatrixTasksRunner.RunDeterminant),
        new("Векторы: косинусное сходство", MatrixTasksRunner.RunCosine),
        new("Одночлен: умножение", MonomialTasksRunner.RunMultiply),
        new("Односвязный список: k-й элемент с конца", LinkedListTasksRunner.RunKthFromEnd),
        new("Односвязный список: дублирование значения", LinkedListTasksRunner.RunDuplicate),
        new("Односвязный список: объединение и разделение", LinkedListTasksRunner.RunMergeSplit),
        new("Односвязный список: равные соседние элементы", LinkedListTasksRunner.RunAdjacentPairs),
        new("Кольцевые списки", LinkedListTasksRunner.RunCircularLists),
        new("Большие целые числа: умножение", BigIntegerTasksRunner.RunMultiplication),
        new("Большие целые числа: деление и остаток", BigIntegerTasksRunner.RunDivision),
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
