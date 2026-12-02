namespace Queue;

public static class QueueTasks
{
    public static (List<T> Matching, List<T> NonMatching) DistributeByCondition<T>(
        IEnumerable<T> items,
        Func<T, bool> predicate)
    {
        ArgumentNullException.ThrowIfNull(items);
        ArgumentNullException.ThrowIfNull(predicate);

        LinkedQueue<T> matching = new();
        LinkedQueue<T> nonMatching = new();

        foreach (T item in items)
        {
            if (predicate(item))
                matching.Enqueue(item);
            else
                nonMatching.Enqueue(item);
        }

        return (Drain(matching), Drain(nonMatching));
    }

    private static List<T> Drain<T>(LinkedQueue<T> queue)
    {
        List<T> result = [];

        while (!queue.IsEmpty())
            result.Add(queue.Dequeue());

        return result;
    }
}
