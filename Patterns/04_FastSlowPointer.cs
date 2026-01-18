using LeetCodePatterns.DataStructures;

namespace LeetCodePatterns.Patterns;

/// <summary>
/// ╔══════════════════════════════════════════════════════════════════════════════╗
/// ║                      FAST AND SLOW POINTER PATTERN                            ║
/// ║                    (Floyd's Tortoise and Hare Algorithm)                      ║
/// ╠══════════════════════════════════════════════════════════════════════════════╣
/// ║  WHAT IS IT?                                                                  ║
/// ║  -----------                                                                  ║
/// ║  Two pointers that move at different speeds through a data structure.        ║
/// ║  The fast pointer moves 2 steps while slow moves 1 step.                     ║
/// ║                                                                              ║
/// ║  WHY DOES IT WORK?                                                           ║
/// ║  ─────────────────                                                           ║
/// ║  If there's a cycle, fast pointer will eventually "lap" the slow pointer.    ║
/// ║  Think of two runners on a circular track - the faster one will catch up.    ║
/// ║                                                                              ║
/// ║  WHEN TO USE IT?                                                             ║
/// ║  ----------------                                                            ║
/// ║  • Detect cycles in linked list or arrays                                    ║
/// ║  • Find the middle of a linked list                                          ║
/// ║  • Find the start of a cycle                                                 ║
/// ║  • Determine if a number is a "happy number"                                 ║
/// ║  • Find duplicates in arrays with specific constraints                       ║
/// ║                                                                              ║
/// ║  TIME COMPLEXITY: O(n)                                                       ║
/// ║  SPACE COMPLEXITY: O(1) - This is the key advantage!                         ║
/// ║                                                                              ║
/// ║  COMMON PROBLEMS                                                             ║
/// ║  ───────────────                                                             ║
/// ║  • LeetCode 141: Linked List Cycle                                           ║
/// ║  • LeetCode 142: Linked List Cycle II (Find cycle start)                     ║
/// ║  • LeetCode 876: Middle of the Linked List                                   ║
/// ║  • LeetCode 202: Happy Number                                                ║
/// ║  • LeetCode 287: Find the Duplicate Number                                   ║
/// ╚══════════════════════════════════════════════════════════════════════════════╝
/// </summary>
public class FastSlowPointer
{
    public static void Run()
    {
        Console.WriteLine("═══════════════════════════════════════════════════════════════");
        Console.WriteLine("                 FAST AND SLOW POINTER PATTERN");
        Console.WriteLine("              (Floyd's Tortoise and Hare Algorithm)");
        Console.WriteLine("═══════════════════════════════════════════════════════════════\n");

        // Example 1: Detect Cycle in Linked List
        DetectCycleExample();

        // Example 2: Find Middle of Linked List
        FindMiddleExample();

        // Example 3: Find Start of Cycle
        FindCycleStartExample();

        // Example 4: Happy Number
        HappyNumberExample();

        // Example 5: Find Duplicate Number (Using cycle detection!)
        FindDuplicateExample();
    }

    /// <summary>
    /// EXAMPLE 1: Linked List Cycle Detection (LeetCode 141)
    ///
    /// Detect if a linked list has a cycle.
    ///
    /// APPROACH: Floyd's Cycle Detection
    /// ───────────────────────────────────
    /// • Slow pointer moves 1 step at a time
    /// • Fast pointer moves 2 steps at a time
    /// • If there's a cycle, they WILL meet
    /// • If no cycle, fast pointer reaches null
    ///
    /// WHY THEY MEET:
    /// Imagine two runners on a circular track. The faster one will always
    /// catch up to the slower one because the distance between them decreases
    /// by 1 with each step (fast gains 2, slow gains 1, net difference = 1).
    /// </summary>
    private static void DetectCycleExample()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│ EXAMPLE 1: Linked List Cycle Detection (LeetCode 141)       │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        // Create a linked list with a cycle: 3 -> 2 -> 0 -> -4 -> (back to 2)
        var head = new ListNode(3);
        var node2 = new ListNode(2);
        var node3 = new ListNode(0);
        var node4 = new ListNode(-4);

        head.Next = node2;
        node2.Next = node3;
        node3.Next = node4;
        node4.Next = node2; // Creates cycle!

        Console.WriteLine("Linked list: 3 -> 2 -> 0 -> -4 -> (back to node with value 2)");
        Console.WriteLine("                  ^              |");
        Console.WriteLine("                  |______________|");
        Console.WriteLine();

        bool hasCycle = HasCycle(head);
        Console.WriteLine($"\nHas cycle: {hasCycle}\n");
    }

    private static bool HasCycle(ListNode? head)
    {
        if (head == null) return false;

        ListNode? slow = head;
        ListNode? fast = head;

        Console.WriteLine("Step-by-step walkthrough:");
        Console.WriteLine("─────────────────────────────────────────────────────────────");
        Console.WriteLine("Slow moves 1 step, Fast moves 2 steps\n");

        int step = 0;
        while (fast != null && fast.Next != null)
        {
            slow = slow!.Next;          // Move 1 step
            fast = fast.Next.Next;      // Move 2 steps
            step++;

            Console.WriteLine($"Step {step}:");
            Console.WriteLine($"  Slow at node with value: {slow?.Val}");
            Console.WriteLine($"  Fast at node with value: {fast?.Val}");

            if (slow == fast)
            {
                Console.WriteLine($"  → MEET! Cycle detected!");
                return true;
            }
        }

        Console.WriteLine("Fast reached end - no cycle");
        return false;
    }

    /// <summary>
    /// EXAMPLE 2: Find Middle of Linked List (LeetCode 876)
    ///
    /// Return the middle node. If two middle nodes, return the second one.
    ///
    /// APPROACH:
    /// ─────────
    /// • When fast reaches end, slow will be at middle
    /// • Fast travels 2x the distance of slow
    /// • So when fast finishes (n nodes), slow is at n/2
    ///
    ///    1 -> 2 -> 3 -> 4 -> 5
    ///    S    F
    ///         S         F
    ///              S              F (null)
    ///    Middle is at slow = 3
    /// </summary>
    private static void FindMiddleExample()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│ EXAMPLE 2: Find Middle of Linked List (LeetCode 876)        │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        int[] values = { 1, 2, 3, 4, 5 };
        ListNode? head = ListNode.FromArray(values);

        Console.WriteLine($"Linked list: {head}");
        Console.WriteLine();

        ListNode? middle = MiddleNode(head);
        Console.WriteLine($"\nMiddle node value: {middle?.Val}");
        Console.WriteLine($"From middle to end: {middle}\n");
    }

    private static ListNode? MiddleNode(ListNode? head)
    {
        if (head == null) return null;

        ListNode? slow = head;
        ListNode? fast = head;

        Console.WriteLine("Step-by-step walkthrough:");
        Console.WriteLine("─────────────────────────────────────────────────────────────");
        Console.WriteLine("Slow moves 1 step, Fast moves 2 steps");
        Console.WriteLine("When fast reaches end, slow is at middle\n");

        int step = 0;
        while (fast != null && fast.Next != null)
        {
            Console.WriteLine($"Step {step}: slow={slow?.Val}, fast={fast?.Val}");
            slow = slow!.Next;
            fast = fast.Next.Next;
            step++;
        }

        Console.WriteLine($"Step {step}: slow={slow?.Val}, fast={(fast?.Val.ToString() ?? "null")}");
        Console.WriteLine($"Fast reached end/null, slow is at middle");

        return slow;
    }

    /// <summary>
    /// EXAMPLE 3: Find Start of Cycle (LeetCode 142)
    ///
    /// Given a linked list with a cycle, find the node where cycle begins.
    ///
    /// APPROACH: Two-Phase Floyd's Algorithm
    /// ──────────────────────────────────────
    /// Phase 1: Find meeting point (same as cycle detection)
    /// Phase 2: Move one pointer to head, keep other at meeting point
    ///          Move both at same speed - they meet at cycle start!
    ///
    /// MATHEMATICAL PROOF (simplified):
    /// Let's say:
    /// - Distance from head to cycle start = a
    /// - Distance from cycle start to meeting point = b
    /// - Cycle length = c
    ///
    /// When they meet:
    /// - Slow traveled: a + b
    /// - Fast traveled: a + b + n*c (went around n times)
    /// - Since fast is 2x slow: 2(a + b) = a + b + n*c
    /// - Therefore: a + b = n*c, which means a = n*c - b
    ///
    /// This means: distance from head to start = distance from meeting point to start!
    /// </summary>
    private static void FindCycleStartExample()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│ EXAMPLE 3: Find Cycle Start (LeetCode 142)                  │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        // Create: 3 -> 2 -> 0 -> -4 -> (back to 2)
        var head = new ListNode(3);
        var node2 = new ListNode(2);
        var node3 = new ListNode(0);
        var node4 = new ListNode(-4);

        head.Next = node2;
        node2.Next = node3;
        node3.Next = node4;
        node4.Next = node2; // Cycle starts at node2

        Console.WriteLine("Linked list: 3 -> 2 -> 0 -> -4 -> (back to node with value 2)");
        Console.WriteLine("Cycle start should be at node with value 2\n");

        ListNode? cycleStart = DetectCycle(head);
        Console.WriteLine($"\nCycle starts at node with value: {cycleStart?.Val}\n");
    }

    private static ListNode? DetectCycle(ListNode? head)
    {
        if (head == null) return null;

        Console.WriteLine("PHASE 1: Find meeting point");
        Console.WriteLine("─────────────────────────────────────────────────────────────");

        ListNode? slow = head;
        ListNode? fast = head;

        // Phase 1: Find meeting point
        while (fast != null && fast.Next != null)
        {
            slow = slow!.Next;
            fast = fast.Next.Next;

            if (slow == fast)
            {
                Console.WriteLine($"Meeting point found at node with value: {slow?.Val}");
                break;
            }
        }

        // No cycle
        if (fast == null || fast.Next == null)
        {
            return null;
        }

        // Phase 2: Find cycle start
        Console.WriteLine("\nPHASE 2: Find cycle start");
        Console.WriteLine("─────────────────────────────────────────────────────────────");
        Console.WriteLine("Move one pointer to head, both move at same speed");
        Console.WriteLine("They will meet at cycle start!\n");

        ListNode? pointer1 = head;
        ListNode? pointer2 = slow;

        int step = 0;
        while (pointer1 != pointer2)
        {
            Console.WriteLine($"Step {step}: pointer1={pointer1?.Val}, pointer2={pointer2?.Val}");
            pointer1 = pointer1!.Next;
            pointer2 = pointer2!.Next;
            step++;
        }

        Console.WriteLine($"Step {step}: pointer1={pointer1?.Val}, pointer2={pointer2?.Val}");
        Console.WriteLine($"They met at cycle start!");

        return pointer1;
    }

    /// <summary>
    /// EXAMPLE 4: Happy Number (LeetCode 202)
    ///
    /// A number is "happy" if replacing it with sum of squares of its digits
    /// eventually leads to 1. If it loops endlessly, it's not happy.
    ///
    /// APPROACH: Cycle Detection (without linked list!)
    /// ────────────────────────────────────────────────
    /// The sequence of numbers forms an implicit linked list.
    /// Use fast/slow pointers to detect if we reach 1 or enter a cycle.
    ///
    /// Example: 19 is happy
    /// 19 -> 1² + 9² = 82 -> 8² + 2² = 68 -> 6² + 8² = 100 -> 1² + 0² + 0² = 1 ✓
    ///
    /// Example: 2 is not happy (enters cycle)
    /// 2 -> 4 -> 16 -> 37 -> 58 -> 89 -> 145 -> 42 -> 20 -> 4 (cycle!)
    /// </summary>
    private static void HappyNumberExample()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│ EXAMPLE 4: Happy Number (LeetCode 202)                      │");
        Console.WriteLine("│ Using cycle detection without a linked list!               │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        int[] testNumbers = { 19, 2 };

        foreach (int n in testNumbers)
        {
            Console.WriteLine($"Testing n = {n}:");
            bool isHappy = IsHappy(n);
            Console.WriteLine($"Is {n} a happy number? {isHappy}\n");
        }
    }

    private static bool IsHappy(int n)
    {
        int slow = n;
        int fast = GetNext(n);

        Console.WriteLine("  Following the sequence with fast/slow pointers:");

        int steps = 0;
        while (fast != 1 && slow != fast)
        {
            Console.WriteLine($"    slow={slow}, fast={fast}");
            slow = GetNext(slow);         // Move 1 step
            fast = GetNext(GetNext(fast)); // Move 2 steps
            steps++;

            if (steps > 10)
            {
                Console.WriteLine("    ... (continuing)");
                // Continue silently
                while (fast != 1 && slow != fast)
                {
                    slow = GetNext(slow);
                    fast = GetNext(GetNext(fast));
                }
                break;
            }
        }

        if (fast == 1)
        {
            Console.WriteLine($"    Reached 1! This is a happy number.");
        }
        else
        {
            Console.WriteLine($"    Detected cycle (slow={slow}, fast={fast}). Not a happy number.");
        }

        return fast == 1;
    }

    private static int GetNext(int n)
    {
        int sum = 0;
        while (n > 0)
        {
            int digit = n % 10;
            sum += digit * digit;
            n /= 10;
        }
        return sum;
    }

    /// <summary>
    /// EXAMPLE 5: Find the Duplicate Number (LeetCode 287)
    ///
    /// Array of n+1 integers from 1 to n, exactly one duplicate. Find it in O(1) space.
    ///
    /// APPROACH: Treat array as implicit linked list!
    /// ─────────────────────────────────────────────
    /// Index i points to nums[i]. Since there's a duplicate, two indices
    /// point to the same value = cycle exists!
    ///
    /// Example: [1, 3, 4, 2, 2]
    /// Index:    0  1  2  3  4
    ///
    /// Following pointers:
    /// 0 -> nums[0]=1 -> nums[1]=3 -> nums[3]=2 -> nums[2]=4 -> nums[4]=2 (cycle!)
    ///
    /// This is a BRILLIANT application of Floyd's algorithm!
    /// </summary>
    private static void FindDuplicateExample()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│ EXAMPLE 5: Find Duplicate Number (LeetCode 287)             │");
        Console.WriteLine("│ BRILLIANT: Treat array as implicit linked list!             │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        int[] nums = { 1, 3, 4, 2, 2 };
        Console.WriteLine($"Array: [{string.Join(", ", nums)}]");
        Console.WriteLine("Values are 1 to n, with exactly one duplicate\n");

        Console.WriteLine("KEY INSIGHT: Treat each value as a pointer to the next index!");
        Console.WriteLine("nums[i] tells us where to go next. A duplicate means two");
        Console.WriteLine("indices point to the same place = a cycle!\n");

        int duplicate = FindDuplicate(nums);
        Console.WriteLine($"\nThe duplicate number is: {duplicate}\n");
    }

    private static int FindDuplicate(int[] nums)
    {
        Console.WriteLine("Following the implicit linked list:");
        Console.WriteLine("─────────────────────────────────────────────────────────────\n");

        // Phase 1: Find meeting point
        Console.WriteLine("PHASE 1: Find meeting point");
        int slow = nums[0];
        int fast = nums[0];

        int step = 0;
        do
        {
            slow = nums[slow];           // Move 1 step
            fast = nums[nums[fast]];     // Move 2 steps
            step++;
            Console.WriteLine($"  Step {step}: slow={slow}, fast={fast}");
        } while (slow != fast);

        Console.WriteLine($"  Meeting point: {slow}\n");

        // Phase 2: Find cycle start (the duplicate!)
        Console.WriteLine("PHASE 2: Find cycle start (the duplicate!)");
        slow = nums[0];
        step = 0;

        while (slow != fast)
        {
            Console.WriteLine($"  Step {step}: slow={slow}, fast={fast}");
            slow = nums[slow];
            fast = nums[fast];
            step++;
        }

        Console.WriteLine($"  Step {step}: slow={slow}, fast={fast}");
        Console.WriteLine($"  Found! The duplicate is: {slow}");

        return slow;
    }
}
