using System.Diagnostics;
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

    public static void RunReport()
    {
        const int documentCount = 600;
        const int relevantCount = 60;

        string[] techWords =
        [
            "процессор", "память", "ноутбук", "диск", "монитор",
            "клавиатура", "система", "данные", "технология", "программа"
        ];

        string[] fillerWords =
        [
            "стол", "окно", "книга", "дерево", "город",
            "река", "погода", "музыка", "фильм", "работа"
        ];

        Random random = new(42);
        List<string> documents = new(documentCount);

        for (int i = 0; i < documentCount; i++)
        {
            List<string> words = new(5);

            if (i < relevantCount)
                words.Add("видеокарта");

            for (int j = 0; j < 4; j++)
            {
                string[] pool = i < relevantCount || random.Next(2) == 0 ? techWords : fillerWords;
                words.Add(pool[random.Next(pool.Length)]);
            }

            documents.Add(string.Join(' ', words));
        }

        SearchEngine engine = new();

        Stopwatch indexingWatch = Stopwatch.StartNew();
        engine.FitTransform(documents);
        indexingWatch.Stop();

        Stopwatch queryWatch = Stopwatch.StartNew();
        List<(int DocIndex, double Score)> ranked = engine.RankDocuments("видеокарта");
        queryWatch.Stop();

        List<(int DocIndex, double Score)> synonymRanked = engine.RankDocuments("видюха");

        const int topK = 10;
        int relevantInTop = ranked.Take(topK).Count(result => result.DocIndex < relevantCount);
        double precision = (double)relevantInTop / topK;
        double recall = (double)relevantInTop / relevantCount;
        double f1 = precision + recall > 0 ? 2 * precision * recall / (precision + recall) : 0;

        bool synonymsMatch = ranked.Take(topK).Select(r => r.DocIndex)
            .SequenceEqual(synonymRanked.Take(topK).Select(r => r.DocIndex));

        double sparsity = 1.0 - (double)engine.NonZeroCount /
            Math.Max(1.0, (double)engine.DocumentCount * engine.VocabularySize);

        Console.WriteLine("=== Отчёт по TF-IDF ===");
        Console.WriteLine($"Документов: {engine.DocumentCount}");
        Console.WriteLine($"Размер словаря: {engine.VocabularySize}");
        Console.WriteLine($"Ненулевых элементов матрицы: {engine.NonZeroCount}");
        Console.WriteLine($"Разреженность: {sparsity:P2}");
        Console.WriteLine($"Время индексации: {indexingWatch.Elapsed.TotalMilliseconds:F2} мс");
        Console.WriteLine($"Время запроса: {queryWatch.Elapsed.TotalMilliseconds:F4} мс");
        Console.WriteLine($"Precision@{topK}: {precision:F2}");
        Console.WriteLine($"Recall@{topK}: {recall:F2}");
        Console.WriteLine($"F1@{topK}: {f1:F2}");
        Console.WriteLine($"Синоним \"видюха\" совпал с \"видеокарта\": {(synonymsMatch ? "да" : "нет")}");
        Console.WriteLine();
        Console.WriteLine("Сложность: индекс хранится в CSR (O(nnz)), запрос вычисляет косинус только по ненулевым");
        Console.WriteLine("элементам строк, поэтому время запроса зависит от nnz, а не от размера плотной матрицы.");
    }
}
