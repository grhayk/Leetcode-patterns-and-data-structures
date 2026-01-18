namespace LeetCodePatterns.DataStructures.Implementations;

/// <summary>
/// ╔══════════════════════════════════════════════════════════════════════════════╗
/// ║                              BINARY HEAP                                      ║
/// ║                          (Priority Queue Foundation)                          ║
/// ╠══════════════════════════════════════════════════════════════════════════════╣
/// ║                                                                              ║
/// ║  WHAT IS IT?                                                                  ║
/// ║  -----------                                                                  ║
/// ║  A complete binary tree where each parent has a specific relationship        ║
/// ║  with its children (either always smaller or always larger).                 ║
/// ║                                                                              ║
/// ║  MIN-HEAP: Parent ≤ Children (smallest at root)                              ║
/// ║  MAX-HEAP: Parent ≥ Children (largest at root)                               ║
/// ║                                                                              ║
/// ║  HEAP PROPERTY VISUALIZATION (Min-Heap):                                     ║
/// ║  ────────────────────────────────────────                                    ║
/// ║                                                                              ║
/// ║              1           ← Root is minimum                                   ║
/// ║            /   \                                                             ║
/// ║           3     2        ← Each parent ≤ children                            ║
/// ║          / \   / \                                                           ║
/// ║         5   4 8   7                                                          ║
/// ║                                                                              ║
/// ║  ARRAY REPRESENTATION (The clever part!)                                     ║
/// ║  ─────────────────────────────────────────                                   ║
/// ║  We store the tree in an array using these formulas:                         ║
/// ║                                                                              ║
/// ║  For node at index i:                                                        ║
/// ║  • Parent index:      (i - 1) / 2                                            ║
/// ║  • Left child index:  2*i + 1                                                ║
/// ║  • Right child index: 2*i + 2                                                ║
/// ║                                                                              ║
/// ║  Tree:        1                Array: [1, 3, 2, 5, 4, 8, 7]                   ║
/// ║             /   \              Index:  0  1  2  3  4  5  6                    ║
/// ║            3     2                                                           ║
/// ║           / \   / \            Parent of index 4 = (4-1)/2 = 1               ║
/// ║          5   4 8   7           Children of index 1 = 2*1+1=3, 2*1+2=4        ║
/// ║                                                                              ║
/// ║  OPERATIONS                                                                  ║
/// ║  ──────────                                                                  ║
/// ║  • Insert: Add at end, then "bubble up" (heapify up)    O(log n)            ║
/// ║  • Extract: Remove root, move last to root, "sink down" O(log n)            ║
/// ║  • Peek: Return root                                    O(1)                 ║
/// ║  • Build heap from array:                               O(n)                 ║
/// ║                                                                              ║
/// ║  USE CASES                                                                   ║
/// ║  ─────────                                                                   ║
/// ║  • Priority Queues (task scheduling, event handling)                         ║
/// ║  • Heap Sort                                                                 ║
/// ║  • Finding K largest/smallest elements                                       ║
/// ║  • Median finding (two heaps)                                                ║
/// ║  • Dijkstra's algorithm, Prim's algorithm                                    ║
/// ║                                                                              ║
/// ║  REAL-WORLD: C# PriorityQueue<T,P>, Java PriorityQueue<E>                    ║
/// ║                                                                              ║
/// ╚══════════════════════════════════════════════════════════════════════════════╝
/// </summary>
public class MinHeap<T> where T : IComparable<T>
{
    private readonly List<T> _heap;

    public int Count => _heap.Count;
    public bool IsEmpty => _heap.Count == 0;

    public MinHeap()
    {
        _heap = new List<T>();
    }

    public MinHeap(IEnumerable<T> items)
    {
        _heap = new List<T>(items);
        BuildHeap();
    }

    /// <summary>
    /// Insert element - O(log n)
    ///
    /// HOW IT WORKS:
    /// 1. Add element at the END of array (maintains complete tree property)
    /// 2. "Bubble up": Compare with parent, swap if smaller
    /// 3. Repeat until heap property is restored
    ///
    /// Example: Insert 0 into [1, 3, 2, 5, 4]
    ///
    /// Step 1: Add at end    [1, 3, 2, 5, 4, 0]
    ///                                      ↑
    /// Step 2: Compare 0 with parent (2): 0 < 2, swap
    ///                       [1, 3, 0, 5, 4, 2]
    ///                            ↑
    /// Step 3: Compare 0 with parent (1): 0 < 1, swap
    ///                       [0, 3, 1, 5, 4, 2]
    ///                        ↑ Now at root, done!
    /// </summary>
    public void Insert(T item)
    {
        _heap.Add(item);
        HeapifyUp(_heap.Count - 1);
    }

    /// <summary>
    /// Extract minimum element - O(log n)
    ///
    /// HOW IT WORKS:
    /// 1. Save the root (minimum element)
    /// 2. Move LAST element to root position
    /// 3. "Sink down": Compare with children, swap with smaller child
    /// 4. Repeat until heap property is restored
    ///
    /// Example: Extract from [1, 3, 2, 5, 4, 8]
    ///
    /// Step 1: Save 1, move last to root [8, 3, 2, 5, 4]
    ///                                    ↑
    /// Step 2: Compare 8 with children (3, 2): 2 is smallest, swap
    ///                                   [2, 3, 8, 5, 4]
    ///                                         ↑
    /// Step 3: 8 has no children, done!
    /// Return: 1
    /// </summary>
    public T ExtractMin()
    {
        if (_heap.Count == 0)
            throw new InvalidOperationException("Heap is empty");

        T min = _heap[0];

        // Move last element to root
        _heap[0] = _heap[^1];
        _heap.RemoveAt(_heap.Count - 1);

        // Restore heap property
        if (_heap.Count > 0)
        {
            HeapifyDown(0);
        }

        return min;
    }

    /// <summary>
    /// Peek at minimum without removing - O(1)
    /// </summary>
    public T Peek()
    {
        if (_heap.Count == 0)
            throw new InvalidOperationException("Heap is empty");

        return _heap[0];
    }

    /// <summary>
    /// Bubble up: Restore heap property by moving element up
    /// </summary>
    private void HeapifyUp(int index)
    {
        while (index > 0)
        {
            int parentIndex = (index - 1) / 2;

            // If current is not smaller than parent, we're done
            if (_heap[index].CompareTo(_heap[parentIndex]) >= 0)
                break;

            // Swap with parent
            Swap(index, parentIndex);
            index = parentIndex;
        }
    }

    /// <summary>
    /// Sink down: Restore heap property by moving element down
    /// </summary>
    private void HeapifyDown(int index)
    {
        int size = _heap.Count;

        while (true)
        {
            int smallest = index;
            int leftChild = 2 * index + 1;
            int rightChild = 2 * index + 2;

            // Check if left child is smaller
            if (leftChild < size && _heap[leftChild].CompareTo(_heap[smallest]) < 0)
            {
                smallest = leftChild;
            }

            // Check if right child is even smaller
            if (rightChild < size && _heap[rightChild].CompareTo(_heap[smallest]) < 0)
            {
                smallest = rightChild;
            }

            // If current is already smallest, we're done
            if (smallest == index)
                break;

            Swap(index, smallest);
            index = smallest;
        }
    }

    /// <summary>
    /// Build heap from existing array - O(n)
    ///
    /// WHY O(n) and not O(n log n)?
    /// We only heapify non-leaf nodes (half the nodes).
    /// Nodes closer to leaves do less work.
    /// Mathematical analysis shows total work is O(n).
    /// </summary>
    private void BuildHeap()
    {
        // Start from last non-leaf node and heapify down
        for (int i = _heap.Count / 2 - 1; i >= 0; i--)
        {
            HeapifyDown(i);
        }
    }

    private void Swap(int i, int j)
    {
        (_heap[i], _heap[j]) = (_heap[j], _heap[i]);
    }

    public override string ToString()
    {
        return $"[{string.Join(", ", _heap)}]";
    }

    /// <summary>
    /// Visualize as tree structure
    /// </summary>
    public string ToTreeString()
    {
        if (_heap.Count == 0) return "Empty";

        var lines = new List<string>();
        int level = 0;
        int index = 0;

        while (index < _heap.Count)
        {
            int levelSize = (int)Math.Pow(2, level);
            var levelItems = new List<string>();

            for (int i = 0; i < levelSize && index < _heap.Count; i++, index++)
            {
                levelItems.Add(_heap[index]?.ToString() ?? "null");
            }

            int spacing = (int)Math.Pow(2, Math.Max(0, 4 - level));
            string padding = new(' ', spacing);
            lines.Add(padding + string.Join(padding + padding, levelItems));
            level++;
        }

        return string.Join("\n", lines);
    }
}


/// <summary>
/// Max-Heap implementation (largest element at root)
/// </summary>
public class MaxHeap<T> where T : IComparable<T>
{
    private readonly List<T> _heap;

    public int Count => _heap.Count;
    public bool IsEmpty => _heap.Count == 0;

    public MaxHeap()
    {
        _heap = new List<T>();
    }

    public void Insert(T item)
    {
        _heap.Add(item);
        HeapifyUp(_heap.Count - 1);
    }

    public T ExtractMax()
    {
        if (_heap.Count == 0)
            throw new InvalidOperationException("Heap is empty");

        T max = _heap[0];
        _heap[0] = _heap[^1];
        _heap.RemoveAt(_heap.Count - 1);

        if (_heap.Count > 0)
            HeapifyDown(0);

        return max;
    }

    public T Peek() => _heap.Count > 0 ? _heap[0] : throw new InvalidOperationException("Heap is empty");

    private void HeapifyUp(int index)
    {
        while (index > 0)
        {
            int parentIndex = (index - 1) / 2;
            if (_heap[index].CompareTo(_heap[parentIndex]) <= 0)
                break;

            Swap(index, parentIndex);
            index = parentIndex;
        }
    }

    private void HeapifyDown(int index)
    {
        int size = _heap.Count;

        while (true)
        {
            int largest = index;
            int leftChild = 2 * index + 1;
            int rightChild = 2 * index + 2;

            if (leftChild < size && _heap[leftChild].CompareTo(_heap[largest]) > 0)
                largest = leftChild;

            if (rightChild < size && _heap[rightChild].CompareTo(_heap[largest]) > 0)
                largest = rightChild;

            if (largest == index)
                break;

            Swap(index, largest);
            index = largest;
        }
    }

    private void Swap(int i, int j) => (_heap[i], _heap[j]) = (_heap[j], _heap[i]);

    public override string ToString() => $"[{string.Join(", ", _heap)}]";
}


// ═══════════════════════════════════════════════════════════════════════════════
//                              DEMONSTRATION
// ═══════════════════════════════════════════════════════════════════════════════

public static class BinaryHeapDemo
{
    public static void Demo()
    {
        Console.WriteLine("═══════════════════════════════════════════════════════════════");
        Console.WriteLine("                    BINARY HEAP DEMONSTRATION");
        Console.WriteLine("═══════════════════════════════════════════════════════════════\n");

        DemoMinHeap();
        DemoMaxHeap();
        DemoHeapSort();
    }

    private static void DemoMinHeap()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│       MIN-HEAP (smallest element always at root)            │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        var minHeap = new MinHeap<int>();

        Console.WriteLine("Inserting: 5, 3, 8, 1, 2, 7");
        Console.WriteLine("─────────────────────────────────────────────────────────────");

        foreach (int num in new[] { 5, 3, 8, 1, 2, 7 })
        {
            minHeap.Insert(num);
            Console.WriteLine($"  Insert({num}):");
            Console.WriteLine($"    Array: {minHeap}");
            Console.WriteLine($"    Tree:");
            Console.WriteLine(IndentLines(minHeap.ToTreeString(), "    "));
            Console.WriteLine();
        }

        Console.WriteLine("Extracting all elements (will come out in sorted order!):");
        Console.WriteLine("─────────────────────────────────────────────────────────────");
        var extracted = new List<int>();
        while (!minHeap.IsEmpty)
        {
            int min = minHeap.ExtractMin();
            extracted.Add(min);
            Console.WriteLine($"  ExtractMin() = {min}, Remaining: {minHeap}");
        }
        Console.WriteLine($"\nExtracted in order: [{string.Join(", ", extracted)}] ← Sorted!\n");
    }

    private static void DemoMaxHeap()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│       MAX-HEAP (largest element always at root)             │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        var maxHeap = new MaxHeap<int>();

        Console.WriteLine("Inserting: 5, 3, 8, 1, 2, 7");
        foreach (int num in new[] { 5, 3, 8, 1, 2, 7 })
        {
            maxHeap.Insert(num);
        }

        Console.WriteLine($"After all insertions: {maxHeap}");
        Console.WriteLine($"Peek (max element): {maxHeap.Peek()}\n");

        Console.WriteLine("Extracting all elements:");
        var extracted = new List<int>();
        while (!maxHeap.IsEmpty)
        {
            extracted.Add(maxHeap.ExtractMax());
        }
        Console.WriteLine($"Extracted in order: [{string.Join(", ", extracted)}] ← Descending!\n");
    }

    private static void DemoHeapSort()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│          HEAP SORT (using heap to sort an array)            │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        int[] arr = { 64, 34, 25, 12, 22, 11, 90 };
        Console.WriteLine($"Original array: [{string.Join(", ", arr)}]\n");

        Console.WriteLine("Heap Sort Algorithm:");
        Console.WriteLine("1. Build a heap from the array");
        Console.WriteLine("2. Repeatedly extract min/max to get sorted order\n");

        // Using our MinHeap
        var heap = new MinHeap<int>(arr);
        Console.WriteLine($"Heap built: {heap}");

        var sorted = new List<int>();
        while (!heap.IsEmpty)
        {
            sorted.Add(heap.ExtractMin());
        }

        Console.WriteLine($"Sorted array: [{string.Join(", ", sorted)}]");
        Console.WriteLine("\nTime Complexity: O(n log n)");
        Console.WriteLine("Space Complexity: O(n) for this implementation, O(1) for in-place\n");
    }

    private static string IndentLines(string text, string indent)
    {
        return string.Join("\n", text.Split('\n').Select(line => indent + line));
    }
}
