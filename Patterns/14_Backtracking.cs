namespace LeetCodePatterns.Patterns;

/// <summary>
/// ╔══════════════════════════════════════════════════════════════════════════════╗
/// ║                          BACKTRACKING PATTERN                                 ║
/// ╠══════════════════════════════════════════════════════════════════════════════╣
/// ║  WHAT IS IT?                                                                  ║
/// ║  -----------                                                                  ║
/// ║  Backtracking is a systematic way to explore all possible solutions by        ║
/// ║  building solutions incrementally and abandoning ("backtracking") paths       ║
/// ║  that don't lead to valid solutions.                                         ║
/// ║                                                                              ║
/// ║  BACKTRACKING TEMPLATE                                                       ║
/// ║  ─────────────────────                                                       ║
/// ║  void backtrack(state, choices) {                                            ║
/// ║      if (isGoal(state)):                                                     ║
/// ║          addToResult(state);                                                 ║
/// ║          return;                                                             ║
/// ║                                                                              ║
/// ║      for each choice in choices:                                             ║
/// ║          if (isValid(choice)):                                               ║
/// ║              make(choice);        // Add to current state                    ║
/// ║              backtrack(newState, newChoices);                                ║
/// ║              unmake(choice);      // BACKTRACK: remove from state            ║
/// ║  }                                                                           ║
/// ║                                                                              ║
/// ║  KEY CONCEPTS                                                                ║
/// ║  ────────────                                                                ║
/// ║  1. STATE: Current partial solution being built                              ║
/// ║  2. CHOICES: Available options at each step                                  ║
/// ║  3. CONSTRAINTS: Rules that eliminate invalid choices                        ║
/// ║  4. GOAL: When we've found a complete valid solution                         ║
/// ║                                                                              ║
/// ║  TYPES OF BACKTRACKING PROBLEMS                                              ║
/// ║  ─────────────────────────────────                                           ║
/// ║  1. COMBINATIONS: Choose k from n (order doesn't matter)                     ║
/// ║  2. PERMUTATIONS: Arrange n elements (order matters)                         ║
/// ║  3. SUBSETS: All possible subsets                                            ║
/// ║  4. CONSTRAINT SATISFACTION: N-Queens, Sudoku                                ║
/// ║                                                                              ║
/// ║  TIME COMPLEXITY: Usually exponential O(2^n) or O(n!)                        ║
/// ║  SPACE COMPLEXITY: O(n) for recursion stack + O(k) for current state         ║
/// ║                                                                              ║
/// ║  COMMON PROBLEMS                                                             ║
/// ║  ───────────────                                                             ║
/// ║  • LeetCode 78: Subsets                                                      ║
/// ║  • LeetCode 46: Permutations                                                 ║
/// ║  • LeetCode 77: Combinations                                                 ║
/// ║  • LeetCode 39: Combination Sum                                              ║
/// ║  • LeetCode 51: N-Queens                                                     ║
/// ║  • LeetCode 79: Word Search                                                  ║
/// ╚══════════════════════════════════════════════════════════════════════════════╝
/// </summary>
public class Backtracking
{
    public static void Run()
    {
        Console.WriteLine("═══════════════════════════════════════════════════════════════");
        Console.WriteLine("                    BACKTRACKING PATTERN");
        Console.WriteLine("═══════════════════════════════════════════════════════════════\n");

        // Example 1: Subsets
        SubsetsExample();

        // Example 2: Permutations
        PermutationsExample();

        // Example 3: Combination Sum
        CombinationSumExample();

        // Example 4: N-Queens
        NQueensExample();
    }

    /// <summary>
    /// EXAMPLE 1: Subsets (LeetCode 78)
    ///
    /// Generate all subsets of a set (power set).
    ///
    /// APPROACH: For each element, choose to INCLUDE or EXCLUDE it
    /// ────────────────────────────────────────────────────────────
    /// This is the simplest backtracking pattern.
    /// Decision tree: at each position, branch into include/exclude.
    ///
    /// [1, 2, 3]
    ///           ┌── [1] include
    ///     ┌────1─────────────────┐
    ///     │                      │
    ///     │     ┌── [1,2]        │    ┌── [2]
    ///    []─1───2───────────────[] ───2───────────────[]
    ///     │     └── [1]          │    └── []
    ///     │            │         │           │
    ///     │     ┌── [1,2,3]      │    ┌── [2,3]
    ///     │     3                │    3
    ///     │     └── [1,2]        │    └── [2]
    ///     │            │         │
    ///     │     ┌── [1,3]        │    ┌── [3]
    ///     │     3                │    3
    ///     │     └── [1]          │    └── []
    /// </summary>
    private static void SubsetsExample()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│ EXAMPLE 1: Subsets (LeetCode 78)                            │");
        Console.WriteLine("│ Decision at each element: Include or Exclude                │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        int[] nums = { 1, 2, 3 };
        Console.WriteLine($"Array: [{string.Join(", ", nums)}]");
        Console.WriteLine("Generate all subsets (power set)\n");

        var result = Subsets(nums);

        Console.WriteLine($"\nAll {result.Count} subsets:");
        foreach (var subset in result)
        {
            Console.WriteLine($"  [{string.Join(", ", subset)}]");
        }
        Console.WriteLine();
    }

    private static IList<IList<int>> Subsets(int[] nums)
    {
        var result = new List<IList<int>>();
        var current = new List<int>();

        Console.WriteLine("Step-by-step backtracking:");
        Console.WriteLine("─────────────────────────────────────────────────────────────\n");

        void Backtrack(int index)
        {
            // Base case: processed all elements
            if (index == nums.Length)
            {
                result.Add(new List<int>(current)); // Add copy!
                Console.WriteLine($"  → Found subset: [{string.Join(", ", current)}]");
                return;
            }

            string indent = new(' ', index * 2);
            Console.WriteLine($"{indent}At index {index} (value {nums[index]}):");

            // Choice 1: Include current element
            Console.WriteLine($"{indent}  Include {nums[index]}");
            current.Add(nums[index]);
            Backtrack(index + 1);

            // Backtrack: Remove (undo the choice)
            current.RemoveAt(current.Count - 1);

            // Choice 2: Exclude current element
            Console.WriteLine($"{indent}  Exclude {nums[index]}");
            Backtrack(index + 1);
        }

        Backtrack(0);
        return result;
    }

    /// <summary>
    /// EXAMPLE 2: Permutations (LeetCode 46)
    ///
    /// Generate all permutations of distinct integers.
    ///
    /// APPROACH: At each position, try each unused number
    /// ──────────────────────────────────────────────────
    /// Key difference from subsets: ORDER MATTERS, use all elements.
    /// Track which numbers are already used.
    /// </summary>
    private static void PermutationsExample()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│ EXAMPLE 2: Permutations (LeetCode 46)                       │");
        Console.WriteLine("│ At each position, try each unused element                   │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        int[] nums = { 1, 2, 3 };
        Console.WriteLine($"Array: [{string.Join(", ", nums)}]");
        Console.WriteLine("Generate all permutations\n");

        var result = Permute(nums);

        Console.WriteLine($"\nAll {result.Count} permutations:");
        foreach (var perm in result)
        {
            Console.WriteLine($"  [{string.Join(", ", perm)}]");
        }
        Console.WriteLine();
    }

    private static IList<IList<int>> Permute(int[] nums)
    {
        var result = new List<IList<int>>();
        var current = new List<int>();
        var used = new bool[nums.Length];

        Console.WriteLine("Step-by-step backtracking:");
        Console.WriteLine("─────────────────────────────────────────────────────────────\n");

        void Backtrack()
        {
            // Base case: used all numbers
            if (current.Count == nums.Length)
            {
                result.Add(new List<int>(current));
                Console.WriteLine($"  → Found permutation: [{string.Join(", ", current)}]");
                return;
            }

            string indent = new(' ', current.Count * 2);
            Console.WriteLine($"{indent}Position {current.Count}: trying unused numbers");

            // Try each unused number at current position
            for (int i = 0; i < nums.Length; i++)
            {
                if (used[i]) continue; // Skip if already used

                Console.WriteLine($"{indent}  Try {nums[i]}");

                // Make choice
                current.Add(nums[i]);
                used[i] = true;

                Backtrack();

                // Backtrack: Undo choice
                current.RemoveAt(current.Count - 1);
                used[i] = false;
            }
        }

        Backtrack();
        return result;
    }

    /// <summary>
    /// EXAMPLE 3: Combination Sum (LeetCode 39)
    ///
    /// Find all combinations that sum to target. Numbers can be reused.
    ///
    /// APPROACH: Backtracking with pruning
    /// ────────────────────────────────────
    /// Important optimization: Sort and skip if current > remaining target.
    /// Allow reuse by NOT incrementing index when recursing.
    /// </summary>
    private static void CombinationSumExample()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│ EXAMPLE 3: Combination Sum (LeetCode 39)                    │");
        Console.WriteLine("│ Numbers can be reused. Find all combinations = target.      │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        int[] candidates = { 2, 3, 6, 7 };
        int target = 7;

        Console.WriteLine($"Candidates: [{string.Join(", ", candidates)}]");
        Console.WriteLine($"Target: {target}\n");

        var result = CombinationSum(candidates, target);

        Console.WriteLine($"\nCombinations that sum to {target}:");
        foreach (var combo in result)
        {
            Console.WriteLine($"  [{string.Join(", ", combo)}] = {combo.Sum()}");
        }
        Console.WriteLine();
    }

    private static IList<IList<int>> CombinationSum(int[] candidates, int target)
    {
        var result = new List<IList<int>>();
        var current = new List<int>();

        Array.Sort(candidates); // Sort for pruning!

        Console.WriteLine("Step-by-step backtracking with pruning:");
        Console.WriteLine("─────────────────────────────────────────────────────────────\n");

        void Backtrack(int start, int remaining)
        {
            // Base case: found valid combination
            if (remaining == 0)
            {
                result.Add(new List<int>(current));
                Console.WriteLine($"  → Found: [{string.Join(", ", current)}]");
                return;
            }

            string indent = new(' ', current.Count * 2);

            for (int i = start; i < candidates.Length; i++)
            {
                // PRUNING: If candidate > remaining, skip (since array is sorted)
                if (candidates[i] > remaining)
                {
                    Console.WriteLine($"{indent}Pruning: {candidates[i]} > remaining {remaining}");
                    break;
                }

                Console.WriteLine($"{indent}Try {candidates[i]}, remaining: {remaining} - {candidates[i]} = {remaining - candidates[i]}");

                current.Add(candidates[i]);
                // Key: Use i (not i+1) to allow reuse of same number
                Backtrack(i, remaining - candidates[i]);
                current.RemoveAt(current.Count - 1); // Backtrack
            }
        }

        Backtrack(0, target);
        return result;
    }

    /// <summary>
    /// EXAMPLE 4: N-Queens (LeetCode 51)
    ///
    /// Place N queens on an N×N board so no two attack each other.
    ///
    /// APPROACH: Place queens row by row
    /// ──────────────────────────────────
    /// For each row, try each column position.
    /// Check constraints: same column, same diagonal.
    ///
    /// Key insight: If we place one queen per row, we only need to check
    /// column and diagonal conflicts (not row conflicts).
    /// </summary>
    private static void NQueensExample()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│ EXAMPLE 4: N-Queens (LeetCode 51)                           │");
        Console.WriteLine("│ Place N queens so none attack each other                    │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        int n = 4;
        Console.WriteLine($"Board size: {n}×{n}");
        Console.WriteLine("Place queens (Q) so none share row, column, or diagonal\n");

        var result = SolveNQueens(n);

        Console.WriteLine($"\nFound {result.Count} solution(s):");
        for (int s = 0; s < result.Count; s++)
        {
            Console.WriteLine($"\nSolution {s + 1}:");
            foreach (string row in result[s])
            {
                Console.WriteLine($"  {row}");
            }
        }
        Console.WriteLine();
    }

    private static IList<IList<string>> SolveNQueens(int n)
    {
        var result = new List<IList<string>>();
        var board = new char[n][];

        // Initialize empty board
        for (int i = 0; i < n; i++)
        {
            board[i] = new char[n];
            Array.Fill(board[i], '.');
        }

        // Track which columns and diagonals are attacked
        var cols = new HashSet<int>();
        var diag1 = new HashSet<int>(); // row - col (diagonal going ↗)
        var diag2 = new HashSet<int>(); // row + col (diagonal going ↘)

        Console.WriteLine("Placing queens row by row:");
        Console.WriteLine("─────────────────────────────────────────────────────────────\n");

        void Backtrack(int row)
        {
            if (row == n)
            {
                // Found a valid solution
                var solution = new List<string>();
                foreach (var r in board) solution.Add(new string(r));
                result.Add(solution);
                Console.WriteLine($"Found solution #{result.Count}!");
                return;
            }

            string indent = new(' ', row * 2);
            Console.WriteLine($"{indent}Row {row}: trying columns...");

            for (int col = 0; col < n; col++)
            {
                // Check if position is safe
                if (cols.Contains(col) || diag1.Contains(row - col) || diag2.Contains(row + col))
                {
                    Console.WriteLine($"{indent}  Col {col}: attacked, skip");
                    continue;
                }

                Console.WriteLine($"{indent}  Col {col}: safe, place queen");

                // Place queen
                board[row][col] = 'Q';
                cols.Add(col);
                diag1.Add(row - col);
                diag2.Add(row + col);

                Backtrack(row + 1);

                // Backtrack: Remove queen
                board[row][col] = '.';
                cols.Remove(col);
                diag1.Remove(row - col);
                diag2.Remove(row + col);
            }
        }

        Backtrack(0);
        return result;
    }
}
