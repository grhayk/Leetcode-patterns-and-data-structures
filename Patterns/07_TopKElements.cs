namespace LeetCodePatterns.Patterns;

/// <summary>
/// ╔══════════════════════════════════════════════════════════════════════════════╗
/// ║                          TOP K ELEMENTS PATTERN                               ║
/// ╠══════════════════════════════════════════════════════════════════════════════╣
/// ║  WHAT IS IT?                                                                  ║
/// ║  -----------                                                                  ║
/// ║  Finding the K largest/smallest elements, K most frequent, K closest, etc.   ║
/// ║  using a Heap (Priority Queue) data structure.                               ║
/// ║                                                                              ║
/// ║  KEY DATA STRUCTURE: HEAP                                                    ║
/// ║  ─────────────────────────                                                   ║
/// ║  • Min-Heap: Smallest element at root                                        ║
/// ║  • Max-Heap: Largest element at root                                         ║
/// ║  • Operations: Insert O(log n), Extract O(log n), Peek O(1)                  ║
/// ║                                                                              ║
/// ║  STRATEGY FOR TOP K:                                                         ║
/// ║  ────────────────────                                                        ║
/// ║  • For K largest: Use MIN-heap of size K                                     ║
/// ║    - Keep only K largest, smallest among them at root                        ║
/// ║    - If new element > root, replace root                                     ║
/// ║                                                                              ║
/// ║  • For K smallest: Use MAX-heap of size K                                    ║
/// ║    - Keep only K smallest, largest among them at root                        ║
/// ║    - If new element < root, replace root                                     ║
/// ║                                                                              ║
/// ║  WHY THIS WORKS:                                                             ║
/// ║  ────────────────                                                            ║
/// ║  The heap acts as a "gatekeeper" - it keeps the K "best" elements.           ║
/// ║  Time: O(n log k) which is better than sorting O(n log n) when k << n        ║
/// ║                                                                              ║
/// ║  WHEN TO USE IT?                                                             ║
/// ║  ────────────────                                                            ║
/// ║  • "Find K largest/smallest elements"                                        ║
/// ║  • "Find K most frequent elements"                                           ║
/// ║  • "Find K closest points"                                                   ║
/// ║  • Any problem asking for "Top K" of something                               ║
/// ║                                                                              ║
/// ║  COMMON PROBLEMS                                                             ║
/// ║  ───────────────                                                             ║
/// ║  • LeetCode 215: Kth Largest Element in Array                                ║
/// ║  • LeetCode 347: Top K Frequent Elements                                     ║
/// ║  • LeetCode 973: K Closest Points to Origin                                  ║
/// ║  • LeetCode 692: Top K Frequent Words                                        ║
/// ║  • LeetCode 295: Find Median from Data Stream (two heaps)                    ║
/// ╚══════════════════════════════════════════════════════════════════════════════╝
/// </summary>
public class TopKElements
{
    public static void Run()
    {
        Console.WriteLine("═══════════════════════════════════════════════════════════════");
        Console.WriteLine("                    TOP K ELEMENTS PATTERN");
        Console.WriteLine("═══════════════════════════════════════════════════════════════\n");

        // Example 1: Kth Largest Element
        KthLargestExample();

        // Example 2: Top K Frequent Elements
        TopKFrequentExample();

        // Example 3: K Closest Points
        KClosestPointsExample();

        // Example 4: Find Median from Data Stream (Two Heaps)
        MedianFinderExample();
    }

    /// <summary>
    /// EXAMPLE 1: Kth Largest Element in an Array (LeetCode 215)
    ///
    /// Find the kth largest element (not kth distinct).
    ///
    /// APPROACH: Min-Heap of size K
    /// ─────────────────────────────
    /// • Maintain a min-heap of the K largest elements seen so far
    /// • The root of the heap is the Kth largest
    ///
    /// Why min-heap for largest? Because we want to quickly identify and
    /// remove the smallest among our K candidates.
    ///
    /// Example: [3, 2, 1, 5, 6, 4], k = 2
    /// Process 3: heap = [3]
    /// Process 2: heap = [2, 3]         (size = k)
    /// Process 1: 1 < 2 (root), skip
    /// Process 5: 5 > 2, remove 2, add 5: heap = [3, 5]
    /// Process 6: 6 > 3, remove 3, add 6: heap = [5, 6]
    /// Process 4: 4 < 5, skip
    /// Answer: heap root = 5 (2nd largest)
    /// </summary>
    private static void KthLargestExample()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│ EXAMPLE 1: Kth Largest Element (LeetCode 215)               │");
        Console.WriteLine("│ Pattern: Min-Heap of size K                                 │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        int[] nums = { 3, 2, 1, 5, 6, 4 };
        int k = 2;

        Console.WriteLine($"Array: [{string.Join(", ", nums)}]");
        Console.WriteLine($"Find the {k}th largest element\n");

        int result = FindKthLargest(nums, k);
        Console.WriteLine($"\n{k}th largest element: {result}\n");
    }

    private static int FindKthLargest(int[] nums, int k)
    {
        Console.WriteLine("Step-by-step walkthrough:");
        Console.WriteLine("─────────────────────────────────────────────────────────────");
        Console.WriteLine("Using a MIN-heap of size K to keep K largest elements\n");

        // PriorityQueue in C# is a min-heap by default
        var minHeap = new PriorityQueue<int, int>();

        foreach (int num in nums)
        {
            Console.WriteLine($"Processing {num}:");

            if (minHeap.Count < k)
            {
                // Heap not full yet, add directly
                minHeap.Enqueue(num, num);
                Console.WriteLine($"  Heap not full, add {num}");
            }
            else
            {
                // Heap is full, check if num should be in top K
                int smallest = minHeap.Peek();
                Console.WriteLine($"  Heap full. Current root (smallest in top K): {smallest}");

                if (num > smallest)
                {
                    minHeap.Dequeue();
                    minHeap.Enqueue(num, num);
                    Console.WriteLine($"  {num} > {smallest}, replace root with {num}");
                }
                else
                {
                    Console.WriteLine($"  {num} <= {smallest}, skip");
                }
            }

            // Show heap contents (for educational purposes)
            var heapCopy = new List<int>();
            var tempHeap = new PriorityQueue<int, int>();
            while (minHeap.Count > 0)
            {
                var item = minHeap.Dequeue();
                heapCopy.Add(item);
                tempHeap.Enqueue(item, item);
            }
            while (tempHeap.Count > 0)
            {
                var item = tempHeap.Dequeue();
                minHeap.Enqueue(item, item);
            }
            Console.WriteLine($"  Heap contents: [{string.Join(", ", heapCopy.OrderBy(x => x))}]\n");
        }

        Console.WriteLine($"Final heap root (Kth largest): {minHeap.Peek()}");
        return minHeap.Peek();
    }

    /// <summary>
    /// EXAMPLE 2: Top K Frequent Elements (LeetCode 347)
    ///
    /// Given an array, return the k most frequent elements.
    ///
    /// APPROACH: Count frequencies + Min-Heap
    /// ───────────────────────────────────────
    /// 1. Count frequency of each element using HashMap
    /// 2. Use min-heap of size K based on frequency
    /// 3. The heap contains the K most frequent elements
    /// </summary>
    private static void TopKFrequentExample()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│ EXAMPLE 2: Top K Frequent Elements (LeetCode 347)           │");
        Console.WriteLine("│ Pattern: Frequency Count + Min-Heap                         │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        int[] nums = { 1, 1, 1, 2, 2, 3 };
        int k = 2;

        Console.WriteLine($"Array: [{string.Join(", ", nums)}]");
        Console.WriteLine($"Find the {k} most frequent elements\n");

        int[] result = TopKFrequent(nums, k);
        Console.WriteLine($"\nTop {k} frequent elements: [{string.Join(", ", result)}]\n");
    }

    private static int[] TopKFrequent(int[] nums, int k)
    {
        Console.WriteLine("Step-by-step walkthrough:");
        Console.WriteLine("─────────────────────────────────────────────────────────────\n");

        // Step 1: Count frequencies
        Console.WriteLine("STEP 1: Count frequencies");
        var frequency = new Dictionary<int, int>();
        foreach (int num in nums)
        {
            frequency.TryGetValue(num, out int count);
            frequency[num] = count + 1;
        }

        foreach (var kvp in frequency)
        {
            Console.WriteLine($"  {kvp.Key} appears {kvp.Value} time(s)");
        }
        Console.WriteLine();

        // Step 2: Use min-heap of size K based on frequency
        Console.WriteLine("STEP 2: Build min-heap of size K (by frequency)");

        // PriorityQueue<element, frequency>
        var minHeap = new PriorityQueue<int, int>();

        foreach (var kvp in frequency)
        {
            int element = kvp.Key;
            int freq = kvp.Value;

            Console.WriteLine($"  Processing element {element} (freq={freq}):");

            if (minHeap.Count < k)
            {
                minHeap.Enqueue(element, freq);
                Console.WriteLine($"    Heap not full, add {element}");
            }
            else
            {
                // Check if this element is more frequent than the least frequent in heap
                minHeap.TryPeek(out int leastFreqElement, out int leastFreq);
                Console.WriteLine($"    Heap full. Least frequent in heap: {leastFreqElement} (freq={leastFreq})");

                if (freq > leastFreq)
                {
                    minHeap.Dequeue();
                    minHeap.Enqueue(element, freq);
                    Console.WriteLine($"    {freq} > {leastFreq}, replace with {element}");
                }
                else
                {
                    Console.WriteLine($"    {freq} <= {leastFreq}, skip");
                }
            }
        }

        // Extract results
        var result = new int[k];
        for (int i = k - 1; i >= 0; i--)
        {
            result[i] = minHeap.Dequeue();
        }

        return result;
    }

    /// <summary>
    /// EXAMPLE 3: K Closest Points to Origin (LeetCode 973)
    ///
    /// Given points on a plane, find k points closest to origin (0, 0).
    ///
    /// APPROACH: Max-Heap of size K (by distance)
    /// ──────────────────────────────────────────
    /// For "K smallest" problems, use a MAX-heap of size K.
    /// The root is the largest among K smallest (the "boundary").
    ///
    /// Note: We can use squared distance to avoid sqrt calculation.
    /// </summary>
    private static void KClosestPointsExample()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│ EXAMPLE 3: K Closest Points to Origin (LeetCode 973)        │");
        Console.WriteLine("│ Pattern: Max-Heap of size K (for K smallest)                │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        int[][] points = { new[] { 1, 3 }, new[] { -2, 2 }, new[] { 5, 8 }, new[] { 0, 1 } };
        int k = 2;

        Console.WriteLine("Points:");
        foreach (var p in points)
        {
            double dist = Math.Sqrt(p[0] * p[0] + p[1] * p[1]);
            Console.WriteLine($"  ({p[0]}, {p[1]}) - distance from origin: {dist:F2}");
        }
        Console.WriteLine($"\nFind {k} closest points to origin\n");

        int[][] result = KClosest(points, k);
        Console.WriteLine($"\n{k} closest points:");
        foreach (var p in result)
        {
            Console.WriteLine($"  ({p[0]}, {p[1]})");
        }
        Console.WriteLine();
    }

    private static int[][] KClosest(int[][] points, int k)
    {
        Console.WriteLine("Step-by-step walkthrough:");
        Console.WriteLine("─────────────────────────────────────────────────────────────");
        Console.WriteLine("Using MAX-heap of size K (for K smallest distances)");
        Console.WriteLine("Using squared distance to avoid sqrt calculation\n");

        // Max-heap: negate distance to simulate max-heap with C#'s min-heap
        var maxHeap = new PriorityQueue<int[], int>();

        for (int i = 0; i < points.Length; i++)
        {
            int[] point = points[i];
            int distSquared = point[0] * point[0] + point[1] * point[1];

            Console.WriteLine($"Processing ({point[0]}, {point[1]}), dist² = {distSquared}:");

            if (maxHeap.Count < k)
            {
                maxHeap.Enqueue(point, -distSquared); // Negate for max-heap behavior
                Console.WriteLine($"  Heap not full, add point");
            }
            else
            {
                // Check if this point is closer than the farthest in heap
                maxHeap.TryPeek(out int[] farthestPoint, out int negFarthestDist);
                int farthestDist = -negFarthestDist;

                Console.WriteLine($"  Heap full. Farthest in heap: ({farthestPoint[0]}, {farthestPoint[1]}), dist² = {farthestDist}");

                if (distSquared < farthestDist)
                {
                    maxHeap.Dequeue();
                    maxHeap.Enqueue(point, -distSquared);
                    Console.WriteLine($"  {distSquared} < {farthestDist}, replace");
                }
                else
                {
                    Console.WriteLine($"  {distSquared} >= {farthestDist}, skip");
                }
            }
        }

        // Extract results
        var result = new int[k][];
        for (int i = 0; i < k; i++)
        {
            result[i] = maxHeap.Dequeue();
        }

        return result;
    }

    /// <summary>
    /// EXAMPLE 4: Find Median from Data Stream (LeetCode 295) - HARD
    ///
    /// Design a data structure that supports adding numbers and finding median.
    ///
    /// APPROACH: Two Heaps
    /// ───────────────────
    /// • Max-Heap for the smaller half of numbers
    /// • Min-Heap for the larger half of numbers
    /// • Balance so they differ by at most 1 in size
    ///
    /// The median is:
    /// • If equal size: average of both heap roots
    /// • If unequal: root of the larger heap
    ///
    ///         Max-Heap          Min-Heap
    ///         (small half)      (large half)
    ///            [3]               [5]
    ///           /   \             /   \
    ///         [2]   [1]         [7]   [8]
    ///
    /// Max of small half: 3    Min of large half: 5
    /// Median = (3 + 5) / 2 = 4
    /// </summary>
    private static void MedianFinderExample()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│ EXAMPLE 4: Find Median from Data Stream (LC 295) - HARD     │");
        Console.WriteLine("│ Pattern: Two Heaps (Max-Heap + Min-Heap)                    │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        Console.WriteLine("This pattern uses TWO heaps:");
        Console.WriteLine("• Max-Heap: stores the SMALLER half of numbers");
        Console.WriteLine("• Min-Heap: stores the LARGER half of numbers");
        Console.WriteLine("• The median is at the boundary between them!\n");

        var medianFinder = new MedianFinder();

        int[] numbers = { 2, 3, 4 };
        foreach (int num in numbers)
        {
            Console.WriteLine($"─────────────────────────────────────────────────────────────");
            Console.WriteLine($"Adding number: {num}");
            medianFinder.AddNum(num);
            double median = medianFinder.FindMedian();
            Console.WriteLine($"Current median: {median}\n");
        }
    }

    private class MedianFinder
    {
        // Max-heap for smaller half (negate values to simulate max-heap)
        private readonly PriorityQueue<int, int> _maxHeap = new();

        // Min-heap for larger half
        private readonly PriorityQueue<int, int> _minHeap = new();

        public void AddNum(int num)
        {
            Console.WriteLine($"\n  Step 1: Decide which heap to add to");

            // Always add to max-heap first
            _maxHeap.Enqueue(num, -num);
            Console.WriteLine($"    Add {num} to max-heap (small half)");

            // Move largest from max-heap to min-heap
            int largest = _maxHeap.Dequeue();
            _minHeap.Enqueue(largest, largest);
            Console.WriteLine($"    Move {largest} (largest of small half) to min-heap");

            // Balance: max-heap should have same or one more element than min-heap
            if (_maxHeap.Count < _minHeap.Count)
            {
                int smallest = _minHeap.Dequeue();
                _maxHeap.Enqueue(smallest, -smallest);
                Console.WriteLine($"    Rebalance: Move {smallest} back to max-heap");
            }

            Console.WriteLine($"\n  Current state:");
            Console.WriteLine($"    Max-heap (small half): {_maxHeap.Count} elements, top = {(_maxHeap.Count > 0 ? (-_maxHeap.Peek()).ToString() : "empty")}");
            Console.WriteLine($"    Min-heap (large half): {_minHeap.Count} elements, top = {(_minHeap.Count > 0 ? _minHeap.Peek().ToString() : "empty")}");
        }

        public double FindMedian()
        {
            if (_maxHeap.Count > _minHeap.Count)
            {
                // Odd total: median is max-heap root
                _maxHeap.TryPeek(out int val, out _);
                return -val;
            }
            else
            {
                // Even total: median is average of both roots
                _maxHeap.TryPeek(out int maxVal, out _);
                _minHeap.TryPeek(out int minVal, out _);
                return (-maxVal + minVal) / 2.0;
            }
        }
    }
}
