namespace LeetCodePatterns.Patterns;

/// <summary>
/// ╔══════════════════════════════════════════════════════════════════════════════╗
/// ║                         MONOTONIC STACK PATTERN                               ║
/// ╠══════════════════════════════════════════════════════════════════════════════╣
/// ║  WHAT IS IT?                                                                  ║
/// ║  -----------                                                                  ║
/// ║  A stack that maintains elements in a strictly increasing or decreasing       ║
/// ║  order. When we push a new element, we pop all elements that violate         ║
/// ║  the monotonic property.                                                     ║
/// ║                                                                              ║
/// ║  TYPES:                                                                      ║
/// ║  ──────                                                                      ║
/// ║  • Monotonic Increasing: Elements increase from bottom to top                ║
/// ║    - Useful for finding "next smaller" or "previous smaller"                 ║
/// ║  • Monotonic Decreasing: Elements decrease from bottom to top                ║
/// ║    - Useful for finding "next greater" or "previous greater"                 ║
/// ║                                                                              ║
/// ║  KEY INSIGHT                                                                 ║
/// ║  ───────────                                                                 ║
/// ║  When we pop an element from the stack, the new element is the "answer"      ║
/// ║  for that popped element. This is why it's powerful for "next greater/       ║
/// ║  smaller" problems.                                                          ║
/// ║                                                                              ║
/// ║  WHEN TO USE IT?                                                             ║
/// ║  ----------------                                                            ║
/// ║  • "Find the next greater element"                                           ║
/// ║  • "Find the previous smaller element"                                       ║
/// ║  • Stock span problems                                                       ║
/// ║  • Histogram area problems                                                   ║
/// ║  • Temperature problems (days until warmer)                                  ║
/// ║                                                                              ║
/// ║  TIME COMPLEXITY: O(n) - each element pushed and popped at most once        ║
/// ║  SPACE COMPLEXITY: O(n)                                                      ║
/// ║                                                                              ║
/// ║  COMMON PROBLEMS                                                             ║
/// ║  ───────────────                                                             ║
/// ║  • LeetCode 496: Next Greater Element I                                      ║
/// ║  • LeetCode 739: Daily Temperatures                                          ║
/// ║  • LeetCode 84: Largest Rectangle in Histogram                               ║
/// ║  • LeetCode 503: Next Greater Element II (circular)                          ║
/// ║  • LeetCode 901: Online Stock Span                                           ║
/// ╚══════════════════════════════════════════════════════════════════════════════╝
/// </summary>
public class MonotonicStack
{
    public static void Run()
    {
        Console.WriteLine("═══════════════════════════════════════════════════════════════");
        Console.WriteLine("                   MONOTONIC STACK PATTERN");
        Console.WriteLine("═══════════════════════════════════════════════════════════════\n");

        // Example 1: Next Greater Element
        NextGreaterElementExample();

        // Example 2: Daily Temperatures
        DailyTemperaturesExample();

        // Example 3: Largest Rectangle in Histogram
        LargestRectangleExample();
    }

    /// <summary>
    /// EXAMPLE 1: Next Greater Element (LeetCode 496)
    ///
    /// For each element, find the next element that is greater than it.
    ///
    /// APPROACH: Monotonic Decreasing Stack
    /// ─────────────────────────────────────
    /// • Stack stores indices of elements we haven't found answer for
    /// • When we see a larger element, it's the answer for all smaller ones on stack
    ///
    /// Example: [2, 1, 2, 4, 3]
    ///
    /// i=0: Push 0 (value 2). Stack: [0]
    /// i=1: 1 < 2, push 1. Stack: [0, 1]
    /// i=2: 2 > 1, pop 1 (answer for index 1 is 2)
    ///      2 = 2, push 2. Stack: [0, 2]
    /// i=3: 4 > 2, pop 2 (answer for index 2 is 4)
    ///      4 > 2, pop 0 (answer for index 0 is 4)
    ///      push 3. Stack: [3]
    /// i=4: 3 < 4, push 4. Stack: [3, 4]
    ///
    /// Remaining in stack have no next greater: answer is -1
    /// Result: [4, 2, 4, -1, -1]
    /// </summary>
    private static void NextGreaterElementExample()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│ EXAMPLE 1: Next Greater Element                             │");
        Console.WriteLine("│ Pattern: Monotonic Decreasing Stack                         │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        int[] nums = { 2, 1, 2, 4, 3 };
        Console.WriteLine($"Array: [{string.Join(", ", nums)}]");
        Console.WriteLine("Find the next greater element for each position\n");

        int[] result = NextGreaterElement(nums);
        Console.WriteLine($"\nResult: [{string.Join(", ", result)}]");
        Console.WriteLine("Meaning:");
        for (int i = 0; i < nums.Length; i++)
        {
            Console.WriteLine($"  nums[{i}]={nums[i]} -> next greater: {result[i]}");
        }
        Console.WriteLine();
    }

    private static int[] NextGreaterElement(int[] nums)
    {
        int n = nums.Length;
        int[] result = new int[n];
        Array.Fill(result, -1); // Default: no next greater element

        // Stack stores INDICES (not values) - important for recording answers
        Stack<int> stack = new();

        Console.WriteLine("Step-by-step walkthrough:");
        Console.WriteLine("─────────────────────────────────────────────────────────────");
        Console.WriteLine("Stack stores indices. We maintain decreasing order of VALUES.\n");

        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"\ni = {i}, nums[{i}] = {nums[i]}");
            Console.WriteLine($"  Stack before: [{string.Join(", ", stack.Select(idx => $"{idx}({nums[idx]})"))}]");

            // Pop all smaller elements - current element is their "next greater"
            while (stack.Count > 0 && nums[stack.Peek()] < nums[i])
            {
                int poppedIndex = stack.Pop();
                result[poppedIndex] = nums[i];
                Console.WriteLine($"  Pop {poppedIndex}({nums[poppedIndex]}): next greater is {nums[i]}");
            }

            // Push current index
            stack.Push(i);
            Console.WriteLine($"  Push {i}({nums[i]})");
            Console.WriteLine($"  Stack after: [{string.Join(", ", stack.Select(idx => $"{idx}({nums[idx]})"))}]");
        }

        Console.WriteLine($"\nRemaining in stack have no next greater element (answer = -1):");
        while (stack.Count > 0)
        {
            int idx = stack.Pop();
            Console.WriteLine($"  Index {idx} ({nums[idx]}): -1");
        }

        return result;
    }

    /// <summary>
    /// EXAMPLE 2: Daily Temperatures (LeetCode 739)
    ///
    /// Given temperatures, for each day, find how many days until a warmer temperature.
    ///
    /// APPROACH: Monotonic Decreasing Stack
    /// ─────────────────────────────────────
    /// Similar to next greater, but we return the DISTANCE, not the value.
    ///
    /// Example: [73, 74, 75, 71, 69, 72, 76, 73]
    /// Result:  [1,  1,  4,  2,  1,  1,  0,  0]
    ///          73→74 74→75 75→76 71→72 69→72 72→76 (none) (none)
    /// </summary>
    private static void DailyTemperaturesExample()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│ EXAMPLE 2: Daily Temperatures (LeetCode 739)                │");
        Console.WriteLine("│ How many days until a warmer temperature?                   │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        int[] temperatures = { 73, 74, 75, 71, 69, 72, 76, 73 };
        Console.WriteLine($"Temperatures: [{string.Join(", ", temperatures)}]");
        Console.WriteLine("For each day, find days until warmer temperature\n");

        int[] result = DailyTemperatures(temperatures);
        Console.WriteLine($"\nResult: [{string.Join(", ", result)}]");
        Console.WriteLine("\nExplanation:");
        for (int i = 0; i < temperatures.Length; i++)
        {
            if (result[i] > 0)
                Console.WriteLine($"  Day {i} ({temperatures[i]}°): {result[i]} day(s) until {temperatures[i + result[i]]}°");
            else
                Console.WriteLine($"  Day {i} ({temperatures[i]}°): No warmer day ahead");
        }
        Console.WriteLine();
    }

    private static int[] DailyTemperatures(int[] temperatures)
    {
        int n = temperatures.Length;
        int[] result = new int[n];
        Stack<int> stack = new(); // Stores indices

        Console.WriteLine("Step-by-step (abbreviated):");
        Console.WriteLine("─────────────────────────────────────────────────────────────\n");

        for (int i = 0; i < n; i++)
        {
            while (stack.Count > 0 && temperatures[stack.Peek()] < temperatures[i])
            {
                int prevDay = stack.Pop();
                result[prevDay] = i - prevDay; // DISTANCE, not the temperature!

                Console.WriteLine($"Day {i} ({temperatures[i]}°) is warmer than day {prevDay} ({temperatures[prevDay]}°)");
                Console.WriteLine($"  Distance: {i} - {prevDay} = {result[prevDay]} days");
            }
            stack.Push(i);
        }

        return result;
    }

    /// <summary>
    /// EXAMPLE 3: Largest Rectangle in Histogram (LeetCode 84) - HARD
    ///
    /// Given heights of bars in a histogram, find the largest rectangle.
    ///
    /// APPROACH: Monotonic Increasing Stack
    /// ─────────────────────────────────────
    /// For each bar, we need to know:
    /// - How far left can it extend? (until a shorter bar)
    /// - How far right can it extend? (until a shorter bar)
    ///
    /// When we pop a bar (because current is shorter), we can calculate its area:
    /// - Its right boundary is current index
    /// - Its left boundary is whatever is now on top of stack (or -1)
    /// - Width = right - left - 1
    /// - Area = height × width
    ///
    /// This is a CLASSIC hard problem. Master this pattern!
    /// </summary>
    private static void LargestRectangleExample()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│ EXAMPLE 3: Largest Rectangle in Histogram (LC 84) - HARD    │");
        Console.WriteLine("│ Pattern: Monotonic Increasing Stack                         │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        int[] heights = { 2, 1, 5, 6, 2, 3 };
        Console.WriteLine($"Heights: [{string.Join(", ", heights)}]");
        Console.WriteLine("Find the largest rectangle area\n");

        // Visual representation
        Console.WriteLine("Histogram visualization:");
        Console.WriteLine("     ┌───┐      ");
        Console.WriteLine("   ┌─┤   │      ");
        Console.WriteLine("   │ │   │  ┌───┐");
        Console.WriteLine("┌──┤ │   ├──┤   │");
        Console.WriteLine("│  │ │   │  │   │");
        Console.WriteLine("└──┴─┴───┴──┴───┘");
        Console.WriteLine(" 2  1  5  6  2  3\n");

        int result = LargestRectangleArea(heights);
        Console.WriteLine($"\nLargest rectangle area: {result}");
        Console.WriteLine("(The rectangle with height 5 and width 2, or height 2 and width 4)\n");
    }

    private static int LargestRectangleArea(int[] heights)
    {
        int n = heights.Length;
        Stack<int> stack = new();
        int maxArea = 0;

        Console.WriteLine("Step-by-step walkthrough:");
        Console.WriteLine("─────────────────────────────────────────────────────────────");
        Console.WriteLine("Stack maintains increasing heights (stores indices)\n");

        // Process all bars, then process remaining in stack
        for (int i = 0; i <= n; i++)
        {
            // Use 0 as sentinel for the last iteration to process remaining bars
            int currentHeight = (i == n) ? 0 : heights[i];

            Console.WriteLine($"\ni = {i}, height = {currentHeight}");

            while (stack.Count > 0 && heights[stack.Peek()] > currentHeight)
            {
                int poppedIndex = stack.Pop();
                int poppedHeight = heights[poppedIndex];

                // Width calculation:
                // Right boundary: i (current index)
                // Left boundary: stack top (or -1 if empty)
                int width = stack.Count == 0 ? i : i - stack.Peek() - 1;
                int area = poppedHeight * width;

                Console.WriteLine($"  Pop index {poppedIndex} (height {poppedHeight}):");
                Console.WriteLine($"    Left boundary: {(stack.Count == 0 ? -1 : stack.Peek())}");
                Console.WriteLine($"    Right boundary: {i}");
                Console.WriteLine($"    Width = {width}, Area = {poppedHeight} × {width} = {area}");

                maxArea = Math.Max(maxArea, area);
                Console.WriteLine($"    Max area so far: {maxArea}");
            }

            if (i < n)
            {
                stack.Push(i);
                Console.WriteLine($"  Push index {i} (height {heights[i]})");
            }
        }

        return maxArea;
    }
}
