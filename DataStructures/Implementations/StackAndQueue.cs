namespace LeetCodePatterns.DataStructures.Implementations;

/// <summary>
/// ╔══════════════════════════════════════════════════════════════════════════════╗
/// ║                            STACK AND QUEUE                                    ║
/// ╠══════════════════════════════════════════════════════════════════════════════╣
/// ║                                                                              ║
/// ║  STACK (LIFO - Last In, First Out)                                           ║
/// ║  ──────────────────────────────────                                          ║
/// ║  Think of a stack of plates - you add to top, remove from top.               ║
/// ║                                                                              ║
/// ║     │     │                                                                  ║
/// ║     │  C  │ ← Top (most recently added)                                      ║
/// ║     │  B  │                                                                  ║
/// ║     │  A  │ ← Bottom (first added)                                           ║
/// ║     └─────┘                                                                  ║
/// ║                                                                              ║
/// ║  Operations: Push (add), Pop (remove), Peek (view top)                       ║
/// ║  All operations: O(1)                                                        ║
/// ║                                                                              ║
/// ║  QUEUE (FIFO - First In, First Out)                                          ║
/// ║  ───────────────────────────────────                                         ║
/// ║  Think of a line at a store - first person in line gets served first.        ║
/// ║                                                                              ║
/// ║     Front                      Rear                                          ║
/// ║       ↓                          ↓                                           ║
/// ║     ┌───┬───┬───┬───┐                                                        ║
/// ║     │ A │ B │ C │ D │   A entered first, will exit first                     ║
/// ║     └───┴───┴───┴───┘                                                        ║
/// ║       ↑                          ↑                                           ║
/// ║    Dequeue                    Enqueue                                        ║
/// ║                                                                              ║
/// ║  Operations: Enqueue (add to rear), Dequeue (remove from front), Peek        ║
/// ║  All operations: O(1)                                                        ║
/// ║                                                                              ║
/// ╚══════════════════════════════════════════════════════════════════════════════╝
/// </summary>


// ═══════════════════════════════════════════════════════════════════════════════
//                                   STACK
// ═══════════════════════════════════════════════════════════════════════════════

/// <summary>
/// ╔══════════════════════════════════════════════════════════════════════════════╗
/// ║  STACK - LIFO (Last In, First Out)                                           ║
/// ╠══════════════════════════════════════════════════════════════════════════════╣
/// ║                                                                              ║
/// ║  IMPLEMENTATION OPTIONS:                                                     ║
/// ║  ───────────────────────                                                     ║
/// ║  1. Array-based: Use dynamic array, push/pop at end                          ║
/// ║     - Better cache locality                                                  ║
/// ║     - Occasional resize cost                                                 ║
/// ║                                                                              ║
/// ║  2. Linked list-based: Push/pop at head                                      ║
/// ║     - No resize needed                                                       ║
/// ║     - Extra memory for pointers                                              ║
/// ║                                                                              ║
/// ║  USE CASES:                                                                  ║
/// ║  ──────────                                                                  ║
/// ║  • Function call stack (recursion)                                           ║
/// ║  • Undo/Redo functionality                                                   ║
/// ║  • Expression evaluation (postfix, balanced parentheses)                     ║
/// ║  • Backtracking algorithms                                                   ║
/// ║  • Browser history (back button)                                             ║
/// ║  • DFS traversal (iterative)                                                 ║
/// ║                                                                              ║
/// ║  REAL-WORLD: C# Stack<T>, Java Stack<E>, Python list (with append/pop)       ║
/// ║                                                                              ║
/// ╚══════════════════════════════════════════════════════════════════════════════╝
/// </summary>
public class MyStack<T>
{
    private T[] _items;
    private int _top;  // Index of the next empty slot (also equals count)
    private const int DefaultCapacity = 4;

    public int Count => _top;
    public bool IsEmpty => _top == 0;

    public MyStack()
    {
        _items = new T[DefaultCapacity];
        _top = 0;
    }

    /// <summary>
    /// Push element onto stack - O(1) amortized
    ///
    /// HOW IT WORKS:
    /// 1. If array is full, double its size
    /// 2. Place element at _top position
    /// 3. Increment _top
    ///
    ///   Before Push(D):     After Push(D):
    ///   │     │             │  D  │ ← _top points here next
    ///   │  C  │ ← _top      │  C  │
    ///   │  B  │             │  B  │
    ///   │  A  │             │  A  │
    ///   └─────┘             └─────┘
    /// </summary>
    public void Push(T item)
    {
        if (_top == _items.Length)
        {
            Resize(_items.Length * 2);
        }

        _items[_top] = item;
        _top++;
    }

    /// <summary>
    /// Pop element from stack - O(1)
    ///
    /// HOW IT WORKS:
    /// 1. Decrement _top
    /// 2. Return and clear the element at _top
    ///
    ///   Before Pop():       After Pop():
    ///   │  D  │ ← _top      │     │ ← _top points here
    ///   │  C  │             │  C  │
    ///   │  B  │             │  B  │
    ///   │  A  │             │  A  │
    ///   └─────┘             └─────┘
    ///   Returns: D
    /// </summary>
    public T Pop()
    {
        if (_top == 0)
            throw new InvalidOperationException("Stack is empty");

        _top--;
        T item = _items[_top];
        _items[_top] = default!;  // Clear reference for GC
        return item;
    }

    /// <summary>
    /// Peek at top element without removing - O(1)
    /// </summary>
    public T Peek()
    {
        if (_top == 0)
            throw new InvalidOperationException("Stack is empty");

        return _items[_top - 1];
    }

    private void Resize(int newCapacity)
    {
        T[] newItems = new T[newCapacity];
        Array.Copy(_items, newItems, _top);
        _items = newItems;
    }

    public override string ToString()
    {
        if (_top == 0) return "Empty (top)";

        var parts = new List<string>();
        for (int i = _top - 1; i >= 0; i--)
        {
            string marker = i == _top - 1 ? " ← top" : "";
            parts.Add($"│ {_items[i]} │{marker}");
        }
        parts.Add("└───┘");
        return string.Join("\n", parts);
    }

    public string ToStringHorizontal()
    {
        if (_top == 0) return "[Empty]";
        var items = new T[_top];
        Array.Copy(_items, items, _top);
        return $"Bottom [{string.Join(", ", items)}] Top";
    }
}


// ═══════════════════════════════════════════════════════════════════════════════
//                                   QUEUE
// ═══════════════════════════════════════════════════════════════════════════════

/// <summary>
/// ╔══════════════════════════════════════════════════════════════════════════════╗
/// ║  QUEUE - FIFO (First In, First Out)                                          ║
/// ╠══════════════════════════════════════════════════════════════════════════════╣
/// ║                                                                              ║
/// ║  IMPLEMENTATION OPTIONS:                                                     ║
/// ║  ───────────────────────                                                     ║
/// ║  1. Circular array (ring buffer): Efficient use of space                     ║
/// ║     - Uses modulo arithmetic to wrap around                                  ║
/// ║     - This is what we'll implement below                                     ║
/// ║                                                                              ║
/// ║  2. Linked list: Add to tail, remove from head                               ║
/// ║     - No need to worry about wrapping                                        ║
/// ║     - More memory overhead                                                   ║
/// ║                                                                              ║
/// ║  CIRCULAR ARRAY VISUALIZATION:                                               ║
/// ║  ──────────────────────────────                                              ║
/// ║                                                                              ║
/// ║  Array: [_, A, B, C, D, _, _, _]                                             ║
/// ║            ↑           ↑                                                     ║
/// ║          front       rear                                                    ║
/// ║                                                                              ║
/// ║  After more enqueues and dequeues, it can wrap:                              ║
/// ║                                                                              ║
/// ║  Array: [G, H, _, _, _, E, F, _]                                             ║
/// ║               ↑        ↑                                                     ║
/// ║             rear     front                                                   ║
/// ║                                                                              ║
/// ║  USE CASES:                                                                  ║
/// ║  ──────────                                                                  ║
/// ║  • Task scheduling (CPU, print jobs)                                         ║
/// ║  • BFS traversal                                                             ║
/// ║  • Buffering (streaming, I/O)                                                ║
/// ║  • Message queues                                                            ║
/// ║  • Handling requests (web servers)                                           ║
/// ║                                                                              ║
/// ║  REAL-WORLD: C# Queue<T>, Java Queue<E>, Python collections.deque            ║
/// ║                                                                              ║
/// ╚══════════════════════════════════════════════════════════════════════════════╝
/// </summary>
public class MyQueue<T>
{
    private T[] _items;
    private int _front;  // Index of first element
    private int _rear;   // Index where next element will be added
    private int _count;
    private const int DefaultCapacity = 4;

    public int Count => _count;
    public bool IsEmpty => _count == 0;

    public MyQueue()
    {
        _items = new T[DefaultCapacity];
        _front = 0;
        _rear = 0;
        _count = 0;
    }

    /// <summary>
    /// Enqueue (add to rear) - O(1) amortized
    ///
    /// HOW IT WORKS (Circular Array):
    /// 1. If full, resize
    /// 2. Place element at _rear position
    /// 3. Move _rear forward (with wrap-around using modulo)
    ///
    /// The modulo operation makes it "circular":
    /// _rear = (_rear + 1) % capacity
    ///
    /// Example with capacity 4:
    /// If _rear is 3, next position is (3+1) % 4 = 0 (wraps to beginning)
    /// </summary>
    public void Enqueue(T item)
    {
        if (_count == _items.Length)
        {
            Resize(_items.Length * 2);
        }

        _items[_rear] = item;
        _rear = (_rear + 1) % _items.Length;  // Circular increment
        _count++;
    }

    /// <summary>
    /// Dequeue (remove from front) - O(1)
    ///
    /// HOW IT WORKS:
    /// 1. Get element at _front
    /// 2. Clear that slot
    /// 3. Move _front forward (with wrap-around)
    /// 4. Decrement count
    /// </summary>
    public T Dequeue()
    {
        if (_count == 0)
            throw new InvalidOperationException("Queue is empty");

        T item = _items[_front];
        _items[_front] = default!;  // Clear for GC
        _front = (_front + 1) % _items.Length;  // Circular increment
        _count--;

        return item;
    }

    /// <summary>
    /// Peek at front element - O(1)
    /// </summary>
    public T Peek()
    {
        if (_count == 0)
            throw new InvalidOperationException("Queue is empty");

        return _items[_front];
    }

    /// <summary>
    /// Resize the circular array
    ///
    /// This is tricky because elements might be wrapped around!
    /// We need to "unwrap" them into a new array starting from index 0.
    /// </summary>
    private void Resize(int newCapacity)
    {
        T[] newItems = new T[newCapacity];

        // Copy elements in order (unwrapping the circular structure)
        for (int i = 0; i < _count; i++)
        {
            newItems[i] = _items[(_front + i) % _items.Length];
        }

        _items = newItems;
        _front = 0;
        _rear = _count;
    }

    public override string ToString()
    {
        if (_count == 0) return "Front [] Rear";

        var parts = new List<string>();
        for (int i = 0; i < _count; i++)
        {
            parts.Add(_items[(_front + i) % _items.Length]?.ToString() ?? "null");
        }
        return $"Front [{string.Join(", ", parts)}] Rear";
    }

    /// <summary>
    /// Visualize the internal circular array structure
    /// </summary>
    public string ToStringInternal()
    {
        var parts = new List<string>();
        for (int i = 0; i < _items.Length; i++)
        {
            string val = _items[i]?.ToString() ?? "_";
            string markers = "";
            if (i == _front && _count > 0) markers += "F";
            if (i == _rear) markers += "R";
            parts.Add(markers.Length > 0 ? $"{val}({markers})" : val);
        }
        return $"[{string.Join(", ", parts)}]";
    }
}


// ═══════════════════════════════════════════════════════════════════════════════
//                            DEQUE (Double-Ended Queue)
// ═══════════════════════════════════════════════════════════════════════════════

/// <summary>
/// ╔══════════════════════════════════════════════════════════════════════════════╗
/// ║  DEQUE - Double-Ended Queue                                                  ║
/// ╠══════════════════════════════════════════════════════════════════════════════╣
/// ║                                                                              ║
/// ║  A deque allows insertion and removal from BOTH ends in O(1).               ║
/// ║                                                                              ║
/// ║     AddFirst        AddLast                                                  ║
/// ║         ↓               ↓                                                    ║
/// ║       ┌───┬───┬───┬───┬───┐                                                  ║
/// ║       │ A │ B │ C │ D │ E │                                                  ║
/// ║       └───┴───┴───┴───┴───┘                                                  ║
/// ║         ↑               ↑                                                    ║
/// ║    RemoveFirst     RemoveLast                                                ║
/// ║                                                                              ║
/// ║  It's a generalization that can act as:                                      ║
/// ║  • Stack (use one end only)                                                  ║
/// ║  • Queue (add at one end, remove from other)                                 ║
/// ║                                                                              ║
/// ║  USE CASES:                                                                  ║
/// ║  ──────────                                                                  ║
/// ║  • Sliding window maximum/minimum                                            ║
/// ║  • Work-stealing algorithms                                                  ║
/// ║  • Palindrome checking                                                       ║
/// ║  • Undo/Redo with limited history                                            ║
/// ║                                                                              ║
/// ║  REAL-WORLD: C# LinkedList<T>, Python collections.deque                      ║
/// ║                                                                              ║
/// ╚══════════════════════════════════════════════════════════════════════════════╝
/// </summary>
public class Deque<T>
{
    private readonly DoublyLinkedList<T> _list = new();

    public int Count => _list.Count;
    public bool IsEmpty => _list.IsEmpty;

    public void AddFirst(T item) => _list.AddFirst(item);
    public void AddLast(T item) => _list.AddLast(item);
    public T RemoveFirst() => _list.RemoveFirst();
    public T RemoveLast() => _list.RemoveLast();

    public T PeekFirst()
    {
        var head = _list.GetHead();
        if (head == null) throw new InvalidOperationException("Deque is empty");
        return head.Data;
    }

    public T PeekLast()
    {
        var tail = _list.GetTail();
        if (tail == null) throw new InvalidOperationException("Deque is empty");
        return tail.Data;
    }

    public override string ToString() => _list.ToString();
}


// ═══════════════════════════════════════════════════════════════════════════════
//                              DEMONSTRATION
// ═══════════════════════════════════════════════════════════════════════════════

public static class StackQueueDemo
{
    public static void Demo()
    {
        Console.WriteLine("═══════════════════════════════════════════════════════════════");
        Console.WriteLine("                 STACK AND QUEUE DEMONSTRATION");
        Console.WriteLine("═══════════════════════════════════════════════════════════════\n");

        DemoStack();
        DemoQueue();
        DemoDeque();
        DemoBalancedParentheses();
    }

    private static void DemoStack()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│           STACK - LIFO (Last In, First Out)                 │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        var stack = new MyStack<string>();

        Console.WriteLine("Pushing elements: A, B, C, D");
        Console.WriteLine("─────────────────────────────────────────────────────────────");
        foreach (var item in new[] { "A", "B", "C", "D" })
        {
            stack.Push(item);
            Console.WriteLine($"  Push({item}): {stack.ToStringHorizontal()}");
        }

        Console.WriteLine("\nStack visualization:");
        Console.WriteLine(stack);

        Console.WriteLine("\nPopping elements (LIFO order):");
        Console.WriteLine("─────────────────────────────────────────────────────────────");
        while (!stack.IsEmpty)
        {
            Console.WriteLine($"  Pop(): {stack.Pop()} → {stack.ToStringHorizontal()}");
        }
        Console.WriteLine();
    }

    private static void DemoQueue()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│           QUEUE - FIFO (First In, First Out)                │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        var queue = new MyQueue<string>();

        Console.WriteLine("Enqueueing elements: A, B, C, D");
        Console.WriteLine("─────────────────────────────────────────────────────────────");
        foreach (var item in new[] { "A", "B", "C", "D" })
        {
            queue.Enqueue(item);
            Console.WriteLine($"  Enqueue({item}): {queue}");
            Console.WriteLine($"    Internal array: {queue.ToStringInternal()}");
        }

        Console.WriteLine("\nDequeue some, then enqueue more (watch circular wrapping!):");
        Console.WriteLine("─────────────────────────────────────────────────────────────");
        Console.WriteLine($"  Dequeue(): {queue.Dequeue()}");
        Console.WriteLine($"    {queue} | Internal: {queue.ToStringInternal()}");
        Console.WriteLine($"  Dequeue(): {queue.Dequeue()}");
        Console.WriteLine($"    {queue} | Internal: {queue.ToStringInternal()}");
        queue.Enqueue("E");
        Console.WriteLine($"  Enqueue(E): {queue}");
        Console.WriteLine($"    Internal: {queue.ToStringInternal()} ← Notice E wrapped to front!");

        Console.WriteLine("\nDequeueing remaining elements (FIFO order):");
        Console.WriteLine("─────────────────────────────────────────────────────────────");
        while (!queue.IsEmpty)
        {
            Console.WriteLine($"  Dequeue(): {queue.Dequeue()}");
        }
        Console.WriteLine();
    }

    private static void DemoDeque()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│               DEQUE - Double-Ended Queue                    │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        var deque = new Deque<int>();

        Console.WriteLine("Adding from both ends:");
        Console.WriteLine("─────────────────────────────────────────────────────────────");
        deque.AddLast(2);
        Console.WriteLine($"  AddLast(2):  {deque}");
        deque.AddFirst(1);
        Console.WriteLine($"  AddFirst(1): {deque}");
        deque.AddLast(3);
        Console.WriteLine($"  AddLast(3):  {deque}");
        deque.AddFirst(0);
        Console.WriteLine($"  AddFirst(0): {deque}");

        Console.WriteLine("\nRemoving from both ends:");
        Console.WriteLine("─────────────────────────────────────────────────────────────");
        Console.WriteLine($"  RemoveFirst(): {deque.RemoveFirst()} → {deque}");
        Console.WriteLine($"  RemoveLast():  {deque.RemoveLast()} → {deque}");
        Console.WriteLine();
    }

    private static void DemoBalancedParentheses()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│  CLASSIC STACK APPLICATION: Balanced Parentheses Check      │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        string[] testCases = { "({[]})", "([)]", "((()))", "({[})", "" };

        Console.WriteLine("Algorithm: Push opening brackets, pop and match for closing\n");

        foreach (var s in testCases)
        {
            bool isBalanced = IsBalanced(s);
            Console.WriteLine($"  \"{s}\" → {(isBalanced ? "Balanced" : "NOT Balanced")}");
        }
        Console.WriteLine();
    }

    private static bool IsBalanced(string s)
    {
        var stack = new MyStack<char>();
        var pairs = new Dictionary<char, char>
        {
            { ')', '(' },
            { ']', '[' },
            { '}', '{' }
        };

        foreach (char c in s)
        {
            if (c == '(' || c == '[' || c == '{')
            {
                stack.Push(c);
            }
            else if (c == ')' || c == ']' || c == '}')
            {
                if (stack.IsEmpty || stack.Pop() != pairs[c])
                    return false;
            }
        }

        return stack.IsEmpty;
    }
}
