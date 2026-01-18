namespace LeetCodePatterns.DataStructures;

/// <summary>
/// Standard binary tree node used in many LeetCode problems.
/// This is the exact structure LeetCode uses for tree problems.
/// </summary>
public class TreeNode
{
    public int Val { get; set; }
    public TreeNode? Left { get; set; }
    public TreeNode? Right { get; set; }

    public TreeNode(int val = 0, TreeNode? left = null, TreeNode? right = null)
    {
        Val = val;
        Left = left;
        Right = right;
    }

    /// <summary>
    /// Creates a binary tree from level-order array representation.
    /// null values in the array represent missing nodes.
    /// Example: [3, 9, 20, null, null, 15, 7] creates:
    ///       3
    ///      / \
    ///     9   20
    ///        /  \
    ///       15   7
    /// </summary>
    public static TreeNode? FromArray(int?[] arr)
    {
        if (arr.Length == 0 || arr[0] == null) return null;

        TreeNode root = new(arr[0].Value);
        Queue<TreeNode> queue = new();
        queue.Enqueue(root);

        int i = 1;
        while (queue.Count > 0 && i < arr.Length)
        {
            TreeNode current = queue.Dequeue();

            // Left child
            if (i < arr.Length && arr[i] != null)
            {
                current.Left = new TreeNode(arr[i]!.Value);
                queue.Enqueue(current.Left);
            }
            i++;

            // Right child
            if (i < arr.Length && arr[i] != null)
            {
                current.Right = new TreeNode(arr[i]!.Value);
                queue.Enqueue(current.Right);
            }
            i++;
        }

        return root;
    }

    /// <summary>
    /// Returns a string representation of the tree (level-order).
    /// </summary>
    public override string ToString()
    {
        var result = new List<string>();
        var queue = new Queue<TreeNode?>();
        queue.Enqueue(this);

        while (queue.Count > 0)
        {
            var node = queue.Dequeue();
            if (node == null)
            {
                result.Add("null");
            }
            else
            {
                result.Add(node.Val.ToString());
                queue.Enqueue(node.Left);
                queue.Enqueue(node.Right);
            }
        }

        // Remove trailing nulls
        while (result.Count > 0 && result[^1] == "null")
            result.RemoveAt(result.Count - 1);

        return $"[{string.Join(", ", result)}]";
    }
}
