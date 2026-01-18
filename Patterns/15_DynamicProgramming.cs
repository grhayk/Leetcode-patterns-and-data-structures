namespace LeetCodePatterns.Patterns;

/// <summary>
/// ╔══════════════════════════════════════════════════════════════════════════════╗
/// ║                        DYNAMIC PROGRAMMING PATTERN                            ║
/// ╠══════════════════════════════════════════════════════════════════════════════╣
/// ║  WHAT IS IT?                                                                  ║
/// ║  -----------                                                                  ║
/// ║  DP solves complex problems by breaking them into overlapping subproblems,   ║
/// ║  solving each subproblem once, and storing results to avoid recomputation.   ║
/// ║                                                                              ║
/// ║  TWO KEY PROPERTIES                                                          ║
/// ║  ───────────────────                                                         ║
/// ║  1. OPTIMAL SUBSTRUCTURE: Optimal solution contains optimal sub-solutions    ║
/// ║  2. OVERLAPPING SUBPROBLEMS: Same subproblems solved multiple times          ║
/// ║                                                                              ║
/// ║  TWO APPROACHES                                                              ║
/// ║  ──────────────                                                              ║
/// ║  1. TOP-DOWN (Memoization): Recursive with caching                           ║
/// ║     - Natural, follows problem definition                                    ║
/// ║     - Only computes needed subproblems                                       ║
/// ║                                                                              ║
/// ║  2. BOTTOM-UP (Tabulation): Iterative, fill table                            ║
/// ║     - Usually more efficient (no recursion overhead)                         ║
/// ║     - Can optimize space in many cases                                       ║
/// ║                                                                              ║
/// ║  DP PROBLEM-SOLVING FRAMEWORK                                                ║
/// ║  ─────────────────────────────                                               ║
/// ║  1. Define STATE: What info do we need to describe a subproblem?             ║
/// ║  2. Define RECURRENCE: How do states relate? dp[i] = f(dp[j])               ║
/// ║  3. Define BASE CASES: Smallest subproblems we can solve directly            ║
/// ║  4. Define ANSWER: Which state contains our final answer?                    ║
/// ║                                                                              ║
/// ║  COMMON DP PATTERNS                                                          ║
/// ║  ──────────────────                                                          ║
/// ║  • 1D DP: Fibonacci, climbing stairs, house robber                           ║
/// ║  • 2D DP: Grid paths, longest common subsequence, knapsack                   ║
/// ║  • Interval DP: Matrix chain multiplication                                  ║
/// ║  • String DP: Edit distance, palindrome problems                             ║
/// ║  • Tree DP: Tree diameter, house robber III                                  ║
/// ║                                                                              ║
/// ║  COMMON PROBLEMS                                                             ║
/// ║  ───────────────                                                             ║
/// ║  • LeetCode 70: Climbing Stairs                                              ║
/// ║  • LeetCode 198: House Robber                                                ║
/// ║  • LeetCode 300: Longest Increasing Subsequence                              ║
/// ║  • LeetCode 322: Coin Change                                                 ║
/// ║  • LeetCode 1143: Longest Common Subsequence                                 ║
/// ║  • LeetCode 62: Unique Paths                                                 ║
/// ╚══════════════════════════════════════════════════════════════════════════════╝
/// </summary>
public class DynamicProgramming
{
    public static void Run()
    {
        Console.WriteLine("═══════════════════════════════════════════════════════════════");
        Console.WriteLine("                  DYNAMIC PROGRAMMING PATTERN");
        Console.WriteLine("═══════════════════════════════════════════════════════════════\n");

        // Example 1: Climbing Stairs (Basic 1D DP)
        ClimbingStairsExample();

        // Example 2: House Robber (Decision DP)
        HouseRobberExample();

        // Example 3: Coin Change (Unbounded Knapsack)
        CoinChangeExample();

        // Example 4: Longest Increasing Subsequence
        LISExample();

        // Example 5: Longest Common Subsequence (2D DP)
        LCSExample();

        // Example 6: 0/1 Knapsack
        KnapsackExample();
    }

    /// <summary>
    /// EXAMPLE 1: Climbing Stairs (LeetCode 70)
    ///
    /// You can climb 1 or 2 steps at a time. How many ways to reach top?
    ///
    /// STATE:     dp[i] = number of ways to reach step i
    /// RECURRENCE: dp[i] = dp[i-1] + dp[i-2] (come from 1 step back OR 2 steps back)
    /// BASE CASE: dp[0] = 1, dp[1] = 1
    ///
    /// This is essentially Fibonacci!
    /// </summary>
    private static void ClimbingStairsExample()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│ EXAMPLE 1: Climbing Stairs (LeetCode 70)                    │");
        Console.WriteLine("│ dp[i] = dp[i-1] + dp[i-2] (Fibonacci-like)                  │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        int n = 5;
        Console.WriteLine($"Number of stairs: {n}");
        Console.WriteLine("Can climb 1 or 2 steps at a time\n");

        int ways = ClimbStairs(n);
        Console.WriteLine($"\nNumber of ways to reach top: {ways}\n");
    }

    private static int ClimbStairs(int n)
    {
        Console.WriteLine("DP Table Construction:");
        Console.WriteLine("─────────────────────────────────────────────────────────────\n");

        if (n <= 2)
        {
            Console.WriteLine($"Base case: n={n}, return {n}");
            return n;
        }

        int[] dp = new int[n + 1];
        dp[1] = 1; // 1 way to reach step 1
        dp[2] = 2; // 2 ways to reach step 2 (1+1 or 2)

        Console.WriteLine($"Base cases: dp[1]={dp[1]}, dp[2]={dp[2]}\n");

        for (int i = 3; i <= n; i++)
        {
            dp[i] = dp[i - 1] + dp[i - 2];
            Console.WriteLine($"dp[{i}] = dp[{i - 1}] + dp[{i - 2}] = {dp[i - 1]} + {dp[i - 2]} = {dp[i]}");
        }

        Console.WriteLine($"\nFinal DP array: [{string.Join(", ", dp.Skip(1))}]");
        return dp[n];
    }

    /// <summary>
    /// EXAMPLE 2: House Robber (LeetCode 198)
    ///
    /// Can't rob adjacent houses. Maximize money.
    ///
    /// STATE:     dp[i] = max money robbing houses 0..i
    /// RECURRENCE: dp[i] = max(
    ///               dp[i-1],           // Skip house i
    ///               dp[i-2] + nums[i]  // Rob house i
    ///             )
    /// BASE CASE: dp[0] = nums[0], dp[1] = max(nums[0], nums[1])
    ///
    /// At each house: ROB or SKIP?
    /// </summary>
    private static void HouseRobberExample()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│ EXAMPLE 2: House Robber (LeetCode 198)                      │");
        Console.WriteLine("│ Can't rob adjacent houses. Maximize profit.                 │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        int[] nums = { 2, 7, 9, 3, 1 };
        Console.WriteLine($"House values: [{string.Join(", ", nums)}]");
        Console.WriteLine("Cannot rob two adjacent houses\n");

        int maxMoney = Rob(nums);
        Console.WriteLine($"\nMaximum money: {maxMoney}\n");
    }

    private static int Rob(int[] nums)
    {
        if (nums.Length == 0) return 0;
        if (nums.Length == 1) return nums[0];

        Console.WriteLine("DP Table Construction:");
        Console.WriteLine("─────────────────────────────────────────────────────────────");
        Console.WriteLine("Decision at each house: ROB (add value + dp[i-2]) or SKIP (dp[i-1])\n");

        int[] dp = new int[nums.Length];
        dp[0] = nums[0];
        dp[1] = Math.Max(nums[0], nums[1]);

        Console.WriteLine($"dp[0] = nums[0] = {dp[0]} (only option: rob first house)");
        Console.WriteLine($"dp[1] = max(nums[0], nums[1]) = max({nums[0]}, {nums[1]}) = {dp[1]}\n");

        for (int i = 2; i < nums.Length; i++)
        {
            int skipHouse = dp[i - 1];
            int robHouse = dp[i - 2] + nums[i];

            dp[i] = Math.Max(skipHouse, robHouse);

            Console.WriteLine($"House {i} (value {nums[i]}):");
            Console.WriteLine($"  Skip: dp[{i - 1}] = {skipHouse}");
            Console.WriteLine($"  Rob:  dp[{i - 2}] + nums[{i}] = {dp[i - 2]} + {nums[i]} = {robHouse}");
            Console.WriteLine($"  dp[{i}] = max({skipHouse}, {robHouse}) = {dp[i]}");
            Console.WriteLine();
        }

        return dp[nums.Length - 1];
    }

    /// <summary>
    /// EXAMPLE 3: Coin Change (LeetCode 322)
    ///
    /// Find minimum coins to make amount. Can reuse coins.
    ///
    /// STATE:     dp[a] = minimum coins to make amount a
    /// RECURRENCE: dp[a] = min(dp[a - coin] + 1) for all coins
    /// BASE CASE: dp[0] = 0
    ///
    /// This is the "Unbounded Knapsack" pattern.
    /// </summary>
    private static void CoinChangeExample()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│ EXAMPLE 3: Coin Change (LeetCode 322)                       │");
        Console.WriteLine("│ Minimum coins to make amount (Unbounded Knapsack)           │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        int[] coins = { 1, 2, 5 };
        int amount = 11;

        Console.WriteLine($"Coins: [{string.Join(", ", coins)}]");
        Console.WriteLine($"Target amount: {amount}\n");

        int result = CoinChange(coins, amount);
        Console.WriteLine($"\nMinimum coins needed: {result}\n");
    }

    private static int CoinChange(int[] coins, int amount)
    {
        Console.WriteLine("DP Table Construction:");
        Console.WriteLine("─────────────────────────────────────────────────────────────");
        Console.WriteLine("dp[a] = min coins to make amount a\n");

        int[] dp = new int[amount + 1];
        Array.Fill(dp, amount + 1); // Initialize with impossible value
        dp[0] = 0; // Base case: 0 coins to make 0

        for (int a = 1; a <= amount; a++)
        {
            Console.WriteLine($"Amount {a}:");

            foreach (int coin in coins)
            {
                if (coin <= a)
                {
                    int prevCoins = dp[a - coin];
                    if (prevCoins + 1 < dp[a])
                    {
                        dp[a] = prevCoins + 1;
                        Console.WriteLine($"  Use coin {coin}: dp[{a - coin}] + 1 = {prevCoins} + 1 = {dp[a]}");
                    }
                }
            }

            Console.WriteLine($"  dp[{a}] = {(dp[a] > amount ? "impossible" : dp[a].ToString())}");
        }

        return dp[amount] > amount ? -1 : dp[amount];
    }

    /// <summary>
    /// EXAMPLE 4: Longest Increasing Subsequence (LeetCode 300)
    ///
    /// Find length of longest increasing subsequence.
    ///
    /// STATE:     dp[i] = LIS ending at index i
    /// RECURRENCE: dp[i] = max(dp[j] + 1) for all j < i where nums[j] < nums[i]
    /// BASE CASE: dp[i] = 1 (each element is a subsequence of length 1)
    ///
    /// Time: O(n²), can be optimized to O(n log n) with binary search.
    /// </summary>
    private static void LISExample()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│ EXAMPLE 4: Longest Increasing Subsequence (LeetCode 300)    │");
        Console.WriteLine("│ dp[i] = LIS ending at index i                               │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        int[] nums = { 10, 9, 2, 5, 3, 7, 101, 18 };
        Console.WriteLine($"Array: [{string.Join(", ", nums)}]");
        Console.WriteLine("Find length of longest increasing subsequence\n");

        int result = LengthOfLIS(nums);
        Console.WriteLine($"\nLIS length: {result}");
        Console.WriteLine("Example LIS: [2, 3, 7, 101] or [2, 3, 7, 18] or [2, 5, 7, 101]\n");
    }

    private static int LengthOfLIS(int[] nums)
    {
        int n = nums.Length;
        int[] dp = new int[n];
        Array.Fill(dp, 1); // Base case: each element is LIS of length 1

        Console.WriteLine("DP Table Construction:");
        Console.WriteLine("─────────────────────────────────────────────────────────────\n");

        int maxLength = 1;

        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"i={i}, nums[{i}]={nums[i]}:");

            for (int j = 0; j < i; j++)
            {
                if (nums[j] < nums[i]) // Can extend subsequence ending at j
                {
                    if (dp[j] + 1 > dp[i])
                    {
                        dp[i] = dp[j] + 1;
                        Console.WriteLine($"  nums[{j}]={nums[j]} < {nums[i]}: dp[{i}] = dp[{j}]+1 = {dp[i]}");
                    }
                }
            }

            maxLength = Math.Max(maxLength, dp[i]);
            Console.WriteLine($"  Final dp[{i}] = {dp[i]}\n");
        }

        Console.WriteLine($"DP array: [{string.Join(", ", dp)}]");
        return maxLength;
    }

    /// <summary>
    /// EXAMPLE 5: Longest Common Subsequence (LeetCode 1143)
    ///
    /// Find length of LCS between two strings.
    ///
    /// STATE:     dp[i][j] = LCS length of text1[0..i-1] and text2[0..j-1]
    /// RECURRENCE:
    ///   If text1[i-1] == text2[j-1]: dp[i][j] = dp[i-1][j-1] + 1
    ///   Else: dp[i][j] = max(dp[i-1][j], dp[i][j-1])
    /// BASE CASE: dp[0][j] = dp[i][0] = 0 (empty string)
    ///
    /// Classic 2D DP problem!
    /// </summary>
    private static void LCSExample()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│ EXAMPLE 5: Longest Common Subsequence (LeetCode 1143)       │");
        Console.WriteLine("│ Classic 2D DP problem                                       │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        string text1 = "abcde";
        string text2 = "ace";

        Console.WriteLine($"Text 1: \"{text1}\"");
        Console.WriteLine($"Text 2: \"{text2}\"\n");

        int result = LongestCommonSubsequence(text1, text2);
        Console.WriteLine($"\nLCS length: {result}");
        Console.WriteLine("LCS is \"ace\"\n");
    }

    private static int LongestCommonSubsequence(string text1, string text2)
    {
        int m = text1.Length;
        int n = text2.Length;

        // dp[i][j] = LCS of text1[0..i-1] and text2[0..j-1]
        int[,] dp = new int[m + 1, n + 1];

        Console.WriteLine("DP Table Construction:");
        Console.WriteLine("─────────────────────────────────────────────────────────────");
        Console.WriteLine("If chars match: dp[i][j] = dp[i-1][j-1] + 1");
        Console.WriteLine("If chars don't match: dp[i][j] = max(dp[i-1][j], dp[i][j-1])\n");

        for (int i = 1; i <= m; i++)
        {
            for (int j = 1; j <= n; j++)
            {
                if (text1[i - 1] == text2[j - 1])
                {
                    dp[i, j] = dp[i - 1, j - 1] + 1;
                    Console.WriteLine($"'{text1[i - 1]}' == '{text2[j - 1]}': dp[{i},{j}] = dp[{i - 1},{j - 1}] + 1 = {dp[i, j]}");
                }
                else
                {
                    dp[i, j] = Math.Max(dp[i - 1, j], dp[i, j - 1]);
                }
            }
        }

        // Print DP table
        Console.WriteLine("\nFinal DP table:");
        Console.Write("      ");
        foreach (char c in text2) Console.Write($"{c,3}");
        Console.WriteLine();

        for (int i = 0; i <= m; i++)
        {
            Console.Write(i == 0 ? "  " : $"{text1[i - 1]} ");
            for (int j = 0; j <= n; j++)
            {
                Console.Write($"{dp[i, j],3}");
            }
            Console.WriteLine();
        }

        return dp[m, n];
    }

    /// <summary>
    /// EXAMPLE 6: 0/1 Knapsack Problem
    ///
    /// Given weights and values of items, maximize value in a knapsack of capacity W.
    /// Each item can only be used once.
    ///
    /// STATE:     dp[i][w] = max value using items 0..i-1 with capacity w
    /// RECURRENCE:
    ///   Don't take item: dp[i][w] = dp[i-1][w]
    ///   Take item (if fits): dp[i][w] = dp[i-1][w-weight[i]] + value[i]
    /// BASE CASE: dp[0][w] = 0 (no items)
    ///
    /// This is THE classic DP problem. Many variations exist.
    /// </summary>
    private static void KnapsackExample()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│ EXAMPLE 6: 0/1 Knapsack Problem                             │");
        Console.WriteLine("│ Each item can be used at most once                          │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        int[] weights = { 1, 2, 3 };
        int[] values = { 6, 10, 12 };
        int capacity = 5;

        Console.WriteLine($"Item weights: [{string.Join(", ", weights)}]");
        Console.WriteLine($"Item values:  [{string.Join(", ", values)}]");
        Console.WriteLine($"Knapsack capacity: {capacity}\n");

        int maxValue = Knapsack(weights, values, capacity);
        Console.WriteLine($"\nMaximum value: {maxValue}\n");
    }

    private static int Knapsack(int[] weights, int[] values, int capacity)
    {
        int n = weights.Length;

        // dp[i][w] = max value with first i items and capacity w
        int[,] dp = new int[n + 1, capacity + 1];

        Console.WriteLine("DP Table Construction:");
        Console.WriteLine("─────────────────────────────────────────────────────────────");
        Console.WriteLine("For each item: TAKE (if fits) or SKIP\n");

        for (int i = 1; i <= n; i++)
        {
            int itemWeight = weights[i - 1];
            int itemValue = values[i - 1];

            Console.WriteLine($"Item {i}: weight={itemWeight}, value={itemValue}");

            for (int w = 0; w <= capacity; w++)
            {
                // Option 1: Don't take this item
                dp[i, w] = dp[i - 1, w];

                // Option 2: Take this item (if it fits)
                if (itemWeight <= w)
                {
                    int takeItem = dp[i - 1, w - itemWeight] + itemValue;
                    dp[i, w] = Math.Max(dp[i, w], takeItem);
                }
            }

            // Print row
            Console.Write($"  dp[{i}]: ");
            for (int w = 0; w <= capacity; w++)
            {
                Console.Write($"{dp[i, w],3}");
            }
            Console.WriteLine();
        }

        return dp[n, capacity];
    }
}
