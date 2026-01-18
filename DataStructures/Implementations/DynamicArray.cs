namespace LeetCodePatterns.DataStructures.Implementations;

/// <summary>
/// ╔══════════════════════════════════════════════════════════════════════════════╗
/// ║                         DYNAMIC ARRAY (ArrayList)                             ║
/// ╠══════════════════════════════════════════════════════════════════════════════╣
/// ║  WHAT IS IT?                                                                  ║
/// ║  -----------                                                                  ║
/// ║  A dynamic array is a resizable array that grows automatically when needed.  ║
/// ║  Unlike static arrays with fixed size, dynamic arrays can expand.            ║
/// ║                                                                              ║
/// ║  HOW IT WORKS INTERNALLY                                                     ║
/// ║  ────────────────────────                                                    ║
/// ║  1. Starts with an initial capacity (e.g., 4 elements)                       ║
/// ║  2. When array is full and we need to add more:                              ║
/// ║     a. Create a NEW array with 2x the capacity                               ║
/// ║     b. Copy all elements from old array to new array                         ║
/// ║     c. Use the new array going forward                                       ║
/// ║  3. This "doubling" strategy gives amortized O(1) insertion                  ║
/// ║                                                                              ║
/// ║  WHY DOUBLE THE SIZE?                                                        ║
/// ║  ────────────────────                                                        ║
/// ║  If we only added 1 extra slot, we'd copy n elements n times = O(n²)         ║
/// ║  By doubling, we copy less frequently. Over n insertions, total copies       ║
/// ║  are n + n/2 + n/4 + ... ≈ 2n = O(n), so each insert is O(1) amortized.      ║
/// ║                                                                              ║
/// ║  TIME COMPLEXITY                                                             ║
/// ║  ───────────────                                                             ║
/// ║  • Access by index: O(1)   - Direct memory access                            ║
/// ║  • Add at end: O(1)*       - Amortized (occasional O(n) for resize)          ║
/// ║  • Insert at index: O(n)   - Must shift elements                             ║
/// ║  • Remove at index: O(n)   - Must shift elements                             ║
/// ║  • Search: O(n)            - Must scan all elements                          ║
/// ║                                                                              ║
/// ║  SPACE COMPLEXITY: O(n)                                                      ║
/// ║                                                                              ║
/// ║  REAL-WORLD IMPLEMENTATIONS                                                  ║
/// ║  ──────────────────────────                                                  ║
/// ║  • C#: List<T>                                                               ║
/// ║  • Java: ArrayList<T>                                                        ║
/// ║  • Python: list                                                              ║
/// ║  • C++: std::vector<T>                                                       ║
/// ║                                                                              ║
/// ║  USE CASES                                                                   ║
/// ║  ─────────                                                                   ║
/// ║  • When you need fast random access by index                                 ║
/// ║  • When most operations are at the end (add/remove)                          ║
/// ║  • When you don't know the size upfront                                      ║
/// ║  • Implementing stacks, queues, heaps                                        ║
/// ╚══════════════════════════════════════════════════════════════════════════════╝
/// </summary>
public class DynamicArray<T>
{
    private T[] _items;          // Internal array storage
    private int _count;          // Number of elements currently stored
    private const int DefaultCapacity = 4;

    /// <summary>
    /// Current number of elements in the array.
    /// </summary>
    public int Count => _count;

    /// <summary>
    /// Current capacity (how many elements can fit before resize).
    /// </summary>
    public int Capacity => _items.Length;

    public DynamicArray()
    {
        _items = new T[DefaultCapacity];
        _count = 0;
    }

    public DynamicArray(int initialCapacity)
    {
        if (initialCapacity < 0)
            throw new ArgumentOutOfRangeException(nameof(initialCapacity));

        _items = new T[initialCapacity == 0 ? DefaultCapacity : initialCapacity];
        _count = 0;
    }

    /// <summary>
    /// Access element by index - O(1)
    ///
    /// HOW IT WORKS:
    /// Arrays store elements in contiguous memory.
    /// Address of element[i] = baseAddress + (i × elementSize)
    /// This direct calculation gives O(1) access.
    /// </summary>
    public T this[int index]
    {
        get
        {
            if (index < 0 || index >= _count)
                throw new IndexOutOfRangeException();
            return _items[index];
        }
        set
        {
            if (index < 0 || index >= _count)
                throw new IndexOutOfRangeException();
            _items[index] = value;
        }
    }

    /// <summary>
    /// Add element at the end - O(1) amortized
    ///
    /// HOW IT WORKS:
    /// 1. Check if array is full (count == capacity)
    /// 2. If full, double the capacity (expensive but rare)
    /// 3. Place element at _items[_count]
    /// 4. Increment count
    /// </summary>
    public void Add(T item)
    {
        // Resize if necessary
        if (_count == _items.Length)
        {
            Resize(_items.Length * 2);
        }

        _items[_count] = item;
        _count++;
    }

    /// <summary>
    /// Insert element at specific index - O(n)
    ///
    /// HOW IT WORKS:
    /// 1. Check if resize needed
    /// 2. Shift all elements from index onwards to the right by 1
    /// 3. Place new element at the index
    ///
    /// Visual:
    /// Before: [A, B, C, D, _, _]  Insert 'X' at index 2
    ///              ↓
    /// Shift:  [A, B, _, C, D, _]  Move C,D right
    ///              ↓
    /// After:  [A, B, X, C, D, _]  Insert X
    /// </summary>
    public void Insert(int index, T item)
    {
        if (index < 0 || index > _count)
            throw new IndexOutOfRangeException();

        if (_count == _items.Length)
        {
            Resize(_items.Length * 2);
        }

        // Shift elements to the right
        // Start from end to avoid overwriting
        for (int i = _count; i > index; i--)
        {
            _items[i] = _items[i - 1];
        }

        _items[index] = item;
        _count++;
    }

    /// <summary>
    /// Remove element at index - O(n)
    ///
    /// HOW IT WORKS:
    /// 1. Shift all elements after index to the left by 1
    /// 2. Decrement count
    /// 3. Optionally clear the last slot (for GC with reference types)
    ///
    /// Visual:
    /// Before: [A, B, X, C, D]  Remove at index 2
    ///              ↓
    /// Shift:  [A, B, C, D, D]  Move C,D left
    ///              ↓
    /// After:  [A, B, C, D, _]  Clear last slot
    /// </summary>
    public void RemoveAt(int index)
    {
        if (index < 0 || index >= _count)
            throw new IndexOutOfRangeException();

        // Shift elements to the left
        for (int i = index; i < _count - 1; i++)
        {
            _items[i] = _items[i + 1];
        }

        _count--;
        _items[_count] = default!; // Clear the last slot (helps GC)
    }

    /// <summary>
    /// Remove first occurrence of item - O(n)
    /// </summary>
    public bool Remove(T item)
    {
        int index = IndexOf(item);
        if (index >= 0)
        {
            RemoveAt(index);
            return true;
        }
        return false;
    }

    /// <summary>
    /// Find index of element - O(n)
    ///
    /// HOW IT WORKS:
    /// Linear search - check each element one by one.
    /// No way to do better without additional data structures.
    /// </summary>
    public int IndexOf(T item)
    {
        for (int i = 0; i < _count; i++)
        {
            if (EqualityComparer<T>.Default.Equals(_items[i], item))
                return i;
        }
        return -1;
    }

    /// <summary>
    /// Check if element exists - O(n)
    /// </summary>
    public bool Contains(T item) => IndexOf(item) >= 0;

    /// <summary>
    /// Clear all elements - O(n) for reference types, O(1) for value types
    /// </summary>
    public void Clear()
    {
        // Clear references to help garbage collector
        Array.Clear(_items, 0, _count);
        _count = 0;
    }

    /// <summary>
    /// Resize internal array - O(n)
    ///
    /// HOW IT WORKS:
    /// 1. Create new array with new capacity
    /// 2. Copy all elements from old array to new array
    /// 3. Replace old array reference with new array
    ///
    /// This is the "expensive" operation that happens occasionally.
    /// </summary>
    private void Resize(int newCapacity)
    {
        T[] newItems = new T[newCapacity];

        // Copy elements to new array
        for (int i = 0; i < _count; i++)
        {
            newItems[i] = _items[i];
        }

        _items = newItems;
    }

    /// <summary>
    /// Convert to regular array - O(n)
    /// </summary>
    public T[] ToArray()
    {
        T[] result = new T[_count];
        Array.Copy(_items, result, _count);
        return result;
    }

    public override string ToString()
    {
        return $"[{string.Join(", ", ToArray())}] (Count: {_count}, Capacity: {Capacity})";
    }

    // ═══════════════════════════════════════════════════════════════════════════
    //                              DEMONSTRATION
    // ═══════════════════════════════════════════════════════════════════════════

    public static void Demo()
    {
        Console.WriteLine("═══════════════════════════════════════════════════════════════");
        Console.WriteLine("              DYNAMIC ARRAY DEMONSTRATION");
        Console.WriteLine("═══════════════════════════════════════════════════════════════\n");

        var arr = new DynamicArray<int>();

        Console.WriteLine("Created empty dynamic array with default capacity 4");
        Console.WriteLine($"Initial state: {arr}\n");

        // Demonstrate adding elements and automatic resizing
        Console.WriteLine("Adding elements 10, 20, 30, 40:");
        Console.WriteLine("─────────────────────────────────────────────────────────────");
        for (int i = 1; i <= 4; i++)
        {
            arr.Add(i * 10);
            Console.WriteLine($"  Added {i * 10}: {arr}");
        }

        Console.WriteLine("\nAdding element 50 (triggers resize!):");
        Console.WriteLine("─────────────────────────────────────────────────────────────");
        Console.WriteLine($"  Before: Capacity = {arr.Capacity}");
        arr.Add(50);
        Console.WriteLine($"  After:  {arr}");
        Console.WriteLine("  Notice: Capacity doubled from 4 to 8!\n");

        // Demonstrate insertion
        Console.WriteLine("Inserting 25 at index 2:");
        Console.WriteLine("─────────────────────────────────────────────────────────────");
        Console.WriteLine($"  Before: {arr}");
        arr.Insert(2, 25);
        Console.WriteLine($"  After:  {arr}");
        Console.WriteLine("  Elements at index 2+ shifted right\n");

        // Demonstrate removal
        Console.WriteLine("Removing element at index 1:");
        Console.WriteLine("─────────────────────────────────────────────────────────────");
        Console.WriteLine($"  Before: {arr}");
        arr.RemoveAt(1);
        Console.WriteLine($"  After:  {arr}");
        Console.WriteLine("  Elements shifted left to fill gap\n");

        // Demonstrate access
        Console.WriteLine("Random access by index:");
        Console.WriteLine("─────────────────────────────────────────────────────────────");
        Console.WriteLine($"  arr[0] = {arr[0]}");
        Console.WriteLine($"  arr[2] = {arr[2]}");
        Console.WriteLine("  This is O(1) - direct memory access!\n");

        // Demonstrate search
        Console.WriteLine("Searching for elements:");
        Console.WriteLine("─────────────────────────────────────────────────────────────");
        Console.WriteLine($"  Contains(30): {arr.Contains(30)}");
        Console.WriteLine($"  Contains(99): {arr.Contains(99)}");
        Console.WriteLine($"  IndexOf(40): {arr.IndexOf(40)}");
        Console.WriteLine("  Search is O(n) - must scan elements\n");
    }
}
