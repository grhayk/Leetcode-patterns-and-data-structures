namespace LeetCodePatterns.DataStructures.Implementations;

/// <summary>
/// ╔══════════════════════════════════════════════════════════════════════════════╗
/// ║                              HASH TABLE                                       ║
/// ║                    (Dictionary / Hash Map / Associative Array)                ║
/// ╠══════════════════════════════════════════════════════════════════════════════╣
/// ║                                                                              ║
/// ║  WHAT IS IT?                                                                  ║
/// ║  -----------                                                                  ║
/// ║  A data structure that maps keys to values using a hash function.            ║
/// ║  Provides O(1) average time for insert, delete, and lookup!                  ║
/// ║                                                                              ║
/// ║  HOW IT WORKS                                                                ║
/// ║  ────────────                                                                ║
/// ║                                                                              ║
/// ║   Key ──→ Hash Function ──→ Index ──→ Bucket ──→ Value                       ║
/// ║                                                                              ║
/// ║  1. HASH FUNCTION: Converts key to an integer (hash code)                    ║
/// ║     "apple" → 12345                                                          ║
/// ║                                                                              ║
/// ║  2. INDEX CALCULATION: hash code % array_size = bucket index                 ║
/// ║     12345 % 8 = 1                                                            ║
/// ║                                                                              ║
/// ║  3. STORE/RETRIEVE: Access bucket at that index                              ║
/// ║                                                                              ║
/// ║  COLLISION HANDLING                                                          ║
/// ║  ──────────────────                                                          ║
/// ║  Different keys can hash to the same index! Two main strategies:             ║
/// ║                                                                              ║
/// ║  1. CHAINING (Separate Chaining):                                            ║
/// ║     Each bucket is a linked list of (key, value) pairs                       ║
/// ║                                                                              ║
/// ║     Index 0: [(key1, val1)] → [(key5, val5)] → null                          ║
/// ║     Index 1: [(key2, val2)] → null                                           ║
/// ║     Index 2: null                                                            ║
/// ║     Index 3: [(key3, val3)] → [(key4, val4)] → null                          ║
/// ║                                                                              ║
/// ║  2. OPEN ADDRESSING:                                                         ║
/// ║     If bucket is occupied, probe for next empty slot                         ║
/// ║     - Linear probing: check next slot                                        ║
/// ║     - Quadratic probing: check slots at 1, 4, 9, 16... positions away        ║
/// ║     - Double hashing: use second hash function                               ║
/// ║                                                                              ║
/// ║  LOAD FACTOR & RESIZING                                                      ║
/// ║  ─────────────────────                                                       ║
/// ║  Load Factor = number of entries / number of buckets                         ║
/// ║                                                                              ║
/// ║  When load factor exceeds threshold (typically 0.75):                        ║
/// ║  • Double the number of buckets                                              ║
/// ║  • Rehash ALL existing entries (expensive but rare)                          ║
/// ║                                                                              ║
/// ║  TIME COMPLEXITY                                                             ║
/// ║  ───────────────                                                             ║
/// ║  Average case: O(1) for insert, delete, lookup                               ║
/// ║  Worst case: O(n) when all keys hash to same bucket                          ║
/// ║                                                                              ║
/// ║  REAL-WORLD IMPLEMENTATIONS                                                  ║
/// ║  ──────────────────────────                                                  ║
/// ║  • C#: Dictionary<K,V>, HashSet<T>                                           ║
/// ║  • Java: HashMap<K,V>, HashSet<E>                                            ║
/// ║  • Python: dict, set                                                         ║
/// ║  • JavaScript: Object, Map, Set                                              ║
/// ║                                                                              ║
/// ║  USE CASES                                                                   ║
/// ║  ─────────                                                                   ║
/// ║  • Caching (memoization)                                                     ║
/// ║  • Counting frequencies                                                      ║
/// ║  • Detecting duplicates                                                      ║
/// ║  • Symbol tables in compilers                                                ║
/// ║  • Database indexing                                                         ║
/// ║  • Two-sum type problems                                                     ║
/// ║                                                                              ║
/// ╚══════════════════════════════════════════════════════════════════════════════╝
/// </summary>
public class HashTable<TKey, TValue> where TKey : notnull
{
    /// <summary>
    /// Entry in the hash table (for chaining)
    /// </summary>
    private class Entry
    {
        public TKey Key { get; }
        public TValue Value { get; set; }
        public Entry? Next { get; set; }

        public Entry(TKey key, TValue value)
        {
            Key = key;
            Value = value;
            Next = null;
        }
    }

    private Entry?[] _buckets;    // Array of linked list heads
    private int _count;           // Number of entries
    private const int DefaultCapacity = 8;
    private const double LoadFactorThreshold = 0.75;

    public int Count => _count;

    public HashTable()
    {
        _buckets = new Entry?[DefaultCapacity];
        _count = 0;
    }

    /// <summary>
    /// Get the bucket index for a key
    ///
    /// HOW IT WORKS:
    /// 1. Get hash code from key (built-in GetHashCode method)
    /// 2. Make it positive (hash codes can be negative)
    /// 3. Modulo by bucket count to get valid index
    /// </summary>
    private int GetBucketIndex(TKey key)
    {
        int hashCode = key.GetHashCode();
        // Ensure positive: use bitwise AND with max int
        int positiveHash = hashCode & 0x7FFFFFFF;
        return positiveHash % _buckets.Length;
    }

    /// <summary>
    /// Add or update a key-value pair - O(1) average
    ///
    /// HOW IT WORKS:
    /// 1. Calculate bucket index using hash function
    /// 2. Search the bucket's linked list for existing key
    /// 3. If found, update value
    /// 4. If not found, add new entry to front of list
    /// 5. Check if resize needed
    /// </summary>
    public void Put(TKey key, TValue value)
    {
        // Check if resize needed BEFORE adding
        if ((double)(_count + 1) / _buckets.Length > LoadFactorThreshold)
        {
            Resize();
        }

        int index = GetBucketIndex(key);

        // Search for existing key in bucket chain
        Entry? current = _buckets[index];
        while (current != null)
        {
            if (current.Key.Equals(key))
            {
                // Key exists, update value
                current.Value = value;
                return;
            }
            current = current.Next;
        }

        // Key not found, add new entry at front of chain
        var newEntry = new Entry(key, value);
        newEntry.Next = _buckets[index];
        _buckets[index] = newEntry;
        _count++;
    }

    /// <summary>
    /// Get value by key - O(1) average
    ///
    /// HOW IT WORKS:
    /// 1. Calculate bucket index
    /// 2. Search the bucket's linked list for the key
    /// 3. Return value if found
    /// </summary>
    public TValue Get(TKey key)
    {
        int index = GetBucketIndex(key);

        Entry? current = _buckets[index];
        while (current != null)
        {
            if (current.Key.Equals(key))
            {
                return current.Value;
            }
            current = current.Next;
        }

        throw new KeyNotFoundException($"Key '{key}' not found");
    }

    /// <summary>
    /// Try to get value - O(1) average
    /// </summary>
    public bool TryGetValue(TKey key, out TValue? value)
    {
        int index = GetBucketIndex(key);

        Entry? current = _buckets[index];
        while (current != null)
        {
            if (current.Key.Equals(key))
            {
                value = current.Value;
                return true;
            }
            current = current.Next;
        }

        value = default;
        return false;
    }

    /// <summary>
    /// Check if key exists - O(1) average
    /// </summary>
    public bool ContainsKey(TKey key)
    {
        return TryGetValue(key, out _);
    }

    /// <summary>
    /// Remove key - O(1) average
    ///
    /// HOW IT WORKS:
    /// 1. Calculate bucket index
    /// 2. Search linked list for the key
    /// 3. If found, remove node from linked list
    /// </summary>
    public bool Remove(TKey key)
    {
        int index = GetBucketIndex(key);

        Entry? current = _buckets[index];
        Entry? prev = null;

        while (current != null)
        {
            if (current.Key.Equals(key))
            {
                // Found! Remove from chain
                if (prev == null)
                {
                    // It's the first entry in bucket
                    _buckets[index] = current.Next;
                }
                else
                {
                    // It's in the middle or end
                    prev.Next = current.Next;
                }
                _count--;
                return true;
            }
            prev = current;
            current = current.Next;
        }

        return false; // Key not found
    }

    /// <summary>
    /// Resize and rehash - O(n)
    ///
    /// HOW IT WORKS:
    /// 1. Create new bucket array (double size)
    /// 2. For each entry in old array:
    ///    - Recalculate index using new size
    ///    - Insert into new array
    ///
    /// This is expensive but happens rarely (amortized O(1))
    /// </summary>
    private void Resize()
    {
        var oldBuckets = _buckets;
        _buckets = new Entry?[oldBuckets.Length * 2];
        _count = 0;

        // Rehash all entries
        foreach (var bucket in oldBuckets)
        {
            var current = bucket;
            while (current != null)
            {
                Put(current.Key, current.Value);
                current = current.Next;
            }
        }
    }

    /// <summary>
    /// Indexer for convenient access
    /// </summary>
    public TValue this[TKey key]
    {
        get => Get(key);
        set => Put(key, value);
    }

    /// <summary>
    /// Get all keys
    /// </summary>
    public IEnumerable<TKey> Keys
    {
        get
        {
            foreach (var bucket in _buckets)
            {
                var current = bucket;
                while (current != null)
                {
                    yield return current.Key;
                    current = current.Next;
                }
            }
        }
    }

    /// <summary>
    /// Get visualization of internal structure
    /// </summary>
    public string ToStringDetailed()
    {
        var lines = new List<string>();
        lines.Add($"HashTable (count={_count}, buckets={_buckets.Length}, load={_count / (double)_buckets.Length:F2})");
        lines.Add(new string('─', 60));

        for (int i = 0; i < _buckets.Length; i++)
        {
            var chain = new List<string>();
            var current = _buckets[i];
            while (current != null)
            {
                chain.Add($"[{current.Key}:{current.Value}]");
                current = current.Next;
            }

            string content = chain.Count > 0 ? string.Join(" → ", chain) : "empty";
            lines.Add($"  Bucket {i}: {content}");
        }

        return string.Join("\n", lines);
    }

    // ═══════════════════════════════════════════════════════════════════════════
    //                              DEMONSTRATION
    // ═══════════════════════════════════════════════════════════════════════════

    public static void Demo()
    {
        Console.WriteLine("═══════════════════════════════════════════════════════════════");
        Console.WriteLine("                    HASH TABLE DEMONSTRATION");
        Console.WriteLine("═══════════════════════════════════════════════════════════════\n");

        var hashTable = new HashTable<string, int>();

        Console.WriteLine("Adding elements and showing internal structure:");
        Console.WriteLine("─────────────────────────────────────────────────────────────\n");

        string[] names = { "Alice", "Bob", "Charlie", "David", "Eve", "Frank" };
        int[] ages = { 25, 30, 35, 28, 22, 40 };

        for (int i = 0; i < names.Length; i++)
        {
            Console.WriteLine($"Put(\"{names[i]}\", {ages[i]})");
            Console.WriteLine($"  Hash code of \"{names[i]}\": {names[i].GetHashCode()}");
            Console.WriteLine($"  Bucket index: {(names[i].GetHashCode() & 0x7FFFFFFF) % 8}");
            hashTable.Put(names[i], ages[i]);
            Console.WriteLine();
        }

        Console.WriteLine("\nInternal structure after insertions:");
        Console.WriteLine("─────────────────────────────────────────────────────────────");
        Console.WriteLine(hashTable.ToStringDetailed());

        Console.WriteLine("\n\nLookup operations:");
        Console.WriteLine("─────────────────────────────────────────────────────────────");
        Console.WriteLine($"  Get(\"Charlie\"): {hashTable.Get("Charlie")}");
        Console.WriteLine($"  ContainsKey(\"Eve\"): {hashTable.ContainsKey("Eve")}");
        Console.WriteLine($"  ContainsKey(\"Zoe\"): {hashTable.ContainsKey("Zoe")}");

        Console.WriteLine("\nUpdate operation:");
        Console.WriteLine("─────────────────────────────────────────────────────────────");
        Console.WriteLine($"  Before: Alice's age = {hashTable["Alice"]}");
        hashTable["Alice"] = 26;
        Console.WriteLine($"  After Put(\"Alice\", 26): Alice's age = {hashTable["Alice"]}");

        Console.WriteLine("\nRemove operation:");
        Console.WriteLine("─────────────────────────────────────────────────────────────");
        Console.WriteLine($"  Remove(\"Bob\"): {hashTable.Remove("Bob")}");
        Console.WriteLine($"  ContainsKey(\"Bob\"): {hashTable.ContainsKey("Bob")}");
        Console.WriteLine($"  Count: {hashTable.Count}");

        Console.WriteLine("\nAll keys:");
        Console.WriteLine("─────────────────────────────────────────────────────────────");
        Console.WriteLine($"  [{string.Join(", ", hashTable.Keys)}]");
        Console.WriteLine();
    }
}
