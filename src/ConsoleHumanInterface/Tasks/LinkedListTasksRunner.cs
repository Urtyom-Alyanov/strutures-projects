using DataStructures;
using DataStructures.Lists;

namespace ConsoleHumanInterface.Tasks;

internal static class LinkedListTasksRunner
{
    public static void RunKthFromEnd()
    {
        MyArray<int> values = ConsoleInput.ReadIntArray("Введите элементы списка через пробел: ");
        SinglyLinkedList<int> list = new();

        foreach (int value in values)
            list.AddLast(value);

        Console.WriteLine($"Список: {list}");

        if (!ConsoleInput.TryReadInt("Введите k (номер с конца): ", out int k))
        {
            Console.WriteLine("k должно быть целым числом.");
            return;
        }

        Console.WriteLine(list.TryGetKthFromEnd(k, out int result)
            ? $"{k}-й элемент с конца: {result}"
            : $"Элемента с номером {k} с конца не существует.");
    }

    public static void RunDuplicate()
    {
        SinglyLinkedList<int> list = ReadList("Введите элементы списка через пробел: ");

        if (!ConsoleInput.TryReadInt("Введите значение для дублирования: ", out int value))
        {
            Console.WriteLine("Значение должно быть целым числом.");
            return;
        }

        Console.WriteLine($"Исходный список: {list}");
        int inserted = list.Duplicate(value);
        Console.WriteLine($"Вставлено копий: {inserted}");
        Console.WriteLine($"Результат: {list}");
    }

    public static void RunMergeSplit()
    {
        SinglyLinkedList<int> first = ReadList("Введите элементы первого списка через пробел: ");
        SinglyLinkedList<int> second = ReadList("Введите элементы второго списка через пробел: ");

        Console.WriteLine($"Первый: {first}");
        Console.WriteLine($"Второй: {second}");

        first.Merge(second);
        Console.WriteLine($"Объединённый список: {first}");

        if (!ConsoleInput.TryReadInt("Введите индекс для разделения: ", out int index))
        {
            Console.WriteLine("Индекс должен быть целым числом.");
            return;
        }

        if (index < 0 || index > first.Count)
        {
            Console.WriteLine($"Индекс должен быть в диапазоне 0..{first.Count}.");
            return;
        }

        (SinglyLinkedList<int> left, SinglyLinkedList<int> right) = first.SplitAt(index);
        Console.WriteLine($"Левая часть: {left}");
        Console.WriteLine($"Правая часть: {right}");
    }

    public static void RunAdjacentPairs()
    {
        SinglyLinkedList<int> list = ReadList("Введите элементы списка через пробел: ");
        Console.WriteLine($"Список: {list}");
        Console.WriteLine($"Пар равных соседних элементов: {list.CountEqualAdjacentPairs()}");
    }

    public static void RunCircularLists()
    {
        MyArray<int> values = ConsoleInput.ReadIntArray("Введите элементы кольцевого списка через пробел: ");

        CircularSinglyLinkedList<int> singly = new();
        CircularDoublyLinkedList<int> doubly = new();

        foreach (int value in values)
        {
            singly.AddLast(value);
            doubly.AddLast(value);
        }

        Console.WriteLine($"Односвязный кольцевой: {singly}");
        Console.WriteLine($"Двусвязный кольцевой: {doubly}");

        if (values.Length > 0)
        {
            int first = values[0];
            singly.Remove(first);
            doubly.Remove(first);
            Console.WriteLine($"После удаления {first}: {singly} | {doubly}");

            singly.AddFirst(first);
            doubly.AddFirst(first);
            Console.WriteLine($"После AddFirst({first}): {singly} | {doubly}");
        }
    }

    private static SinglyLinkedList<int> ReadList(string prompt)
    {
        MyArray<int> values = ConsoleInput.ReadIntArray(prompt);
        SinglyLinkedList<int> list = new();

        foreach (int value in values)
            list.AddLast(value);

        return list;
    }
}
