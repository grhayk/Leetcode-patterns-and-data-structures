namespace LeetCodePatterns.DataStructures.Implementations;

/// <summary>
/// ╔══════════════════════════════════════════════════════════════════════════════╗
/// ║                           TRIE (PREFIX TREE)                                  ║
/// ╠══════════════════════════════════════════════════════════════════════════════╣
/// ║                                                                              ║
/// ║  WHAT IS IT?                                                                  ║
/// ║  -----------                                                                  ║
/// ║  A tree structure optimized for string operations where each node            ║
/// ║  represents a character. Path from root to node represents a prefix.         ║
/// ║                                                                              ║
/// ║  VISUALIZATION:                                                              ║
/// ║  ─────────────                                                               ║
/// ║                                                                              ║
/// ║  Words: "cat", "car", "card", "care", "dog"                                  ║
/// ║                                                                              ║
/// ║                    (root)                                                    ║
/// ║                   /      \                                                   ║
/// ║                  c        d                                                  ║
/// ║                  |        |                                                  ║
/// ║                  a        o                                                  ║
/// ║                 /|\       |                                                  ║
/// ║                t r*       g*                                                 ║
/// ║               *  |                                                           ║
/// ║                  d*/e*                                                       ║
/// ║                                                                              ║
/// ║  * = end of word marker                                                      ║
/// ║                                                                              ║
/// ║  WHY USE TRIE OVER HASH TABLE?                                               ║
/// ║  ─────────────────────────────                                               ║
/// ║  • Prefix operations (autocomplete) are O(prefix_length)                     ║
/// ║  • No hash collisions                                                        ║
/// ║  • Alphabetically sorted traversal is natural                                ║
/// ║  • Space efficient when many words share prefixes                            ║
/// ║                                                                              ║
/// ║  OPERATIONS                                                                  ║
/// ║  ──────────                                                                  ║
/// ║  • Insert word:    O(m) where m = word length                                ║
/// ║  • Search word:    O(m)                                                      ║
/// ║  • Search prefix:  O(m)                                                      ║
/// ║  • Delete word:    O(m)                                                      ║
/// ║  • Autocomplete:   O(prefix + number of results)                             ║
/// ║                                                                              ║
/// ║  SPACE COMPLEXITY                                                            ║
/// ║  ────────────────                                                            ║
/// ║  Worst case: O(total characters) - when no prefixes shared                   ║
/// ║  Best case: Much less when many prefixes shared                              ║
/// ║                                                                              ║
/// ║  USE CASES                                                                   ║
/// ║  ─────────                                                                   ║
/// ║  • Autocomplete / Typeahead                                                  ║
/// ║  • Spell checker                                                             ║
/// ║  • IP routing (longest prefix match)                                         ║
/// ║  • Word games (Boggle, Scrabble)                                             ║
/// ║  • Dictionary implementation                                                 ║
/// ║                                                                              ║
/// ╚══════════════════════════════════════════════════════════════════════════════╝
/// </summary>
public class TrieNodeImpl
{
    // For lowercase English letters, we use array of size 26
    // Index 0 = 'a', Index 1 = 'b', etc.
    public TrieNodeImpl?[] Children { get; } = new TrieNodeImpl?[26];

    // Marks if this node represents end of a complete word
    public bool IsEndOfWord { get; set; }

    // Optional: Store the word itself (useful for autocomplete)
    public string? Word { get; set; }

    // Count of words passing through this node (useful for deletion)
    public int PassCount { get; set; }
}

public class TrieImpl
{
    private readonly TrieNodeImpl _root;

    public TrieImpl()
    {
        _root = new TrieNodeImpl();
    }

    /// <summary>
    /// Insert a word - O(m) where m is word length
    ///
    /// HOW IT WORKS:
    /// 1. Start at root
    /// 2. For each character, calculate index (char - 'a')
    /// 3. If child doesn't exist, create it
    /// 4. Move to child
    /// 5. Mark last node as end of word
    ///
    /// Example: Insert "cat"
    ///
    /// root → (create 'c') → (create 'a') → (create 't', mark end)
    /// </summary>
    public void Insert(string word)
    {
        var current = _root;

        foreach (char c in word.ToLower())
        {
            int index = c - 'a';

            if (current.Children[index] == null)
            {
                current.Children[index] = new TrieNodeImpl();
            }

            current = current.Children[index]!;
            current.PassCount++;
        }

        current.IsEndOfWord = true;
        current.Word = word;
    }

    /// <summary>
    /// Search for exact word - O(m)
    ///
    /// HOW IT WORKS:
    /// Traverse following characters, return true if we reach end
    /// and that node is marked as end of word
    /// </summary>
    public bool Search(string word)
    {
        var node = GetNode(word.ToLower());
        return node != null && node.IsEndOfWord;
    }

    /// <summary>
    /// Check if any word starts with prefix - O(m)
    ///
    /// HOW IT WORKS:
    /// Same as search, but don't require end of word marker
    /// </summary>
    public bool StartsWith(string prefix)
    {
        return GetNode(prefix.ToLower()) != null;
    }

    /// <summary>
    /// Get all words with given prefix - O(prefix + results)
    /// This is the AUTOCOMPLETE operation!
    /// </summary>
    public IEnumerable<string> GetWordsWithPrefix(string prefix)
    {
        var results = new List<string>();
        var node = GetNode(prefix.ToLower());

        if (node != null)
        {
            CollectWords(node, results);
        }

        return results;
    }

    /// <summary>
    /// Count words with given prefix
    /// </summary>
    public int CountWordsWithPrefix(string prefix)
    {
        var node = GetNode(prefix.ToLower());
        return node?.PassCount ?? 0;
    }

    /// <summary>
    /// Delete a word - O(m)
    /// </summary>
    public bool Delete(string word)
    {
        return DeleteHelper(_root, word.ToLower(), 0);
    }

    private bool DeleteHelper(TrieNodeImpl node, string word, int depth)
    {
        if (depth == word.Length)
        {
            if (!node.IsEndOfWord)
                return false;

            node.IsEndOfWord = false;
            node.Word = null;
            return true;
        }

        int index = word[depth] - 'a';
        var child = node.Children[index];

        if (child == null)
            return false;

        bool deleted = DeleteHelper(child, word, depth + 1);

        if (deleted)
        {
            child.PassCount--;

            // Remove child if it's no longer needed
            if (child.PassCount == 0)
            {
                node.Children[index] = null;
            }
        }

        return deleted;
    }

    private TrieNodeImpl? GetNode(string s)
    {
        var current = _root;

        foreach (char c in s)
        {
            int index = c - 'a';

            if (current.Children[index] == null)
                return null;

            current = current.Children[index]!;
        }

        return current;
    }

    private void CollectWords(TrieNodeImpl node, List<string> results)
    {
        if (node.IsEndOfWord && node.Word != null)
        {
            results.Add(node.Word);
        }

        for (int i = 0; i < 26; i++)
        {
            if (node.Children[i] != null)
            {
                CollectWords(node.Children[i]!, results);
            }
        }
    }

    /// <summary>
    /// Visualize trie structure
    /// </summary>
    public string ToTreeString()
    {
        var lines = new List<string>();
        lines.Add("(root)");
        PrintTrie(_root, "", lines);
        return string.Join("\n", lines);
    }

    private void PrintTrie(TrieNodeImpl node, string prefix, List<string> lines)
    {
        var children = new List<(char c, TrieNodeImpl child)>();

        for (int i = 0; i < 26; i++)
        {
            if (node.Children[i] != null)
            {
                children.Add(((char)('a' + i), node.Children[i]!));
            }
        }

        for (int i = 0; i < children.Count; i++)
        {
            var (c, child) = children[i];
            bool isLast = i == children.Count - 1;
            string marker = child.IsEndOfWord ? "*" : "";

            lines.Add($"{prefix}{(isLast ? "└── " : "├── ")}{c}{marker}");
            PrintTrie(child, prefix + (isLast ? "    " : "│   "), lines);
        }
    }

    // ═══════════════════════════════════════════════════════════════════════════
    //                              DEMONSTRATION
    // ═══════════════════════════════════════════════════════════════════════════

    public static void Demo()
    {
        Console.WriteLine("═══════════════════════════════════════════════════════════════");
        Console.WriteLine("                      TRIE DEMONSTRATION");
        Console.WriteLine("═══════════════════════════════════════════════════════════════\n");

        var trie = new TrieImpl();

        string[] words = { "cat", "car", "card", "care", "careful", "dog", "dodge" };

        Console.WriteLine($"Inserting words: {string.Join(", ", words)}");
        Console.WriteLine("─────────────────────────────────────────────────────────────\n");

        foreach (string word in words)
        {
            trie.Insert(word);
        }

        Console.WriteLine("Trie structure (* = end of word):");
        Console.WriteLine(trie.ToTreeString());

        Console.WriteLine("\nSearch operations:");
        Console.WriteLine("─────────────────────────────────────────────────────────────");
        string[] searchTerms = { "car", "care", "cat", "ca", "cart" };
        foreach (string term in searchTerms)
        {
            Console.WriteLine($"  Search(\"{term}\"): {trie.Search(term)}");
        }

        Console.WriteLine("\nPrefix operations:");
        Console.WriteLine("─────────────────────────────────────────────────────────────");
        string[] prefixes = { "car", "ca", "do", "x" };
        foreach (string prefix in prefixes)
        {
            Console.WriteLine($"  StartsWith(\"{prefix}\"): {trie.StartsWith(prefix)}");
            Console.WriteLine($"  CountWordsWithPrefix(\"{prefix}\"): {trie.CountWordsWithPrefix(prefix)}");
        }

        Console.WriteLine("\nAutocomplete (most important use case!):");
        Console.WriteLine("─────────────────────────────────────────────────────────────");
        string[] autocompletePrefixes = { "car", "do", "c" };
        foreach (string prefix in autocompletePrefixes)
        {
            var suggestions = trie.GetWordsWithPrefix(prefix);
            Console.WriteLine($"  \"{prefix}\" → [{string.Join(", ", suggestions)}]");
        }

        Console.WriteLine("\nDelete operation:");
        Console.WriteLine("─────────────────────────────────────────────────────────────");
        Console.WriteLine($"  Delete(\"care\"): {trie.Delete("care")}");
        Console.WriteLine($"  Search(\"care\"): {trie.Search("care")}");
        Console.WriteLine($"  Search(\"careful\"): {trie.Search("careful")}");
        Console.WriteLine($"  Autocomplete(\"car\"): [{string.Join(", ", trie.GetWordsWithPrefix("car"))}]");
        Console.WriteLine();
    }
}
