namespace LeetCodePatterns.DataStructures;

/// <summary>
/// Standard singly linked list node used in many LeetCode problems.
/// This is the exact structure LeetCode uses for linked list problems.
/// </summary>
public class ListNode
{
    public int Val { get; set; }
    public ListNode? Next { get; set; }

    public ListNode(int val = 0, ListNode? next = null)
    {
        Val = val;
        Next = next;
    }

    /// <summary>
    /// Helper to create a linked list from an array for testing.
    /// </summary>
    public static ListNode? FromArray(int[] arr)
    {
        if (arr.Length == 0) return null;

        ListNode head = new(arr[0]);
        ListNode current = head;

        for (int i = 1; i < arr.Length; i++)
        {
            current.Next = new ListNode(arr[i]);
            current = current.Next;
        }

        return head;
    }

    /// <summary>
    /// Helper to convert linked list to array for display.
    /// </summary>
    public static int[] ToArray(ListNode? head)
    {
        var result = new List<int>();
        while (head != null)
        {
            result.Add(head.Val);
            head = head.Next;
        }
        return result.ToArray();
    }

    public override string ToString()
    {
        return $"[{string.Join(" -> ", ToArray(this))}]";
    }
}
