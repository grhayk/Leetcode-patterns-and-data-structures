namespace LeetCodePatterns.DataStructures;

/// <summary>
/// ╔══════════════════════════════════════════════════════════════════════════════════════════╗
/// ║                                                                                          ║
/// ║                    C# COLLECTIONS QUICK REFERENCE GUIDE                                  ║
/// ║                    ────────────────────────────────────                                  ║
/// ║                                                                                          ║
/// ║   A practical guide to choosing the right collection for your needs                      ║
/// ║                                                                                          ║
/// ╚══════════════════════════════════════════════════════════════════════════════════════════╝
///
///
/// ════════════════════════════════════════════════════════════════════════════════════════════
/// DECISION FLOWCHART: "Which Collection Should I Use?"
/// ════════════════════════════════════════════════════════════════════════════════════════════
///
///   Start
///     │
///     ▼
///   Need key-value pairs? ──Yes──► Need sorted keys? ──Yes──► SortedDictionary&lt;K,V&gt;
///     │                                    │
///     No                                   No
///     │                                    │
///     ▼                                    ▼
///   Need only unique values? ────────► Dictionary&lt;K,V&gt;
///     │
///     Yes
///     │
///     ▼
///   Need sorted order? ──Yes──► SortedSet&lt;T&gt;
///     │
///     No
///     │
///     ▼
///   HashSet&lt;T&gt;
///
///   ─────────────────────────────────────────────────────────────────────────
///
///   Need ordered collection?
///     │
///     ▼
///   LIFO (Last In First Out)? ──Yes──► Stack&lt;T&gt;
///     │
///     No
///     │
///     ▼
///   FIFO (First In First Out)? ──Yes──► Queue&lt;T&gt;
///     │
///     No
///     │
///     ▼
///   Need priority ordering? ──Yes──► PriorityQueue&lt;T,P&gt;
///     │
///     No
///     │
///     ▼
///   Need fast index access? ──Yes──► List&lt;T&gt; (or T[] array)
///     │
///     No
///     │
///     ▼
///   Frequent insert/delete at ends? ──Yes──► LinkedList&lt;T&gt;
///     │
///     No
///     │
///     ▼
///   List&lt;T&gt; (default choice for most cases)
///
///
/// ════════════════════════════════════════════════════════════════════════════════════════════
/// COLLECTION COMPARISON TABLE
/// ════════════════════════════════════════════════════════════════════════════════════════════
///
/// ┌────────────────────┬──────────┬──────────┬──────────┬──────────┬─────────────────────────┐
/// │ Collection         │ Add      │ Remove   │ Access   │ Search   │ Best For                │
/// ├────────────────────┼──────────┼──────────┼──────────┼──────────┼─────────────────────────┤
/// │ List&lt;T&gt;            │ O(1)*    │ O(n)     │ O(1)     │ O(n)     │ Random access, iteration│
/// │ LinkedList&lt;T&gt;      │ O(1)     │ O(1)     │ O(n)     │ O(n)     │ Frequent insert/delete  │
/// │ Stack&lt;T&gt;           │ O(1)*    │ O(1)     │ O(1)top  │ O(n)     │ LIFO operations         │
/// │ Queue&lt;T&gt;           │ O(1)*    │ O(1)     │ O(1)front│ O(n)     │ FIFO operations         │
/// │ HashSet&lt;T&gt;         │ O(1)     │ O(1)     │ N/A      │ O(1)     │ Unique items, membership│
/// │ Dictionary&lt;K,V&gt;    │ O(1)     │ O(1)     │ O(1)     │ O(1)key  │ Key-value lookup        │
/// │ SortedSet&lt;T&gt;       │ O(log n) │ O(log n) │ N/A      │ O(log n) │ Sorted unique items     │
/// │ SortedDict&lt;K,V&gt;    │ O(log n) │ O(log n) │ O(log n) │ O(log n) │ Sorted key-value        │
/// │ PriorityQueue&lt;T,P&gt; │ O(log n) │ O(log n) │ O(1)min  │ O(n)     │ Priority-based retrieval│
/// └────────────────────┴──────────┴──────────┴──────────┴──────────┴─────────────────────────┘
///
/// * Amortized O(1) - occasional O(n) when resizing
///
///
/// ════════════════════════════════════════════════════════════════════════════════════════════
/// DETAILED COLLECTION GUIDE
/// ════════════════════════════════════════════════════════════════════════════════════════════
///
///
/// ─────────────────────────────────────────────────────────────────────────────────────────────
/// LIST&lt;T&gt; - The Default Choice
/// ─────────────────────────────────────────────────────────────────────────────────────────────
///
/// Internal: Dynamic array (like our DynamicArray implementation)
///
/// USE WHEN:
/// • You need fast access by index
/// • You mostly add/remove at the end
/// • You don't know the size upfront
/// • You need to iterate frequently
///
/// AVOID WHEN:
/// • Frequent insertions/deletions in the middle
/// • You need fast search (use HashSet or Dictionary)
///
/// EXAMPLE:
///     var list = new List&lt;int&gt; { 1, 2, 3 };
///     list.Add(4);           // O(1) amortized
///     int x = list[2];       // O(1) random access
///     list.Insert(1, 10);    // O(n) - shifts elements
///     list.Remove(10);       // O(n) - finds and shifts
///
///
/// ─────────────────────────────────────────────────────────────────────────────────────────────
/// DICTIONARY&lt;K,V&gt; - Key-Value Storage (Hash Table)
/// ─────────────────────────────────────────────────────────────────────────────────────────────
///
/// Internal: Hash table with separate chaining
///
/// USE WHEN:
/// • You need to look up values by key
/// • Counting frequencies
/// • Caching/memoization
/// • Two Sum type problems
/// • Building indexes
///
/// EXAMPLE:
///     var dict = new Dictionary&lt;string, int&gt;();
///     dict["apple"] = 5;                    // O(1) add/update
///     int count = dict["apple"];            // O(1) lookup
///     bool exists = dict.ContainsKey("x");  // O(1) check
///     dict.TryGetValue("key", out var val); // Safe lookup
///
/// COUNTING PATTERN:
///     var freq = new Dictionary&lt;char, int&gt;();
///     foreach (char c in "hello")
///     {
///         freq[c] = freq.GetValueOrDefault(c, 0) + 1;
///     }
///     // freq = {'h':1, 'e':1, 'l':2, 'o':1}
///
///
/// ─────────────────────────────────────────────────────────────────────────────────────────────
/// HASHSET&lt;T&gt; - Unique Elements with O(1) Lookup
/// ─────────────────────────────────────────────────────────────────────────────────────────────
///
/// Internal: Hash table (keys only, no values)
///
/// USE WHEN:
/// • Checking if element exists (membership testing)
/// • Removing duplicates
/// • Set operations (union, intersection)
/// • Tracking visited nodes
///
/// EXAMPLE:
///     var set = new HashSet&lt;int&gt; { 1, 2, 3 };
///     set.Add(4);              // O(1)
///     set.Add(2);              // No effect - already exists
///     bool has = set.Contains(3);  // O(1) - FAST!
///
///     // Set operations
///     var other = new HashSet&lt;int&gt; { 3, 4, 5 };
///     set.UnionWith(other);        // {1,2,3,4,5}
///     set.IntersectWith(other);    // {3,4}
///     set.ExceptWith(other);       // Elements in set but not other
///
/// DEDUP PATTERN:
///     int[] arr = { 1, 2, 2, 3, 3, 3 };
///     var unique = new HashSet&lt;int&gt;(arr);  // {1, 2, 3}
///
///
/// ─────────────────────────────────────────────────────────────────────────────────────────────
/// STACK&lt;T&gt; - Last In, First Out (LIFO)
/// ─────────────────────────────────────────────────────────────────────────────────────────────
///
/// Internal: Dynamic array
///
/// USE WHEN:
/// • Undo/redo functionality
/// • Expression evaluation (parentheses matching)
/// • DFS traversal (iterative)
/// • Backtracking
/// • Call stack simulation
///
/// EXAMPLE:
///     var stack = new Stack&lt;int&gt;();
///     stack.Push(1);         // Add to top
///     stack.Push(2);
///     stack.Push(3);
///     int top = stack.Pop(); // Remove and return 3
///     int peek = stack.Peek(); // View 2 without removing
///
/// BALANCED PARENTHESES PATTERN:
///     bool IsValid(string s)
///     {
///         var stack = new Stack&lt;char&gt;();
///         var pairs = new Dictionary&lt;char, char&gt;
///             { {')', '('}, {']', '['}, {'}', '{'} };
///
///         foreach (char c in s)
///         {
///             if (pairs.ContainsValue(c))
///                 stack.Push(c);
///             else if (pairs.ContainsKey(c))
///             {
///                 if (stack.Count == 0 || stack.Pop() != pairs[c])
///                     return false;
///             }
///         }
///         return stack.Count == 0;
///     }
///
///
/// ─────────────────────────────────────────────────────────────────────────────────────────────
/// QUEUE&lt;T&gt; - First In, First Out (FIFO)
/// ─────────────────────────────────────────────────────────────────────────────────────────────
///
/// Internal: Circular array (ring buffer)
///
/// USE WHEN:
/// • BFS traversal
/// • Task scheduling
/// • Message queues
/// • Level-order tree traversal
///
/// EXAMPLE:
///     var queue = new Queue&lt;int&gt;();
///     queue.Enqueue(1);      // Add to back
///     queue.Enqueue(2);
///     queue.Enqueue(3);
///     int first = queue.Dequeue(); // Remove from front: 1
///     int peek = queue.Peek();      // View 2 without removing
///
/// BFS PATTERN:
///     void BFS(Node root)
///     {
///         var queue = new Queue&lt;Node&gt;();
///         queue.Enqueue(root);
///
///         while (queue.Count > 0)
///         {
///             var node = queue.Dequeue();
///             Process(node);
///
///             foreach (var child in node.Children)
///                 queue.Enqueue(child);
///         }
///     }
///
///
/// ─────────────────────────────────────────────────────────────────────────────────────────────
/// PRIORITYQUEUE&lt;TElement, TPriority&gt; - Heap-Based Priority (.NET 6+)
/// ─────────────────────────────────────────────────────────────────────────────────────────────
///
/// Internal: Binary min-heap (lowest priority value dequeued first)
///
/// USE WHEN:
/// • Processing items by priority
/// • Dijkstra's shortest path
/// • K largest/smallest elements
/// • Task scheduling with priorities
/// • Merge K sorted lists
///
/// NOTE: It's a MIN-HEAP by default (lowest priority first)!
///       For max-heap behavior, negate priorities or use custom comparer.
///
/// EXAMPLE:
///     var pq = new PriorityQueue&lt;string, int&gt;();
///     pq.Enqueue("Low priority task", 10);
///     pq.Enqueue("High priority task", 1);   // Lower number = higher priority
///     pq.Enqueue("Medium priority", 5);
///
///     while (pq.Count > 0)
///     {
///         string task = pq.Dequeue();
///         // Processes: High (1), Medium (5), Low (10)
///     }
///
/// MAX-HEAP TRICK (negate priorities):
///     var maxHeap = new PriorityQueue&lt;int, int&gt;();
///     maxHeap.Enqueue(5, -5);   // Negate to get max behavior
///     maxHeap.Enqueue(3, -3);
///     maxHeap.Enqueue(8, -8);
///     // Dequeue order: 8, 5, 3
///
/// K LARGEST ELEMENTS:
///     int[] FindKLargest(int[] nums, int k)
///     {
///         var minHeap = new PriorityQueue&lt;int, int&gt;();
///
///         foreach (int num in nums)
///         {
///             minHeap.Enqueue(num, num);
///             if (minHeap.Count > k)
///                 minHeap.Dequeue();  // Remove smallest
///         }
///
///         return minHeap.UnorderedItems.Select(x => x.Element).ToArray();
///     }
///
///
/// ─────────────────────────────────────────────────────────────────────────────────────────────
/// SORTEDSET&lt;T&gt; - Sorted Unique Elements (Red-Black Tree)
/// ─────────────────────────────────────────────────────────────────────────────────────────────
///
/// Internal: Self-balancing Red-Black tree (O(log n) guaranteed)
///
/// USE WHEN:
/// • Need unique elements in sorted order
/// • Need Min/Max in O(log n)
/// • Range queries
/// • Need guaranteed O(log n) (not just average)
///
/// EXAMPLE:
///     var sorted = new SortedSet&lt;int&gt; { 5, 3, 8, 1, 9 };
///     // Stored as: {1, 3, 5, 8, 9} - always sorted!
///
///     int min = sorted.Min;  // 1
///     int max = sorted.Max;  // 9
///
///     // Range view
///     var range = sorted.GetViewBetween(3, 8);  // {3, 5, 8}
///
///
/// ─────────────────────────────────────────────────────────────────────────────────────────────
/// SORTEDDICTIONARY&lt;K,V&gt; - Sorted Key-Value Pairs (Red-Black Tree)
/// ─────────────────────────────────────────────────────────────────────────────────────────────
///
/// Internal: Self-balancing Red-Black tree
///
/// USE WHEN:
/// • Need key-value pairs with keys in sorted order
/// • Iterating in sorted key order
/// • Range-based key lookups
///
/// EXAMPLE:
///     var sorted = new SortedDictionary&lt;string, int&gt;
///     {
///         ["banana"] = 3,
///         ["apple"] = 5,
///         ["cherry"] = 2
///     };
///
///     foreach (var kvp in sorted)
///         Console.WriteLine($"{kvp.Key}: {kvp.Value}");
///     // Output: apple: 5, banana: 3, cherry: 2 (sorted by key!)
///
///
/// ─────────────────────────────────────────────────────────────────────────────────────────────
/// LINKEDLIST&lt;T&gt; - Doubly Linked List
/// ─────────────────────────────────────────────────────────────────────────────────────────────
///
/// Internal: Doubly linked list with head and tail pointers
///
/// USE WHEN:
/// • Frequent insertions/deletions at both ends
/// • Implementing LRU cache (with Dictionary)
/// • Need to remove elements while iterating
///
/// USUALLY AVOID: List&lt;T&gt; is faster for most use cases due to cache locality
///
/// EXAMPLE:
///     var linked = new LinkedList&lt;int&gt;();
///     linked.AddFirst(1);
///     linked.AddLast(3);
///     linked.AddAfter(linked.First!, 2);  // 1 -> 2 -> 3
///
///     linked.RemoveFirst();  // O(1)
///     linked.RemoveLast();   // O(1)
///
///
/// ════════════════════════════════════════════════════════════════════════════════════════════
/// COMMON INTERVIEW PATTERNS - WHICH COLLECTION TO USE
/// ════════════════════════════════════════════════════════════════════════════════════════════
///
/// PATTERN                          │ PRIMARY COLLECTION(S)
/// ─────────────────────────────────┼──────────────────────────────────
/// Two Sum                          │ Dictionary&lt;int, int&gt; (value → index)
/// Contains Duplicate               │ HashSet&lt;int&gt;
/// Anagram Check                    │ Dictionary&lt;char, int&gt; (frequency)
/// Sliding Window                   │ Dictionary or HashSet (for tracking)
/// Top K Elements                   │ PriorityQueue&lt;T, int&gt;
/// BFS Traversal                    │ Queue&lt;T&gt; + HashSet&lt;T&gt; (visited)
/// DFS Traversal                    │ Stack&lt;T&gt; + HashSet&lt;T&gt; (visited)
/// Parentheses Matching             │ Stack&lt;char&gt;
/// Monotonic Stack Problems         │ Stack&lt;int&gt;
/// Merge K Sorted Lists             │ PriorityQueue&lt;ListNode, int&gt;
/// LRU Cache                        │ Dictionary + LinkedList
/// Level Order Traversal            │ Queue&lt;TreeNode&gt;
/// Dijkstra's Algorithm             │ PriorityQueue&lt;Node, int&gt;
/// Union Find                       │ Dictionary&lt;int, int&gt; (parent map)
/// Trie Implementation              │ Dictionary&lt;char, TrieNode&gt;
///
///
/// ════════════════════════════════════════════════════════════════════════════════════════════
/// THREAD-SAFE COLLECTIONS (System.Collections.Concurrent)
/// ════════════════════════════════════════════════════════════════════════════════════════════
///
/// For multi-threaded scenarios:
///
/// • ConcurrentDictionary&lt;K,V&gt;  - Thread-safe dictionary
/// • ConcurrentQueue&lt;T&gt;         - Thread-safe FIFO queue
/// • ConcurrentStack&lt;T&gt;         - Thread-safe LIFO stack
/// • ConcurrentBag&lt;T&gt;           - Thread-safe unordered collection
/// • BlockingCollection&lt;T&gt;      - Producer-consumer scenarios
///
/// EXAMPLE:
///     var dict = new ConcurrentDictionary&lt;string, int&gt;();
///     dict.AddOrUpdate("key", 1, (k, old) => old + 1);  // Thread-safe increment
///     dict.TryGetValue("key", out int value);
///
///
/// ════════════════════════════════════════════════════════════════════════════════════════════
/// IMMUTABLE COLLECTIONS (System.Collections.Immutable)
/// ════════════════════════════════════════════════════════════════════════════════════════════
///
/// For functional programming patterns where you want to avoid mutation:
///
/// • ImmutableList&lt;T&gt;
/// • ImmutableDictionary&lt;K,V&gt;
/// • ImmutableHashSet&lt;T&gt;
/// • ImmutableStack&lt;T&gt;
/// • ImmutableQueue&lt;T&gt;
///
/// Operations return NEW collections, original is unchanged:
///     var list = ImmutableList.Create(1, 2, 3);
///     var newList = list.Add(4);  // list is still {1,2,3}, newList is {1,2,3,4}
///
///
/// ════════════════════════════════════════════════════════════════════════════════════════════
/// QUICK TIPS
/// ════════════════════════════════════════════════════════════════════════════════════════════
///
/// 1. DEFAULT TO List&lt;T&gt; unless you have a specific reason not to
///
/// 2. Need O(1) lookup? → Dictionary or HashSet
///
/// 3. Need sorted data?
///    - Unique items → SortedSet&lt;T&gt;
///    - Key-value → SortedDictionary&lt;K,V&gt;
///
/// 4. Processing by priority? → PriorityQueue&lt;T,P&gt;
///
/// 5. LIFO? → Stack&lt;T&gt;
///    FIFO? → Queue&lt;T&gt;
///
/// 6. Don't over-optimize! Profile first, then choose the right collection.
///
/// 7. Memory matters:
///    - List&lt;T&gt; and arrays have better cache locality
///    - LinkedList&lt;T&gt; has pointer overhead
///    - HashSet/Dictionary may use more memory (load factor ~0.75)
///
/// ════════════════════════════════════════════════════════════════════════════════════════════
/// </summary>
public static class CSharpCollectionsGuide
{
    public static void Demo()
    {
        Console.WriteLine("═══════════════════════════════════════════════════════════════");
        Console.WriteLine("              C# COLLECTIONS QUICK REFERENCE");
        Console.WriteLine("═══════════════════════════════════════════════════════════════\n");

        DemoComparisonTable();
        DemoCommonPatterns();
        DemoPriorityQueueTips();
    }

    private static void DemoComparisonTable()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│                 WHEN TO USE WHICH COLLECTION                 │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        Console.WriteLine("  NEED                              USE THIS");
        Console.WriteLine("  ─────────────────────────────────────────────────────────────");
        Console.WriteLine("  Fast lookup by key              → Dictionary<K,V>");
        Console.WriteLine("  Check if item exists            → HashSet<T>");
        Console.WriteLine("  Sorted unique items             → SortedSet<T>");
        Console.WriteLine("  Sorted key-value pairs          → SortedDictionary<K,V>");
        Console.WriteLine("  Process by priority             → PriorityQueue<T,P>");
        Console.WriteLine("  LIFO (undo, DFS, backtrack)     → Stack<T>");
        Console.WriteLine("  FIFO (BFS, scheduling)          → Queue<T>");
        Console.WriteLine("  Random access by index          → List<T>");
        Console.WriteLine("  Frequent insert/delete at ends  → LinkedList<T>");
        Console.WriteLine();
    }

    private static void DemoCommonPatterns()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│                    COMMON CODE PATTERNS                      │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        // Frequency counting
        Console.WriteLine("FREQUENCY COUNTING (Dictionary):");
        Console.WriteLine("─────────────────────────────────────────────────────────────");
        string word = "mississippi";
        var freq = new Dictionary<char, int>();
        foreach (char c in word)
        {
            freq[c] = freq.GetValueOrDefault(c, 0) + 1;
        }
        Console.WriteLine($"  Input: \"{word}\"");
        Console.WriteLine($"  Frequencies: {string.Join(", ", freq.Select(kv => $"'{kv.Key}':{kv.Value}"))}");
        Console.WriteLine();

        // Remove duplicates
        Console.WriteLine("REMOVE DUPLICATES (HashSet):");
        Console.WriteLine("─────────────────────────────────────────────────────────────");
        int[] nums = { 4, 2, 7, 2, 1, 4, 7, 8 };
        var unique = new HashSet<int>(nums);
        Console.WriteLine($"  Input:  [{string.Join(", ", nums)}]");
        Console.WriteLine($"  Unique: [{string.Join(", ", unique)}]");
        Console.WriteLine();

        // Two Sum pattern
        Console.WriteLine("TWO SUM PATTERN (Dictionary):");
        Console.WriteLine("─────────────────────────────────────────────────────────────");
        int[] arr = { 2, 7, 11, 15 };
        int target = 9;
        var seen = new Dictionary<int, int>();
        string result = "Not found";
        for (int i = 0; i < arr.Length; i++)
        {
            int complement = target - arr[i];
            if (seen.TryGetValue(complement, out int j))
            {
                result = $"Indices [{j}, {i}] → values [{arr[j]}, {arr[i]}]";
                break;
            }
            seen[arr[i]] = i;
        }
        Console.WriteLine($"  Array: [{string.Join(", ", arr)}], Target: {target}");
        Console.WriteLine($"  Result: {result}");
        Console.WriteLine();
    }

    private static void DemoPriorityQueueTips()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│              PRIORITYQUEUE TIPS (.NET 6+)                    │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        Console.WriteLine("MIN-HEAP (default - lowest priority first):");
        Console.WriteLine("─────────────────────────────────────────────────────────────");
        var minHeap = new PriorityQueue<string, int>();
        minHeap.Enqueue("Task C (priority 3)", 3);
        minHeap.Enqueue("Task A (priority 1)", 1);
        minHeap.Enqueue("Task B (priority 2)", 2);

        Console.WriteLine("  Added: Task C (3), Task A (1), Task B (2)");
        Console.Write("  Dequeue order: ");
        while (minHeap.Count > 0)
        {
            Console.Write($"{minHeap.Dequeue().Split(' ')[1]} ");
        }
        Console.WriteLine("\n");

        Console.WriteLine("MAX-HEAP (negate priorities):");
        Console.WriteLine("─────────────────────────────────────────────────────────────");
        var maxHeap = new PriorityQueue<int, int>();
        int[] values = { 5, 2, 8, 1, 9 };
        foreach (int v in values)
        {
            maxHeap.Enqueue(v, -v);  // Negate for max-heap behavior
        }

        Console.WriteLine($"  Added: [{string.Join(", ", values)}]");
        Console.Write("  Dequeue order (max first): ");
        while (maxHeap.Count > 0)
        {
            Console.Write($"{maxHeap.Dequeue()} ");
        }
        Console.WriteLine("\n");

        Console.WriteLine("K LARGEST ELEMENTS (using min-heap of size k):");
        Console.WriteLine("─────────────────────────────────────────────────────────────");
        int[] numbers = { 3, 1, 4, 1, 5, 9, 2, 6, 5, 3, 5 };
        int k = 3;
        var kHeap = new PriorityQueue<int, int>();

        foreach (int num in numbers)
        {
            kHeap.Enqueue(num, num);
            if (kHeap.Count > k)
            {
                kHeap.Dequeue();  // Remove smallest, keeping k largest
            }
        }

        var kLargest = new List<int>();
        while (kHeap.Count > 0)
        {
            kLargest.Add(kHeap.Dequeue());
        }
        kLargest.Reverse();

        Console.WriteLine($"  Array: [{string.Join(", ", numbers)}]");
        Console.WriteLine($"  {k} largest: [{string.Join(", ", kLargest)}]");
        Console.WriteLine();
    }
}
