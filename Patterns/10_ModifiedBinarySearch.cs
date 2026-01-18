namespace LeetCodePatterns.Patterns;

/// <summary>
/// ╔══════════════════════════════════════════════════════════════════════════════╗
/// ║                       MODIFIED BINARY SEARCH PATTERN                          ║
/// ╠══════════════════════════════════════════════════════════════════════════════╣
/// ║  WHAT IS IT?                                                                  ║
/// ║  -----------                                                                  ║
/// ║  Binary Search adapted for various scenarios beyond simple "find element".   ║
/// ║  The key insight: whenever you can eliminate half the search space,          ║
/// ║  binary search might apply!                                                  ║
/// ║                                                                              ║
/// ║  CLASSIC BINARY SEARCH TEMPLATE                                              ║
/// ║  ──────────────────────────────                                              ║
/// ║  left = 0, right = n - 1                                                     ║
/// ║  while (left <= right):                                                      ║
/// ║      mid = left + (right - left) / 2  // Avoid overflow!                     ║
/// ║      if (found): return mid                                                  ║
/// ║      elif (go left): right = mid - 1                                         ║
/// ║      else: left = mid + 1                                                    ║
/// ║                                                                              ║
/// ║  VARIATIONS                                                                  ║
/// ║  ──────────                                                                  ║
/// ║  1. Find exact element                                                       ║
/// ║  2. Find first occurrence (leftmost)                                         ║
/// ║  3. Find last occurrence (rightmost)                                         ║
/// ║  4. Find insertion position                                                  ║
/// ║  5. Search in rotated sorted array                                           ║
/// ║  6. Find peak element                                                        ║
/// ║  7. Search in 2D matrix                                                      ║
/// ║  8. Binary search on answer (minimize/maximize problems)                     ║
/// ║                                                                              ║
/// ║  TIME COMPLEXITY: O(log n)                                                   ║
/// ║  SPACE COMPLEXITY: O(1) iterative, O(log n) recursive                        ║
/// ║                                                                              ║
/// ║  COMMON PROBLEMS                                                             ║
/// ║  ───────────────                                                             ║
/// ║  • LeetCode 33: Search in Rotated Sorted Array                               ║
/// ║  • LeetCode 34: Find First and Last Position                                 ║
/// ║  • LeetCode 153: Find Minimum in Rotated Sorted Array                        ║
/// ║  • LeetCode 162: Find Peak Element                                           ║
/// ║  • LeetCode 875: Koko Eating Bananas (binary search on answer)               ║
/// ╚══════════════════════════════════════════════════════════════════════════════╝
/// </summary>
public class ModifiedBinarySearch
{
    public static void Run()
    {
        Console.WriteLine("═══════════════════════════════════════════════════════════════");
        Console.WriteLine("                 MODIFIED BINARY SEARCH PATTERN");
        Console.WriteLine("═══════════════════════════════════════════════════════════════\n");

        // Example 1: Classic Binary Search
        ClassicBinarySearchExample();

        // Example 2: Find First and Last Position
        FirstLastPositionExample();

        // Example 3: Search in Rotated Sorted Array
        RotatedArraySearchExample();

        // Example 4: Find Peak Element
        FindPeakExample();

        // Example 5: Binary Search on Answer (Koko Eating Bananas)
        KokoEatingBananasExample();
    }

    /// <summary>
    /// EXAMPLE 1: Classic Binary Search
    ///
    /// The foundation. Understand this perfectly before moving on.
    ///
    /// KEY POINTS:
    /// • Use left + (right - left) / 2 instead of (left + right) / 2 to avoid overflow
    /// • Each iteration eliminates half the search space
    /// • Loop ends when left > right
    /// </summary>
    private static void ClassicBinarySearchExample()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│ EXAMPLE 1: Classic Binary Search                            │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        int[] nums = { 1, 3, 5, 7, 9, 11, 13, 15, 17 };
        int target = 7;

        Console.WriteLine($"Array: [{string.Join(", ", nums)}]");
        Console.WriteLine($"Target: {target}\n");

        int result = BinarySearch(nums, target);
        Console.WriteLine($"\nTarget {target} found at index: {result}\n");
    }

    private static int BinarySearch(int[] nums, int target)
    {
        int left = 0;
        int right = nums.Length - 1;

        Console.WriteLine("Step-by-step walkthrough:");
        Console.WriteLine("─────────────────────────────────────────────────────────────\n");

        int iteration = 0;
        while (left <= right)
        {
            iteration++;
            // IMPORTANT: Use this formula to avoid integer overflow
            int mid = left + (right - left) / 2;

            Console.WriteLine($"Iteration {iteration}:");
            Console.WriteLine($"  left={left}, right={right}, mid={mid}");
            Console.WriteLine($"  nums[mid] = {nums[mid]}");

            if (nums[mid] == target)
            {
                Console.WriteLine($"  Found! nums[{mid}] == {target}");
                return mid;
            }
            else if (nums[mid] < target)
            {
                Console.WriteLine($"  {nums[mid]} < {target}: search right half");
                left = mid + 1;
            }
            else
            {
                Console.WriteLine($"  {nums[mid]} > {target}: search left half");
                right = mid - 1;
            }
            Console.WriteLine();
        }

        return -1; // Not found
    }

    /// <summary>
    /// EXAMPLE 2: Find First and Last Position (LeetCode 34)
    ///
    /// Given a sorted array with duplicates, find the starting and ending position
    /// of a target value.
    ///
    /// APPROACH: Two Binary Searches
    /// ─────────────────────────────
    /// 1. Find leftmost (first) occurrence
    /// 2. Find rightmost (last) occurrence
    ///
    /// KEY INSIGHT: When you find target, don't stop!
    /// - For leftmost: continue searching LEFT (right = mid - 1)
    /// - For rightmost: continue searching RIGHT (left = mid + 1)
    /// </summary>
    private static void FirstLastPositionExample()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│ EXAMPLE 2: Find First and Last Position (LeetCode 34)       │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        int[] nums = { 5, 7, 7, 8, 8, 8, 8, 10 };
        int target = 8;

        Console.WriteLine($"Array: [{string.Join(", ", nums)}]");
        Console.WriteLine($"Target: {target}\n");

        int[] result = SearchRange(nums, target);
        Console.WriteLine($"\nFirst and last position of {target}: [{result[0]}, {result[1]}]\n");
    }

    private static int[] SearchRange(int[] nums, int target)
    {
        Console.WriteLine("Step-by-step walkthrough:");
        Console.WriteLine("─────────────────────────────────────────────────────────────\n");

        int first = FindFirst(nums, target);
        int last = FindLast(nums, target);

        return new int[] { first, last };
    }

    private static int FindFirst(int[] nums, int target)
    {
        Console.WriteLine("FINDING FIRST OCCURRENCE:");
        Console.WriteLine("(When target found, continue searching LEFT)\n");

        int left = 0, right = nums.Length - 1;
        int result = -1;

        while (left <= right)
        {
            int mid = left + (right - left) / 2;

            Console.WriteLine($"  left={left}, right={right}, mid={mid}, nums[mid]={nums[mid]}");

            if (nums[mid] == target)
            {
                Console.WriteLine($"    Found at {mid}! But continue searching left for earlier occurrence");
                result = mid;
                right = mid - 1; // Continue searching left!
            }
            else if (nums[mid] < target)
            {
                left = mid + 1;
            }
            else
            {
                right = mid - 1;
            }
        }

        Console.WriteLine($"  First occurrence: {result}\n");
        return result;
    }

    private static int FindLast(int[] nums, int target)
    {
        Console.WriteLine("FINDING LAST OCCURRENCE:");
        Console.WriteLine("(When target found, continue searching RIGHT)\n");

        int left = 0, right = nums.Length - 1;
        int result = -1;

        while (left <= right)
        {
            int mid = left + (right - left) / 2;

            Console.WriteLine($"  left={left}, right={right}, mid={mid}, nums[mid]={nums[mid]}");

            if (nums[mid] == target)
            {
                Console.WriteLine($"    Found at {mid}! But continue searching right for later occurrence");
                result = mid;
                left = mid + 1; // Continue searching right!
            }
            else if (nums[mid] < target)
            {
                left = mid + 1;
            }
            else
            {
                right = mid - 1;
            }
        }

        Console.WriteLine($"  Last occurrence: {result}\n");
        return result;
    }

    /// <summary>
    /// EXAMPLE 3: Search in Rotated Sorted Array (LeetCode 33)
    ///
    /// Array was sorted, then rotated at some pivot.
    /// Example: [0,1,2,4,5,6,7] → rotated at 4 → [4,5,6,7,0,1,2]
    ///
    /// KEY INSIGHT: At least one half is always sorted!
    /// ──────────────────────────────────────────────────
    /// Compare nums[mid] with nums[left]:
    /// - If nums[left] <= nums[mid]: LEFT half is sorted
    /// - Otherwise: RIGHT half is sorted
    ///
    /// Then check if target is in the sorted half:
    /// - If yes, search there
    /// - If no, search the other half
    /// </summary>
    private static void RotatedArraySearchExample()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│ EXAMPLE 3: Search in Rotated Sorted Array (LeetCode 33)     │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        int[] nums = { 4, 5, 6, 7, 0, 1, 2 };
        int target = 0;

        Console.WriteLine($"Original sorted: [0, 1, 2, 4, 5, 6, 7]");
        Console.WriteLine($"Rotated array:   [{string.Join(", ", nums)}]");
        Console.WriteLine($"Target: {target}\n");

        int result = SearchRotated(nums, target);
        Console.WriteLine($"\nTarget {target} found at index: {result}\n");
    }

    private static int SearchRotated(int[] nums, int target)
    {
        int left = 0, right = nums.Length - 1;

        Console.WriteLine("Step-by-step walkthrough:");
        Console.WriteLine("─────────────────────────────────────────────────────────────");
        Console.WriteLine("Key insight: At least one half is always sorted!\n");

        while (left <= right)
        {
            int mid = left + (right - left) / 2;

            Console.WriteLine($"left={left}, right={right}, mid={mid}");
            Console.WriteLine($"nums[left]={nums[left]}, nums[mid]={nums[mid]}, nums[right]={nums[right]}");

            if (nums[mid] == target)
            {
                Console.WriteLine($"  Found target at index {mid}!");
                return mid;
            }

            // Check which half is sorted
            if (nums[left] <= nums[mid])
            {
                // LEFT half is sorted
                Console.WriteLine($"  Left half [{nums[left]}..{nums[mid]}] is sorted");

                if (nums[left] <= target && target < nums[mid])
                {
                    Console.WriteLine($"  Target {target} is in sorted left half, go left");
                    right = mid - 1;
                }
                else
                {
                    Console.WriteLine($"  Target {target} is NOT in sorted left half, go right");
                    left = mid + 1;
                }
            }
            else
            {
                // RIGHT half is sorted
                Console.WriteLine($"  Right half [{nums[mid]}..{nums[right]}] is sorted");

                if (nums[mid] < target && target <= nums[right])
                {
                    Console.WriteLine($"  Target {target} is in sorted right half, go right");
                    left = mid + 1;
                }
                else
                {
                    Console.WriteLine($"  Target {target} is NOT in sorted right half, go left");
                    right = mid - 1;
                }
            }
            Console.WriteLine();
        }

        return -1;
    }

    /// <summary>
    /// EXAMPLE 4: Find Peak Element (LeetCode 162)
    ///
    /// A peak element is greater than its neighbors.
    /// Array may have multiple peaks; return ANY peak.
    ///
    /// KEY INSIGHT: Binary search by comparing with neighbor
    /// ────────────────────────────────────────────────────
    /// If nums[mid] < nums[mid + 1], peak is on the RIGHT
    /// (because we're going uphill, so there must be a peak ahead)
    ///
    /// If nums[mid] >= nums[mid + 1], peak is on the LEFT (or at mid)
    /// (because we're at a peak or going downhill from left)
    /// </summary>
    private static void FindPeakExample()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│ EXAMPLE 4: Find Peak Element (LeetCode 162)                 │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        int[] nums = { 1, 2, 1, 3, 5, 6, 4 };

        Console.WriteLine($"Array: [{string.Join(", ", nums)}]");
        Console.WriteLine("Visual:");
        Console.WriteLine("         6    ");
        Console.WriteLine("       5 │    ");
        Console.WriteLine("     3 │ │  4 ");
        Console.WriteLine("   2 │ │ │  │ ");
        Console.WriteLine(" 1 │ 1 │ │  │ ");
        Console.WriteLine(" │ │ │ │ │  │ ");
        Console.WriteLine(" 0 1 2 3 4  5 6 (index)");
        Console.WriteLine();

        int peak = FindPeakElement(nums);
        Console.WriteLine($"\nPeak element at index: {peak} (value = {nums[peak]})\n");
    }

    private static int FindPeakElement(int[] nums)
    {
        int left = 0, right = nums.Length - 1;

        Console.WriteLine("Step-by-step walkthrough:");
        Console.WriteLine("─────────────────────────────────────────────────────────────");
        Console.WriteLine("If mid < mid+1: going uphill, peak must be on right");
        Console.WriteLine("If mid >= mid+1: at peak or going down, peak is on left or at mid\n");

        while (left < right) // Note: left < right, not left <= right
        {
            int mid = left + (right - left) / 2;

            Console.WriteLine($"left={left}, right={right}, mid={mid}");
            Console.WriteLine($"nums[mid]={nums[mid]}, nums[mid+1]={nums[mid + 1]}");

            if (nums[mid] < nums[mid + 1])
            {
                Console.WriteLine($"  Going uphill! Peak is on the right.");
                left = mid + 1;
            }
            else
            {
                Console.WriteLine($"  At peak or going downhill. Peak is at mid or left.");
                right = mid;
            }
            Console.WriteLine();
        }

        Console.WriteLine($"Loop ended with left=right={left}. This is the peak!");
        return left;
    }

    /// <summary>
    /// EXAMPLE 5: Koko Eating Bananas (LeetCode 875) - Binary Search on Answer
    ///
    /// Koko has piles of bananas. She can eat k bananas per hour.
    /// Each hour, she picks a pile and eats k bananas (or entire pile if < k).
    /// Find the minimum k to finish all bananas in h hours.
    ///
    /// KEY INSIGHT: Binary Search on the ANSWER (k)
    /// ────────────────────────────────────────────
    /// The answer k is in range [1, max(piles)].
    /// For any k, we can calculate hours needed.
    /// If hours <= h, k works! But maybe smaller k also works → search left
    /// If hours > h, k is too slow → search right
    ///
    /// This pattern applies to many "minimize/maximize" problems!
    /// </summary>
    private static void KokoEatingBananasExample()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│ EXAMPLE 5: Koko Eating Bananas (LeetCode 875)               │");
        Console.WriteLine("│ Pattern: Binary Search on Answer                            │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        int[] piles = { 3, 6, 7, 11 };
        int h = 8;

        Console.WriteLine($"Banana piles: [{string.Join(", ", piles)}]");
        Console.WriteLine($"Hours available: {h}");
        Console.WriteLine("Find minimum eating speed k\n");

        int k = MinEatingSpeed(piles, h);
        Console.WriteLine($"\nMinimum eating speed: {k} bananas/hour\n");
    }

    private static int MinEatingSpeed(int[] piles, int h)
    {
        // Binary search bounds
        int left = 1;                        // Minimum possible speed
        int right = piles.Max();             // Maximum possible speed

        Console.WriteLine("Step-by-step walkthrough:");
        Console.WriteLine("─────────────────────────────────────────────────────────────");
        Console.WriteLine($"Search range for k: [{left}, {right}]");
        Console.WriteLine("For each k, calculate hours needed. Binary search for minimum k.\n");

        int result = right;

        while (left <= right)
        {
            int mid = left + (right - left) / 2;

            Console.WriteLine($"Trying k = {mid}:");

            // Calculate hours needed with this speed
            long hoursNeeded = 0;
            foreach (int pile in piles)
            {
                // Ceiling division: (pile + mid - 1) / mid
                hoursNeeded += (pile + mid - 1) / mid;
            }

            Console.WriteLine($"  Hours needed: {hoursNeeded}");

            if (hoursNeeded <= h)
            {
                Console.WriteLine($"  {hoursNeeded} <= {h}: Can finish! Try slower speed (search left)");
                result = mid;
                right = mid - 1;
            }
            else
            {
                Console.WriteLine($"  {hoursNeeded} > {h}: Too slow! Need faster speed (search right)");
                left = mid + 1;
            }
            Console.WriteLine();
        }

        return result;
    }
}
