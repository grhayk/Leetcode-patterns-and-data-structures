namespace LeetCodePatterns.Patterns;

/// <summary>
/// ╔══════════════════════════════════════════════════════════════════════════════╗
/// ║                           TWO POINTER PATTERN                                 ║
/// ╠══════════════════════════════════════════════════════════════════════════════╣
/// ║  WHAT IS IT?                                                                  ║
/// ║  -----------                                                                  ║
/// ║  Two pointers technique uses two pointers (indices) that move through the    ║
/// ║  data structure in a coordinated way to solve problems efficiently.          ║
/// ║                                                                              ║
/// ║  TYPES OF TWO POINTER:                                                       ║
/// ║  ----------------------                                                      ║
/// ║  1. OPPOSITE DIRECTION: Pointers start at opposite ends, move toward center ║
/// ║     - Used for: palindromes, sorted array problems, container with water     ║
/// ║                                                                              ║
/// ║  2. SAME DIRECTION: Both pointers start at beginning, one moves faster       ║
/// ║     - Used for: removing duplicates, merging arrays, partition problems      ║
/// ║                                                                              ║
/// ║  WHEN TO USE IT?                                                             ║
/// ║  ----------------                                                            ║
/// ║  • Problems involving sorted arrays or strings                               ║
/// ║  • Finding pairs that satisfy a condition                                    ║
/// ║  • Comparing elements from both ends                                         ║
/// ║  • In-place array manipulation                                               ║
/// ║  • When brute force is O(n²), two pointers can make it O(n)                  ║
/// ║                                                                              ║
/// ║  TIME COMPLEXITY: Usually O(n)                                               ║
/// ║  SPACE COMPLEXITY: Usually O(1)                                              ║
/// ║                                                                              ║
/// ║  COMMON PROBLEMS                                                             ║
/// ║  ---------------                                                             ║
/// ║  • LeetCode 1: Two Sum (with sorted input)                                   ║
/// ║  • LeetCode 15: 3Sum                                                         ║
/// ║  • LeetCode 11: Container With Most Water                                    ║
/// ║  • LeetCode 125: Valid Palindrome                                            ║
/// ║  • LeetCode 167: Two Sum II - Input Array Is Sorted                          ║
/// ║  • LeetCode 26: Remove Duplicates from Sorted Array                          ║
/// ╚══════════════════════════════════════════════════════════════════════════════╝
/// </summary>
public class TwoPointer
{
    public static void Run()
    {
        Console.WriteLine("═══════════════════════════════════════════════════════════════");
        Console.WriteLine("                    TWO POINTER PATTERN");
        Console.WriteLine("═══════════════════════════════════════════════════════════════\n");

        // Example 1: Two Sum II (Opposite Direction)
        TwoSumExample();

        // Example 2: Valid Palindrome (Opposite Direction)
        ValidPalindromeExample();

        // Example 3: Remove Duplicates (Same Direction)
        RemoveDuplicatesExample();

        // Example 4: 3Sum (Classic Interview Problem)
        ThreeSumExample();

        // Example 5: Container With Most Water
        ContainerWithMostWaterExample();
    }

    /// <summary>
    /// EXAMPLE 1: Two Sum II - Input Array Is Sorted (LeetCode 167)
    ///
    /// Given a sorted array, find two numbers that add up to a target.
    ///
    /// APPROACH: Opposite Direction Pointers
    /// ─────────────────────────────────────
    /// • Start with left pointer at beginning, right pointer at end
    /// • If sum is too small, move left pointer right (increase sum)
    /// • If sum is too big, move right pointer left (decrease sum)
    /// • If sum equals target, we found our answer
    ///
    ///    [2, 7, 11, 15]  target = 9
    ///     L          R   2 + 15 = 17 > 9, move R left
    ///     L      R       2 + 11 = 13 > 9, move R left
    ///     L  R           2 + 7  = 9  ✓ Found!
    /// </summary>
    private static void TwoSumExample()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│ EXAMPLE 1: Two Sum II - Sorted Array (LeetCode 167)         │");
        Console.WriteLine("│ Pattern: Opposite Direction Pointers                        │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        int[] numbers = { 2, 7, 11, 15 };
        int target = 9;

        Console.WriteLine($"Array: [{string.Join(", ", numbers)}]");
        Console.WriteLine($"Target: {target}\n");

        int[] result = TwoSumSorted(numbers, target);
        Console.WriteLine($"\nResult: indices [{result[0]}, {result[1]}] (1-indexed)");
        Console.WriteLine($"Verification: {numbers[result[0] - 1]} + {numbers[result[1] - 1]} = {target}\n");
    }

    private static int[] TwoSumSorted(int[] numbers, int target)
    {
        int left = 0;
        int right = numbers.Length - 1;

        Console.WriteLine("Step-by-step walkthrough:");
        Console.WriteLine("─────────────────────────────────────────────────────────────");

        while (left < right)
        {
            int sum = numbers[left] + numbers[right];

            Console.WriteLine($"left={left}, right={right}: {numbers[left]} + {numbers[right]} = {sum}");

            if (sum == target)
            {
                Console.WriteLine($"  → Found! Sum equals target.");
                return new int[] { left + 1, right + 1 }; // 1-indexed as per LeetCode
            }
            else if (sum < target)
            {
                Console.WriteLine($"  → Sum too small, move LEFT pointer right to increase sum.");
                left++;
            }
            else
            {
                Console.WriteLine($"  → Sum too big, move RIGHT pointer left to decrease sum.");
                right--;
            }
        }

        return new int[] { -1, -1 }; // No solution found
    }

    /// <summary>
    /// EXAMPLE 2: Valid Palindrome (LeetCode 125)
    ///
    /// Check if a string is a palindrome, considering only alphanumeric characters.
    ///
    /// APPROACH: Opposite Direction Pointers
    /// ─────────────────────────────────────
    /// • Compare characters from both ends, moving toward center
    /// • Skip non-alphanumeric characters
    /// • If all comparisons match, it's a palindrome
    /// </summary>
    private static void ValidPalindromeExample()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│ EXAMPLE 2: Valid Palindrome (LeetCode 125)                  │");
        Console.WriteLine("│ Pattern: Opposite Direction Pointers                        │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        string s = "A man, a plan, a canal: Panama";
        Console.WriteLine($"Input: \"{s}\"");

        bool result = IsPalindrome(s);
        Console.WriteLine($"\nIs Palindrome: {result}\n");
    }

    private static bool IsPalindrome(string s)
    {
        int left = 0;
        int right = s.Length - 1;

        Console.WriteLine("\nStep-by-step walkthrough:");
        Console.WriteLine("─────────────────────────────────────────────────────────────");

        while (left < right)
        {
            // Skip non-alphanumeric characters
            while (left < right && !char.IsLetterOrDigit(s[left]))
            {
                Console.WriteLine($"  Skipping non-alphanumeric at left={left}: '{s[left]}'");
                left++;
            }

            while (left < right && !char.IsLetterOrDigit(s[right]))
            {
                Console.WriteLine($"  Skipping non-alphanumeric at right={right}: '{s[right]}'");
                right--;
            }

            if (left < right)
            {
                char leftChar = char.ToLower(s[left]);
                char rightChar = char.ToLower(s[right]);

                Console.WriteLine($"Comparing: '{leftChar}' (pos {left}) vs '{rightChar}' (pos {right})");

                if (leftChar != rightChar)
                {
                    Console.WriteLine($"  → Mismatch! Not a palindrome.");
                    return false;
                }

                Console.WriteLine($"  → Match!");
                left++;
                right--;
            }
        }

        Console.WriteLine("All characters matched!");
        return true;
    }

    /// <summary>
    /// EXAMPLE 3: Remove Duplicates from Sorted Array (LeetCode 26)
    ///
    /// Remove duplicates in-place from a sorted array. Return the new length.
    ///
    /// APPROACH: Same Direction Pointers (Slow & Fast)
    /// ───────────────────────────────────────────────
    /// • SLOW pointer: marks the position for the next unique element
    /// • FAST pointer: scans through the array looking for unique elements
    /// • When fast finds a new unique element, copy it to slow's position
    ///
    ///    [1, 1, 2, 2, 3]
    ///     S  F           nums[F]=1 == nums[S]=1, just move F
    ///     S     F        nums[F]=2 != nums[S]=1, copy and move S
    ///    [1, 2, 2, 2, 3]
    ///        S     F     nums[F]=2 == nums[S]=2, just move F
    ///        S        F  nums[F]=3 != nums[S]=2, copy and move S
    ///    [1, 2, 3, 2, 3]
    ///           S        Final length = S + 1 = 3
    /// </summary>
    private static void RemoveDuplicatesExample()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│ EXAMPLE 3: Remove Duplicates from Sorted Array (LC 26)      │");
        Console.WriteLine("│ Pattern: Same Direction Pointers (Slow/Fast)                │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        int[] nums = { 0, 0, 1, 1, 1, 2, 2, 3, 3, 4 };
        Console.WriteLine($"Original array: [{string.Join(", ", nums)}]");

        int newLength = RemoveDuplicates(nums);
        Console.WriteLine($"\nNew length: {newLength}");
        Console.WriteLine($"Modified array (first {newLength} elements): [{string.Join(", ", nums.Take(newLength))}]\n");
    }

    private static int RemoveDuplicates(int[] nums)
    {
        if (nums.Length == 0) return 0;

        Console.WriteLine("\nStep-by-step walkthrough:");
        Console.WriteLine("─────────────────────────────────────────────────────────────");

        int slow = 0; // Points to the last unique element

        for (int fast = 1; fast < nums.Length; fast++)
        {
            Console.WriteLine($"slow={slow} (val={nums[slow]}), fast={fast} (val={nums[fast]})");

            if (nums[fast] != nums[slow])
            {
                // Found a new unique element
                slow++;
                nums[slow] = nums[fast];
                Console.WriteLine($"  → Different! Move slow to {slow}, copy {nums[fast]}");
                Console.WriteLine($"  → Array now: [{string.Join(", ", nums)}]");
            }
            else
            {
                Console.WriteLine($"  → Same value, just move fast forward");
            }
        }

        return slow + 1;
    }

    /// <summary>
    /// EXAMPLE 4: 3Sum (LeetCode 15) - CLASSIC INTERVIEW PROBLEM
    ///
    /// Find all unique triplets that sum to zero.
    ///
    /// APPROACH: Sort + Fix One + Two Pointer
    /// ──────────────────────────────────────
    /// • Sort the array first
    /// • Fix one element, then use two pointers for the remaining two
    /// • Skip duplicates to avoid duplicate triplets
    ///
    /// This reduces from O(n³) brute force to O(n²)
    /// </summary>
    private static void ThreeSumExample()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│ EXAMPLE 4: 3Sum (LeetCode 15) - CLASSIC INTERVIEW PROBLEM   │");
        Console.WriteLine("│ Pattern: Sort + Fix One + Two Pointer                       │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        int[] nums = { -1, 0, 1, 2, -1, -4 };
        Console.WriteLine($"Array: [{string.Join(", ", nums)}]");
        Console.WriteLine("Find all unique triplets that sum to 0\n");

        var result = ThreeSum(nums);

        Console.WriteLine($"\nAll triplets that sum to 0:");
        foreach (var triplet in result)
        {
            Console.WriteLine($"  [{string.Join(", ", triplet)}]");
        }
        Console.WriteLine();
    }

    private static IList<IList<int>> ThreeSum(int[] nums)
    {
        var result = new List<IList<int>>();

        // Step 1: Sort the array (crucial for two-pointer approach)
        Array.Sort(nums);
        Console.WriteLine($"After sorting: [{string.Join(", ", nums)}]");
        Console.WriteLine("\nStep-by-step walkthrough:");
        Console.WriteLine("─────────────────────────────────────────────────────────────");

        for (int i = 0; i < nums.Length - 2; i++)
        {
            // Skip duplicates for the first element
            if (i > 0 && nums[i] == nums[i - 1])
            {
                Console.WriteLine($"\ni={i}: Skipping duplicate value {nums[i]}");
                continue;
            }

            Console.WriteLine($"\ni={i}: Fixed first element = {nums[i]}");
            Console.WriteLine($"  Need two numbers that sum to {-nums[i]}");

            int left = i + 1;
            int right = nums.Length - 1;

            while (left < right)
            {
                int sum = nums[i] + nums[left] + nums[right];
                Console.WriteLine($"  left={left} ({nums[left]}), right={right} ({nums[right]}): sum = {sum}");

                if (sum == 0)
                {
                    Console.WriteLine($"    → Found triplet! [{nums[i]}, {nums[left]}, {nums[right]}]");
                    result.Add(new List<int> { nums[i], nums[left], nums[right] });

                    // Skip duplicates for left and right
                    while (left < right && nums[left] == nums[left + 1])
                    {
                        Console.WriteLine($"    → Skipping duplicate left value {nums[left]}");
                        left++;
                    }
                    while (left < right && nums[right] == nums[right - 1])
                    {
                        Console.WriteLine($"    → Skipping duplicate right value {nums[right]}");
                        right--;
                    }

                    left++;
                    right--;
                }
                else if (sum < 0)
                {
                    Console.WriteLine($"    → Sum too small, move left pointer right");
                    left++;
                }
                else
                {
                    Console.WriteLine($"    → Sum too big, move right pointer left");
                    right--;
                }
            }
        }

        return result;
    }

    /// <summary>
    /// EXAMPLE 5: Container With Most Water (LeetCode 11)
    ///
    /// Given heights of vertical lines, find two lines that together with the x-axis
    /// form a container that holds the most water.
    ///
    /// APPROACH: Opposite Direction + Greedy
    /// ─────────────────────────────────────
    /// • Start with the widest container (left at start, right at end)
    /// • The area is limited by the shorter line
    /// • Move the pointer pointing to the shorter line inward
    ///   (moving the taller one can only decrease the area)
    ///
    ///    height = [1, 8, 6, 2, 5, 4, 8, 3, 7]
    ///              L                       R  area = min(1,7) × 8 = 8
    ///                 L                    R  area = min(8,7) × 7 = 49
    ///    ... keep moving and track maximum
    /// </summary>
    private static void ContainerWithMostWaterExample()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│ EXAMPLE 5: Container With Most Water (LeetCode 11)          │");
        Console.WriteLine("│ Pattern: Opposite Direction + Greedy                        │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        int[] height = { 1, 8, 6, 2, 5, 4, 8, 3, 7 };
        Console.WriteLine($"Heights: [{string.Join(", ", height)}]");
        Console.WriteLine("Find two lines that form container with most water\n");

        int maxArea = MaxArea(height);
        Console.WriteLine($"\nMaximum water area: {maxArea}\n");
    }

    private static int MaxArea(int[] height)
    {
        int left = 0;
        int right = height.Length - 1;
        int maxArea = 0;

        Console.WriteLine("Step-by-step walkthrough:");
        Console.WriteLine("─────────────────────────────────────────────────────────────");
        Console.WriteLine("Formula: area = min(height[left], height[right]) × (right - left)\n");

        while (left < right)
        {
            int width = right - left;
            int minHeight = Math.Min(height[left], height[right]);
            int area = minHeight * width;

            Console.WriteLine($"left={left} (h={height[left]}), right={right} (h={height[right]})");
            Console.WriteLine($"  Area = min({height[left]}, {height[right]}) × {width} = {minHeight} × {width} = {area}");

            maxArea = Math.Max(maxArea, area);
            Console.WriteLine($"  Max area so far: {maxArea}");

            // Move the pointer pointing to the shorter line
            if (height[left] < height[right])
            {
                Console.WriteLine($"  → Left line shorter, move left pointer right\n");
                left++;
            }
            else
            {
                Console.WriteLine($"  → Right line shorter (or equal), move right pointer left\n");
                right--;
            }
        }

        return maxArea;
    }
}
