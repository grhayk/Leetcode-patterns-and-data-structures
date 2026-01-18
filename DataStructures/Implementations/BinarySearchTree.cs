namespace LeetCodePatterns.DataStructures.Implementations;

/// <summary>
/// ╔══════════════════════════════════════════════════════════════════════════════╗
/// ║                         BINARY SEARCH TREE (BST)                              ║
/// ╠══════════════════════════════════════════════════════════════════════════════╣
/// ║                                                                              ║
/// ║  WHAT IS IT?                                                                  ║
/// ║  -----------                                                                  ║
/// ║  A binary tree where for each node:                                          ║
/// ║  • All values in LEFT subtree are SMALLER                                    ║
/// ║  • All values in RIGHT subtree are LARGER                                    ║
/// ║                                                                              ║
/// ║  BST PROPERTY VISUALIZATION:                                                 ║
/// ║  ───────────────────────────                                                 ║
/// ║                                                                              ║
/// ║              8            ← Root                                             ║
/// ║            /   \                                                             ║
/// ║           3     10        ← 3 < 8, 10 > 8                                    ║
/// ║          / \      \                                                          ║
/// ║         1   6      14     ← 1 < 3, 6 > 3 (but < 8!)                          ║
/// ║            / \    /                                                          ║
/// ║           4   7  13       ← All maintain BST property                        ║
/// ║                                                                              ║
/// ║  KEY INSIGHT: Inorder traversal gives SORTED order!                          ║
/// ║  Inorder of above: 1, 3, 4, 6, 7, 8, 10, 13, 14                              ║
/// ║                                                                              ║
/// ║  OPERATIONS                                                                  ║
/// ║  ──────────                                                                  ║
/// ║                    Average     Worst (unbalanced)                            ║
/// ║  Search:           O(log n)    O(n)                                          ║
/// ║  Insert:           O(log n)    O(n)                                          ║
/// ║  Delete:           O(log n)    O(n)                                          ║
/// ║  Find Min/Max:     O(log n)    O(n)                                          ║
/// ║                                                                              ║
/// ║  WHY WORST CASE O(n)?                                                        ║
/// ║  ────────────────────                                                        ║
/// ║  If we insert sorted data: 1, 2, 3, 4, 5                                     ║
/// ║  We get a "linked list" tree:                                                ║
/// ║       1                                                                      ║
/// ║        \                                                                     ║
/// ║         2                                                                    ║
/// ║          \                                                                   ║
/// ║           3 ...                                                              ║
/// ║                                                                              ║
/// ║  Solution: Use self-balancing trees (AVL, Red-Black)                         ║
/// ║                                                                              ║
/// ║  USE CASES                                                                   ║
/// ║  ─────────                                                                   ║
/// ║  • Maintaining sorted data with efficient operations                         ║
/// ║  • Range queries (find all values between X and Y)                           ║
/// ║  • Finding predecessor/successor                                             ║
/// ║  • Implementing sets and maps (balanced versions)                            ║
/// ║                                                                              ║
/// ║  REAL-WORLD: C# SortedSet<T>/SortedDictionary (Red-Black Tree)               ║
/// ║              Java TreeSet/TreeMap (Red-Black Tree)                           ║
/// ║                                                                              ║
/// ╚══════════════════════════════════════════════════════════════════════════════╝
/// </summary>
public class BSTNode<T>
{
    public T Value { get; set; }
    public BSTNode<T>? Left { get; set; }
    public BSTNode<T>? Right { get; set; }

    public BSTNode(T value)
    {
        Value = value;
        Left = null;
        Right = null;
    }
}

public class BinarySearchTree<T> where T : IComparable<T>
{
    private BSTNode<T>? _root;
    private int _count;

    public int Count => _count;
    public bool IsEmpty => _root == null;

    /// <summary>
    /// Insert a value - O(log n) average, O(n) worst
    ///
    /// HOW IT WORKS:
    /// 1. Start at root
    /// 2. If value < current node, go left
    /// 3. If value > current node, go right
    /// 4. When we reach null, insert there
    ///
    /// Example: Insert 5 into tree with root 8
    ///
    ///        8              8
    ///       / \    →       / \
    ///      3   10         3   10
    ///                    /
    ///                   5 (new)
    ///
    /// 5 < 8 → go left
    /// 5 > 3 → go right (null found, insert here)
    /// </summary>
    public void Insert(T value)
    {
        _root = InsertRecursive(_root, value);
        _count++;
    }

    private BSTNode<T> InsertRecursive(BSTNode<T>? node, T value)
    {
        if (node == null)
        {
            return new BSTNode<T>(value);
        }

        int comparison = value.CompareTo(node.Value);

        if (comparison < 0)
        {
            node.Left = InsertRecursive(node.Left, value);
        }
        else if (comparison > 0)
        {
            node.Right = InsertRecursive(node.Right, value);
        }
        // If equal, we could either ignore (no duplicates) or go right
        // Here we'll ignore duplicates

        return node;
    }

    /// <summary>
    /// Search for a value - O(log n) average, O(n) worst
    ///
    /// HOW IT WORKS:
    /// Same as insert, but we return true when found, false at null
    /// </summary>
    public bool Contains(T value)
    {
        return Search(_root, value) != null;
    }

    private BSTNode<T>? Search(BSTNode<T>? node, T value)
    {
        if (node == null)
            return null;

        int comparison = value.CompareTo(node.Value);

        if (comparison == 0)
            return node;
        else if (comparison < 0)
            return Search(node.Left, value);
        else
            return Search(node.Right, value);
    }

    /// <summary>
    /// Delete a value - O(log n) average, O(n) worst
    ///
    /// THREE CASES:
    /// 1. Node has NO children: Just remove it
    /// 2. Node has ONE child: Replace node with its child
    /// 3. Node has TWO children: Replace with inorder successor (smallest in right subtree)
    ///
    /// Case 3 Example: Delete 8
    ///
    ///        8                    10
    ///       / \                  / \
    ///      3   10      →        3   14
    ///     / \    \             / \  /
    ///    1   6   14           1   6 13
    ///           /
    ///          13
    ///
    /// Find inorder successor of 8 = 10 (min in right subtree)
    /// Replace 8 with 10, then delete 10 from right subtree
    /// </summary>
    public bool Delete(T value)
    {
        int originalCount = _count;
        _root = DeleteRecursive(_root, value);
        return _count < originalCount;
    }

    private BSTNode<T>? DeleteRecursive(BSTNode<T>? node, T value)
    {
        if (node == null)
            return null;

        int comparison = value.CompareTo(node.Value);

        if (comparison < 0)
        {
            node.Left = DeleteRecursive(node.Left, value);
        }
        else if (comparison > 0)
        {
            node.Right = DeleteRecursive(node.Right, value);
        }
        else
        {
            // Found the node to delete
            _count--;

            // Case 1 & 2: No children or one child
            if (node.Left == null)
                return node.Right;
            if (node.Right == null)
                return node.Left;

            // Case 3: Two children
            // Find inorder successor (min in right subtree)
            node.Value = FindMin(node.Right);
            // Delete the inorder successor
            _count++; // Will be decremented in recursive call
            node.Right = DeleteRecursive(node.Right, node.Value);
        }

        return node;
    }

    /// <summary>
    /// Find minimum value - O(log n) average
    /// Keep going left until we can't anymore
    /// </summary>
    public T FindMin()
    {
        if (_root == null)
            throw new InvalidOperationException("Tree is empty");
        return FindMin(_root);
    }

    private T FindMin(BSTNode<T> node)
    {
        while (node.Left != null)
            node = node.Left;
        return node.Value;
    }

    /// <summary>
    /// Find maximum value - O(log n) average
    /// Keep going right until we can't anymore
    /// </summary>
    public T FindMax()
    {
        if (_root == null)
            throw new InvalidOperationException("Tree is empty");

        var node = _root;
        while (node.Right != null)
            node = node.Right;
        return node.Value;
    }

    /// <summary>
    /// Inorder traversal - gives sorted order!
    /// Left → Root → Right
    /// </summary>
    public IEnumerable<T> InorderTraversal()
    {
        var result = new List<T>();
        InorderHelper(_root, result);
        return result;
    }

    private void InorderHelper(BSTNode<T>? node, List<T> result)
    {
        if (node == null) return;

        InorderHelper(node.Left, result);   // Left
        result.Add(node.Value);              // Root
        InorderHelper(node.Right, result);   // Right
    }

    /// <summary>
    /// Preorder traversal
    /// Root → Left → Right
    /// </summary>
    public IEnumerable<T> PreorderTraversal()
    {
        var result = new List<T>();
        PreorderHelper(_root, result);
        return result;
    }

    private void PreorderHelper(BSTNode<T>? node, List<T> result)
    {
        if (node == null) return;

        result.Add(node.Value);              // Root
        PreorderHelper(node.Left, result);   // Left
        PreorderHelper(node.Right, result);  // Right
    }

    /// <summary>
    /// Get height of tree
    /// </summary>
    public int GetHeight()
    {
        return GetHeightHelper(_root);
    }

    private int GetHeightHelper(BSTNode<T>? node)
    {
        if (node == null) return 0;
        return 1 + Math.Max(GetHeightHelper(node.Left), GetHeightHelper(node.Right));
    }

    /// <summary>
    /// Visualize tree structure
    /// </summary>
    public string ToTreeString()
    {
        if (_root == null) return "Empty";

        var lines = new List<string>();
        PrintTree(_root, "", true, lines);
        return string.Join("\n", lines);
    }

    private void PrintTree(BSTNode<T>? node, string indent, bool isLast, List<string> lines)
    {
        if (node == null) return;

        lines.Add(indent + (isLast ? "└── " : "├── ") + node.Value);

        indent += isLast ? "    " : "│   ";

        var children = new List<BSTNode<T>?>();
        if (node.Left != null || node.Right != null)
        {
            children.Add(node.Left);
            children.Add(node.Right);
        }

        for (int i = 0; i < children.Count; i++)
        {
            if (children[i] != null)
            {
                PrintTree(children[i], indent, i == children.Count - 1 || (i == 0 && children[1] == null), lines);
            }
            else if (i == 0 && children.Count > 1 && children[1] != null)
            {
                lines.Add(indent + "├── (null)");
            }
        }
    }

    // ═══════════════════════════════════════════════════════════════════════════
    //                              DEMONSTRATION
    // ═══════════════════════════════════════════════════════════════════════════

    public static void Demo()
    {
        Console.WriteLine("═══════════════════════════════════════════════════════════════");
        Console.WriteLine("                BINARY SEARCH TREE DEMONSTRATION");
        Console.WriteLine("═══════════════════════════════════════════════════════════════\n");

        var bst = new BinarySearchTree<int>();

        Console.WriteLine("Inserting: 8, 3, 10, 1, 6, 14, 4, 7, 13");
        Console.WriteLine("─────────────────────────────────────────────────────────────\n");

        foreach (int num in new[] { 8, 3, 10, 1, 6, 14, 4, 7, 13 })
        {
            bst.Insert(num);
        }

        Console.WriteLine("Tree structure:");
        Console.WriteLine(bst.ToTreeString());

        Console.WriteLine("\nTraversals:");
        Console.WriteLine("─────────────────────────────────────────────────────────────");
        Console.WriteLine($"  Inorder (sorted!): [{string.Join(", ", bst.InorderTraversal())}]");
        Console.WriteLine($"  Preorder:          [{string.Join(", ", bst.PreorderTraversal())}]");

        Console.WriteLine("\nSearch operations:");
        Console.WriteLine("─────────────────────────────────────────────────────────────");
        Console.WriteLine($"  Contains(6): {bst.Contains(6)}");
        Console.WriteLine($"  Contains(5): {bst.Contains(5)}");
        Console.WriteLine($"  FindMin(): {bst.FindMin()}");
        Console.WriteLine($"  FindMax(): {bst.FindMax()}");
        Console.WriteLine($"  Height: {bst.GetHeight()}");

        Console.WriteLine("\nDelete operations:");
        Console.WriteLine("─────────────────────────────────────────────────────────────");

        Console.WriteLine("\nDeleting 1 (leaf node - Case 1):");
        bst.Delete(1);
        Console.WriteLine(bst.ToTreeString());

        Console.WriteLine("\nDeleting 14 (one child - Case 2):");
        bst.Delete(14);
        Console.WriteLine(bst.ToTreeString());

        Console.WriteLine("\nDeleting 3 (two children - Case 3):");
        Console.WriteLine("  Will be replaced by inorder successor (4)");
        bst.Delete(3);
        Console.WriteLine(bst.ToTreeString());

        Console.WriteLine($"\nInorder after deletions: [{string.Join(", ", bst.InorderTraversal())}]");
        Console.WriteLine($"Count: {bst.Count}\n");

        Console.WriteLine("─────────────────────────────────────────────────────────────");
        Console.WriteLine("UNBALANCED TREE PROBLEM:");
        Console.WriteLine("─────────────────────────────────────────────────────────────\n");

        var unbalanced = new BinarySearchTree<int>();
        Console.WriteLine("Inserting sorted data: 1, 2, 3, 4, 5");
        foreach (int num in new[] { 1, 2, 3, 4, 5 })
        {
            unbalanced.Insert(num);
        }

        Console.WriteLine("\nTree becomes a linked list (worst case!):");
        Console.WriteLine(unbalanced.ToTreeString());
        Console.WriteLine($"Height: {unbalanced.GetHeight()} (should be ~3 for 5 nodes if balanced)");
        Console.WriteLine("\nSolution: Use self-balancing trees (AVL, Red-Black)\n");
    }
}
