namespace LeetCodePatterns.Patterns;

/// <summary>
/// ╔══════════════════════════════════════════════════════════════════════════════╗
/// ║                         SLIDING WINDOW PATTERN                                ║
/// ╠══════════════════════════════════════════════════════════════════════════════╣
/// ║  WHAT IS IT?                                                                  ║
/// ║  -----------                                                                  ║
/// ║  Sliding Window is a technique that uses a "window" (subarray/substring)      ║
/// ║  that expands or contracts as we iterate through the data structure.         ║
/// ║                                                                              ║
/// ║  TYPES OF SLIDING WINDOW:                                                    ║
/// ║  ─────────────────────────                                                   ║
/// ║  1. FIXED SIZE WINDOW: Window size stays constant                            ║
/// ║     - Calculate something for every window of size k                         ║
/// ║                                                                              ║
/// ║  2. VARIABLE SIZE WINDOW: Window expands/contracts based on conditions       ║
/// ║     - Find smallest/longest subarray satisfying a condition                  ║
/// ║                                                                              ║
/// ║  WHEN TO USE IT?                                                             ║
/// ║  ----------------                                                            ║
/// ║  • "Find longest/shortest subarray/substring with condition X"               ║
/// ║  • "Find maximum/minimum sum of contiguous elements"                         ║
/// ║  • Problems involving consecutive elements                                   ║
/// ║  • When brute force examines all subarrays O(n²), sliding window is O(n)     ║
/// ║                                                                              ║
/// ║  KEY INSIGHT                                                                 ║
/// ║  ───────────                                                                 ║
/// ║  Instead of recalculating for each window position from scratch,             ║
/// ║  we UPDATE the calculation by removing elements leaving the window           ║
/// ║  and adding elements entering the window.                                    ║
/// ║                                                                              ║
/// ║  TIME COMPLEXITY: O(n)                                                       ║
/// ║  SPACE COMPLEXITY: O(1) to O(k) where k is related to the problem            ║
/// ║                                                                              ║
/// ║  COMMON PROBLEMS                                                             ║
/// ║  ───────────────                                                             ║
/// ║  • LeetCode 3: Longest Substring Without Repeating Characters                ║
/// ║  • LeetCode 209: Minimum Size Subarray Sum                                   ║
/// ║  • LeetCode 76: Minimum Window Substring                                     ║
/// ║  • LeetCode 438: Find All Anagrams in a String                               ║
/// ║  • LeetCode 567: Permutation in String                                       ║
/// ╚══════════════════════════════════════════════════════════════════════════════╝
/// </summary>
public class SlidingWindow
{
    public static void Run()
    {
        Console.WriteLine("═══════════════════════════════════════════════════════════════");
        Console.WriteLine("                   SLIDING WINDOW PATTERN");
        Console.WriteLine("═══════════════════════════════════════════════════════════════\n");

        // Example 1: Fixed Size Window - Maximum Sum of Subarray
        MaxSumSubarrayExample();

        // Example 2: Variable Window - Longest Substring Without Repeating Characters
        LongestSubstringExample();

        // Example 3: Variable Window - Minimum Size Subarray Sum
        MinSizeSubarrayExample();

        // Example 4: Anagram Finding (Character Frequency Window)
        FindAnagramsExample();
    }

    /// <summary>
    /// EXAMPLE 1: Maximum Sum Subarray of Size K (Fixed Window)
    ///
    /// Find the maximum sum of any contiguous subarray of size k.
    ///
    /// APPROACH: Fixed Size Sliding Window
    /// ────────────────────────────────────
    /// 1. Calculate sum of first k elements
    /// 2. Slide the window: subtract element leaving, add element entering
    ///
    ///    [2, 1, 5, 1, 3, 2]  k=3
    ///    [2, 1, 5]           sum = 8
    ///       [1, 5, 1]        sum = 8 - 2 + 1 = 7
    ///          [5, 1, 3]     sum = 7 - 1 + 3 = 9 (maximum!)
    ///             [1, 3, 2]  sum = 9 - 5 + 2 = 6
    /// </summary>
    private static void MaxSumSubarrayExample()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│ EXAMPLE 1: Maximum Sum Subarray of Size K (Fixed Window)    │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        int[] nums = { 2, 1, 5, 1, 3, 2 };
        int k = 3;

        Console.WriteLine($"Array: [{string.Join(", ", nums)}]");
        Console.WriteLine($"Window size k = {k}\n");

        int maxSum = MaxSumSubarray(nums, k);
        Console.WriteLine($"\nMaximum sum of subarray with size {k}: {maxSum}\n");
    }

    private static int MaxSumSubarray(int[] nums, int k)
    {
        if (nums.Length < k) return 0;

        Console.WriteLine("Step-by-step walkthrough:");
        Console.WriteLine("─────────────────────────────────────────────────────────────");

        // Calculate sum of first window
        int windowSum = 0;
        for (int i = 0; i < k; i++)
        {
            windowSum += nums[i];
        }

        Console.WriteLine($"Initial window [{string.Join(", ", nums.Take(k))}]: sum = {windowSum}");
        int maxSum = windowSum;

        // Slide the window
        for (int i = k; i < nums.Length; i++)
        {
            int leaving = nums[i - k];
            int entering = nums[i];

            // Key operation: update sum by removing old element and adding new
            windowSum = windowSum - leaving + entering;

            Console.WriteLine($"\nSlide window:");
            Console.WriteLine($"  Remove nums[{i - k}] = {leaving}");
            Console.WriteLine($"  Add nums[{i}] = {entering}");
            Console.WriteLine($"  Window [{string.Join(", ", nums.Skip(i - k + 1).Take(k))}]: sum = {windowSum}");

            maxSum = Math.Max(maxSum, windowSum);
            Console.WriteLine($"  Max sum so far: {maxSum}");
        }

        return maxSum;
    }

    /// <summary>
    /// EXAMPLE 2: Longest Substring Without Repeating Characters (LeetCode 3)
    ///
    /// Find the length of the longest substring without repeating characters.
    ///
    /// APPROACH: Variable Size Sliding Window + HashSet
    /// ─────────────────────────────────────────────────
    /// • Expand window (right pointer) to include new characters
    /// • If duplicate found, shrink window (left pointer) until no duplicate
    /// • Track the maximum window size
    ///
    ///    "abcabcbb"
    ///     L
    ///     R        window: "a" (size 1)
    ///     L R      window: "ab" (size 2)
    ///     L  R     window: "abc" (size 3)
    ///     L   R    'a' is duplicate! Move L until 'a' is removed
    ///      L  R    window: "bca" (size 3)
    ///    ... continue
    /// </summary>
    private static void LongestSubstringExample()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│ EXAMPLE 2: Longest Substring Without Repeating (LC 3)       │");
        Console.WriteLine("│ Pattern: Variable Size Window + HashSet                     │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        string s = "abcabcbb";
        Console.WriteLine($"Input: \"{s}\"\n");

        int result = LengthOfLongestSubstring(s);
        Console.WriteLine($"\nLongest substring without repeating characters: {result}\n");
    }

    private static int LengthOfLongestSubstring(string s)
    {
        // HashSet to track characters in current window
        var charSet = new HashSet<char>();

        int left = 0;
        int maxLength = 0;

        Console.WriteLine("Step-by-step walkthrough:");
        Console.WriteLine("─────────────────────────────────────────────────────────────");

        for (int right = 0; right < s.Length; right++)
        {
            char currentChar = s[right];
            Console.WriteLine($"\nright={right}, char='{currentChar}'");

            // If character already in window, shrink from left until it's removed
            while (charSet.Contains(currentChar))
            {
                Console.WriteLine($"  '{currentChar}' already in window! Remove '{s[left]}' from left");
                charSet.Remove(s[left]);
                left++;
            }

            // Add current character to window
            charSet.Add(currentChar);

            // Update max length
            int windowSize = right - left + 1;
            maxLength = Math.Max(maxLength, windowSize);

            Console.WriteLine($"  Window: \"{s.Substring(left, right - left + 1)}\" (size {windowSize})");
            Console.WriteLine($"  Max length so far: {maxLength}");
        }

        return maxLength;
    }

    /// <summary>
    /// EXAMPLE 3: Minimum Size Subarray Sum (LeetCode 209)
    ///
    /// Find the minimal length of a subarray whose sum >= target.
    ///
    /// APPROACH: Variable Size Sliding Window
    /// ───────────────────────────────────────
    /// • Expand window until sum >= target
    /// • Then shrink window as much as possible while maintaining sum >= target
    /// • Track minimum window size
    ///
    /// This is the "shrinkable window" variant - expand to satisfy, shrink to optimize.
    /// </summary>
    private static void MinSizeSubarrayExample()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│ EXAMPLE 3: Minimum Size Subarray Sum (LeetCode 209)         │");
        Console.WriteLine("│ Pattern: Variable Size Window (Expand & Shrink)             │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        int[] nums = { 2, 3, 1, 2, 4, 3 };
        int target = 7;

        Console.WriteLine($"Array: [{string.Join(", ", nums)}]");
        Console.WriteLine($"Target: {target}\n");

        int result = MinSubArrayLen(target, nums);
        Console.WriteLine($"\nMinimum subarray length with sum >= {target}: {result}\n");
    }

    private static int MinSubArrayLen(int target, int[] nums)
    {
        int left = 0;
        int windowSum = 0;
        int minLength = int.MaxValue;

        Console.WriteLine("Step-by-step walkthrough:");
        Console.WriteLine("─────────────────────────────────────────────────────────────");

        for (int right = 0; right < nums.Length; right++)
        {
            // Expand window
            windowSum += nums[right];
            Console.WriteLine($"\nExpand: Add nums[{right}] = {nums[right]}, windowSum = {windowSum}");

            // Shrink window while sum is still >= target
            while (windowSum >= target)
            {
                int windowSize = right - left + 1;
                Console.WriteLine($"  Sum {windowSum} >= {target}! Window size = {windowSize}");

                minLength = Math.Min(minLength, windowSize);
                Console.WriteLine($"  Min length so far: {minLength}");

                // Try to shrink
                Console.WriteLine($"  Shrink: Remove nums[{left}] = {nums[left]}");
                windowSum -= nums[left];
                left++;
            }
        }

        return minLength == int.MaxValue ? 0 : minLength;
    }

    /// <summary>
    /// EXAMPLE 4: Find All Anagrams in a String (LeetCode 438)
    ///
    /// Find all starting indices of p's anagrams in s.
    ///
    /// APPROACH: Fixed Size Window + Character Frequency Matching
    /// ────────────────────────────────────────────────────────────
    /// • Window size is fixed = length of p
    /// • Track character frequencies in both p and current window
    /// • When frequencies match, we found an anagram
    ///
    /// This pattern is VERY common for substring/anagram problems!
    /// </summary>
    private static void FindAnagramsExample()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│ EXAMPLE 4: Find All Anagrams in a String (LeetCode 438)     │");
        Console.WriteLine("│ Pattern: Fixed Window + Character Frequency Matching        │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        string s = "cbaebabacd";
        string p = "abc";

        Console.WriteLine($"String s: \"{s}\"");
        Console.WriteLine($"Pattern p: \"{p}\"");
        Console.WriteLine($"Window size: {p.Length}\n");

        var result = FindAnagrams(s, p);
        Console.WriteLine($"\nAnagram starting indices: [{string.Join(", ", result)}]");

        // Show the actual anagrams
        Console.WriteLine("Anagrams found:");
        foreach (int index in result)
        {
            Console.WriteLine($"  Index {index}: \"{s.Substring(index, p.Length)}\"");
        }
        Console.WriteLine();
    }

    private static IList<int> FindAnagrams(string s, string p)
    {
        var result = new List<int>();

        if (s.Length < p.Length) return result;

        // Character frequency arrays (for lowercase letters)
        int[] pCount = new int[26];
        int[] windowCount = new int[26];

        // Count frequency of characters in p
        foreach (char c in p)
        {
            pCount[c - 'a']++;
        }

        Console.WriteLine("Step-by-step walkthrough:");
        Console.WriteLine("─────────────────────────────────────────────────────────────");
        Console.WriteLine($"Pattern frequency: {GetFrequencyString(pCount)}\n");

        for (int i = 0; i < s.Length; i++)
        {
            // Add character entering the window
            windowCount[s[i] - 'a']++;

            // Remove character leaving the window (if window is full)
            if (i >= p.Length)
            {
                windowCount[s[i - p.Length] - 'a']--;
            }

            // Check if we have a valid window
            if (i >= p.Length - 1)
            {
                string window = s.Substring(i - p.Length + 1, p.Length);
                Console.WriteLine($"Window at index {i - p.Length + 1}: \"{window}\"");
                Console.WriteLine($"  Window frequency: {GetFrequencyString(windowCount)}");

                if (ArraysEqual(pCount, windowCount))
                {
                    Console.WriteLine($"  → MATCH! Found anagram at index {i - p.Length + 1}");
                    result.Add(i - p.Length + 1);
                }
                else
                {
                    Console.WriteLine($"  → No match");
                }
            }
        }

        return result;
    }

    private static bool ArraysEqual(int[] a, int[] b)
    {
        for (int i = 0; i < 26; i++)
        {
            if (a[i] != b[i]) return false;
        }
        return true;
    }

    private static string GetFrequencyString(int[] counts)
    {
        var chars = new List<string>();
        for (int i = 0; i < 26; i++)
        {
            if (counts[i] > 0)
            {
                chars.Add($"{(char)('a' + i)}:{counts[i]}");
            }
        }
        return $"{{ {string.Join(", ", chars)} }}";
    }
}
