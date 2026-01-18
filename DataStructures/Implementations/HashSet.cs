namespace LeetCodePatterns.DataStructures.Implementations;

/// <summary>
/// ╔══════════════════════════════════════════════════════════════════════════════╗
/// ║                                HASH SET                                      ║
/// ║                    (Unique Collection with O(1) Operations)                  ║
/// ╠══════════════════════════════════════════════════════════════════════════════╣
/// ║                                                                              ║
/// ║  WHAT IS IT?                                                                  ║
/// ║  -----------                                                                  ║
/// ║  A collection that stores UNIQUE elements with O(1) average time for         ║
/// ║  add, remove, and contains operations. It's essentially a Hash Table         ║
/// ║  that only stores keys (no values).                                          ║
/// ║                                                                              ║
/// ║  HASHSET vs HASHTABLE (DICTIONARY)                                           ║
/// ║  ──────────────────────────────────                                          ║
/// ║                                                                              ║
/// ║  HashTable/Dictionary:     HashSet:                                          ║
/// ║  ┌─────────┬───────┐       ┌─────────┐                                       ║
/// ║  │  Key    │ Value │       │  Key    │                                       ║
/// ║  ├─────────┼───────┤       ├─────────┤                                       ║
/// ║  │ "apple" │  5    │       │ "apple" │                                       ║
/// ║  │ "banana"│  3    │       │ "banana"│                                       ║
/// ║  │ "cherry"│  7    │       │ "cherry"│                                       ║
/// ║  └─────────┴───────┘       └─────────┘                                       ║
/// ║                                                                              ║
/// ║  HashSet = HashTable without values (just keys)                              ║
/// ║                                                                              ║
/// ║  HOW IT WORKS (Same as HashTable)                                            ║
/// ║  ─────────────────────────────────                                           ║
/// ║                                                                              ║
/// ║   Element ──→ Hash Function ──→ Index ──→ Bucket                             ║
/// ║                                                                              ║
/// ║  1. Compute hash code of element                                             ║
/// ║  2. Map to bucket index: hashCode % bucketCount                              ║
/// ║  3. Store element in bucket (handle collisions via chaining)                 ║
/// ║                                                                              ║
/// ║  TIME COMPLEXITY                                                             ║
/// ║  ───────────────                                                             ║
/// ║  • Add:      O(1) average, O(n) worst case                                   ║
/// ║  • Remove:   O(1) average, O(n) worst case                                   ║
/// ║  • Contains: O(1) average, O(n) worst case                                   ║
/// ║                                                                              ║
/// ║  SET OPERATIONS                                                              ║
/// ║  ──────────────                                                              ║
/// ║                                                                              ║
/// ║  Union (A ∪ B):        All elements in A or B or both                        ║
/// ║    {1,2,3} ∪ {3,4,5} = {1,2,3,4,5}                                           ║
/// ║                                                                              ║
/// ║  Intersection (A ∩ B): Elements in both A and B                              ║
/// ║    {1,2,3} ∩ {3,4,5} = {3}                                                   ║
/// ║                                                                              ║
/// ║  Difference (A - B):   Elements in A but not in B                            ║
/// ║    {1,2,3} - {3,4,5} = {1,2}                                                 ║
/// ║                                                                              ║
/// ║  Symmetric Diff (A △ B): Elements in A or B but not both                     ║
/// ║    {1,2,3} △ {3,4,5} = {1,2,4,5}                                             ║
/// ║                                                                              ║
/// ║  USE CASES                                                                   ║
/// ║  ─────────                                                                   ║
/// ║  • Removing duplicates from a collection                                     ║
/// ║  • Fast membership testing (is X in the set?)                                ║
/// ║  • Finding unique elements                                                   ║
/// ║  • Set operations (union, intersection, difference)                          ║
/// ║  • Tracking visited nodes in graph algorithms                                ║
/// ║  • Caching seen values (e.g., detecting cycles)                              ║
/// ║                                                                              ║
/// ║  LEETCODE PATTERNS USING HASHSET                                             ║
/// ║  ────────────────────────────────                                            ║
/// ║  • Two Sum (with HashSet for complements)                                    ║
/// ║  • Contains Duplicate                                                        ║
/// ║  • Longest Consecutive Sequence                                              ║
/// ║  • Happy Number (cycle detection)                                            ║
/// ║  • Intersection of Two Arrays                                                ║
/// ║                                                                              ║
/// ║  REAL-WORLD: C# HashSet<T>, Java HashSet<E>, Python set                      ║
/// ║                                                                              ║
/// ╚══════════════════════════════════════════════════════════════════════════════╝
/// </summary>
public class MyHashSet<T> where T : notnull
{
    private class Node
    {
        public T Value { get; }
        public Node? Next { get; set; }

        public Node(T value)
        {
            Value = value;
            Next = null;
        }
    }

    private Node?[] _buckets;
    private int _count;
    private const int DefaultCapacity = 16;
    private const double LoadFactorThreshold = 0.75;

    public int Count => _count;
    public bool IsEmpty => _count == 0;

    public MyHashSet()
    {
        _buckets = new Node?[DefaultCapacity];
        _count = 0;
    }

    /// <summary>
    /// Get bucket index for an element
    /// </summary>
    private int GetBucketIndex(T item)
    {
        int hashCode = item.GetHashCode();
        int positiveHash = hashCode & 0x7FFFFFFF;
        return positiveHash % _buckets.Length;
    }

    /// <summary>
    /// Add element to set - O(1) average
    ///
    /// HOW IT WORKS:
    /// 1. Check if element already exists (sets don't allow duplicates)
    /// 2. If not, add to the appropriate bucket
    /// 3. Resize if load factor exceeded
    ///
    /// Returns: true if added, false if already exists
    /// </summary>
    public bool Add(T item)
    {
        // Resize if needed
        if ((double)(_count + 1) / _buckets.Length > LoadFactorThreshold)
        {
            Resize();
        }

        int index = GetBucketIndex(item);

        // Check if already exists
        Node? current = _buckets[index];
        while (current != null)
        {
            if (current.Value.Equals(item))
            {
                return false; // Already exists
            }
            current = current.Next;
        }

        // Add to front of chain
        var newNode = new Node(item);
        newNode.Next = _buckets[index];
        _buckets[index] = newNode;
        _count++;
        return true;
    }

    /// <summary>
    /// Check if element exists - O(1) average
    ///
    /// This is the MOST COMMON use case for HashSet!
    /// Much faster than searching through a list.
    /// </summary>
    public bool Contains(T item)
    {
        int index = GetBucketIndex(item);

        Node? current = _buckets[index];
        while (current != null)
        {
            if (current.Value.Equals(item))
            {
                return true;
            }
            current = current.Next;
        }

        return false;
    }

    /// <summary>
    /// Remove element - O(1) average
    /// </summary>
    public bool Remove(T item)
    {
        int index = GetBucketIndex(item);

        Node? current = _buckets[index];
        Node? prev = null;

        while (current != null)
        {
            if (current.Value.Equals(item))
            {
                if (prev == null)
                {
                    _buckets[index] = current.Next;
                }
                else
                {
                    prev.Next = current.Next;
                }
                _count--;
                return true;
            }
            prev = current;
            current = current.Next;
        }

        return false;
    }

    /// <summary>
    /// Clear all elements
    /// </summary>
    public void Clear()
    {
        _buckets = new Node?[DefaultCapacity];
        _count = 0;
    }

    /// <summary>
    /// Resize when load factor exceeded
    /// </summary>
    private void Resize()
    {
        var oldBuckets = _buckets;
        _buckets = new Node?[oldBuckets.Length * 2];
        _count = 0;

        foreach (var bucket in oldBuckets)
        {
            var current = bucket;
            while (current != null)
            {
                Add(current.Value);
                current = current.Next;
            }
        }
    }

    /// <summary>
    /// Get all elements as enumerable
    /// </summary>
    public IEnumerable<T> GetAll()
    {
        foreach (var bucket in _buckets)
        {
            var current = bucket;
            while (current != null)
            {
                yield return current.Value;
                current = current.Next;
            }
        }
    }

    // ═══════════════════════════════════════════════════════════════════════════
    //                            SET OPERATIONS
    // ═══════════════════════════════════════════════════════════════════════════

    /// <summary>
    /// Union: Returns all elements that are in this set OR the other set
    ///
    /// A = {1, 2, 3}
    /// B = {3, 4, 5}
    /// A ∪ B = {1, 2, 3, 4, 5}
    /// </summary>
    public MyHashSet<T> Union(MyHashSet<T> other)
    {
        var result = new MyHashSet<T>();

        // Add all from this set
        foreach (var item in GetAll())
        {
            result.Add(item);
        }

        // Add all from other set (duplicates automatically ignored)
        foreach (var item in other.GetAll())
        {
            result.Add(item);
        }

        return result;
    }

    /// <summary>
    /// Intersection: Returns elements that are in BOTH sets
    ///
    /// A = {1, 2, 3}
    /// B = {3, 4, 5}
    /// A ∩ B = {3}
    /// </summary>
    public MyHashSet<T> Intersection(MyHashSet<T> other)
    {
        var result = new MyHashSet<T>();

        // Iterate through smaller set for efficiency
        var smaller = _count <= other._count ? this : other;
        var larger = _count <= other._count ? other : this;

        foreach (var item in smaller.GetAll())
        {
            if (larger.Contains(item))
            {
                result.Add(item);
            }
        }

        return result;
    }

    /// <summary>
    /// Difference: Returns elements in this set but NOT in other set
    ///
    /// A = {1, 2, 3}
    /// B = {3, 4, 5}
    /// A - B = {1, 2}
    /// </summary>
    public MyHashSet<T> Difference(MyHashSet<T> other)
    {
        var result = new MyHashSet<T>();

        foreach (var item in GetAll())
        {
            if (!other.Contains(item))
            {
                result.Add(item);
            }
        }

        return result;
    }

    /// <summary>
    /// Symmetric Difference: Elements in either set but NOT in both
    ///
    /// A = {1, 2, 3}
    /// B = {3, 4, 5}
    /// A △ B = {1, 2, 4, 5}
    /// </summary>
    public MyHashSet<T> SymmetricDifference(MyHashSet<T> other)
    {
        var result = new MyHashSet<T>();

        // Add elements from this set that are not in other
        foreach (var item in GetAll())
        {
            if (!other.Contains(item))
            {
                result.Add(item);
            }
        }

        // Add elements from other set that are not in this
        foreach (var item in other.GetAll())
        {
            if (!Contains(item))
            {
                result.Add(item);
            }
        }

        return result;
    }

    /// <summary>
    /// Check if this set is a subset of another
    /// A ⊆ B means every element in A is also in B
    /// </summary>
    public bool IsSubsetOf(MyHashSet<T> other)
    {
        foreach (var item in GetAll())
        {
            if (!other.Contains(item))
            {
                return false;
            }
        }
        return true;
    }

    /// <summary>
    /// Check if this set is a superset of another
    /// A ⊇ B means every element in B is also in A
    /// </summary>
    public bool IsSupersetOf(MyHashSet<T> other)
    {
        return other.IsSubsetOf(this);
    }

    public override string ToString()
    {
        return "{" + string.Join(", ", GetAll()) + "}";
    }

    /// <summary>
    /// Detailed view showing internal bucket structure
    /// </summary>
    public string ToStringDetailed()
    {
        var lines = new List<string>();
        lines.Add($"HashSet (count={_count}, buckets={_buckets.Length}, load={_count / (double)_buckets.Length:F2})");
        lines.Add(new string('─', 50));

        for (int i = 0; i < _buckets.Length; i++)
        {
            var chain = new List<string>();
            var current = _buckets[i];
            while (current != null)
            {
                chain.Add($"[{current.Value}]");
                current = current.Next;
            }

            if (chain.Count > 0)
            {
                lines.Add($"  Bucket {i}: {string.Join(" → ", chain)}");
            }
        }

        return string.Join("\n", lines);
    }

    // ═══════════════════════════════════════════════════════════════════════════
    //                              DEMONSTRATION
    // ═══════════════════════════════════════════════════════════════════════════

    public static void Demo()
    {
        Console.WriteLine("═══════════════════════════════════════════════════════════════");
        Console.WriteLine("                    HASH SET DEMONSTRATION");
        Console.WriteLine("═══════════════════════════════════════════════════════════════\n");

        DemoBasicOperations();
        DemoSetOperations();
        DemoCommonUseCases();
    }

    private static void DemoBasicOperations()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│                    BASIC OPERATIONS                          │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        var set = new MyHashSet<string>();

        Console.WriteLine("Adding elements: apple, banana, cherry, apple (duplicate)");
        Console.WriteLine("─────────────────────────────────────────────────────────────");

        Console.WriteLine($"  Add(\"apple\"): {set.Add("apple")}");
        Console.WriteLine($"  Add(\"banana\"): {set.Add("banana")}");
        Console.WriteLine($"  Add(\"cherry\"): {set.Add("cherry")}");
        Console.WriteLine($"  Add(\"apple\"): {set.Add("apple")} ← Duplicate rejected!");

        Console.WriteLine($"\nSet contents: {set}");
        Console.WriteLine($"Count: {set.Count}");

        Console.WriteLine("\nContains operations (O(1) average!):");
        Console.WriteLine("─────────────────────────────────────────────────────────────");
        Console.WriteLine($"  Contains(\"banana\"): {set.Contains("banana")}");
        Console.WriteLine($"  Contains(\"grape\"): {set.Contains("grape")}");

        Console.WriteLine("\nRemove operation:");
        Console.WriteLine("─────────────────────────────────────────────────────────────");
        Console.WriteLine($"  Remove(\"banana\"): {set.Remove("banana")}");
        Console.WriteLine($"  Set after removal: {set}");
        Console.WriteLine();
    }

    private static void DemoSetOperations()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│                    SET OPERATIONS                            │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        var setA = new MyHashSet<int>();
        var setB = new MyHashSet<int>();

        foreach (int n in new[] { 1, 2, 3, 4, 5 }) setA.Add(n);
        foreach (int n in new[] { 4, 5, 6, 7, 8 }) setB.Add(n);

        Console.WriteLine($"Set A: {setA}");
        Console.WriteLine($"Set B: {setB}");
        Console.WriteLine("─────────────────────────────────────────────────────────────\n");

        Console.WriteLine($"Union (A ∪ B):              {setA.Union(setB)}");
        Console.WriteLine("  All elements in A or B or both\n");

        Console.WriteLine($"Intersection (A ∩ B):       {setA.Intersection(setB)}");
        Console.WriteLine("  Elements in both A and B\n");

        Console.WriteLine($"Difference (A - B):         {setA.Difference(setB)}");
        Console.WriteLine("  Elements in A but not in B\n");

        Console.WriteLine($"Difference (B - A):         {setB.Difference(setA)}");
        Console.WriteLine("  Elements in B but not in A\n");

        Console.WriteLine($"Symmetric Diff (A △ B):     {setA.SymmetricDifference(setB)}");
        Console.WriteLine("  Elements in A or B but not both\n");

        // Subset/Superset
        var setC = new MyHashSet<int>();
        foreach (int n in new[] { 2, 3 }) setC.Add(n);

        Console.WriteLine($"Set C: {setC}");
        Console.WriteLine($"Is C subset of A? {setC.IsSubsetOf(setA)}");
        Console.WriteLine($"Is A superset of C? {setA.IsSupersetOf(setC)}");
        Console.WriteLine();
    }

    private static void DemoCommonUseCases()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│              COMMON USE CASES / LEETCODE PATTERNS            │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        // Use Case 1: Remove Duplicates
        Console.WriteLine("1. REMOVE DUPLICATES FROM ARRAY");
        Console.WriteLine("─────────────────────────────────────────────────────────────");
        int[] arrayWithDupes = { 1, 2, 2, 3, 4, 4, 4, 5 };
        Console.WriteLine($"   Input:  [{string.Join(", ", arrayWithDupes)}]");

        var uniqueSet = new MyHashSet<int>();
        foreach (int n in arrayWithDupes) uniqueSet.Add(n);
        Console.WriteLine($"   Output: {uniqueSet}");
        Console.WriteLine();

        // Use Case 2: Contains Duplicate (LeetCode #217)
        Console.WriteLine("2. CONTAINS DUPLICATE (LeetCode #217)");
        Console.WriteLine("─────────────────────────────────────────────────────────────");
        int[] nums1 = { 1, 2, 3, 1 };
        int[] nums2 = { 1, 2, 3, 4 };

        Console.WriteLine($"   [{string.Join(", ", nums1)}] → {ContainsDuplicate(nums1)}");
        Console.WriteLine($"   [{string.Join(", ", nums2)}] → {ContainsDuplicate(nums2)}");
        Console.WriteLine();

        // Use Case 3: Intersection of Two Arrays (LeetCode #349)
        Console.WriteLine("3. INTERSECTION OF TWO ARRAYS (LeetCode #349)");
        Console.WriteLine("─────────────────────────────────────────────────────────────");
        int[] arr1 = { 1, 2, 2, 1 };
        int[] arr2 = { 2, 2 };
        Console.WriteLine($"   Array 1: [{string.Join(", ", arr1)}]");
        Console.WriteLine($"   Array 2: [{string.Join(", ", arr2)}]");

        var set1 = new MyHashSet<int>();
        var set2 = new MyHashSet<int>();
        foreach (int n in arr1) set1.Add(n);
        foreach (int n in arr2) set2.Add(n);
        Console.WriteLine($"   Intersection: {set1.Intersection(set2)}");
        Console.WriteLine();

        // Use Case 4: Happy Number (LeetCode #202) - Cycle Detection
        Console.WriteLine("4. HAPPY NUMBER - CYCLE DETECTION (LeetCode #202)");
        Console.WriteLine("─────────────────────────────────────────────────────────────");
        Console.WriteLine("   Is 19 a happy number? " + IsHappyNumber(19));
        Console.WriteLine("   Is 2 a happy number? " + IsHappyNumber(2));
        Console.WriteLine("   (Use HashSet to detect cycles in the sequence)");
        Console.WriteLine();
    }

    // Helper: Contains Duplicate
    private static bool ContainsDuplicate(int[] nums)
    {
        var seen = new MyHashSet<int>();
        foreach (int num in nums)
        {
            if (!seen.Add(num)) // Add returns false if duplicate
            {
                return true;
            }
        }
        return false;
    }

    // Helper: Happy Number
    private static bool IsHappyNumber(int n)
    {
        var seen = new MyHashSet<int>();

        while (n != 1 && seen.Add(n))
        {
            int sum = 0;
            while (n > 0)
            {
                int digit = n % 10;
                sum += digit * digit;
                n /= 10;
            }
            n = sum;
        }

        return n == 1;
    }
}
