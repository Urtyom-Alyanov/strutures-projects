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
}
