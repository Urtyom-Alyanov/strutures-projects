using System.Collections;

namespace DataStructures.Lists;

public sealed class SinglyLinkedList<T> : IEnumerable<T>
{
    private sealed class Node(T value)
    {
        public T Value { get; set; } = value;
        public Node? Next { get; set; }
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
        _head = node;
        _tail ??= node;
        Count++;
    }

    public void AddLast(T value)
    {
        Node node = new(value);

        if (_tail is null)
            _head = _tail = node;
        else
        {
            _tail.Next = node;
            _tail = node;
        }

        Count++;
    }

    public bool InsertAfter(T existingValue, T newValue)
    {
        Node? current = FindNode(existingValue);
        if (current is null)
            return false;

        Node node = new(newValue) { Next = current.Next };
        current.Next = node;

        if (ReferenceEquals(current, _tail))
            _tail = node;

        Count++;
        return true;
    }

    public bool InsertBefore(T existingValue, T newValue)
    {
        Node? previous = null;
        Node? current = _head;
        EqualityComparer<T> comparer = EqualityComparer<T>.Default;

        while (current is not null && !comparer.Equals(current.Value, existingValue))
        {
            previous = current;
            current = current.Next;
        }

        if (current is null)
            return false;

        if (previous is null)
        {
            AddFirst(newValue);
            return true;
        }

        Node node = new(newValue) { Next = current };
        previous.Next = node;
        Count++;
        return true;
    }

    public bool Remove(T value)
    {
        Node? previous = null;
        Node? current = _head;
        EqualityComparer<T> comparer = EqualityComparer<T>.Default;

        while (current is not null && !comparer.Equals(current.Value, value))
        {
            previous = current;
            current = current.Next;
        }

        if (current is null)
            return false;

        if (previous is null)
            _head = current.Next;
        else
            previous.Next = current.Next;

        if (ReferenceEquals(current, _tail))
            _tail = previous;

        Count--;

        if (Count == 0)
            _head = _tail = null;

        return true;
    }

    public bool RemoveFirst()
    {
        if (_head is null)
            return false;

        _head = _head.Next;
        Count--;

        if (Count == 0)
            _tail = null;

        return true;
    }

    public bool Contains(T value) => FindNode(value) is not null;

    public int IndexOf(T value)
    {
        EqualityComparer<T> comparer = EqualityComparer<T>.Default;
        Node? current = _head;
        int index = 0;

        while (current is not null)
        {
            if (comparer.Equals(current.Value, value))
                return index;

            current = current.Next;
            index++;
        }

        return -1;
    }

    public T GetKthFromEnd(int k)
    {
        if (!TryGetKthFromEnd(k, out T value))
            throw new ArgumentOutOfRangeException(nameof(k), $"Элемента с номером {k} с конца не существует.");

        return value;
    }

    public bool TryGetKthFromEnd(int k, out T value)
    {
        if (k <= 0)
        {
            value = default!;
            return false;
        }

        Node? fast = _head;

        for (int i = 0; i < k; i++)
        {
            if (fast is null)
            {
                value = default!;
                return false;
            }

            fast = fast.Next;
        }

        Node? slow = _head;

        while (fast is not null)
        {
            fast = fast.Next;
            slow = slow!.Next;
        }

        value = slow!.Value;
        return true;
    }

    public void Reverse()
    {
        Node? previous = null;
        Node? current = _head;
        _tail = _head;

        while (current is not null)
        {
            Node? next = current.Next;
            current.Next = previous;
            previous = current;
            current = next;
        }

        _head = previous;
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
                Node copy = new(current.Value) { Next = current.Next };
                current.Next = copy;

                if (ReferenceEquals(current, _tail))
                    _tail = copy;

                Count++;
                inserted++;
                current = copy.Next;
            }
            else
            {
                current = current.Next;
            }
        }

        return inserted;
    }

    public void Merge(SinglyLinkedList<T> other)
    {
        ArgumentNullException.ThrowIfNull(other);

        foreach (T value in other)
            AddLast(value);
    }

    public (SinglyLinkedList<T> Left, SinglyLinkedList<T> Right) SplitAt(int index)
    {
        if (index < 0 || index > Count)
            throw new ArgumentOutOfRangeException(nameof(index), $"Индекс {index} выходит за границы списка длиной {Count}.");

        SinglyLinkedList<T> left = new();
        SinglyLinkedList<T> right = new();
        Node? current = _head;

        for (int i = 0; i < Count; i++)
        {
            if (current is not null)
            {
                if (i < index)
                    left.AddLast(current.Value);
                else
                    right.AddLast(current.Value);

                current = current.Next;
            }
        }

        return (left, right);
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
