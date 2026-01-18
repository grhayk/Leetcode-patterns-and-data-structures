namespace LeetCodePatterns.Patterns;

/// <summary>
/// ╔══════════════════════════════════════════════════════════════════════════════╗
/// ║                       OVERLAPPING INTERVALS PATTERN                           ║
/// ╠══════════════════════════════════════════════════════════════════════════════╣
/// ║  WHAT IS IT?                                                                  ║
/// ║  -----------                                                                  ║
/// ║  Problems involving intervals (pairs of start/end times) where we need       ║
/// ║  to merge overlapping ones, find conflicts, or count overlaps.               ║
/// ║                                                                              ║
/// ║  KEY TECHNIQUES                                                              ║
/// ║  ──────────────                                                              ║
/// ║  1. SORT BY START TIME: Essential first step for most interval problems      ║
/// ║                                                                              ║
/// ║  2. OVERLAP CHECK: Two intervals [a,b] and [c,d] overlap if:                 ║
/// ║     - a <= d AND c <= b  (general formula)                                   ║
/// ║     - Or simply: they overlap if one starts before the other ends            ║
/// ║                                                                              ║
/// ║  3. MERGE: When overlapping, new interval is:                                ║
/// ║     - Start: min(a, c)                                                       ║
/// ║     - End: max(b, d)                                                         ║
/// ║                                                                              ║
/// ║  WHEN TO USE IT?                                                             ║
/// ║  ────────────────                                                            ║
/// ║  • Merge overlapping intervals                                               ║
/// ║  • Insert a new interval into sorted list                                    ║
/// ║  • Find meeting room requirements                                            ║
/// ║  • Check for schedule conflicts                                              ║
/// ║  • Find free time slots                                                      ║
/// ║                                                                              ║
/// ║  TIME COMPLEXITY: Usually O(n log n) due to sorting                          ║
/// ║  SPACE COMPLEXITY: O(n) for result storage                                   ║
/// ║                                                                              ║
/// ║  COMMON PROBLEMS                                                             ║
/// ║  ───────────────                                                             ║
/// ║  • LeetCode 56: Merge Intervals                                              ║
/// ║  • LeetCode 57: Insert Interval                                              ║
/// ║  • LeetCode 252: Meeting Rooms (check for conflicts)                         ║
/// ║  • LeetCode 253: Meeting Rooms II (min rooms needed)                         ║
/// ║  • LeetCode 986: Interval List Intersections                                 ║
/// ╚══════════════════════════════════════════════════════════════════════════════╝
/// </summary>
public class OverlappingIntervals
{
    public static void Run()
    {
        Console.WriteLine("═══════════════════════════════════════════════════════════════");
        Console.WriteLine("                 OVERLAPPING INTERVALS PATTERN");
        Console.WriteLine("═══════════════════════════════════════════════════════════════\n");

        // Example 1: Merge Intervals
        MergeIntervalsExample();

        // Example 2: Insert Interval
        InsertIntervalExample();

        // Example 3: Meeting Rooms (Check for Conflicts)
        MeetingRoomsExample();

        // Example 4: Meeting Rooms II (Min Rooms Needed)
        MeetingRoomsIIExample();
    }

    /// <summary>
    /// EXAMPLE 1: Merge Intervals (LeetCode 56)
    ///
    /// Given a collection of intervals, merge all overlapping intervals.
    ///
    /// APPROACH:
    /// ─────────
    /// 1. Sort intervals by start time
    /// 2. For each interval:
    ///    - If it overlaps with previous, merge them
    ///    - Otherwise, add it as a new interval
    ///
    /// Example: [[1,3],[2,6],[8,10],[15,18]]
    ///
    /// Sorted (already sorted):
    /// [1,3] - add to result
    /// [2,6] - overlaps with [1,3] (2 <= 3), merge to [1,6]
    /// [8,10] - no overlap with [1,6], add new
    /// [15,18] - no overlap with [8,10], add new
    ///
    /// Result: [[1,6],[8,10],[15,18]]
    /// </summary>
    private static void MergeIntervalsExample()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│ EXAMPLE 1: Merge Intervals (LeetCode 56)                    │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        int[][] intervals = { new[] { 1, 3 }, new[] { 2, 6 }, new[] { 8, 10 }, new[] { 15, 18 } };

        Console.WriteLine("Intervals:");
        PrintIntervals(intervals);
        Console.WriteLine();

        // Visual timeline
        Console.WriteLine("Timeline visualization:");
        Console.WriteLine("0    5    10   15   20");
        Console.WriteLine("├────┼────┼────┼────┤");
        Console.WriteLine("[1──3]");
        Console.WriteLine("  [2────6]");
        Console.WriteLine("        [8─10]");
        Console.WriteLine("              [15─18]");
        Console.WriteLine();

        int[][] result = Merge(intervals);

        Console.WriteLine("\nMerged intervals:");
        PrintIntervals(result);
        Console.WriteLine();
    }

    private static int[][] Merge(int[][] intervals)
    {
        if (intervals.Length <= 1) return intervals;

        Console.WriteLine("Step-by-step walkthrough:");
        Console.WriteLine("─────────────────────────────────────────────────────────────\n");

        // Step 1: Sort by start time
        Array.Sort(intervals, (a, b) => a[0].CompareTo(b[0]));
        Console.WriteLine("After sorting by start time:");
        PrintIntervals(intervals);
        Console.WriteLine();

        var result = new List<int[]>();
        result.Add(intervals[0]);
        Console.WriteLine($"Start with first interval: [{intervals[0][0]}, {intervals[0][1]}]\n");

        for (int i = 1; i < intervals.Length; i++)
        {
            int[] current = intervals[i];
            int[] lastMerged = result[^1];

            Console.WriteLine($"Processing [{current[0]}, {current[1]}]:");
            Console.WriteLine($"  Last merged interval: [{lastMerged[0]}, {lastMerged[1]}]");

            // Check overlap: current starts before last ends
            if (current[0] <= lastMerged[1])
            {
                // Overlap! Merge by extending the end
                int newEnd = Math.Max(lastMerged[1], current[1]);
                Console.WriteLine($"  Overlap! (current start {current[0]} <= last end {lastMerged[1]})");
                Console.WriteLine($"  Merge: new end = max({lastMerged[1]}, {current[1]}) = {newEnd}");
                lastMerged[1] = newEnd;
            }
            else
            {
                // No overlap, add as new interval
                Console.WriteLine($"  No overlap (current start {current[0]} > last end {lastMerged[1]})");
                Console.WriteLine($"  Add as new interval");
                result.Add(current);
            }

            Console.WriteLine($"  Result so far: ");
            PrintIntervals(result.ToArray(), "    ");
            Console.WriteLine();
        }

        return result.ToArray();
    }

    /// <summary>
    /// EXAMPLE 2: Insert Interval (LeetCode 57)
    ///
    /// Insert a new interval into a sorted list of non-overlapping intervals.
    /// Merge if necessary.
    ///
    /// APPROACH:
    /// ─────────
    /// 1. Add all intervals that end before new interval starts
    /// 2. Merge all overlapping intervals with the new one
    /// 3. Add all intervals that start after new interval ends
    /// </summary>
    private static void InsertIntervalExample()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│ EXAMPLE 2: Insert Interval (LeetCode 57)                    │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        int[][] intervals = { new[] { 1, 2 }, new[] { 3, 5 }, new[] { 6, 7 }, new[] { 8, 10 }, new[] { 12, 16 } };
        int[] newInterval = { 4, 8 };

        Console.WriteLine("Existing intervals:");
        PrintIntervals(intervals);
        Console.WriteLine($"New interval to insert: [{newInterval[0]}, {newInterval[1]}]\n");

        int[][] result = Insert(intervals, newInterval);

        Console.WriteLine("\nResult after insertion:");
        PrintIntervals(result);
        Console.WriteLine();
    }

    private static int[][] Insert(int[][] intervals, int[] newInterval)
    {
        var result = new List<int[]>();
        int i = 0;
        int n = intervals.Length;

        Console.WriteLine("Step-by-step walkthrough:");
        Console.WriteLine("─────────────────────────────────────────────────────────────\n");

        // Step 1: Add all intervals that END before newInterval starts
        Console.WriteLine("STEP 1: Add intervals that end before new interval starts");
        while (i < n && intervals[i][1] < newInterval[0])
        {
            Console.WriteLine($"  [{intervals[i][0]}, {intervals[i][1]}] ends before {newInterval[0]}, add it");
            result.Add(intervals[i]);
            i++;
        }
        Console.WriteLine();

        // Step 2: Merge overlapping intervals
        Console.WriteLine("STEP 2: Merge overlapping intervals with new interval");
        while (i < n && intervals[i][0] <= newInterval[1])
        {
            Console.WriteLine($"  [{intervals[i][0]}, {intervals[i][1]}] overlaps with [{newInterval[0]}, {newInterval[1]}]");
            newInterval[0] = Math.Min(newInterval[0], intervals[i][0]);
            newInterval[1] = Math.Max(newInterval[1], intervals[i][1]);
            Console.WriteLine($"    Merged: [{newInterval[0]}, {newInterval[1]}]");
            i++;
        }
        result.Add(newInterval);
        Console.WriteLine($"  Final merged interval: [{newInterval[0]}, {newInterval[1]}]\n");

        // Step 3: Add remaining intervals
        Console.WriteLine("STEP 3: Add remaining intervals");
        while (i < n)
        {
            Console.WriteLine($"  [{intervals[i][0]}, {intervals[i][1]}] starts after merged interval, add it");
            result.Add(intervals[i]);
            i++;
        }

        return result.ToArray();
    }

    /// <summary>
    /// EXAMPLE 3: Meeting Rooms (LeetCode 252)
    ///
    /// Given meeting times, determine if a person can attend all meetings.
    /// (Check if there are any overlapping intervals)
    ///
    /// APPROACH:
    /// ─────────
    /// 1. Sort by start time
    /// 2. Check if any meeting starts before the previous one ends
    /// </summary>
    private static void MeetingRoomsExample()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│ EXAMPLE 3: Meeting Rooms - Can Attend All? (LeetCode 252)   │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        int[][] meetings1 = { new[] { 0, 30 }, new[] { 5, 10 }, new[] { 15, 20 } };
        int[][] meetings2 = { new[] { 7, 10 }, new[] { 2, 4 } };

        Console.WriteLine("Test Case 1:");
        PrintIntervals(meetings1);
        bool canAttend1 = CanAttendMeetings(meetings1);
        Console.WriteLine($"Can attend all meetings: {canAttend1}\n");

        Console.WriteLine("Test Case 2:");
        PrintIntervals(meetings2);
        bool canAttend2 = CanAttendMeetings(meetings2);
        Console.WriteLine($"Can attend all meetings: {canAttend2}\n");
    }

    private static bool CanAttendMeetings(int[][] intervals)
    {
        if (intervals.Length <= 1) return true;

        // Sort by start time
        Array.Sort(intervals, (a, b) => a[0].CompareTo(b[0]));

        Console.WriteLine("After sorting by start time:");
        PrintIntervals(intervals);

        // Check for overlaps
        for (int i = 1; i < intervals.Length; i++)
        {
            // If current meeting starts before previous ends, conflict!
            if (intervals[i][0] < intervals[i - 1][1])
            {
                Console.WriteLine($"Conflict: [{intervals[i - 1][0]}, {intervals[i - 1][1]}] overlaps with [{intervals[i][0]}, {intervals[i][1]}]");
                return false;
            }
        }

        Console.WriteLine("No conflicts found!");
        return true;
    }

    /// <summary>
    /// EXAMPLE 4: Meeting Rooms II (LeetCode 253)
    ///
    /// Given meeting times, find the minimum number of meeting rooms required.
    ///
    /// APPROACH: Sort + Two Pointers (or Min-Heap)
    /// ──────────────────────────────────────────
    /// Method 1: Separate start and end times
    /// - Sort both arrays
    /// - Use two pointers to simulate timeline
    /// - When start happens: need a room (+1)
    /// - When end happens: room freed (-1)
    /// - Track maximum rooms needed at any time
    ///
    /// Think of it as: at any point, rooms_needed = meetings_started - meetings_ended
    /// </summary>
    private static void MeetingRoomsIIExample()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│ EXAMPLE 4: Meeting Rooms II - Min Rooms (LeetCode 253)      │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        int[][] intervals = { new[] { 0, 30 }, new[] { 5, 10 }, new[] { 15, 20 } };

        Console.WriteLine("Meetings:");
        PrintIntervals(intervals);
        Console.WriteLine();

        // Visual timeline
        Console.WriteLine("Timeline visualization:");
        Console.WriteLine("0    5    10   15   20   25   30");
        Console.WriteLine("├────┼────┼────┼────┼────┼────┤");
        Console.WriteLine("[──────────────────────────────]  Meeting 1 (0-30)");
        Console.WriteLine("     [────]                      Meeting 2 (5-10)");
        Console.WriteLine("               [────]            Meeting 3 (15-20)");
        Console.WriteLine();

        int minRooms = MinMeetingRooms(intervals);
        Console.WriteLine($"\nMinimum meeting rooms required: {minRooms}\n");
    }

    private static int MinMeetingRooms(int[][] intervals)
    {
        if (intervals.Length == 0) return 0;

        Console.WriteLine("Step-by-step walkthrough (Two Pointers Method):");
        Console.WriteLine("─────────────────────────────────────────────────────────────\n");

        int n = intervals.Length;

        // Extract and sort start/end times separately
        int[] starts = intervals.Select(i => i[0]).OrderBy(x => x).ToArray();
        int[] ends = intervals.Select(i => i[1]).OrderBy(x => x).ToArray();

        Console.WriteLine($"Start times (sorted): [{string.Join(", ", starts)}]");
        Console.WriteLine($"End times (sorted):   [{string.Join(", ", ends)}]\n");

        int startPtr = 0, endPtr = 0;
        int roomsNeeded = 0, maxRooms = 0;

        Console.WriteLine("Simulating timeline:");
        Console.WriteLine("─────────────────────────────────────────────────────────────");

        while (startPtr < n)
        {
            Console.WriteLine($"\nStart pointer at time {starts[startPtr]}, End pointer at time {ends[endPtr]}");

            if (starts[startPtr] < ends[endPtr])
            {
                // A meeting starts before any meeting ends
                roomsNeeded++;
                Console.WriteLine($"  Meeting starts at {starts[startPtr]}: rooms needed = {roomsNeeded}");
                startPtr++;
            }
            else
            {
                // A meeting ends before (or at) next start
                roomsNeeded--;
                Console.WriteLine($"  Meeting ends at {ends[endPtr]}: rooms needed = {roomsNeeded}");
                endPtr++;
            }

            maxRooms = Math.Max(maxRooms, roomsNeeded);
            Console.WriteLine($"  Max rooms so far: {maxRooms}");
        }

        return maxRooms;
    }

    private static void PrintIntervals(int[][] intervals, string indent = "")
    {
        Console.WriteLine($"{indent}[{string.Join(", ", intervals.Select(i => $"[{i[0]}, {i[1]}]"))}]");
    }
}
