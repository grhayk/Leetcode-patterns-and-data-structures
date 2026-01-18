using LeetCodePatterns.DataStructures;

namespace LeetCodePatterns.Patterns;

/// <summary>
/// ╔══════════════════════════════════════════════════════════════════════════════╗
/// ║                     BREADTH-FIRST SEARCH (BFS) PATTERN                        ║
/// ╠══════════════════════════════════════════════════════════════════════════════╣
/// ║  WHAT IS IT?                                                                  ║
/// ║  -----------                                                                  ║
/// ║  BFS explores all neighbors at the current depth before moving to the        ║
/// ║  next depth level. Think of it as exploring in "waves" or "layers".          ║
/// ║                                                                              ║
/// ║  HOW IT WORKS                                                                ║
/// ║  ────────────                                                                ║
/// ║  1. Start with root/source in a queue                                        ║
/// ║  2. Process all nodes at current level                                       ║
/// ║  3. Add their children/neighbors to queue                                    ║
/// ║  4. Move to next level                                                       ║
/// ║                                                                              ║
/// ║  BFS TEMPLATE                                                                ║
/// ║  ────────────                                                                ║
/// ║  queue.Enqueue(start);                                                       ║
/// ║  while (queue not empty) {                                                   ║
/// ║      int levelSize = queue.Count;  // Important for level tracking!          ║
/// ║      for (int i = 0; i < levelSize; i++) {                                   ║
/// ║          node = queue.Dequeue();                                             ║
/// ║          process(node);                                                      ║
/// ║          queue.Enqueue(all neighbors);                                       ║
/// ║      }                                                                        ║
/// ║      level++;                                                                 ║
/// ║  }                                                                            ║
/// ║                                                                              ║
/// ║  BFS VS DFS                                                                  ║
/// ║  ──────────                                                                  ║
/// ║  • BFS: Use QUEUE. Explores level by level. Finds SHORTEST path.             ║
/// ║  • DFS: Use STACK (or recursion). Explores depth first. Uses less memory.    ║
/// ║                                                                              ║
/// ║  WHEN TO USE BFS?                                                            ║
/// ║  ─────────────────                                                           ║
/// ║  • SHORTEST PATH in unweighted graph                                         ║
/// ║  • Level-order traversal                                                     ║
/// ║  • Finding nodes at specific distance                                        ║
/// ║  • When solution is likely near the root                                     ║
/// ║                                                                              ║
/// ║  TIME COMPLEXITY: O(V + E) for graphs, O(n) for trees                        ║
/// ║  SPACE COMPLEXITY: O(w) where w is max width (queue size)                    ║
/// ║                                                                              ║
/// ║  COMMON PROBLEMS                                                             ║
/// ║  ───────────────                                                             ║
/// ║  • LeetCode 102: Binary Tree Level Order Traversal                           ║
/// ║  • LeetCode 200: Number of Islands (BFS variant)                             ║
/// ║  • LeetCode 994: Rotting Oranges                                             ║
/// ║  • LeetCode 752: Open the Lock                                               ║
/// ║  • LeetCode 127: Word Ladder                                                 ║
/// ╚══════════════════════════════════════════════════════════════════════════════╝
/// </summary>
public class BFS
{
    public static void Run()
    {
        Console.WriteLine("═══════════════════════════════════════════════════════════════");
        Console.WriteLine("                BREADTH-FIRST SEARCH (BFS) PATTERN");
        Console.WriteLine("═══════════════════════════════════════════════════════════════\n");

        // Example 1: Level Order Traversal
        LevelOrderTraversalExample();

        // Example 2: Shortest Path in Binary Matrix
        ShortestPathExample();

        // Example 3: Rotting Oranges
        RottingOrangesExample();

        // Example 4: Word Ladder
        WordLadderExample();
    }

    /// <summary>
    /// EXAMPLE 1: Binary Tree Level Order Traversal (LeetCode 102)
    ///
    /// Return values of nodes level by level.
    ///
    /// APPROACH: BFS with level tracking
    /// ──────────────────────────────────
    /// Key: Use queue.Count BEFORE processing to know level size.
    ///
    ///         3
    ///        / \
    ///       9   20
    ///          /  \
    ///         15   7
    ///
    /// Level 0: [3]
    /// Level 1: [9, 20]
    /// Level 2: [15, 7]
    /// </summary>
    private static void LevelOrderTraversalExample()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│ EXAMPLE 1: Binary Tree Level Order Traversal (LC 102)       │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        var root = TreeNode.FromArray(new int?[] { 3, 9, 20, null, null, 15, 7 });

        Console.WriteLine("Tree structure:");
        Console.WriteLine("        3       Level 0");
        Console.WriteLine("       / \\");
        Console.WriteLine("      9   20    Level 1");
        Console.WriteLine("         /  \\");
        Console.WriteLine("        15   7  Level 2");
        Console.WriteLine();

        var result = LevelOrder(root);

        Console.WriteLine("\nResult:");
        for (int i = 0; i < result.Count; i++)
        {
            Console.WriteLine($"  Level {i}: [{string.Join(", ", result[i])}]");
        }
        Console.WriteLine();
    }

    private static IList<IList<int>> LevelOrder(TreeNode? root)
    {
        var result = new List<IList<int>>();
        if (root == null) return result;

        var queue = new Queue<TreeNode>();
        queue.Enqueue(root);

        Console.WriteLine("Step-by-step BFS:");
        Console.WriteLine("─────────────────────────────────────────────────────────────\n");

        int level = 0;
        while (queue.Count > 0)
        {
            int levelSize = queue.Count; // Capture BEFORE processing!
            var currentLevel = new List<int>();

            Console.WriteLine($"Level {level}: Processing {levelSize} node(s)");

            for (int i = 0; i < levelSize; i++)
            {
                var node = queue.Dequeue();
                currentLevel.Add(node.Val);

                Console.WriteLine($"  Dequeue node {node.Val}");

                if (node.Left != null)
                {
                    queue.Enqueue(node.Left);
                    Console.WriteLine($"    Enqueue left child: {node.Left.Val}");
                }
                if (node.Right != null)
                {
                    queue.Enqueue(node.Right);
                    Console.WriteLine($"    Enqueue right child: {node.Right.Val}");
                }
            }

            result.Add(currentLevel);
            Console.WriteLine($"  Level {level} complete: [{string.Join(", ", currentLevel)}]\n");
            level++;
        }

        return result;
    }

    /// <summary>
    /// EXAMPLE 2: Shortest Path in Binary Matrix (LeetCode 1091)
    ///
    /// Find shortest path from top-left to bottom-right in a grid.
    /// Can move in 8 directions. 0 = empty, 1 = blocked.
    ///
    /// KEY INSIGHT: BFS guarantees shortest path in unweighted graphs!
    /// ─────────────────────────────────────────────────────────────
    /// First time we reach destination = shortest path.
    /// No need to track visited distances, just visited or not.
    /// </summary>
    private static void ShortestPathExample()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│ EXAMPLE 2: Shortest Path in Binary Matrix (LeetCode 1091)   │");
        Console.WriteLine("│ KEY: BFS guarantees shortest path in unweighted graph!      │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        int[][] grid =
        {
            new[] { 0, 0, 0 },
            new[] { 1, 1, 0 },
            new[] { 1, 1, 0 }
        };

        Console.WriteLine("Grid (0 = empty, 1 = blocked):");
        Console.WriteLine("Start: top-left, End: bottom-right");
        foreach (var row in grid)
        {
            Console.WriteLine($"  {string.Join(" ", row)}");
        }
        Console.WriteLine();

        int result = ShortestPathBinaryMatrix(grid);
        Console.WriteLine($"\nShortest path length: {result}\n");
    }

    private static int ShortestPathBinaryMatrix(int[][] grid)
    {
        int n = grid.Length;
        if (grid[0][0] == 1 || grid[n - 1][n - 1] == 1)
        {
            Console.WriteLine("Start or end is blocked!");
            return -1;
        }

        // 8 directions (including diagonals)
        int[] dr = { -1, -1, -1, 0, 0, 1, 1, 1 };
        int[] dc = { -1, 0, 1, -1, 1, -1, 0, 1 };

        var queue = new Queue<(int row, int col, int dist)>();
        queue.Enqueue((0, 0, 1)); // Start at (0,0) with distance 1
        grid[0][0] = 1; // Mark as visited

        Console.WriteLine("Step-by-step BFS:");
        Console.WriteLine("─────────────────────────────────────────────────────────────\n");

        while (queue.Count > 0)
        {
            var (row, col, dist) = queue.Dequeue();
            Console.WriteLine($"Processing ({row}, {col}) at distance {dist}");

            // Reached destination?
            if (row == n - 1 && col == n - 1)
            {
                Console.WriteLine($"  Reached destination! Distance = {dist}");
                return dist;
            }

            // Explore 8 neighbors
            for (int i = 0; i < 8; i++)
            {
                int newRow = row + dr[i];
                int newCol = col + dc[i];

                // Valid cell and not visited?
                if (newRow >= 0 && newRow < n && newCol >= 0 && newCol < n
                    && grid[newRow][newCol] == 0)
                {
                    grid[newRow][newCol] = 1; // Mark visited
                    queue.Enqueue((newRow, newCol, dist + 1));
                    Console.WriteLine($"  Enqueue ({newRow}, {newCol}) at distance {dist + 1}");
                }
            }
        }

        return -1; // No path found
    }

    /// <summary>
    /// EXAMPLE 3: Rotting Oranges (LeetCode 994)
    ///
    /// Every minute, fresh oranges adjacent to rotten ones become rotten.
    /// Find minimum minutes until no fresh oranges remain.
    ///
    /// APPROACH: Multi-source BFS
    /// ───────────────────────────
    /// Start BFS from ALL rotten oranges simultaneously!
    /// Each BFS level = one minute.
    /// </summary>
    private static void RottingOrangesExample()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│ EXAMPLE 3: Rotting Oranges (LeetCode 994)                   │");
        Console.WriteLine("│ Pattern: Multi-source BFS                                   │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        int[][] grid =
        {
            new[] { 2, 1, 1 },
            new[] { 1, 1, 0 },
            new[] { 0, 1, 1 }
        };

        Console.WriteLine("Grid (0 = empty, 1 = fresh, 2 = rotten):");
        foreach (var row in grid)
        {
            Console.WriteLine($"  {string.Join(" ", row)}");
        }
        Console.WriteLine();

        int result = OrangesRotting(grid);

        if (result == -1)
            Console.WriteLine("\nImpossible to rot all oranges!\n");
        else
            Console.WriteLine($"\nMinimum minutes to rot all oranges: {result}\n");
    }

    private static int OrangesRotting(int[][] grid)
    {
        int rows = grid.Length;
        int cols = grid[0].Length;
        var queue = new Queue<(int row, int col)>();
        int freshCount = 0;

        Console.WriteLine("Step-by-step Multi-source BFS:");
        Console.WriteLine("─────────────────────────────────────────────────────────────\n");

        // Find all initial rotten oranges and count fresh
        Console.WriteLine("Initial state:");
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                if (grid[r][c] == 2)
                {
                    queue.Enqueue((r, c));
                    Console.WriteLine($"  Rotten orange at ({r}, {c})");
                }
                else if (grid[r][c] == 1)
                {
                    freshCount++;
                }
            }
        }
        Console.WriteLine($"  Total fresh oranges: {freshCount}\n");

        if (freshCount == 0) return 0;

        int[] dr = { -1, 1, 0, 0 };
        int[] dc = { 0, 0, -1, 1 };

        int minutes = 0;

        while (queue.Count > 0 && freshCount > 0)
        {
            int levelSize = queue.Count;
            Console.WriteLine($"Minute {minutes + 1}:");

            for (int i = 0; i < levelSize; i++)
            {
                var (row, col) = queue.Dequeue();

                for (int d = 0; d < 4; d++)
                {
                    int newRow = row + dr[d];
                    int newCol = col + dc[d];

                    if (newRow >= 0 && newRow < rows &&
                        newCol >= 0 && newCol < cols &&
                        grid[newRow][newCol] == 1)
                    {
                        grid[newRow][newCol] = 2; // Rot it!
                        queue.Enqueue((newRow, newCol));
                        freshCount--;
                        Console.WriteLine($"  Orange at ({newRow}, {newCol}) rotted! Fresh remaining: {freshCount}");
                    }
                }
            }

            minutes++;
        }

        return freshCount == 0 ? minutes : -1;
    }

    /// <summary>
    /// EXAMPLE 4: Word Ladder (LeetCode 127)
    ///
    /// Transform one word into another, changing one letter at a time.
    /// Each intermediate word must exist in the word list.
    /// Find the shortest transformation sequence length.
    ///
    /// APPROACH: BFS where each word is a node
    /// ────────────────────────────────────────
    /// Two words are connected if they differ by exactly one letter.
    /// BFS finds the shortest path in this "word graph".
    /// </summary>
    private static void WordLadderExample()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│ EXAMPLE 4: Word Ladder (LeetCode 127)                       │");
        Console.WriteLine("│ BFS in implicit graph of words                              │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        string beginWord = "hit";
        string endWord = "cog";
        string[] wordList = { "hot", "dot", "dog", "lot", "log", "cog" };

        Console.WriteLine($"Begin word: \"{beginWord}\"");
        Console.WriteLine($"End word: \"{endWord}\"");
        Console.WriteLine($"Word list: [{string.Join(", ", wordList.Select(w => $"\"{w}\""))}]");
        Console.WriteLine();

        int result = LadderLength(beginWord, endWord, wordList.ToList());

        if (result == 0)
            Console.WriteLine("\nNo transformation possible!\n");
        else
            Console.WriteLine($"\nShortest transformation length: {result}\n");
    }

    private static int LadderLength(string beginWord, string endWord, List<string> wordList)
    {
        var wordSet = new HashSet<string>(wordList);
        if (!wordSet.Contains(endWord))
        {
            Console.WriteLine("End word not in word list!");
            return 0;
        }

        var queue = new Queue<(string word, int length)>();
        var visited = new HashSet<string>();

        queue.Enqueue((beginWord, 1));
        visited.Add(beginWord);

        Console.WriteLine("Step-by-step BFS:");
        Console.WriteLine("─────────────────────────────────────────────────────────────\n");

        while (queue.Count > 0)
        {
            var (word, length) = queue.Dequeue();
            Console.WriteLine($"Processing \"{word}\" at length {length}");

            // Try changing each character
            for (int i = 0; i < word.Length; i++)
            {
                char[] charArray = word.ToCharArray();
                for (char c = 'a'; c <= 'z'; c++)
                {
                    if (c == word[i]) continue;

                    charArray[i] = c;
                    string newWord = new(charArray);

                    if (newWord == endWord)
                    {
                        Console.WriteLine($"  Found end word! \"{word}\" -> \"{newWord}\"");
                        Console.WriteLine($"  Path length: {length + 1}");
                        return length + 1;
                    }

                    if (wordSet.Contains(newWord) && !visited.Contains(newWord))
                    {
                        visited.Add(newWord);
                        queue.Enqueue((newWord, length + 1));
                        Console.WriteLine($"  \"{word}\" -> \"{newWord}\" (enqueued)");
                    }
                }
            }
        }

        return 0;
    }
}
