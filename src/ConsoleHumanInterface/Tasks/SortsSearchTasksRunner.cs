using SortsAndSearch;
using SortsAndSearch.Searches;
using SortsAndSearch.Sorts;

namespace ConsoleHumanInterface.Tasks;

internal static class SortsSearchTasksRunner
{
    public static void RunBenchmark()
    {
        if (!ConsoleInput.TryReadUInt("Введите размер массива для сортировки/поиска: ", out uint size))
        {
            Console.WriteLine("Неверное число.");
            return;
        }

        int[] array = new int[size];
        Random random = new();

        for (int i = 0; i < array.Length; i++)
            array[i] = random.Next(1, 100000);

        List<AlgorithmBenchmark.ResultRecord> results = [];
        Console.WriteLine("\n=== Сортировки ===");

        AlgorithmBenchmark.RunSorting("BubbleSort", array, new BubbleSort(), results, size);
        AlgorithmBenchmark.RunSorting("InsertionSort", array, new InsertionSort(), results, size);
        AlgorithmBenchmark.RunSorting("SelectionSort", array, new SelectionSort(), results, size);
        AlgorithmBenchmark.RunSorting("CocktailSort", array, new CocktailSort(), results, size);
        AlgorithmBenchmark.RunSorting("ShellSort", array, new ShellSort(), results, size);
        AlgorithmBenchmark.RunSorting("MergeSort", array, new MergeSort(), results, size);
        AlgorithmBenchmark.RunSorting("QuickSort", array, new QuickSort(), results, size);
        AlgorithmBenchmark.RunSorting("HeapSort", array, new HeapSort(), results, size);

        int[] sortedArray = (int[])array.Clone();
        Array.Sort(sortedArray);

        Console.WriteLine("\n=== Поиск ===");
        int target = sortedArray[sortedArray.Length / 2];
        AlgorithmBenchmark.RunSearching("LinearSearch", new LinearSearch(sortedArray), target, results, size);
        AlgorithmBenchmark.RunSearching("BinarySearch", new BinarySearch(sortedArray), target, results, size);
        AlgorithmBenchmark.RunSearching("JumpSearch", new JumpSearch(sortedArray), target, results, size);
        AlgorithmBenchmark.RunSearching("InterpolationSearch", new InterpolationSearch(sortedArray), target, results, size);
    }
}
