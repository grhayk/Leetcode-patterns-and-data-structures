namespace LeetCodePatterns.Patterns;

/// <summary>
/// ╔══════════════════════════════════════════════════════════════════════════════╗
/// ║                          QUICK SELECT ALGORITHM                               ║
/// ╠══════════════════════════════════════════════════════════════════════════════╣
/// ║  WHAT IS IT?                                                                  ║
/// ║  -----------                                                                  ║
/// ║  Quick Select is a selection algorithm to find the k-th smallest/largest     ║
/// ║  element. It's based on the partition scheme of QuickSort, but only          ║
/// ║  recurses into ONE half instead of both.                                     ║
/// ║                                                                              ║
/// ║  HOW IT WORKS                                                                ║
/// ║  ────────────                                                                ║
/// ║  1. Choose a pivot element                                                   ║
/// ║  2. Partition: move smaller elements left, larger elements right             ║
/// ║  3. The pivot ends up at its final sorted position                           ║
/// ║  4. If pivot position == k, we found our answer!                             ║
/// ║  5. If pivot position > k, search left half                                  ║
/// ║  6. If pivot position < k, search right half                                 ║
/// ║                                                                              ║
/// ║  KEY INSIGHT                                                                 ║
/// ║  ───────────                                                                 ║
/// ║  Unlike QuickSort which processes both halves, Quick Select only goes        ║
/// ║  into ONE half. This makes average case O(n) instead of O(n log n).          ║
/// ║                                                                              ║
/// ║  TIME COMPLEXITY                                                             ║
/// ║  ───────────────                                                             ║
/// ║  • Average: O(n) - each partition reduces problem by half                    ║
/// ║  • Worst: O(n²) - if pivot is always the smallest/largest                    ║
/// ║  • Can be improved to guaranteed O(n) with "median of medians" pivot         ║
/// ║                                                                              ║
/// ║  SPACE COMPLEXITY: O(1) for iterative, O(log n) for recursive                ║
/// ║                                                                              ║
/// ║  WHEN TO USE IT?                                                             ║
/// ║  ────────────────                                                            ║
/// ║  • Find kth largest/smallest element                                         ║
/// ║  • When you don't need the full sorted array                                 ║
/// ║  • Better than heap when you only need to find once (not streaming)          ║
/// ║                                                                              ║
/// ║  COMPARISON WITH HEAP:                                                       ║
/// ║  ─────────────────────                                                       ║
/// ║  • Heap: O(n log k) - better when k is small relative to n                   ║
/// ║  • Quick Select: O(n) average - better for one-time queries                  ║
/// ║  • Heap: Useful for streaming data                                           ║
/// ║  • Quick Select: Modifies the array in-place                                 ║
/// ║                                                                              ║
/// ║  COMMON PROBLEMS                                                             ║
/// ║  ───────────────                                                             ║
/// ║  • LeetCode 215: Kth Largest Element (can use Quick Select or Heap)          ║
/// ║  • LeetCode 973: K Closest Points (variation)                                ║
/// ╚══════════════════════════════════════════════════════════════════════════════╝
/// </summary>
public class QuickSelect
{
    public static void Run()
    {
        Console.WriteLine("═══════════════════════════════════════════════════════════════");
        Console.WriteLine("                    QUICK SELECT ALGORITHM");
        Console.WriteLine("═══════════════════════════════════════════════════════════════\n");

        // Example 1: Understanding Partition
        PartitionExample();

        // Example 2: Kth Largest Element Using Quick Select
        KthLargestExample();

        // Example 3: Kth Smallest Element
        KthSmallestExample();
    }

    /// <summary>
    /// EXAMPLE 1: Understanding Partition (The Core of Quick Select)
    ///
    /// Partition rearranges the array so that:
    /// • All elements less than pivot are on the left
    /// • All elements greater than pivot are on the right
    /// • Pivot is at its final sorted position
    ///
    /// This is the same partition used in QuickSort!
    ///
    /// Example: [3, 6, 2, 7, 5, 1, 4], pivot = 4 (last element)
    ///
    /// Using Lomuto partition scheme:
    /// - i tracks the boundary of "smaller than pivot" region
    /// - j scans through the array
    ///
    /// Initial:  [3, 6, 2, 7, 5, 1, 4]
    ///            i  j
    /// 3 < 4:    [3, 6, 2, 7, 5, 1, 4]  swap with self, i++
    ///               i  j
    /// 6 > 4:    [3, 6, 2, 7, 5, 1, 4]  no swap, just move j
    ///               i     j
    /// 2 < 4:    [3, 2, 6, 7, 5, 1, 4]  swap 6 and 2, i++
    ///                  i     j
    /// 7 > 4:    [3, 2, 6, 7, 5, 1, 4]  no swap
    ///                  i        j
    /// 5 > 4:    [3, 2, 6, 7, 5, 1, 4]  no swap
    ///                  i           j
    /// 1 < 4:    [3, 2, 1, 7, 5, 6, 4]  swap 6 and 1, i++
    ///                     i
    /// Final:    [3, 2, 1, 4, 5, 6, 7]  swap pivot (4) with nums[i]
    ///                     ^
    ///                     pivot at index 3
    /// </summary>
    private static void PartitionExample()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│ EXAMPLE 1: Understanding the Partition Operation            │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        int[] nums = { 3, 6, 2, 7, 5, 1, 4 };
        Console.WriteLine($"Original array: [{string.Join(", ", nums)}]");
        Console.WriteLine($"Pivot: {nums[^1]} (last element)\n");

        int pivotIndex = PartitionWithExplanation(nums, 0, nums.Length - 1);

        Console.WriteLine($"\nAfter partition: [{string.Join(", ", nums)}]");
        Console.WriteLine($"Pivot index: {pivotIndex}");
        Console.WriteLine($"Left of pivot (< {nums[pivotIndex]}): [{string.Join(", ", nums.Take(pivotIndex))}]");
        Console.WriteLine($"Right of pivot (> {nums[pivotIndex]}): [{string.Join(", ", nums.Skip(pivotIndex + 1))}]\n");
    }

    private static int PartitionWithExplanation(int[] nums, int left, int right)
    {
        int pivot = nums[right]; // Choose rightmost as pivot
        int i = left; // Boundary for elements smaller than pivot

        Console.WriteLine("Step-by-step partition (Lomuto scheme):");
        Console.WriteLine("─────────────────────────────────────────────────────────────");
        Console.WriteLine($"Pivot = {pivot}");
        Console.WriteLine($"i starts at {left} (boundary of 'smaller than pivot' region)\n");

        for (int j = left; j < right; j++)
        {
            Console.WriteLine($"j={j}: nums[{j}]={nums[j]} vs pivot={pivot}");

            if (nums[j] < pivot)
            {
                Console.WriteLine($"  {nums[j]} < {pivot}: swap nums[{i}]={nums[i]} with nums[{j}]={nums[j]}, i++");
                (nums[i], nums[j]) = (nums[j], nums[i]);
                i++;
            }
            else
            {
                Console.WriteLine($"  {nums[j]} >= {pivot}: no swap");
            }

            Console.WriteLine($"  Array: [{string.Join(", ", nums)}], i={i}\n");
        }

        // Place pivot at its final position
        Console.WriteLine($"Finally, swap pivot nums[{right}]={nums[right]} with nums[{i}]={nums[i]}");
        (nums[i], nums[right]) = (nums[right], nums[i]);

        return i;
    }

    /// <summary>
    /// EXAMPLE 2: Kth Largest Element Using Quick Select (LeetCode 215)
    ///
    /// APPROACH:
    /// ─────────
    /// • Kth largest = (n - k)th smallest in 0-indexed
    /// • After partition, if pivot index == n - k, we found it!
    /// • Otherwise, search the appropriate half
    ///
    /// Example: [3, 2, 1, 5, 6, 4], k = 2 (find 2nd largest)
    /// n - k = 6 - 2 = 4 (we need element at index 4 in sorted array)
    /// Sorted: [1, 2, 3, 4, 5, 6]
    ///          0  1  2  3  4  5
    /// Index 4 = 5 (which is the 2nd largest!)
    /// </summary>
    private static void KthLargestExample()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│ EXAMPLE 2: Kth Largest Element - Quick Select               │");
        Console.WriteLine("│ Time: O(n) average, Space: O(1)                             │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        int[] nums = { 3, 2, 1, 5, 6, 4 };
        int k = 2;

        Console.WriteLine($"Array: [{string.Join(", ", nums)}]");
        Console.WriteLine($"Find the {k}th largest element");
        Console.WriteLine($"Note: {k}th largest = element at index {nums.Length - k} in sorted array\n");

        int result = FindKthLargest(nums, k);
        Console.WriteLine($"\n{k}th largest element: {result}\n");
    }

    private static int FindKthLargest(int[] nums, int k)
    {
        // Kth largest = element at index (n - k) when sorted
        int targetIndex = nums.Length - k;

        Console.WriteLine("Step-by-step Quick Select:");
        Console.WriteLine("─────────────────────────────────────────────────────────────\n");

        int left = 0, right = nums.Length - 1;
        int iteration = 0;

        while (left <= right)
        {
            iteration++;
            Console.WriteLine($"Iteration {iteration}:");
            Console.WriteLine($"  Searching in range [{left}, {right}]");
            Console.WriteLine($"  Current array slice: [{string.Join(", ", nums.Skip(left).Take(right - left + 1))}]");

            int pivotIndex = Partition(nums, left, right);

            Console.WriteLine($"  After partition: [{string.Join(", ", nums)}]");
            Console.WriteLine($"  Pivot at index {pivotIndex} (value {nums[pivotIndex]})");
            Console.WriteLine($"  Target index: {targetIndex}");

            if (pivotIndex == targetIndex)
            {
                Console.WriteLine($"  Found! Pivot index matches target index!");
                return nums[pivotIndex];
            }
            else if (pivotIndex < targetIndex)
            {
                Console.WriteLine($"  Pivot index {pivotIndex} < target {targetIndex}: search RIGHT half\n");
                left = pivotIndex + 1;
            }
            else
            {
                Console.WriteLine($"  Pivot index {pivotIndex} > target {targetIndex}: search LEFT half\n");
                right = pivotIndex - 1;
            }
        }

        return nums[left];
    }

    private static int Partition(int[] nums, int left, int right)
    {
        // Optimization: random pivot to avoid worst case
        int randomIndex = new Random().Next(left, right + 1);
        (nums[randomIndex], nums[right]) = (nums[right], nums[randomIndex]);

        int pivot = nums[right];
        int i = left;

        for (int j = left; j < right; j++)
        {
            if (nums[j] < pivot)
            {
                (nums[i], nums[j]) = (nums[j], nums[i]);
                i++;
            }
        }

        (nums[i], nums[right]) = (nums[right], nums[i]);
        return i;
    }

    /// <summary>
    /// EXAMPLE 3: Kth Smallest Element
    ///
    /// Similar to kth largest, but we look for index k-1 (0-indexed).
    /// </summary>
    private static void KthSmallestExample()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│ EXAMPLE 3: Kth Smallest Element                             │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        int[] nums = { 7, 10, 4, 3, 20, 15 };
        int k = 3;

        Console.WriteLine($"Array: [{string.Join(", ", nums)}]");
        Console.WriteLine($"Find the {k}th smallest element\n");

        Console.WriteLine($"Sorted array would be: [{string.Join(", ", nums.OrderBy(x => x))}]");
        Console.WriteLine($"3rd smallest = element at index 2 = 7\n");

        int result = FindKthSmallest(nums, k);
        Console.WriteLine($"\n{k}th smallest element: {result}\n");
    }

    private static int FindKthSmallest(int[] nums, int k)
    {
        // Kth smallest = element at index (k - 1) when sorted
        int targetIndex = k - 1;

        Console.WriteLine($"Looking for element at index {targetIndex} (0-indexed)");
        Console.WriteLine("─────────────────────────────────────────────────────────────\n");

        int left = 0, right = nums.Length - 1;

        while (left <= right)
        {
            int pivotIndex = Partition(nums, left, right);

            Console.WriteLine($"Partition result: pivot at index {pivotIndex} (value {nums[pivotIndex]})");
            Console.WriteLine($"Array: [{string.Join(", ", nums)}]");

            if (pivotIndex == targetIndex)
            {
                Console.WriteLine($"Found at index {pivotIndex}!");
                return nums[pivotIndex];
            }
            else if (pivotIndex < targetIndex)
            {
                Console.WriteLine($"Search right half (index > {pivotIndex})\n");
                left = pivotIndex + 1;
            }
            else
            {
                Console.WriteLine($"Search left half (index < {pivotIndex})\n");
                right = pivotIndex - 1;
            }
        }

        return nums[left];
    }
}
