using System.Collections;

namespace DataStructures.Lists;

public sealed class CircularSinglyLinkedList<T> : IEnumerable<T>
{
    private sealed class Node(T value)
    {
        public T Value { get; set; } = value;
        public Node? Next { get; set; }
    }

    private Node? _tail;

    public int Count { get; private set; }

    public bool IsEmpty => Count == 0;

    public T First => _tail is null ? throw new InvalidOperationException("Список пуст.") : _tail.Next!.Value;

    public T Last => _tail is null ? throw new InvalidOperationException("Список пуст.") : _tail.Value;

    public void AddFirst(T value)
    {
        if (_tail is null)
        {
            Node only = new(value);
            only.Next = only;
            _tail = only;
        }
        else
        {
            Node head = _tail.Next!;
            Node node = new(value) { Next = head };
            _tail.Next = node;
        }

        Count++;
    }

    public void AddLast(T value)
    {
        if (_tail is null)
        {
            Node only = new(value);
            only.Next = only;
            _tail = only;
        }
        else
        {
            Node head = _tail.Next!;
            Node node = new(value) { Next = head };
            _tail.Next = node;
            _tail = node;
        }

        Count++;
    }

    public bool Remove(T value)
    {
        if (_tail is null)
            return false;

        Node previous = _tail;
        Node current = _tail.Next!;
        EqualityComparer<T> comparer = EqualityComparer<T>.Default;

        for (int i = 0; i < Count; i++)
        {
            if (comparer.Equals(current.Value, value))
            {
                previous.Next = current.Next;

                if (ReferenceEquals(current, _tail))
                    _tail = ReferenceEquals(previous, current) ? null : previous;

                Count--;

                if (Count == 0)
                    _tail = null;

                return true;
            }

            previous = current;
            current = current.Next!;
        }

        return false;
    }

    public bool Contains(T value)
    {
        EqualityComparer<T> comparer = EqualityComparer<T>.Default;

        foreach (T item in this)
        {
            if (comparer.Equals(item, value))
                return true;
        }

        return false;
    }

    public void Clear()
    {
        _tail = null;
        Count = 0;
    }

    public IEnumerator<T> GetEnumerator()
    {
        if (_tail is null)
            yield break;

        Node current = _tail.Next!;

        for (int i = 0; i < Count; i++)
        {
            yield return current.Value;
            current = current.Next!;
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public override string ToString() => $"[{string.Join(", ", this)}]";
}
