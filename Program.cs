using LeetCodePatterns.Patterns;
using LeetCodePatterns.DataStructures.Implementations;

namespace LeetCodePatterns;

/// <summary>
/// ╔══════════════════════════════════════════════════════════════════════════════════════╗
/// ║                                                                                      ║
/// ║      ██╗     ███████╗███████╗████████╗ ██████╗ ██████╗ ██████╗ ███████╗              ║
/// ║      ██║     ██╔════╝██╔════╝╚══██╔══╝██╔════╝██╔═══██╗██╔══██╗██╔════╝              ║
/// ║      ██║     █████╗  █████╗     ██║   ██║     ██║   ██║██║  ██║█████╗                ║
/// ║      ██║     ██╔══╝  ██╔══╝     ██║   ██║     ██║   ██║██║  ██║██╔══╝                ║
/// ║      ███████╗███████╗███████╗   ██║   ╚██████╗╚██████╔╝██████╔╝███████╗              ║
/// ║      ╚══════╝╚══════╝╚══════╝   ╚═╝    ╚═════╝ ╚═════╝ ╚═════╝ ╚══════╝              ║
/// ║                                                                                      ║
/// ║      ██████╗  █████╗ ████████╗████████╗███████╗██████╗ ███╗   ██╗███████╗            ║
/// ║      ██╔══██╗██╔══██╗╚══██╔══╝╚══██╔══╝██╔════╝██╔══██╗████╗  ██║██╔════╝            ║
/// ║      ██████╔╝███████║   ██║      ██║   █████╗  ██████╔╝██╔██╗ ██║███████╗            ║
/// ║      ██╔═══╝ ██╔══██║   ██║      ██║   ██╔══╝  ██╔══██╗██║╚██╗██║╚════██║            ║
/// ║      ██║     ██║  ██║   ██║      ██║   ███████╗██║  ██║██║ ╚████║███████║            ║
/// ║      ╚═╝     ╚═╝  ╚═╝   ╚═╝      ╚═╝   ╚══════╝╚═╝  ╚═╝╚═╝  ╚═══╝╚══════╝            ║
/// ║                                                                                      ║
/// ║                     Master the Essential Interview Patterns                          ║
/// ║                                                                                      ║
/// ╚══════════════════════════════════════════════════════════════════════════════════════╝
///
/// This interactive guide covers 16+ essential patterns for coding interviews.
/// Each pattern includes:
///   - Clear explanation of WHAT it is and WHEN to use it
///   - Step-by-step walkthroughs with visualizations
///   - Common LeetCode problems that use the pattern
///   - Time and space complexity analysis
///
/// PATTERNS COVERED:
/// ─────────────────
///  1. Prefix Sum              9. Overlapping Intervals
///  2. Two Pointer            10. Modified Binary Search
///  3. Sliding Window         11. DFS (Depth-First Search)
///  4. Fast & Slow Pointer    12. BFS (Breadth-First Search)
///  5. Linked List Reversal   13. Matrix Traversal
///  6. Monotonic Stack        14. Backtracking
///  7. Top K Elements         15. Dynamic Programming
///  8. Quick Select           16. Bonus: Union Find, Trie, Topological Sort, Bit Manipulation
///
/// HOW TO USE:
/// ───────────
/// Run the program and select a pattern to explore. Each pattern includes
/// detailed examples with step-by-step explanations.
///
/// TIP: Study the patterns in order if you're new to algorithms.
/// For interview prep, focus on understanding WHEN to apply each pattern.
/// </summary>
class Program
{
    private static readonly (string Name, Action Runner)[] Patterns =
    {
        ("Prefix Sum", PrefixSum.Run),
        ("Two Pointer", TwoPointer.Run),
        ("Sliding Window", SlidingWindow.Run),
        ("Fast & Slow Pointer (Floyd's Algorithm)", FastSlowPointer.Run),
        ("Linked List In-Place Reversal", LinkedListReversal.Run),
        ("Monotonic Stack", MonotonicStack.Run),
        ("Top K Elements (Heap)", TopKElements.Run),
        ("Quick Select", QuickSelect.Run),
        ("Overlapping Intervals", OverlappingIntervals.Run),
        ("Modified Binary Search", ModifiedBinarySearch.Run),
        ("DFS (Depth-First Search)", DFS.Run),
        ("BFS (Breadth-First Search)", BFS.Run),
        ("Matrix Traversal", MatrixTraversal.Run),
        ("Backtracking", Backtracking.Run),
        ("Dynamic Programming", DynamicProgramming.Run),
        ("Bonus: Union Find, Trie, Topological Sort, Bit Manipulation", BonusPatterns.Run)
    };

    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        while (true)
        {
            PrintMenu();

            Console.Write("\nEnter your choice (1-{0}, 'a' for all, 'd' for data structures, 'q' to quit): ", Patterns.Length);
            string? input = Console.ReadLine()?.Trim().ToLower();

            if (input == "q" || input == "quit" || input == "exit")
            {
                Console.WriteLine("\nHappy coding! Good luck with your interviews!\n");
                break;
            }

            if (input == "d" || input == "ds" || input == "data")
            {
                DataStructuresMenu();
                continue;
            }

            if (input == "a" || input == "all")
            {
                RunAllPatterns();
                continue;
            }

            if (int.TryParse(input, out int choice) && choice >= 1 && choice <= Patterns.Length)
            {
                Console.Clear();
                Patterns[choice - 1].Runner();
                PressAnyKeyToContinue();
            }
            else
            {
                Console.WriteLine("\nInvalid choice. Please try again.\n");
            }
        }
    }

    private static void PrintMenu()
    {
        Console.Clear();
        Console.WriteLine(@"
╔══════════════════════════════════════════════════════════════════════════════╗
║                         LEETCODE PATTERNS GUIDE                              ║
║                   Master the Essential Interview Patterns                    ║
╠══════════════════════════════════════════════════════════════════════════════╣
║                                                                              ║
║  ARRAY & STRING PATTERNS                                                     ║
║  ───────────────────────                                                     ║
║   1.  Prefix Sum                 - Range queries in O(1)                     ║
║   2.  Two Pointer                - Sorted arrays, pairs, palindromes         ║
║   3.  Sliding Window             - Subarrays, substrings with conditions     ║
║                                                                              ║
║  LINKED LIST PATTERNS                                                        ║
║  ────────────────────                                                        ║
║   4.  Fast & Slow Pointer        - Cycle detection, middle finding           ║
║   5.  Linked List Reversal       - In-place reversal techniques              ║
║                                                                              ║
║  STACK & HEAP PATTERNS                                                       ║
║  ─────────────────────                                                       ║
║   6.  Monotonic Stack            - Next greater/smaller element              ║
║   7.  Top K Elements             - K largest/smallest using heap             ║
║   8.  Quick Select               - Kth element in O(n) average               ║
║                                                                              ║
║  INTERVAL & SEARCH PATTERNS                                                  ║
║  ──────────────────────────                                                  ║
║   9.  Overlapping Intervals      - Merge, insert, meeting rooms              ║
║  10.  Modified Binary Search     - Rotated arrays, first/last position       ║
║                                                                              ║
║  GRAPH & TREE PATTERNS                                                       ║
║  ─────────────────────                                                       ║
║  11.  DFS (Depth-First Search)   - Tree/graph traversal, path finding        ║
║  12.  BFS (Breadth-First Search) - Shortest path, level-order traversal      ║
║  13.  Matrix Traversal           - Spiral, diagonal, rotation                ║
║                                                                              ║
║  ADVANCED PATTERNS                                                           ║
║  ─────────────────                                                           ║
║  14.  Backtracking               - Permutations, combinations, N-Queens      ║
║  15.  Dynamic Programming        - Optimal substructure problems             ║
║  16.  Bonus Patterns             - Union Find, Trie, TopSort, Bit Ops        ║
║                                                                              ║
╠══════════════════════════════════════════════════════════════════════════════╣
║  [a] Run All Patterns    [d] Data Structures    [q] Quit                     ║
╚══════════════════════════════════════════════════════════════════════════════╝");
    }

    private static void RunAllPatterns()
    {
        Console.Clear();
        Console.WriteLine("Running all patterns...\n");
        Console.WriteLine("═══════════════════════════════════════════════════════════════");
        Console.WriteLine("                     ALL PATTERNS DEMO");
        Console.WriteLine("═══════════════════════════════════════════════════════════════\n");

        for (int i = 0; i < Patterns.Length; i++)
        {
            Console.WriteLine($"\n{'═'.ToString().PadRight(70, '═')}");
            Console.WriteLine($"  PATTERN {i + 1}: {Patterns[i].Name.ToUpper()}");
            Console.WriteLine($"{'═'.ToString().PadRight(70, '═')}\n");

            Patterns[i].Runner();

            Console.WriteLine("\n" + new string('─', 70));
            Console.WriteLine("Press any key to continue to next pattern...");
            Console.ReadKey(true);
            Console.Clear();
        }

        Console.WriteLine("\n═══════════════════════════════════════════════════════════════");
        Console.WriteLine("                    ALL PATTERNS COMPLETED!");
        Console.WriteLine("═══════════════════════════════════════════════════════════════\n");

        PressAnyKeyToContinue();
    }

    private static void PressAnyKeyToContinue()
    {
        Console.WriteLine("\n" + new string('─', 70));
        Console.WriteLine("Press any key to return to menu...");
        Console.ReadKey(true);
    }

    // ═══════════════════════════════════════════════════════════════════════════════
    //                          DATA STRUCTURES SECTION
    // ═══════════════════════════════════════════════════════════════════════════════

    private static readonly (string Name, Action Runner)[] DataStructures =
    {
        ("Dynamic Array (ArrayList)", DynamicArray<int>.Demo),
        ("Linked Lists (Singly & Doubly)", LinkedListDemo.Demo),
        ("Stack, Queue, Deque", StackQueueDemo.Demo),
        ("Hash Table (Dictionary)", HashTable<string, int>.Demo),
        ("Hash Set (Unique Collection)", MyHashSet<int>.Demo),
        ("Binary Heap (Min/Max)", BinaryHeapDemo.Demo),
        ("Binary Search Tree", BinarySearchTree<int>.Demo),
        ("Trie (Prefix Tree)", TrieImpl.Demo),
        ("Graph (Adjacency List & Matrix)", GraphDemo.Demo),
        ("C# Collections Quick Reference", CSharpCollectionsGuide.Demo)
    };

    private static void DataStructuresMenu()
    {
        while (true)
        {
            PrintDataStructuresMenu();

            Console.Write("\nEnter your choice (1-{0}, 'a' for all, 'b' to go back): ", DataStructures.Length);
            string? input = Console.ReadLine()?.Trim().ToLower();

            if (input == "b" || input == "back" || input == "q")
            {
                return;
            }

            if (input == "a" || input == "all")
            {
                RunAllDataStructures();
                continue;
            }

            if (int.TryParse(input, out int choice) && choice >= 1 && choice <= DataStructures.Length)
            {
                Console.Clear();
                DataStructures[choice - 1].Runner();
                PressAnyKeyToContinue();
            }
            else
            {
                Console.WriteLine("\nInvalid choice. Please try again.\n");
            }
        }
    }

    private static void PrintDataStructuresMenu()
    {
        Console.Clear();
        Console.WriteLine(@"
╔══════════════════════════════════════════════════════════════════════════════╗
║                      DATA STRUCTURES - UNDER THE HOOD                        ║
║              Learn How Common Data Structures Work Internally                ║
╠══════════════════════════════════════════════════════════════════════════════╣
║                                                                              ║
║  LINEAR DATA STRUCTURES                                                      ║
║  ─────────────────────                                                       ║
║   1.  Dynamic Array (ArrayList)  - Auto-resizing array, amortized O(1)       ║
║   2.  Linked Lists               - Singly & Doubly linked, O(1) insert       ║
║   3.  Stack, Queue, Deque        - LIFO, FIFO, and double-ended operations   ║
║                                                                              ║
║  HASH-BASED DATA STRUCTURES                                                  ║
║  ──────────────────────────                                                  ║
║   4.  Hash Table (Dictionary)    - O(1) average lookup, key-value storage    ║
║   5.  Hash Set                   - O(1) membership test, unique elements     ║
║                                                                              ║
║  TREE-BASED DATA STRUCTURES                                                  ║
║  ──────────────────────────                                                  ║
║   6.  Binary Heap (Min/Max)      - Priority queue, O(log n) operations       ║
║   7.  Binary Search Tree         - Sorted storage, O(log n) average ops      ║
║   8.  Trie (Prefix Tree)         - String operations, autocomplete           ║
║                                                                              ║
║  GRAPH DATA STRUCTURES                                                       ║
║  ─────────────────────                                                       ║
║   9.  Graph (Adj List & Matrix)  - Vertices and edges, BFS/DFS/Dijkstra      ║
║                                                                              ║
║  REFERENCE GUIDE                                                             ║
║  ───────────────                                                             ║
║  10.  C# Collections Reference   - When to use which collection              ║
║                                                                              ║
╠══════════════════════════════════════════════════════════════════════════════╣
║  [a] Run All Data Structures    [b] Back to Main Menu                        ║
╚══════════════════════════════════════════════════════════════════════════════╝");
    }

    private static void RunAllDataStructures()
    {
        Console.Clear();
        Console.WriteLine("Running all data structure demos...\n");
        Console.WriteLine("═══════════════════════════════════════════════════════════════");
        Console.WriteLine("                 ALL DATA STRUCTURES DEMO");
        Console.WriteLine("═══════════════════════════════════════════════════════════════\n");

        for (int i = 0; i < DataStructures.Length; i++)
        {
            Console.WriteLine($"\n{'═'.ToString().PadRight(70, '═')}");
            Console.WriteLine($"  DATA STRUCTURE {i + 1}: {DataStructures[i].Name.ToUpper()}");
            Console.WriteLine($"{'═'.ToString().PadRight(70, '═')}\n");

            DataStructures[i].Runner();

            Console.WriteLine("\n" + new string('─', 70));
            Console.WriteLine("Press any key to continue to next data structure...");
            Console.ReadKey(true);
            Console.Clear();
        }

        Console.WriteLine("\n═══════════════════════════════════════════════════════════════");
        Console.WriteLine("               ALL DATA STRUCTURES COMPLETED!");
        Console.WriteLine("═══════════════════════════════════════════════════════════════\n");

        PressAnyKeyToContinue();
    }
}
