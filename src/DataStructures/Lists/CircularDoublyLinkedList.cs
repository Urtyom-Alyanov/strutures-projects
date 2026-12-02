using System.Collections;

namespace DataStructures.Lists;

public sealed class CircularDoublyLinkedList<T> : IEnumerable<T>
{
    private sealed class Node(T value)
    {
        public T Value { get; set; } = value;
        public Node? Next { get; set; }
        public Node? Previous { get; set; }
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
            only.Previous = only;
            _tail = only;
            Count++;
            return;
        }

        Node head = _tail.Next!;
        Node node = new(value) { Next = head, Previous = _tail };
        _tail.Next = node;
        head.Previous = node;
        Count++;
    }

    public void AddLast(T value)
    {
        if (_tail is null)
        {
            Node only = new(value);
            only.Next = only;
            only.Previous = only;
            _tail = only;
            Count++;
            return;
        }

        Node head = _tail.Next!;
        Node node = new(value) { Next = head, Previous = _tail };
        _tail.Next = node;
        head.Previous = node;
        _tail = node;
        Count++;
    }

    public bool Remove(T value)
    {
        if (_tail is null)
            return false;

        EqualityComparer<T> comparer = EqualityComparer<T>.Default;
        Node? current = _tail.Next;

        for (int i = 0; i < Count && current is not null; i++)
        {
            if (comparer.Equals(current.Value, value))
            {
                RemoveNode(current);
                return true;
            }

            current = current.Next;
        }

        return false;
    }

    public bool RemoveFirst()
    {
        if (_tail is null)
            return false;

        RemoveNode(_tail.Next!);
        return true;
    }

    public bool RemoveLast()
    {
        if (_tail is null)
            return false;

        RemoveNode(_tail);
        return true;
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

    public void Reverse()
    {
        if (_tail is null)
            return;

        Node current = _tail.Next!;

        for (int i = 0; i < Count; i++)
        {
            (current.Next, current.Previous) = (current.Previous, current.Next);
            current = current.Next!;
        }

        _tail = _tail.Next!;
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

    private void RemoveNode(Node node)
    {
        if (Count == 1)
        {
            _tail = null;
        }
        else
        {
            node.Previous!.Next = node.Next;
            node.Next!.Previous = node.Previous;

            if (ReferenceEquals(node, _tail))
                _tail = node.Previous;
        }

        Count--;
    }
}
