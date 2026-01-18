namespace LeetCodePatterns.Patterns;

/// <summary>
/// ╔══════════════════════════════════════════════════════════════════════════════╗
/// ║                        MATRIX TRAVERSAL PATTERN                               ║
/// ╠══════════════════════════════════════════════════════════════════════════════╣
/// ║  WHAT IS IT?                                                                  ║
/// ║  -----------                                                                  ║
/// ║  Techniques for traversing 2D grids/matrices in various ways:                ║
/// ║  row by row, column by column, diagonally, spirally, etc.                    ║
/// ║                                                                              ║
/// ║  COMMON TRAVERSAL PATTERNS                                                   ║
/// ║  ─────────────────────────                                                   ║
/// ║  1. ROW-WISE: Left to right, top to bottom                                   ║
/// ║  2. COLUMN-WISE: Top to bottom, left to right                                ║
/// ║  3. DIAGONAL: Various diagonal patterns                                      ║
/// ║  4. SPIRAL: Outside to inside spiral                                         ║
/// ║  5. ZIGZAG: Alternating direction each row                                   ║
/// ║                                                                              ║
/// ║  DIRECTION ARRAYS (Very useful!)                                             ║
/// ║  ───────────────────────────────                                             ║
/// ║  4-directional: dr = {-1, 1, 0, 0}, dc = {0, 0, -1, 1}                        ║
/// ║  8-directional: add diagonals {-1,-1}, {-1,1}, {1,-1}, {1,1}                  ║
/// ║                                                                              ║
/// ║  BOUNDARY CHECKING                                                           ║
/// ║  ─────────────────                                                           ║
/// ║  bool isValid(r, c) => r >= 0 && r < rows && c >= 0 && c < cols              ║
/// ║                                                                              ║
/// ║  WHEN TO USE IT?                                                             ║
/// ║  ────────────────                                                            ║
/// ║  • Print matrix in specific order                                            ║
/// ║  • Search/flood-fill problems                                                ║
/// ║  • Game boards (chess, tic-tac-toe)                                          ║
/// ║  • Image processing                                                          ║
/// ║  • Dynamic programming on grids                                              ║
/// ║                                                                              ║
/// ║  COMMON PROBLEMS                                                             ║
/// ║  ───────────────                                                             ║
/// ║  • LeetCode 54: Spiral Matrix                                                ║
/// ║  • LeetCode 48: Rotate Image                                                 ║
/// ║  • LeetCode 73: Set Matrix Zeroes                                            ║
/// ║  • LeetCode 36: Valid Sudoku                                                 ║
/// ║  • LeetCode 289: Game of Life                                                ║
/// ╚══════════════════════════════════════════════════════════════════════════════╝
/// </summary>
public class MatrixTraversal
{
    public static void Run()
    {
        Console.WriteLine("═══════════════════════════════════════════════════════════════");
        Console.WriteLine("                    MATRIX TRAVERSAL PATTERN");
        Console.WriteLine("═══════════════════════════════════════════════════════════════\n");

        // Example 1: Spiral Matrix
        SpiralMatrixExample();

        // Example 2: Rotate Image
        RotateImageExample();

        // Example 3: Set Matrix Zeroes
        SetMatrixZeroesExample();

        // Example 4: Diagonal Traversal
        DiagonalTraversalExample();
    }

    /// <summary>
    /// EXAMPLE 1: Spiral Matrix (LeetCode 54)
    ///
    /// Return all elements in spiral order.
    ///
    /// APPROACH: Layer by Layer with boundaries
    /// ─────────────────────────────────────────
    /// Track four boundaries: top, bottom, left, right
    /// Traverse in order: right → down → left → up
    /// Shrink boundaries after each direction
    ///
    /// [1, 2, 3]       Spiral: 1→2→3
    /// [4, 5, 6]                    ↓
    /// [7, 8, 9]       7←8←9←6
    ///                 ↓
    ///                 4→5
    ///
    /// Result: [1, 2, 3, 6, 9, 8, 7, 4, 5]
    /// </summary>
    private static void SpiralMatrixExample()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│ EXAMPLE 1: Spiral Matrix (LeetCode 54)                      │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        int[][] matrix =
        {
            new[] { 1, 2, 3 },
            new[] { 4, 5, 6 },
            new[] { 7, 8, 9 }
        };

        Console.WriteLine("Matrix:");
        PrintMatrix(matrix);
        Console.WriteLine();

        var result = SpiralOrder(matrix);
        Console.WriteLine($"\nSpiral order: [{string.Join(", ", result)}]\n");
    }

    private static IList<int> SpiralOrder(int[][] matrix)
    {
        var result = new List<int>();
        if (matrix.Length == 0) return result;

        int top = 0;
        int bottom = matrix.Length - 1;
        int left = 0;
        int right = matrix[0].Length - 1;

        Console.WriteLine("Step-by-step walkthrough:");
        Console.WriteLine("─────────────────────────────────────────────────────────────");
        Console.WriteLine("Four boundaries: top, bottom, left, right");
        Console.WriteLine("Traverse: RIGHT → DOWN → LEFT → UP, then shrink boundaries\n");

        while (top <= bottom && left <= right)
        {
            Console.WriteLine($"Boundaries: top={top}, bottom={bottom}, left={left}, right={right}");

            // Traverse RIGHT (along top row)
            Console.Write("  RIGHT: ");
            for (int c = left; c <= right; c++)
            {
                result.Add(matrix[top][c]);
                Console.Write($"{matrix[top][c]} ");
            }
            Console.WriteLine();
            top++; // Shrink top boundary

            // Traverse DOWN (along right column)
            if (top <= bottom)
            {
                Console.Write("  DOWN: ");
                for (int r = top; r <= bottom; r++)
                {
                    result.Add(matrix[r][right]);
                    Console.Write($"{matrix[r][right]} ");
                }
                Console.WriteLine();
                right--; // Shrink right boundary
            }

            // Traverse LEFT (along bottom row)
            if (top <= bottom && left <= right)
            {
                Console.Write("  LEFT: ");
                for (int c = right; c >= left; c--)
                {
                    result.Add(matrix[bottom][c]);
                    Console.Write($"{matrix[bottom][c]} ");
                }
                Console.WriteLine();
                bottom--; // Shrink bottom boundary
            }

            // Traverse UP (along left column)
            if (top <= bottom && left <= right)
            {
                Console.Write("  UP: ");
                for (int r = bottom; r >= top; r--)
                {
                    result.Add(matrix[r][left]);
                    Console.Write($"{matrix[r][left]} ");
                }
                Console.WriteLine();
                left++; // Shrink left boundary
            }

            Console.WriteLine();
        }

        return result;
    }

    /// <summary>
    /// EXAMPLE 2: Rotate Image (LeetCode 48)
    ///
    /// Rotate the matrix 90 degrees clockwise IN-PLACE.
    ///
    /// APPROACH: Transpose + Reverse rows
    /// ────────────────────────────────────
    /// Step 1: Transpose (swap matrix[i][j] with matrix[j][i])
    /// Step 2: Reverse each row
    ///
    /// Alternative approach: Layer by layer rotation
    ///
    /// Original:    Transpose:    Reverse rows:
    /// [1, 2, 3]    [1, 4, 7]    [7, 4, 1]
    /// [4, 5, 6] → [2, 5, 8] → [8, 5, 2]
    /// [7, 8, 9]    [3, 6, 9]    [9, 6, 3]
    /// </summary>
    private static void RotateImageExample()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│ EXAMPLE 2: Rotate Image 90° Clockwise (LeetCode 48)         │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        int[][] matrix =
        {
            new[] { 1, 2, 3 },
            new[] { 4, 5, 6 },
            new[] { 7, 8, 9 }
        };

        Console.WriteLine("Original matrix:");
        PrintMatrix(matrix);

        Rotate(matrix);

        Console.WriteLine("\nAfter 90° clockwise rotation:");
        PrintMatrix(matrix);
        Console.WriteLine();
    }

    private static void Rotate(int[][] matrix)
    {
        int n = matrix.Length;

        Console.WriteLine("\nStep-by-step walkthrough:");
        Console.WriteLine("─────────────────────────────────────────────────────────────\n");

        // Step 1: Transpose
        Console.WriteLine("STEP 1: Transpose (swap matrix[i][j] with matrix[j][i])");
        for (int i = 0; i < n; i++)
        {
            for (int j = i + 1; j < n; j++)
            {
                Console.WriteLine($"  Swap ({i},{j}) with ({j},{i}): {matrix[i][j]} ↔ {matrix[j][i]}");
                (matrix[i][j], matrix[j][i]) = (matrix[j][i], matrix[i][j]);
            }
        }

        Console.WriteLine("\nAfter transpose:");
        PrintMatrix(matrix);

        // Step 2: Reverse each row
        Console.WriteLine("\nSTEP 2: Reverse each row");
        for (int i = 0; i < n; i++)
        {
            Array.Reverse(matrix[i]);
            Console.WriteLine($"  Row {i} reversed: [{string.Join(", ", matrix[i])}]");
        }
    }

    /// <summary>
    /// EXAMPLE 3: Set Matrix Zeroes (LeetCode 73)
    ///
    /// If an element is 0, set its entire row and column to 0.
    /// Do it IN-PLACE.
    ///
    /// APPROACH: Use first row/column as markers
    /// ──────────────────────────────────────────
    /// 1. Check if first row/column need to be zeroed
    /// 2. Use first row/column to mark which rows/cols have zeros
    /// 3. Zero out based on markers
    /// 4. Zero first row/column if needed
    ///
    /// This achieves O(1) space complexity!
    /// </summary>
    private static void SetMatrixZeroesExample()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│ EXAMPLE 3: Set Matrix Zeroes (LeetCode 73)                  │");
        Console.WriteLine("│ O(1) space solution using first row/col as markers!         │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        int[][] matrix =
        {
            new[] { 1, 1, 1 },
            new[] { 1, 0, 1 },
            new[] { 1, 1, 1 }
        };

        Console.WriteLine("Original matrix (0 at position [1,1]):");
        PrintMatrix(matrix);

        SetZeroes(matrix);

        Console.WriteLine("\nAfter setting zeroes:");
        PrintMatrix(matrix);
        Console.WriteLine();
    }

    private static void SetZeroes(int[][] matrix)
    {
        int rows = matrix.Length;
        int cols = matrix[0].Length;

        bool firstRowZero = false;
        bool firstColZero = false;

        Console.WriteLine("\nStep-by-step walkthrough:");
        Console.WriteLine("─────────────────────────────────────────────────────────────\n");

        // Step 1: Check if first row/col need zeroing
        Console.WriteLine("STEP 1: Check if first row/column contain zeros");
        for (int c = 0; c < cols; c++)
        {
            if (matrix[0][c] == 0)
            {
                firstRowZero = true;
                Console.WriteLine($"  First row has zero at column {c}");
            }
        }

        for (int r = 0; r < rows; r++)
        {
            if (matrix[r][0] == 0)
            {
                firstColZero = true;
                Console.WriteLine($"  First column has zero at row {r}");
            }
        }

        // Step 2: Mark zeros in first row/col
        Console.WriteLine("\nSTEP 2: Use first row/column to mark rows/cols with zeros");
        for (int r = 1; r < rows; r++)
        {
            for (int c = 1; c < cols; c++)
            {
                if (matrix[r][c] == 0)
                {
                    Console.WriteLine($"  Found 0 at [{r},{c}]: mark row {r} and col {c}");
                    matrix[r][0] = 0; // Mark row
                    matrix[0][c] = 0; // Mark column
                }
            }
        }

        Console.WriteLine("\nAfter marking (first row/col as markers):");
        PrintMatrix(matrix);

        // Step 3: Zero out based on markers
        Console.WriteLine("\nSTEP 3: Zero out cells based on markers");
        for (int r = 1; r < rows; r++)
        {
            for (int c = 1; c < cols; c++)
            {
                if (matrix[r][0] == 0 || matrix[0][c] == 0)
                {
                    matrix[r][c] = 0;
                }
            }
        }

        // Step 4: Zero first row/col if needed
        if (firstRowZero)
        {
            Console.WriteLine("STEP 4a: Zero first row");
            for (int c = 0; c < cols; c++) matrix[0][c] = 0;
        }

        if (firstColZero)
        {
            Console.WriteLine("STEP 4b: Zero first column");
            for (int r = 0; r < rows; r++) matrix[r][0] = 0;
        }
    }

    /// <summary>
    /// EXAMPLE 4: Diagonal Traversal (LeetCode 498)
    ///
    /// Return diagonal traversal alternating directions.
    ///
    /// KEY INSIGHT: Elements on same diagonal have constant (row + col)
    /// ─────────────────────────────────────────────────────────────────
    /// For diagonal d: row + col = d
    /// Alternate direction: even d goes up, odd d goes down
    /// </summary>
    private static void DiagonalTraversalExample()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│ EXAMPLE 4: Diagonal Traversal (LeetCode 498)                │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        int[][] matrix =
        {
            new[] { 1, 2, 3 },
            new[] { 4, 5, 6 },
            new[] { 7, 8, 9 }
        };

        Console.WriteLine("Matrix:");
        PrintMatrix(matrix);
        Console.WriteLine();

        Console.WriteLine("Diagonal pattern (elements with same row+col are on same diagonal):");
        Console.WriteLine("  1 (0+0=0)");
        Console.WriteLine("  2 (0+1=1)  4 (1+0=1)");
        Console.WriteLine("  3 (0+2=2)  5 (1+1=2)  7 (2+0=2)");
        Console.WriteLine("  6 (1+2=3)  8 (2+1=3)");
        Console.WriteLine("  9 (2+2=4)");
        Console.WriteLine();

        var result = FindDiagonalOrder(matrix);
        Console.WriteLine($"Diagonal order: [{string.Join(", ", result)}]\n");
    }

    private static int[] FindDiagonalOrder(int[][] matrix)
    {
        if (matrix.Length == 0) return Array.Empty<int>();

        int rows = matrix.Length;
        int cols = matrix[0].Length;
        var result = new List<int>();

        Console.WriteLine("Step-by-step diagonal traversal:");
        Console.WriteLine("─────────────────────────────────────────────────────────────\n");

        // Total number of diagonals = rows + cols - 1
        for (int d = 0; d < rows + cols - 1; d++)
        {
            var diagonal = new List<int>();

            // Find starting point for this diagonal
            int r = d < cols ? 0 : d - cols + 1;
            int c = d < cols ? d : cols - 1;

            Console.Write($"Diagonal {d} (r+c={d}): ");

            // Collect elements going down-left
            while (r < rows && c >= 0)
            {
                diagonal.Add(matrix[r][c]);
                Console.Write($"{matrix[r][c]} ");
                r++;
                c--;
            }

            // Alternate direction
            if (d % 2 == 0)
            {
                diagonal.Reverse();
                Console.Write(" → reversed");
            }

            Console.WriteLine();
            result.AddRange(diagonal);
        }

        return result.ToArray();
    }

    private static void PrintMatrix(int[][] matrix)
    {
        foreach (var row in matrix)
        {
            Console.WriteLine($"  [{string.Join(", ", row)}]");
        }
    }
}
