
namespace TrafficSimulation.Models;

public class CircularQueue<T>
{
    private readonly T[] items;
    private int front;
    private int rear;
    private int count;

    public int Count => count;

    public CircularQueue(int capacity)
    {
        if (capacity <= 0)
            throw new ArgumentException("Capacity must be positive.");

        items = new T[capacity];
        front = 0;
        rear = 0;
        count = 0;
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
        items[front] = default(T);

        front = (front + 1) % items.Length;
        count--;

        return item;
    }

    public T Peek()
    {
        if (count == 0)
            throw new InvalidOperationException("Queue is empty.");

        return items[front];
    }

    public bool IsEmpty()
    {
        return count == 0;
    }

    public bool IsFull()
    {
        return count == items.Length;
    }
}
