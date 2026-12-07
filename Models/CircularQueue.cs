namespace TrafficSimulation.Models;

public class CircularQueue<T>
{
    private readonly T[] items;
    private int front;
    private int rear;
    private int count;

    public int Count => count;
    public int Capacity => items.Length;

    public CircularQueue(int capacity)
    {
        if (capacity <= 0)
            throw new ArgumentException("Capacity must be positive.", nameof(capacity));

        items = new T[capacity];
    }

    public void Enqueue(T item)
    {
        if (count == items.Length)
            throw new InvalidOperationException("Queue is full.");

        items[rear] = item;
        rear = (rear + 1) % items.Length;
        count++;
    }

    public T Dequeue()
    {
        if (count == 0)
            throw new InvalidOperationException("Queue is empty.");

        T item = items[front];
        items[front] = default!;
        front = (front + 1) % items.Length;
        count--;
        return item;
    }

    /// <summary>Removes the first matching item while preserving the order of all others.</summary>
    public T? DequeueFirst(Func<T, bool> predicate)
    {
        ArgumentNullException.ThrowIfNull(predicate);

        int originalCount = count;
        T? match = default;
        bool found = false;

        for (int i = 0; i < originalCount; i++)
        {
            T item = Dequeue();
            if (!found && predicate(item))
            {
                match = item;
                found = true;
            }
            else
            {
                Enqueue(item);
            }
        }

        return found ? match : default;
    }

    public T Peek()
    {
        if (count == 0)
            throw new InvalidOperationException("Queue is empty.");
        return items[front];
    }

    public T[] ToArray()
    {
        var result = new T[count];
        for (int i = 0; i < count; i++)
            result[i] = items[(front + i) % items.Length];
        return result;
    }

    public bool IsEmpty() => count == 0;
    public bool IsFull() => count == items.Length;
}