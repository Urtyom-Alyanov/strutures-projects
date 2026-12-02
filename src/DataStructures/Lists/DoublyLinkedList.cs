using System.Collections;

namespace DataStructures.Lists;

public sealed class DoublyLinkedList<T> : IEnumerable<T>
{
    private sealed class Node(T value)
    {
        public T Value { get; set; } = value;
        public Node? Next { get; set; }
        public Node? Previous { get; set; }
    }

    private Node? _head;
    private Node? _tail;

    public int Count { get; private set; }

    public bool IsEmpty => Count == 0;

    public T First => _head is null ? throw new InvalidOperationException("Список пуст.") : _head.Value;

    public T Last => _tail is null ? throw new InvalidOperationException("Список пуст.") : _tail.Value;

    public void AddFirst(T value)
    {
        Node node = new(value) { Next = _head };

        if (_head is null)
            _tail = node;
        else
            _head.Previous = node;

        _head = node;
        Count++;
    }

    public void AddLast(T value)
    {
        Node node = new(value) { Previous = _tail };

        if (_tail is null)
            _head = node;
        else
            _tail.Next = node;

        _tail = node;
        Count++;
    }

    public bool InsertAfter(T existingValue, T newValue)
    {
        Node? current = FindNode(existingValue);
        if (current is null)
            return false;

        Node? next = current.Next;
        Node node = new(newValue) { Previous = current, Next = next };
        current.Next = node;

        if (next is null)
            _tail = node;
        else
            next.Previous = node;

        Count++;
        return true;
    }

    public bool InsertBefore(T existingValue, T newValue)
    {
        Node? current = FindNode(existingValue);
        if (current is null)
            return false;

        Node? previous = current.Previous;
        Node node = new(newValue) { Previous = previous, Next = current };
        current.Previous = node;

        if (previous is null)
            _head = node;
        else
            previous.Next = node;

        Count++;
        return true;
    }

    public bool Remove(T value)
    {
        Node? current = FindNode(value);
        if (current is null)
            return false;

        if (current.Previous is null)
            _head = current.Next;
        else
            current.Previous.Next = current.Next;

        if (current.Next is null)
            _tail = current.Previous;
        else
            current.Next.Previous = current.Previous;

        Count--;
        return true;
    }

    public bool RemoveFirst()
    {
        if (_head is null)
            return false;

        _head = _head.Next;

        if (_head is null)
            _tail = null;
        else
            _head.Previous = null;

        Count--;
        return true;
    }

    public bool RemoveLast()
    {
        if (_tail is null)
            return false;

        _tail = _tail.Previous;

        if (_tail is null)
            _head = null;
        else
            _tail.Next = null;

        Count--;
        return true;
    }

    public bool Contains(T value) => FindNode(value) is not null;

    public T GetKthFromEnd(int k)
    {
        if (k <= 0 || k > Count)
            throw new ArgumentOutOfRangeException(nameof(k), $"Элемента с номером {k} с конца не существует.");

        Node current = _tail!;

        for (int i = 1; i < k; i++)
            current = current.Previous!;

        return current.Value;
    }

    public void Reverse()
    {
        Node? current = _head;

        while (current is not null)
        {
            Node? next = current.Next;
            current.Next = current.Previous;
            current.Previous = next;
            current = next;
        }

        (_head, _tail) = (_tail, _head);
    }

    public int Duplicate(T value)
    {
        EqualityComparer<T> comparer = EqualityComparer<T>.Default;
        Node? current = _head;
        int inserted = 0;

        while (current is not null)
        {
            if (comparer.Equals(current.Value, value))
            {
                Node? next = current.Next;
                Node copy = new(current.Value) { Previous = current, Next = next };
                current.Next = copy;

                if (next is null)
                    _tail = copy;
                else
                    next.Previous = copy;

                Count++;
                inserted++;
                current = next;
            }
            else
            {
                current = current.Next;
            }
        }

        return inserted;
    }

    public void Merge(DoublyLinkedList<T> other)
    {
        ArgumentNullException.ThrowIfNull(other);

        foreach (T value in other)
            AddLast(value);
    }

    public int CountEqualAdjacentPairs()
    {
        EqualityComparer<T> comparer = EqualityComparer<T>.Default;
        Node? current = _head;
        int pairs = 0;

        while (current?.Next is not null)
        {
            if (comparer.Equals(current.Value, current.Next.Value))
                pairs++;

            current = current.Next;
        }

        return pairs;
    }

    public void Clear()
    {
        _head = null;
        _tail = null;
        Count = 0;
    }

    public IEnumerator<T> GetEnumerator()
    {
        Node? current = _head;

        while (current is not null)
        {
            yield return current.Value;
            current = current.Next;
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public override string ToString() => $"[{string.Join(", ", this)}]";

    private Node? FindNode(T value)
    {
        EqualityComparer<T> comparer = EqualityComparer<T>.Default;
        Node? current = _head;

        while (current is not null)
        {
            if (comparer.Equals(current.Value, value))
                return current;

            current = current.Next;
        }

        return null;
    }
}
