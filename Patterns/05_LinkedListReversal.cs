using LeetCodePatterns.DataStructures;

namespace LeetCodePatterns.Patterns;

/// <summary>
/// ╔══════════════════════════════════════════════════════════════════════════════╗
/// ║                    LINKED LIST IN-PLACE REVERSAL PATTERN                      ║
/// ╠══════════════════════════════════════════════════════════════════════════════╣
/// ║  WHAT IS IT?                                                                  ║
/// ║  -----------                                                                  ║
/// ║  Reversing part or all of a linked list by changing the pointers,            ║
/// ║  without using extra space for a new list.                                   ║
/// ║                                                                              ║
/// ║  KEY TECHNIQUE                                                               ║
/// ║  ─────────────                                                               ║
/// ║  Use three pointers: prev, current, next                                     ║
/// ║  1. Save next node (so we don't lose it)                                     ║
/// ║  2. Reverse the current pointer (current.next = prev)                        ║
/// ║  3. Move prev and current one step forward                                   ║
/// ║                                                                              ║
/// ║  VISUALIZATION:                                                              ║
/// ║  Before: prev -> current -> next -> ...                                      ║
/// ║  After:  prev <- current    next -> ...                                      ║
/// ║                     ↓         ↓                                              ║
/// ║                   prev     current                                           ║
/// ║                                                                              ║
/// ║  WHEN TO USE IT?                                                             ║
/// ║  ----------------                                                            ║
/// ║  • Reverse entire linked list                                                ║
/// ║  • Reverse a portion (between positions m and n)                             ║
/// ║  • Reverse in groups of k                                                    ║
/// ║  • Check if palindrome (reverse second half)                                 ║
/// ║  • Reorder list problems                                                     ║
/// ║                                                                              ║
/// ║  TIME COMPLEXITY: O(n)                                                       ║
/// ║  SPACE COMPLEXITY: O(1)                                                      ║
/// ║                                                                              ║
/// ║  COMMON PROBLEMS                                                             ║
/// ║  ───────────────                                                             ║
/// ║  • LeetCode 206: Reverse Linked List                                         ║
/// ║  • LeetCode 92: Reverse Linked List II (reverse between positions)           ║
/// ║  • LeetCode 25: Reverse Nodes in k-Group                                     ║
/// ║  • LeetCode 234: Palindrome Linked List                                      ║
/// ║  • LeetCode 143: Reorder List                                                ║
/// ╚══════════════════════════════════════════════════════════════════════════════╝
/// </summary>
public class LinkedListReversal
{
    public static void Run()
    {
        Console.WriteLine("═══════════════════════════════════════════════════════════════");
        Console.WriteLine("              LINKED LIST IN-PLACE REVERSAL PATTERN");
        Console.WriteLine("═══════════════════════════════════════════════════════════════\n");

        // Example 1: Reverse Entire List
        ReverseEntireListExample();

        // Example 2: Reverse Between Positions
        ReverseBetweenExample();

        // Example 3: Reverse in K-Groups
        ReverseKGroupExample();

        // Example 4: Palindrome Check Using Reversal
        PalindromeCheckExample();
    }

    /// <summary>
    /// EXAMPLE 1: Reverse Entire Linked List (LeetCode 206)
    ///
    /// The fundamental reversal technique. Master this first!
    ///
    /// APPROACH: Three Pointer Technique
    /// ──────────────────────────────────
    /// prev = null, current = head
    ///
    /// Initial:  null    1 -> 2 -> 3 -> 4 -> 5 -> null
    ///           prev  curr
    ///
    /// Step 1:   null <- 1    2 -> 3 -> 4 -> 5 -> null
    ///                 prev curr
    ///
    /// Step 2:   null <- 1 <- 2    3 -> 4 -> 5 -> null
    ///                       prev curr
    ///
    /// ... continue until current is null
    ///
    /// Final:    null <- 1 <- 2 <- 3 <- 4 <- 5
    ///                                      prev  curr(null)
    /// </summary>
    private static void ReverseEntireListExample()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│ EXAMPLE 1: Reverse Entire Linked List (LeetCode 206)        │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        int[] values = { 1, 2, 3, 4, 5 };
        ListNode? head = ListNode.FromArray(values);

        Console.WriteLine($"Original: {head}");
        Console.WriteLine();

        ListNode? reversed = ReverseList(head);
        Console.WriteLine($"\nReversed: {reversed}\n");
    }

    private static ListNode? ReverseList(ListNode? head)
    {
        Console.WriteLine("Step-by-step walkthrough:");
        Console.WriteLine("─────────────────────────────────────────────────────────────");
        Console.WriteLine("Using three pointers: prev, current, next\n");

        ListNode? prev = null;
        ListNode? current = head;

        int step = 0;
        while (current != null)
        {
            Console.WriteLine($"Step {step}:");
            Console.WriteLine($"  prev = {(prev?.Val.ToString() ?? "null")}, current = {current.Val}");

            // STEP 1: Save next node
            ListNode? next = current.Next;
            Console.WriteLine($"  1. Save next = {(next?.Val.ToString() ?? "null")}");

            // STEP 2: Reverse the pointer
            current.Next = prev;
            Console.WriteLine($"  2. Reverse: current.Next = prev (now {current.Val} -> {(prev?.Val.ToString() ?? "null")})");

            // STEP 3: Move prev and current forward
            prev = current;
            current = next;
            Console.WriteLine($"  3. Move forward: prev = {prev.Val}, current = {(current?.Val.ToString() ?? "null")}");
            Console.WriteLine();

            step++;
        }

        Console.WriteLine($"Done! New head is: {prev?.Val}");
        return prev;
    }

    /// <summary>
    /// EXAMPLE 2: Reverse Linked List II (LeetCode 92)
    ///
    /// Reverse nodes between positions left and right (1-indexed).
    ///
    /// APPROACH: Find position, reverse portion, reconnect
    /// ────────────────────────────────────────────────────
    /// 1. Find the node before 'left' position
    /// 2. Reverse nodes from 'left' to 'right'
    /// 3. Reconnect the reversed portion
    ///
    /// Example: 1 -> 2 -> 3 -> 4 -> 5, left=2, right=4
    /// Result:  1 -> 4 -> 3 -> 2 -> 5
    ///              [reversed part]
    /// </summary>
    private static void ReverseBetweenExample()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│ EXAMPLE 2: Reverse Between Positions (LeetCode 92)          │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        int[] values = { 1, 2, 3, 4, 5 };
        ListNode? head = ListNode.FromArray(values);

        int left = 2, right = 4;

        Console.WriteLine($"Original: {head}");
        Console.WriteLine($"Reverse between positions {left} and {right}\n");

        ListNode? result = ReverseBetween(head, left, right);
        Console.WriteLine($"\nResult: {result}\n");
    }

    private static ListNode? ReverseBetween(ListNode? head, int left, int right)
    {
        if (head == null || left == right) return head;

        Console.WriteLine("Step-by-step walkthrough:");
        Console.WriteLine("─────────────────────────────────────────────────────────────\n");

        // Use dummy node to handle edge case when left = 1
        ListNode dummy = new(0);
        dummy.Next = head;
        ListNode? prev = dummy;

        // Step 1: Move prev to node before 'left' position
        Console.WriteLine("STEP 1: Find node before position 'left'");
        for (int i = 1; i < left; i++)
        {
            prev = prev!.Next;
            Console.WriteLine($"  Moving prev to node {prev?.Val}");
        }
        Console.WriteLine($"  prev is now at: {prev?.Val} (node before position {left})\n");

        // Step 2: Reverse from left to right
        Console.WriteLine("STEP 2: Reverse nodes from position 'left' to 'right'");
        ListNode? current = prev!.Next; // First node to reverse
        ListNode? tail = current;       // This will be the tail of reversed portion

        ListNode? reversePrev = null;
        for (int i = left; i <= right; i++)
        {
            Console.WriteLine($"  Reversing node {current?.Val}");
            ListNode? next = current!.Next;
            current.Next = reversePrev;
            reversePrev = current;
            current = next;
        }
        Console.WriteLine($"  Reversed portion head: {reversePrev?.Val}, tail: {tail?.Val}\n");

        // Step 3: Reconnect
        Console.WriteLine("STEP 3: Reconnect the reversed portion");
        prev.Next = reversePrev;    // Connect before to reversed head
        tail!.Next = current;        // Connect reversed tail to after
        Console.WriteLine($"  Connected {prev.Val} -> {reversePrev?.Val}");
        Console.WriteLine($"  Connected {tail.Val} -> {(current?.Val.ToString() ?? "null")}");

        return dummy.Next;
    }

    /// <summary>
    /// EXAMPLE 3: Reverse Nodes in k-Group (LeetCode 25) - HARD
    ///
    /// Reverse the list in groups of k. If remaining nodes < k, keep them as is.
    ///
    /// APPROACH: Reverse k nodes at a time
    /// ────────────────────────────────────
    /// 1. Check if there are k nodes remaining
    /// 2. If yes, reverse those k nodes
    /// 3. Recursively handle the rest
    ///
    /// Example: 1 -> 2 -> 3 -> 4 -> 5, k=2
    /// Result:  2 -> 1 -> 4 -> 3 -> 5
    ///          [rev]   [rev]  [<k, keep]
    /// </summary>
    private static void ReverseKGroupExample()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│ EXAMPLE 3: Reverse Nodes in k-Group (LeetCode 25) - HARD    │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        int[] values = { 1, 2, 3, 4, 5 };
        ListNode? head = ListNode.FromArray(values);

        int k = 2;

        Console.WriteLine($"Original: {head}");
        Console.WriteLine($"Reverse in groups of k = {k}\n");

        ListNode? result = ReverseKGroup(head, k);
        Console.WriteLine($"\nResult: {result}\n");
    }

    private static ListNode? ReverseKGroup(ListNode? head, int k)
    {
        Console.WriteLine("Step-by-step walkthrough:");
        Console.WriteLine("─────────────────────────────────────────────────────────────\n");

        return ReverseKGroupHelper(head, k, 1);
    }

    private static ListNode? ReverseKGroupHelper(ListNode? head, int k, int groupNum)
    {
        if (head == null) return null;

        // Check if there are k nodes
        Console.WriteLine($"GROUP {groupNum}: Checking if {k} nodes available...");
        ListNode? check = head;
        for (int i = 0; i < k; i++)
        {
            if (check == null)
            {
                Console.WriteLine($"  Only {i} nodes remaining (< {k}), keeping as is\n");
                return head;
            }
            check = check.Next;
        }
        Console.WriteLine($"  Yes! Reversing {k} nodes starting from {head.Val}\n");

        // Reverse k nodes
        ListNode? prev = null;
        ListNode? current = head;
        ListNode? tail = head; // head becomes tail after reversal

        for (int i = 0; i < k; i++)
        {
            ListNode? next = current!.Next;
            current.Next = prev;
            prev = current;
            current = next;
        }

        Console.WriteLine($"  After reversal: head={prev?.Val}, tail={tail.Val}");

        // Recursively reverse the rest
        tail.Next = ReverseKGroupHelper(current, k, groupNum + 1);

        return prev;
    }

    /// <summary>
    /// EXAMPLE 4: Palindrome Linked List (LeetCode 234)
    ///
    /// Check if a linked list is a palindrome using O(1) space.
    ///
    /// APPROACH: Reverse second half and compare
    /// ──────────────────────────────────────────
    /// 1. Find middle using fast/slow pointers
    /// 2. Reverse second half
    /// 3. Compare first half with reversed second half
    /// 4. (Optional) Restore the list
    ///
    /// Example: 1 -> 2 -> 2 -> 1
    /// Middle found, reverse second half: 1 -> 2 | 1 -> 2
    /// Compare: 1==1, 2==2 ✓ Palindrome!
    /// </summary>
    private static void PalindromeCheckExample()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│ EXAMPLE 4: Palindrome Linked List (LeetCode 234)            │");
        Console.WriteLine("│ Combines Fast/Slow pointer + Reversal!                      │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        int[][] testCases = { new[] { 1, 2, 2, 1 }, new[] { 1, 2, 3, 2, 1 }, new[] { 1, 2 } };

        foreach (var values in testCases)
        {
            ListNode? head = ListNode.FromArray(values);
            Console.WriteLine($"List: {head}");
            bool isPalindrome = IsPalindrome(head);
            Console.WriteLine($"Is Palindrome: {isPalindrome}\n");
        }
    }

    private static bool IsPalindrome(ListNode? head)
    {
        if (head == null || head.Next == null) return true;

        // Step 1: Find middle using fast/slow pointers
        ListNode? slow = head;
        ListNode? fast = head;

        while (fast?.Next != null)
        {
            slow = slow!.Next;
            fast = fast.Next.Next;
        }

        // Step 2: Reverse second half (starting from slow)
        ListNode? secondHalfStart = ReverseListSimple(slow);

        // Step 3: Compare both halves
        ListNode? p1 = head;
        ListNode? p2 = secondHalfStart;

        while (p2 != null) // Second half might be shorter
        {
            if (p1!.Val != p2.Val)
            {
                return false;
            }
            p1 = p1.Next;
            p2 = p2.Next;
        }

        return true;
    }

    // Simple reversal helper without console output
    private static ListNode? ReverseListSimple(ListNode? head)
    {
        ListNode? prev = null;
        while (head != null)
        {
            ListNode? next = head.Next;
            head.Next = prev;
            prev = head;
            head = next;
        }
        return prev;
    }
}
