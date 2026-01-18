using LeetCodePatterns.DataStructures;

namespace LeetCodePatterns.Patterns;

/// <summary>
/// ╔══════════════════════════════════════════════════════════════════════════════╗
/// ║                      DEPTH-FIRST SEARCH (DFS) PATTERN                         ║
/// ╠══════════════════════════════════════════════════════════════════════════════╣
/// ║  WHAT IS IT?                                                                  ║
/// ║  -----------                                                                  ║
/// ║  DFS explores as far as possible along each branch before backtracking.      ║
/// ║  Think of it as going deep into one path before trying alternatives.         ║
/// ║                                                                              ║
/// ║  HOW IT WORKS                                                                ║
/// ║  ────────────                                                                ║
/// ║  1. Start at a node                                                          ║
/// ║  2. Visit it and mark as visited                                             ║
/// ║  3. Recursively visit all unvisited neighbors (or children)                  ║
/// ║  4. Backtrack when no more unvisited neighbors                               ║
/// ║                                                                              ║
/// ║  IMPLEMENTATION OPTIONS                                                      ║
/// ║  ──────────────────────                                                      ║
/// ║  1. RECURSIVE: Natural and intuitive. Uses call stack.                       ║
/// ║     void dfs(node) {                                                         ║
/// ║         visit(node);                                                         ║
/// ║         for each neighbor: dfs(neighbor);                                    ║
/// ║     }                                                                        ║
/// ║                                                                              ║
/// ║  2. ITERATIVE: Uses explicit stack. Avoids stack overflow.                   ║
/// ║     stack.push(start);                                                       ║
/// ║     while (stack not empty) {                                                ║
/// ║         node = stack.pop();                                                  ║
/// ║         visit(node);                                                         ║
/// ║         push all neighbors to stack;                                         ║
/// ║     }                                                                        ║
/// ║                                                                              ║
/// ║  WHEN TO USE IT?                                                             ║
/// ║  ────────────────                                                            ║
/// ║  • Tree/graph traversals                                                     ║
/// ║  • Finding connected components                                              ║
/// ║  • Detecting cycles                                                          ║
/// ║  • Path finding (when you need to explore all paths)                         ║
/// ║  • Topological sorting                                                       ║
/// ║  • Maze/puzzle problems                                                      ║
/// ║                                                                              ║
/// ║  TIME COMPLEXITY: O(V + E) for graphs, O(n) for trees                        ║
/// ║  SPACE COMPLEXITY: O(h) where h is max depth (recursive stack)               ║
/// ║                                                                              ║
/// ║  COMMON PROBLEMS                                                             ║
/// ║  ───────────────                                                             ║
/// ║  • LeetCode 104: Maximum Depth of Binary Tree                                ║
/// ║  • LeetCode 200: Number of Islands                                           ║
/// ║  • LeetCode 133: Clone Graph                                                 ║
/// ║  • LeetCode 98: Validate Binary Search Tree                                  ║
/// ║  • LeetCode 207: Course Schedule (cycle detection)                           ║
/// ╚══════════════════════════════════════════════════════════════════════════════╝
/// </summary>
public class DFS
{
    public static void Run()
    {
        Console.WriteLine("═══════════════════════════════════════════════════════════════");
        Console.WriteLine("                 DEPTH-FIRST SEARCH (DFS) PATTERN");
        Console.WriteLine("═══════════════════════════════════════════════════════════════\n");

        // Example 1: Tree Traversals (Preorder, Inorder, Postorder)
        TreeTraversalsExample();

        // Example 2: Maximum Depth of Binary Tree
        MaxDepthExample();

        // Example 3: Validate Binary Search Tree
        ValidateBSTExample();

        // Example 4: Number of Islands (2D Grid DFS)
        NumberOfIslandsExample();
    }

    /// <summary>
    /// EXAMPLE 1: Tree Traversals (DFS Variants)
    ///
    /// Three classic DFS orderings for binary trees:
    ///
    /// PREORDER (Root, Left, Right) - "Visit before children"
    /// - Used for: creating a copy of tree, prefix expression
    ///
    /// INORDER (Left, Root, Right) - "Visit between children"
    /// - Used for: BST gives sorted order
    ///
    /// POSTORDER (Left, Right, Root) - "Visit after children"
    /// - Used for: deleting tree, postfix expression, calculating sizes
    ///
    ///        1
    ///       / \
    ///      2   3
    ///     / \
    ///    4   5
    ///
    /// Preorder:  1, 2, 4, 5, 3
    /// Inorder:   4, 2, 5, 1, 3
    /// Postorder: 4, 5, 2, 3, 1
    /// </summary>
    private static void TreeTraversalsExample()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│ EXAMPLE 1: Tree Traversals (Preorder, Inorder, Postorder)   │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        // Build tree
        var root = new TreeNode(1);
        root.Left = new TreeNode(2);
        root.Right = new TreeNode(3);
        root.Left.Left = new TreeNode(4);
        root.Left.Right = new TreeNode(5);

        Console.WriteLine("Tree structure:");
        Console.WriteLine("       1");
        Console.WriteLine("      / \\");
        Console.WriteLine("     2   3");
        Console.WriteLine("    / \\");
        Console.WriteLine("   4   5");
        Console.WriteLine();

        // Preorder
        Console.WriteLine("PREORDER (Root → Left → Right):");
        Console.WriteLine("─────────────────────────────────────────────────────────────");
        var preorder = new List<int>();
        PreorderDFS(root, preorder);
        Console.WriteLine($"Result: [{string.Join(", ", preorder)}]\n");

        // Inorder
        Console.WriteLine("INORDER (Left → Root → Right):");
        Console.WriteLine("─────────────────────────────────────────────────────────────");
        var inorder = new List<int>();
        InorderDFS(root, inorder);
        Console.WriteLine($"Result: [{string.Join(", ", inorder)}]\n");

        // Postorder
        Console.WriteLine("POSTORDER (Left → Right → Root):");
        Console.WriteLine("─────────────────────────────────────────────────────────────");
        var postorder = new List<int>();
        PostorderDFS(root, postorder);
        Console.WriteLine($"Result: [{string.Join(", ", postorder)}]\n");
    }

    private static void PreorderDFS(TreeNode? node, List<int> result, int depth = 0)
    {
        if (node == null) return;

        string indent = new(' ', depth * 2);
        Console.WriteLine($"{indent}Visit {node.Val} (preorder: process BEFORE children)");

        result.Add(node.Val);  // Process FIRST
        PreorderDFS(node.Left, result, depth + 1);
        PreorderDFS(node.Right, result, depth + 1);
    }

    private static void InorderDFS(TreeNode? node, List<int> result, int depth = 0)
    {
        if (node == null) return;

        string indent = new(' ', depth * 2);
        InorderDFS(node.Left, result, depth + 1);
        Console.WriteLine($"{indent}Visit {node.Val} (inorder: process BETWEEN children)");
        result.Add(node.Val);  // Process in MIDDLE
        InorderDFS(node.Right, result, depth + 1);
    }

    private static void PostorderDFS(TreeNode? node, List<int> result, int depth = 0)
    {
        if (node == null) return;

        string indent = new(' ', depth * 2);
        PostorderDFS(node.Left, result, depth + 1);
        PostorderDFS(node.Right, result, depth + 1);
        Console.WriteLine($"{indent}Visit {node.Val} (postorder: process AFTER children)");
        result.Add(node.Val);  // Process LAST
    }

    /// <summary>
    /// EXAMPLE 2: Maximum Depth of Binary Tree (LeetCode 104)
    ///
    /// DFS to find the longest path from root to leaf.
    ///
    /// APPROACH: Recursive DFS
    /// ───────────────────────
    /// maxDepth(node) = 1 + max(maxDepth(left), maxDepth(right))
    /// Base case: null node has depth 0
    /// </summary>
    private static void MaxDepthExample()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│ EXAMPLE 2: Maximum Depth of Binary Tree (LeetCode 104)      │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        var root = TreeNode.FromArray(new int?[] { 3, 9, 20, null, null, 15, 7 });

        Console.WriteLine("Tree structure:");
        Console.WriteLine("       3");
        Console.WriteLine("      / \\");
        Console.WriteLine("     9   20");
        Console.WriteLine("        /  \\");
        Console.WriteLine("       15   7");
        Console.WriteLine();

        int depth = MaxDepth(root, 1);
        Console.WriteLine($"\nMaximum depth: {depth}\n");
    }

    private static int MaxDepth(TreeNode? node, int currentDepth)
    {
        if (node == null)
        {
            return 0;
        }

        string indent = new(' ', (currentDepth - 1) * 2);
        Console.WriteLine($"{indent}At node {node.Val}, depth = {currentDepth}");

        if (node.Left == null && node.Right == null)
        {
            Console.WriteLine($"{indent}  Leaf node! Return depth {currentDepth}");
            return currentDepth;
        }

        int leftDepth = MaxDepth(node.Left, currentDepth + 1);
        int rightDepth = MaxDepth(node.Right, currentDepth + 1);

        int maxDepth = Math.Max(leftDepth, rightDepth);
        Console.WriteLine($"{indent}  max(left={leftDepth}, right={rightDepth}) = {maxDepth}");

        return maxDepth;
    }

    /// <summary>
    /// EXAMPLE 3: Validate Binary Search Tree (LeetCode 98)
    ///
    /// A valid BST has:
    /// - Left subtree values < node value
    /// - Right subtree values > node value
    /// - Both subtrees are valid BSTs
    ///
    /// APPROACH: DFS with bounds
    /// ─────────────────────────
    /// Track valid range [min, max] for each node.
    /// - Left child: range becomes [min, node.val)
    /// - Right child: range becomes (node.val, max]
    /// </summary>
    private static void ValidateBSTExample()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│ EXAMPLE 3: Validate Binary Search Tree (LeetCode 98)        │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        // Valid BST
        var validBST = new TreeNode(5);
        validBST.Left = new TreeNode(3);
        validBST.Right = new TreeNode(7);
        validBST.Left.Left = new TreeNode(1);
        validBST.Left.Right = new TreeNode(4);

        Console.WriteLine("Tree 1 (Valid BST):");
        Console.WriteLine("       5");
        Console.WriteLine("      / \\");
        Console.WriteLine("     3   7");
        Console.WriteLine("    / \\");
        Console.WriteLine("   1   4");
        Console.WriteLine();

        bool isValid1 = IsValidBST(validBST, null, null, 0);
        Console.WriteLine($"Is valid BST: {isValid1}\n");

        // Invalid BST
        var invalidBST = new TreeNode(5);
        invalidBST.Left = new TreeNode(3);
        invalidBST.Right = new TreeNode(7);
        invalidBST.Left.Left = new TreeNode(1);
        invalidBST.Left.Right = new TreeNode(6); // Invalid! 6 > 5

        Console.WriteLine("Tree 2 (Invalid BST - 6 is in left subtree but > 5):");
        Console.WriteLine("       5");
        Console.WriteLine("      / \\");
        Console.WriteLine("     3   7");
        Console.WriteLine("    / \\");
        Console.WriteLine("   1   6  <- Invalid!");
        Console.WriteLine();

        bool isValid2 = IsValidBST(invalidBST, null, null, 0);
        Console.WriteLine($"Is valid BST: {isValid2}\n");
    }

    private static bool IsValidBST(TreeNode? node, int? min, int? max, int depth)
    {
        if (node == null) return true;

        string indent = new(' ', depth * 2);
        string minStr = min?.ToString() ?? "-∞";
        string maxStr = max?.ToString() ?? "+∞";

        Console.WriteLine($"{indent}Checking node {node.Val}, valid range: ({minStr}, {maxStr})");

        // Check if current node is within bounds
        if ((min != null && node.Val <= min) || (max != null && node.Val >= max))
        {
            Console.WriteLine($"{indent}  INVALID! {node.Val} is outside range ({minStr}, {maxStr})");
            return false;
        }

        Console.WriteLine($"{indent}  {node.Val} is within range, checking subtrees...");

        // Recursively validate subtrees with updated bounds
        bool leftValid = IsValidBST(node.Left, min, node.Val, depth + 1);
        bool rightValid = IsValidBST(node.Right, node.Val, max, depth + 1);

        return leftValid && rightValid;
    }

    /// <summary>
    /// EXAMPLE 4: Number of Islands (LeetCode 200)
    ///
    /// Given a 2D grid of '1's (land) and '0's (water), count islands.
    ///
    /// APPROACH: DFS to "sink" each island
    /// ────────────────────────────────────
    /// For each '1' found:
    /// 1. Count it as a new island
    /// 2. DFS to mark all connected '1's as visited
    ///
    /// DFS explores in 4 directions: up, down, left, right
    /// </summary>
    private static void NumberOfIslandsExample()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│ EXAMPLE 4: Number of Islands (LeetCode 200)                 │");
        Console.WriteLine("│ Pattern: 2D Grid DFS                                        │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        char[][] grid =
        {
            new[] { '1', '1', '0', '0', '0' },
            new[] { '1', '1', '0', '0', '0' },
            new[] { '0', '0', '1', '0', '0' },
            new[] { '0', '0', '0', '1', '1' }
        };

        Console.WriteLine("Grid ('1' = land, '0' = water):");
        PrintGrid(grid);
        Console.WriteLine();

        int count = NumIslands(grid);
        Console.WriteLine($"\nTotal number of islands: {count}\n");
    }

    private static int NumIslands(char[][] grid)
    {
        if (grid.Length == 0) return 0;

        int rows = grid.Length;
        int cols = grid[0].Length;
        int islandCount = 0;

        Console.WriteLine("Step-by-step walkthrough:");
        Console.WriteLine("─────────────────────────────────────────────────────────────\n");

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                if (grid[r][c] == '1')
                {
                    islandCount++;
                    Console.WriteLine($"Found new island #{islandCount} starting at ({r}, {c})");
                    Console.WriteLine("Exploring and sinking this island...");

                    // DFS to mark all connected land as visited (sink the island)
                    DFSIsland(grid, r, c);

                    Console.WriteLine("Grid after sinking:");
                    PrintGrid(grid);
                    Console.WriteLine();
                }
            }
        }

        return islandCount;
    }

    private static void DFSIsland(char[][] grid, int r, int c)
    {
        int rows = grid.Length;
        int cols = grid[0].Length;

        // Base cases: out of bounds or water
        if (r < 0 || r >= rows || c < 0 || c >= cols || grid[r][c] == '0')
        {
            return;
        }

        // Mark as visited (sink the land)
        grid[r][c] = '0';

        // Explore 4 directions
        DFSIsland(grid, r - 1, c); // Up
        DFSIsland(grid, r + 1, c); // Down
        DFSIsland(grid, r, c - 1); // Left
        DFSIsland(grid, r, c + 1); // Right
    }

    private static void PrintGrid(char[][] grid)
    {
        foreach (var row in grid)
        {
            Console.WriteLine($"  {string.Join(" ", row)}");
        }
    }
}
