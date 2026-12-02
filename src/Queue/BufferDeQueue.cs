namespace Queue;

public class BufferDeQueue<T>(uint capacity = 4)
{
    private T[] _buffer = new T[Math.Max(1u, capacity)];
    private uint _head;
    private uint _tail;

    public uint Size { get; private set; }

    public bool IsEmpty() => Size == 0;

    public bool IsFull() => Size == (uint)_buffer.Length;

    public void PushFront(T item)
    {
        EnsureCapacity();
        _head = (_head + (uint)_buffer.Length - 1) % (uint)_buffer.Length;
        _buffer[_head] = item;
        Size++;
    }

    public void PushBack(T item)
    {
        EnsureCapacity();
        _buffer[_tail] = item;
        _tail = (_tail + 1) % (uint)_buffer.Length;
        Size++;
    }

    public T PopFront()
    {
        if (IsEmpty())
            throw new InvalidOperationException("Дек пуст.");

        T item = _buffer[_head];
        _buffer[_head] = default!;
        _head = (_head + 1) % (uint)_buffer.Length;
        Size--;
        return item;
    }

    public T PopBack()
    {
        if (IsEmpty())
            throw new InvalidOperationException("Дек пуст.");

        _tail = (_tail + (uint)_buffer.Length - 1) % (uint)_buffer.Length;
        T item = _buffer[_tail];
        _buffer[_tail] = default!;
        Size--;
        return item;
    }

    public T PeekFront()
    {
        if (IsEmpty())
            throw new InvalidOperationException("Дек пуст.");

        return _buffer[_head];
    }

    public T PeekBack()
    {
        if (IsEmpty())
            throw new InvalidOperationException("Дек пуст.");

        return _buffer[(_tail + (uint)_buffer.Length - 1) % (uint)_buffer.Length];
    }

    public void Clear()
    {
        System.Array.Clear(_buffer);
        _head = 0;
        _tail = 0;
        Size = 0;
    }

    private void EnsureCapacity()
    {
        if (!IsFull())
            return;

        T[] resized = new T[_buffer.Length * 2];

        for (uint i = 0; i < Size; i++)
            resized[i] = _buffer[(_head + i) % (uint)_buffer.Length];

        _buffer = resized;
        _head = 0;
        _tail = Size;
    }
}
