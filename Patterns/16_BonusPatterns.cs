namespace LeetCodePatterns.Patterns;

/// <summary>
/// ╔══════════════════════════════════════════════════════════════════════════════╗
/// ║                           BONUS PATTERNS                                      ║
/// ║     Union Find • Trie • Topological Sort • Bit Manipulation                  ║
/// ╠══════════════════════════════════════════════════════════════════════════════╣
/// ║  These patterns appear frequently in interviews and are essential to know!   ║
/// ╚══════════════════════════════════════════════════════════════════════════════╝
/// </summary>
public class BonusPatterns
{
    public static void Run()
    {
        Console.WriteLine("═══════════════════════════════════════════════════════════════");
        Console.WriteLine("                       BONUS PATTERNS");
        Console.WriteLine("     Union Find • Trie • Topological Sort • Bit Manipulation");
        Console.WriteLine("═══════════════════════════════════════════════════════════════\n");

        // Pattern 1: Union Find (Disjoint Set)
        UnionFindExample();

        // Pattern 2: Trie (Prefix Tree)
        TrieExample();

        // Pattern 3: Topological Sort
        TopologicalSortExample();

        // Pattern 4: Bit Manipulation
        BitManipulationExample();
    }

    #region Union Find (Disjoint Set)
    /// <summary>
    /// ┌─────────────────────────────────────────────────────────────────────────┐
    /// │                      UNION FIND (DISJOINT SET)                          │
    /// ├─────────────────────────────────────────────────────────────────────────┤
    /// │  WHAT: Data structure to track elements partitioned into disjoint sets  │
    /// │                                                                         │
    /// │  OPERATIONS:                                                            │
    /// │  • Find(x): Find the representative/root of x's set                     │
    /// │  • Union(x,y): Merge sets containing x and y                            │
    /// │                                                                         │
    /// │  OPTIMIZATIONS:                                                         │
    /// │  • PATH COMPRESSION: Make nodes point directly to root during Find      │
    /// │  • UNION BY RANK/SIZE: Attach smaller tree under larger tree            │
    /// │                                                                         │
    /// │  TIME: Nearly O(1) per operation (amortized with optimizations)         │
    /// │                                                                         │
    /// │  WHEN TO USE:                                                           │
    /// │  • Connected components in graph                                        │
    /// │  • Detect cycles in undirected graph                                    │
    /// │  • Kruskal's MST algorithm                                              │
    /// │  • "Are X and Y connected?" queries                                     │
    /// │                                                                         │
    /// │  PROBLEMS: LC 200, 547, 684, 721, 990                                   │
    /// └─────────────────────────────────────────────────────────────────────────┘
    /// </summary>
    private static void UnionFindExample()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│              UNION FIND (DISJOINT SET)                      │");
        Console.WriteLine("│  Number of Provinces (LeetCode 547)                         │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        // Adjacency matrix: isConnected[i][j] = 1 means i and j are connected
        int[][] isConnected =
        {
            new[] { 1, 1, 0 },
            new[] { 1, 1, 0 },
            new[] { 0, 0, 1 }
        };

        Console.WriteLine("Cities and connections (adjacency matrix):");
        Console.WriteLine("  City 0 and 1 are connected");
        Console.WriteLine("  City 2 is isolated");
        Console.WriteLine();

        var uf = new UnionFind(3);

        Console.WriteLine("Step-by-step Union-Find:");
        Console.WriteLine("─────────────────────────────────────────────────────────────\n");

        // Process connections
        for (int i = 0; i < isConnected.Length; i++)
        {
            for (int j = i + 1; j < isConnected.Length; j++)
            {
                if (isConnected[i][j] == 1)
                {
                    Console.WriteLine($"Cities {i} and {j} are connected:");
                    uf.UnionWithLog(i, j);
                }
            }
        }

        Console.WriteLine($"\nNumber of provinces (connected components): {uf.GetCount()}\n");
    }

    private class UnionFind
    {
        private readonly int[] _parent;
        private readonly int[] _rank;
        private int _count;

        public UnionFind(int n)
        {
            _parent = new int[n];
            _rank = new int[n];
            _count = n;

            // Initially, each element is its own parent (separate sets)
            for (int i = 0; i < n; i++)
            {
                _parent[i] = i;
                _rank[i] = 0;
            }

            Console.WriteLine("Initial state: each city is its own province");
            Console.WriteLine($"Parents: [{string.Join(", ", _parent)}]");
            Console.WriteLine($"Number of sets: {_count}\n");
        }

        // Find with PATH COMPRESSION
        public int Find(int x)
        {
            if (_parent[x] != x)
            {
                _parent[x] = Find(_parent[x]); // Path compression!
            }
            return _parent[x];
        }

        // Union with RANK optimization
        public void UnionWithLog(int x, int y)
        {
            int rootX = Find(x);
            int rootY = Find(y);

            Console.WriteLine($"  Find({x}) = {rootX}, Find({y}) = {rootY}");

            if (rootX == rootY)
            {
                Console.WriteLine($"  Already in same set, skip\n");
                return;
            }

            // Union by rank: attach smaller tree under larger tree
            if (_rank[rootX] < _rank[rootY])
            {
                _parent[rootX] = rootY;
                Console.WriteLine($"  Attach {rootX} under {rootY}");
            }
            else if (_rank[rootX] > _rank[rootY])
            {
                _parent[rootY] = rootX;
                Console.WriteLine($"  Attach {rootY} under {rootX}");
            }
            else
            {
                _parent[rootY] = rootX;
                _rank[rootX]++;
                Console.WriteLine($"  Same rank, attach {rootY} under {rootX}, increase rank");
            }

            _count--;
            Console.WriteLine($"  Parents: [{string.Join(", ", _parent)}]");
            Console.WriteLine($"  Number of sets: {_count}\n");
        }

        public int GetCount() => _count;
    }
    #endregion

    #region Trie (Prefix Tree)
    /// <summary>
    /// ┌─────────────────────────────────────────────────────────────────────────┐
    /// │                        TRIE (PREFIX TREE)                               │
    /// ├─────────────────────────────────────────────────────────────────────────┤
    /// │  WHAT: Tree structure for efficient string operations                   │
    /// │                                                                         │
    /// │  STRUCTURE:                                                             │
    /// │  • Each node has up to 26 children (for lowercase letters)              │
    /// │  • Path from root to node represents a prefix                           │
    /// │  • Node marked as "end" represents complete word                        │
    /// │                                                                         │
    /// │  OPERATIONS:                                                            │
    /// │  • Insert(word): O(m) where m is word length                            │
    /// │  • Search(word): O(m)                                                   │
    /// │  • StartsWith(prefix): O(m)                                             │
    /// │                                                                         │
    /// │  WHEN TO USE:                                                           │
    /// │  • Autocomplete/typeahead                                               │
    /// │  • Spell checker                                                        │
    /// │  • IP routing (longest prefix match)                                    │
    /// │  • Word games (boggle, word search)                                     │
    /// │                                                                         │
    /// │  PROBLEMS: LC 208, 211, 212, 648, 677                                   │
    /// └─────────────────────────────────────────────────────────────────────────┘
    /// </summary>
    private static void TrieExample()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│                   TRIE (PREFIX TREE)                        │");
        Console.WriteLine("│  Implement Trie (LeetCode 208)                              │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        var trie = new Trie();

        Console.WriteLine("Inserting words: apple, app, application\n");
        trie.Insert("apple");
        trie.Insert("app");
        trie.Insert("application");

        Console.WriteLine("\nTrie structure (conceptual):");
        Console.WriteLine("       root");
        Console.WriteLine("        |");
        Console.WriteLine("        a");
        Console.WriteLine("        |");
        Console.WriteLine("        p");
        Console.WriteLine("        |");
        Console.WriteLine("        p (end: 'app')");
        Console.WriteLine("        |");
        Console.WriteLine("        l");
        Console.WriteLine("       / \\");
        Console.WriteLine("      e   i");
        Console.WriteLine("(end: 'apple')");
        Console.WriteLine("           |");
        Console.WriteLine("          ...");
        Console.WriteLine("           |");
        Console.WriteLine("          n (end: 'application')");
        Console.WriteLine();

        string[] searchWords = { "apple", "app", "ap", "application", "banana" };
        Console.WriteLine("Search results:");
        foreach (string word in searchWords)
        {
            bool found = trie.Search(word);
            Console.WriteLine($"  Search(\"{word}\"): {found}");
        }

        Console.WriteLine();
        string[] prefixes = { "app", "appl", "ban" };
        Console.WriteLine("Prefix results:");
        foreach (string prefix in prefixes)
        {
            bool found = trie.StartsWith(prefix);
            Console.WriteLine($"  StartsWith(\"{prefix}\"): {found}");
        }
        Console.WriteLine();
    }

    private class TrieNode
    {
        public TrieNode?[] Children { get; } = new TrieNode[26];
        public bool IsEndOfWord { get; set; }
    }

    private class Trie
    {
        private readonly TrieNode _root = new();

        public void Insert(string word)
        {
            Console.WriteLine($"Inserting \"{word}\":");
            var current = _root;

            foreach (char c in word)
            {
                int index = c - 'a';
                if (current.Children[index] == null)
                {
                    current.Children[index] = new TrieNode();
                    Console.WriteLine($"  Creating node for '{c}'");
                }
                else
                {
                    Console.WriteLine($"  Node '{c}' exists, traverse");
                }
                current = current.Children[index];
            }

            current.IsEndOfWord = true;
            Console.WriteLine($"  Mark end of word");
        }

        public bool Search(string word)
        {
            var node = SearchPrefix(word);
            return node != null && node.IsEndOfWord;
        }

        public bool StartsWith(string prefix)
        {
            return SearchPrefix(prefix) != null;
        }

        private TrieNode? SearchPrefix(string prefix)
        {
            var current = _root;

            foreach (char c in prefix)
            {
                int index = c - 'a';
                if (current.Children[index] == null)
                {
                    return null;
                }
                current = current.Children[index];
            }

            return current;
        }
    }
    #endregion

    #region Topological Sort
    /// <summary>
    /// ┌─────────────────────────────────────────────────────────────────────────┐
    /// │                        TOPOLOGICAL SORT                                 │
    /// ├─────────────────────────────────────────────────────────────────────────┤
    /// │  WHAT: Linear ordering of vertices where u comes before v if edge u→v  │
    /// │        Only works on DIRECTED ACYCLIC GRAPHS (DAG)                      │
    /// │                                                                         │
    /// │  TWO APPROACHES:                                                        │
    /// │  1. KAHN'S ALGORITHM (BFS-based):                                       │
    /// │     - Start with nodes having 0 in-degree                               │
    /// │     - Remove them, decrease neighbors' in-degree                        │
    /// │     - Repeat until all nodes processed                                  │
    /// │                                                                         │
    /// │  2. DFS-BASED:                                                          │
    /// │     - DFS from each unvisited node                                      │
    /// │     - Add node to result AFTER visiting all neighbors                   │
    /// │     - Reverse the result                                                │
    /// │                                                                         │
    /// │  CYCLE DETECTION: If can't process all nodes, cycle exists!             │
    /// │                                                                         │
    /// │  WHEN TO USE:                                                           │
    /// │  • Task scheduling with dependencies                                    │
    /// │  • Build systems (Makefile order)                                       │
    /// │  • Course prerequisites                                                 │
    /// │                                                                         │
    /// │  PROBLEMS: LC 207, 210, 269, 802                                        │
    /// └─────────────────────────────────────────────────────────────────────────┘
    /// </summary>
    private static void TopologicalSortExample()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│                    TOPOLOGICAL SORT                         │");
        Console.WriteLine("│  Course Schedule II (LeetCode 210)                          │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        int numCourses = 4;
        int[][] prerequisites = { new[] { 1, 0 }, new[] { 2, 0 }, new[] { 3, 1 }, new[] { 3, 2 } };

        Console.WriteLine($"Number of courses: {numCourses}");
        Console.WriteLine("Prerequisites: (course, prerequisite)");
        foreach (var p in prerequisites)
        {
            Console.WriteLine($"  Course {p[0]} requires Course {p[1]}");
        }

        Console.WriteLine("\nGraph visualization:");
        Console.WriteLine("    0 ──→ 1 ──→ 3");
        Console.WriteLine("    │     ↗");
        Console.WriteLine("    └──→ 2");
        Console.WriteLine();

        int[] result = FindOrder(numCourses, prerequisites);

        if (result.Length > 0)
        {
            Console.WriteLine($"\nCourse order: [{string.Join(" → ", result)}]\n");
        }
        else
        {
            Console.WriteLine("\nImpossible! Cycle detected.\n");
        }
    }

    private static int[] FindOrder(int numCourses, int[][] prerequisites)
    {
        Console.WriteLine("Using Kahn's Algorithm (BFS-based):");
        Console.WriteLine("─────────────────────────────────────────────────────────────\n");

        // Build adjacency list and in-degree array
        var adj = new List<int>[numCourses];
        var inDegree = new int[numCourses];

        for (int i = 0; i < numCourses; i++)
        {
            adj[i] = new List<int>();
        }

        foreach (var prereq in prerequisites)
        {
            int course = prereq[0];
            int required = prereq[1];
            adj[required].Add(course);
            inDegree[course]++;
        }

        Console.WriteLine($"In-degrees: [{string.Join(", ", inDegree)}]");
        Console.WriteLine("(In-degree = number of prerequisites)\n");

        // Start with courses having no prerequisites (in-degree = 0)
        var queue = new Queue<int>();
        for (int i = 0; i < numCourses; i++)
        {
            if (inDegree[i] == 0)
            {
                queue.Enqueue(i);
                Console.WriteLine($"Course {i} has no prerequisites, add to queue");
            }
        }
        Console.WriteLine();

        var result = new List<int>();

        while (queue.Count > 0)
        {
            int course = queue.Dequeue();
            result.Add(course);
            Console.WriteLine($"Take course {course}");

            // Reduce in-degree of dependent courses
            foreach (int next in adj[course])
            {
                inDegree[next]--;
                Console.WriteLine($"  Course {next}: in-degree reduced to {inDegree[next]}");

                if (inDegree[next] == 0)
                {
                    queue.Enqueue(next);
                    Console.WriteLine($"  Course {next} can now be taken, add to queue");
                }
            }
        }

        // If we couldn't process all courses, there's a cycle
        if (result.Count != numCourses)
        {
            return Array.Empty<int>();
        }

        return result.ToArray();
    }
    #endregion

    #region Bit Manipulation
    /// <summary>
    /// ┌─────────────────────────────────────────────────────────────────────────┐
    /// │                        BIT MANIPULATION                                 │
    /// ├─────────────────────────────────────────────────────────────────────────┤
    /// │  BASIC OPERATIONS:                                                      │
    /// │  • AND (&): Both bits must be 1                                         │
    /// │  • OR (|): At least one bit is 1                                        │
    /// │  • XOR (^): Exactly one bit is 1                                        │
    /// │  • NOT (~): Flip all bits                                               │
    /// │  • Left Shift (<<): Multiply by 2                                       │
    /// │  • Right Shift (>>): Divide by 2                                        │
    /// │                                                                         │
    /// │  USEFUL TRICKS:                                                         │
    /// │  • n & (n-1): Remove rightmost 1-bit                                    │
    /// │  • n & (-n): Isolate rightmost 1-bit                                    │
    /// │  • n ^ n = 0: XOR with self is 0                                        │
    /// │  • n ^ 0 = n: XOR with 0 is unchanged                                   │
    /// │  • a ^ b ^ b = a: XOR is self-inverse                                   │
    /// │                                                                         │
    /// │  WHEN TO USE:                                                           │
    /// │  • Find single number in pairs                                          │
    /// │  • Count bits                                                           │
    /// │  • Power of 2 checks                                                    │
    /// │  • Subset generation                                                    │
    /// │                                                                         │
    /// │  PROBLEMS: LC 136, 137, 191, 231, 268, 338                              │
    /// └─────────────────────────────────────────────────────────────────────────┘
    /// </summary>
    private static void BitManipulationExample()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│                    BIT MANIPULATION                         │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        // Example 1: Single Number (LeetCode 136)
        SingleNumberExample();

        // Example 2: Count Bits
        CountBitsExample();

        // Example 3: Power of Two
        PowerOfTwoExample();
    }

    private static void SingleNumberExample()
    {
        Console.WriteLine("EXAMPLE 1: Single Number (LeetCode 136)");
        Console.WriteLine("─────────────────────────────────────────────────────────────");
        Console.WriteLine("Every element appears twice except one. Find the single one.\n");

        int[] nums = { 4, 1, 2, 1, 2 };
        Console.WriteLine($"Array: [{string.Join(", ", nums)}]\n");

        Console.WriteLine("Using XOR property: a ^ a = 0 and a ^ 0 = a");
        Console.WriteLine("XOR all numbers: pairs cancel out, single remains!\n");

        int result = 0;
        foreach (int num in nums)
        {
            Console.WriteLine($"  result = {result} ^ {num} = {result ^ num}");
            result ^= num;
        }

        Console.WriteLine($"\nSingle number: {result}\n");
    }

    private static void CountBitsExample()
    {
        Console.WriteLine("EXAMPLE 2: Count Set Bits (Number of 1 bits)");
        Console.WriteLine("─────────────────────────────────────────────────────────────");
        Console.WriteLine("Using n & (n-1) trick: removes rightmost 1-bit\n");

        int n = 11; // Binary: 1011
        Console.WriteLine($"Number: {n} = {Convert.ToString(n, 2)} (binary)\n");

        int count = 0;
        int original = n;

        while (n != 0)
        {
            Console.WriteLine($"  n = {Convert.ToString(n, 2).PadLeft(4, '0')}, n-1 = {Convert.ToString(n - 1, 2).PadLeft(4, '0')}");
            n = n & (n - 1); // Remove rightmost 1-bit
            count++;
            Console.WriteLine($"  n & (n-1) = {Convert.ToString(n, 2).PadLeft(4, '0')}, count = {count}");
        }

        Console.WriteLine($"\n{original} has {count} set bits\n");
    }

    private static void PowerOfTwoExample()
    {
        Console.WriteLine("EXAMPLE 3: Power of Two Check");
        Console.WriteLine("─────────────────────────────────────────────────────────────");
        Console.WriteLine("Power of 2 has exactly one 1-bit: n & (n-1) == 0\n");

        int[] nums = { 1, 2, 3, 4, 16, 18 };

        foreach (int n in nums)
        {
            if (n <= 0)
            {
                Console.WriteLine($"  {n}: false (not positive)");
                continue;
            }

            bool isPowerOf2 = (n & (n - 1)) == 0;
            string binary = Convert.ToString(n, 2).PadLeft(5, '0');
            Console.WriteLine($"  {n,2} = {binary}: {(isPowerOf2 ? "YES" : "no")}");
        }
        Console.WriteLine();
    }
    #endregion
}
