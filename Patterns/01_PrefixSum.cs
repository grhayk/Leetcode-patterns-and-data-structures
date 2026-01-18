namespace LeetCodePatterns.Patterns;

/// <summary>
/// ╔══════════════════════════════════════════════════════════════════════════════╗
/// ║                           PREFIX SUM PATTERN                                  ║
/// ╠══════════════════════════════════════════════════════════════════════════════╣
/// ║  WHAT IS IT?                                                                  ║
/// ║  -----------                                                                  ║
/// ║  Prefix Sum is a technique where we precompute cumulative sums of an array   ║
/// ║  to answer range sum queries in O(1) time.                                   ║
/// ║                                                                              ║
/// ║  WHEN TO USE IT?                                                             ║
/// ║  ----------------                                                            ║
/// ║  • When you need to calculate sum of elements between two indices            ║
/// ║  • When you have multiple range sum queries on the same array                ║
/// ║  • When asked about "subarray sum equals K"                                  ║
/// ║  • Problems involving cumulative calculations                                ║
/// ║                                                                              ║
/// ║  KEY INSIGHT                                                                 ║
/// ║  -----------                                                                 ║
/// ║  If prefix[i] = sum of elements from index 0 to i-1, then:                   ║
/// ║  Sum from index L to R = prefix[R+1] - prefix[L]                             ║
/// ║                                                                              ║
/// ║  TIME COMPLEXITY                                                             ║
/// ║  ---------------                                                             ║
/// ║  • Build prefix array: O(n)                                                  ║
/// ║  • Each range query: O(1)                                                    ║
/// ║                                                                              ║
/// ║  COMMON PROBLEMS                                                             ║
/// ║  ---------------                                                             ║
/// ║  • LeetCode 303: Range Sum Query - Immutable                                 ║
/// ║  • LeetCode 560: Subarray Sum Equals K                                       ║
/// ║  • LeetCode 523: Continuous Subarray Sum                                     ║
/// ║  • LeetCode 974: Subarray Sums Divisible by K                                ║
/// ╚══════════════════════════════════════════════════════════════════════════════╝
/// </summary>
public class PrefixSum
{
    public static void Run()
    {
        Console.WriteLine("═══════════════════════════════════════════════════════════════");
        Console.WriteLine("                    PREFIX SUM PATTERN");
        Console.WriteLine("═══════════════════════════════════════════════════════════════\n");

        // Example 1: Basic Prefix Sum
        BasicPrefixSumExample();

        // Example 2: Range Sum Query (LeetCode 303)
        RangeSumQueryExample();

        // Example 3: Subarray Sum Equals K (LeetCode 560)
        SubarraySumEqualsKExample();
    }

    /// <summary>
    /// EXAMPLE 1: Building a Basic Prefix Sum Array
    ///
    /// Original:  [1, 2, 3, 4, 5]
    /// Prefix:    [0, 1, 3, 6, 10, 15]
    ///                ↑  ↑  ↑   ↑   ↑
    ///                │  │  │   │   └── 1+2+3+4+5 = 15
    ///                │  │  │   └────── 1+2+3+4 = 10
    ///                │  │  └────────── 1+2+3 = 6
    ///                │  └───────────── 1+2 = 3
    ///                └──────────────── 1 = 1
    ///
    /// prefix[0] = 0 (empty sum, important for edge cases!)
    /// </summary>
    private static void BasicPrefixSumExample()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│ EXAMPLE 1: Building a Basic Prefix Sum Array                │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        int[] nums = { 1, 2, 3, 4, 5 };
        Console.WriteLine($"Original array: [{string.Join(", ", nums)}]\n");

        // Build prefix sum array
        // IMPORTANT: prefix array has length n+1, where prefix[0] = 0
        // This makes range sum calculations cleaner
        int[] prefix = new int[nums.Length + 1];
        prefix[0] = 0; // Empty sum

        Console.WriteLine("Building prefix sum step by step:");
        for (int i = 0; i < nums.Length; i++)
        {
            prefix[i + 1] = prefix[i] + nums[i];
            Console.WriteLine($"  prefix[{i + 1}] = prefix[{i}] + nums[{i}] = {prefix[i]} + {nums[i]} = {prefix[i + 1]}");
        }

        Console.WriteLine($"\nPrefix sum array: [{string.Join(", ", prefix)}]");

        // Demonstrate range sum query
        int left = 1, right = 3;
        int rangeSum = prefix[right + 1] - prefix[left];
        Console.WriteLine($"\nSum from index {left} to {right}:");
        Console.WriteLine($"  = prefix[{right + 1}] - prefix[{left}]");
        Console.WriteLine($"  = {prefix[right + 1]} - {prefix[left]}");
        Console.WriteLine($"  = {rangeSum}");
        Console.WriteLine($"  Verification: nums[{left}] + nums[{left + 1}] + nums[{right}] = {nums[left]} + {nums[left + 1]} + {nums[right]} = {nums[left] + nums[left + 1] + nums[right]}\n");
    }

    /// <summary>
    /// EXAMPLE 2: Range Sum Query - Immutable (LeetCode 303)
    ///
    /// Given an integer array nums, handle multiple queries of the form:
    /// Calculate the sum of elements between indices left and right inclusive.
    ///
    /// This is the classic prefix sum application.
    /// </summary>
    private static void RangeSumQueryExample()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│ EXAMPLE 2: Range Sum Query (LeetCode 303)                   │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        int[] nums = { -2, 0, 3, -5, 2, -1 };
        Console.WriteLine($"Array: [{string.Join(", ", nums)}]\n");

        // Create the range sum query object
        var rsq = new NumArray(nums);

        // Test queries
        var queries = new (int left, int right)[] { (0, 2), (2, 5), (0, 5) };

        foreach (var (left, right) in queries)
        {
            int result = rsq.SumRange(left, right);
            Console.WriteLine($"SumRange({left}, {right}) = {result}");
        }
        Console.WriteLine();
    }

    /// <summary>
    /// Helper class for Range Sum Query
    /// </summary>
    private class NumArray
    {
        private readonly int[] _prefix;

        public NumArray(int[] nums)
        {
            // Build prefix sum array
            _prefix = new int[nums.Length + 1];
            for (int i = 0; i < nums.Length; i++)
            {
                _prefix[i + 1] = _prefix[i] + nums[i];
            }
        }

        public int SumRange(int left, int right)
        {
            // The magic formula: sum from L to R = prefix[R+1] - prefix[L]
            return _prefix[right + 1] - _prefix[left];
        }
    }

    /// <summary>
    /// EXAMPLE 3: Subarray Sum Equals K (LeetCode 560)
    ///
    /// Given an array of integers nums and an integer k, return the total number
    /// of subarrays whose sum equals to k.
    ///
    /// KEY INSIGHT:
    /// If prefix[j] - prefix[i] = k, then the subarray from i to j-1 has sum k.
    /// So we need: prefix[j] - k = prefix[i]
    ///
    /// We use a HashMap to count how many times each prefix sum has occurred.
    /// For each position, we check if (currentSum - k) has been seen before.
    ///
    /// This is a VERY common interview pattern!
    /// </summary>
    private static void SubarraySumEqualsKExample()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│ EXAMPLE 3: Subarray Sum Equals K (LeetCode 560)             │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        int[] nums = { 1, 1, 1 };
        int k = 2;

        Console.WriteLine($"Array: [{string.Join(", ", nums)}]");
        Console.WriteLine($"Target sum k = {k}\n");

        int count = SubarraySum(nums, k);
        Console.WriteLine($"\nTotal subarrays with sum = {k}: {count}");
        Console.WriteLine();
    }

    /// <summary>
    /// Counts subarrays with sum equal to k.
    ///
    /// Algorithm walkthrough:
    /// 1. Keep track of running prefix sum
    /// 2. Use a dictionary to count occurrences of each prefix sum
    /// 3. For each position, if (prefixSum - k) exists in dictionary,
    ///    add its count to result (those are valid starting points)
    ///
    /// Time: O(n), Space: O(n)
    /// </summary>
    private static int SubarraySum(int[] nums, int k)
    {
        // Dictionary to store: prefix sum -> count of occurrences
        var prefixCount = new Dictionary<int, int>();

        // IMPORTANT: Initialize with 0 -> 1
        // This handles the case where a subarray starting from index 0 has sum k
        prefixCount[0] = 1;

        int prefixSum = 0;
        int count = 0;

        Console.WriteLine("Step-by-step walkthrough:");
        Console.WriteLine("─────────────────────────────────────────────────────────────");

        for (int i = 0; i < nums.Length; i++)
        {
            // Add current element to prefix sum
            prefixSum += nums[i];

            // Check if (prefixSum - k) exists in our map
            // If it does, there are subarrays ending at i with sum k
            int target = prefixSum - k;

            Console.WriteLine($"\nIndex {i}: nums[{i}] = {nums[i]}");
            Console.WriteLine($"  Current prefix sum = {prefixSum}");
            Console.WriteLine($"  Looking for (prefixSum - k) = {prefixSum} - {k} = {target}");

            if (prefixCount.ContainsKey(target))
            {
                count += prefixCount[target];
                Console.WriteLine($"  Found! Adding {prefixCount[target]} to count. Total count = {count}");
            }
            else
            {
                Console.WriteLine($"  Not found in map.");
            }

            // Add current prefix sum to the map
            prefixCount.TryGetValue(prefixSum, out int currentCount);
            prefixCount[prefixSum] = currentCount + 1;
            Console.WriteLine($"  Updated map: prefixSum {prefixSum} count = {prefixCount[prefixSum]}");
        }

        return count;
    }
}
