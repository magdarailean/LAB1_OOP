interface Queue<T>
{
    void Enqueue(T item);
    T Dequeue();
    int Size();
    bool IsEmpty();
    bool IsFull() { return false; }
}

class CircularQueue<T> : Queue<T>
{
    private readonly T[] items;
    private int front = 0;
    private int rear = 0;
    private int count = 0;

    public CircularQueue(int capacity)
    {
        if (capacity <= 0)
            throw new ArgumentException("Capacity must be positive");
        items = new T[capacity];
    }

    public void Enqueue(T item)
    {
        if (IsFull())
            throw new QueueFullException("Circular queue is full");
        items[rear] = item;
        rear = (rear + 1) % items.Length;
        count++;
    }

    public T Dequeue()
    {
        if (IsEmpty())
            throw new InvalidOperationException("Queue is empty");
        T item = items[front];
        items[front] = default!;
        front = (front + 1) % items.Length;
        count--;
        return item;
    }

    public int Size() { return count; }
    public bool IsEmpty() { return count == 0; }
    public bool IsFull() { return count == items.Length; }
}

class LinkedQueue<T> : Queue<T>
{
    private class Node
    {
        public T Value;
        public Node? Next;

        public Node(T value)
        {
            Value = value;
        }
    }

    private Node? front;
    private Node? rear;
    private int count;

    public void Enqueue(T item)
    {
        Node node = new Node(item);
        if (rear == null)
            front = node;
        else
            rear.Next = node;
        rear = node;
        count++;
    }

    public T Dequeue()
    {
        if (front == null)
            throw new InvalidOperationException("Queue is empty");
        T item = front.Value;
        front = front.Next;
        if (front == null)
            rear = null;
        count--;
        return item;
    }

    public int Size() { return count; }
    public bool IsEmpty() { return count == 0; }
    public bool IsFull() { return false; }
}

class ArrayQueue<T> : Queue<T>
{
    private T[] items;
    private int count;

    public ArrayQueue(int capacity)
    {
        if (capacity <= 0)
            throw new ArgumentException("Capacity must be positive");
        items = new T[capacity];
    }

    public void Enqueue(T item)
    {
        if (count == items.Length)
        {
            T[] larger = new T[items.Length * 2];
            for (int i = 0; i < count; i++)
                larger[i] = items[i];
            items = larger;
        }
        items[count] = item;
        count++;
    }

    public T Dequeue()
    {
        if (IsEmpty())
            throw new InvalidOperationException("Queue is empty");
        T item = items[0];
        for (int i = 1; i < count; i++)
            items[i - 1] = items[i];
        count--;
        items[count] = default!;
        return item;
    }

    public int Size() { return count; }
    public bool IsEmpty() { return count == 0; }
    public bool IsFull() { return false; }
}

static class QueueTests
{
    public static void Run()
    {
        Test(new CircularQueue<int>(2), "CircularQueue");
        Test(new LinkedQueue<int>(), "LinkedQueue");
        Test(new ArrayQueue<int>(1), "ArrayQueue");

        Queue<string> strings = new LinkedQueue<string>();
        strings.Enqueue("first");
        strings.Enqueue("second");
        Check(strings.Dequeue() == "first" && strings.Dequeue() == "second");

        Queue<int> circular = new CircularQueue<int>(1);
        circular.Enqueue(1);
        Check(circular.IsFull());
        try
        {
            circular.Enqueue(2);
            throw new Exception("Expected QueueFullException");
        }
        catch (QueueFullException)
        {
            Console.WriteLine("Full queue test passed");
        }
        Console.WriteLine("All queue tests passed");
    }

    private static void Test(Queue<int> queue, string name)
    {
        Check(queue.IsEmpty());
        queue.Enqueue(10);
        queue.Enqueue(20);
        Check(queue.Size() == 2);
        Check(queue.Dequeue() == 10);
        queue.Enqueue(30);
        Check(queue.Dequeue() == 20);
        Check(queue.Dequeue() == 30);
        Check(queue.IsEmpty());
        try
        {
            queue.Dequeue();
            throw new Exception("Expected InvalidOperationException");
        }
        catch (InvalidOperationException)
        {
            Console.WriteLine(name + " test passed");
        }
    }

    private static void Check(bool condition)
    {
        if (!condition)
            throw new Exception("Queue test failed");
    }
}
