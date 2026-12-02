using TfIdf;

namespace ConsoleHumanInterface.Tasks;

internal static class TfIdfTasksRunner
{
    public static void RunSearch()
    {
        Console.WriteLine("Введите документы по одному. Пустая строка - завершить ввод.");
        List<string> documents = [];
        int index = 1;

        while (true)
        {
            string line = ConsoleInput.ReadLine($"Документ {index}: ");

            if (string.IsNullOrEmpty(line))
                break;

            documents.Add(line);
            index++;
        }

        if (documents.Count == 0)
        {
            Console.WriteLine("Нет документов для индексации.");
            return;
        }

        SearchEngine engine = new();
        engine.FitTransform(documents);

        Console.WriteLine($"\nПроиндексировано {documents.Count} документов. Введите запрос (пустая строка - выход).");

        while (true)
        {
            string query = ConsoleInput.ReadLine("\nЗапрос: ");

            if (string.IsNullOrEmpty(query))
                break;

            var ranked = engine.RankDocuments(query);
            Console.WriteLine("Результаты:");

            for (int i = 0; i < ranked.Count; i++)
            {
                var result = ranked[i];
                Console.WriteLine($"  {i + 1}. Документ {result.DocIndex + 1} (оценка: {result.Score:F4})");
            }
        }
    }
}
