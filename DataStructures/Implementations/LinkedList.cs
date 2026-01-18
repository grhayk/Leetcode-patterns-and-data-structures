namespace LeetCodePatterns.DataStructures.Implementations;

/// <summary>
/// ╔══════════════════════════════════════════════════════════════════════════════╗
/// ║                              LINKED LIST                                      ║
/// ╠══════════════════════════════════════════════════════════════════════════════╣
/// ║  WHAT IS IT?                                                                  ║
/// ║  -----------                                                                  ║
/// ║  A linked list is a linear data structure where elements (nodes) are         ║
/// ║  connected via pointers. Unlike arrays, elements are NOT stored in           ║
/// ║  contiguous memory locations.                                                ║
/// ║                                                                              ║
/// ║  SINGLY LINKED LIST                                                          ║
/// ║  ──────────────────                                                          ║
/// ║  Each node has: Data + Pointer to next node                                  ║
/// ║                                                                              ║
/// ║     ┌───┬───┐   ┌───┬───┐   ┌───┬───┐   ┌───┬───┐                           ║
/// ║     │ A │ ──┼──→│ B │ ──┼──→│ C │ ──┼──→│ D │ / │                           ║
/// ║     └───┴───┘   └───┴───┘   └───┴───┘   └───┴───┘                           ║
/// ║     head                                  tail                               ║
/// ║                                                                              ║
/// ║  DOUBLY LINKED LIST                                                          ║
/// ║  ──────────────────                                                          ║
/// ║  Each node has: Pointer to prev + Data + Pointer to next                     ║
/// ║                                                                              ║
/// ║        ┌───┬───┬───┐   ┌───┬───┬───┐   ┌───┬───┬───┐                        ║
/// ║   null←│ / │ A │ ──┼──→│ ← │ B │ ──┼──→│ ← │ C │ / │→null                   ║
/// ║        └───┴───┴───┘   └───┴───┴───┘   └───┴───┴───┘                        ║
/// ║        head                             tail                                 ║
/// ║                                                                              ║
/// ║  LINKED LIST VS ARRAY                                                        ║
/// ║  ────────────────────                                                        ║
/// ║                    │ Linked List    │ Array                                  ║
/// ║  ──────────────────┼────────────────┼───────────────                         ║
/// ║  Access by index   │ O(n)           │ O(1)                                   ║
/// ║  Insert at head    │ O(1)           │ O(n)                                   ║
/// ║  Insert at tail    │ O(1)*          │ O(1) amortized                         ║
/// ║  Insert in middle  │ O(1)**         │ O(n)                                   ║
/// ║  Delete at head    │ O(1)           │ O(n)                                   ║
/// ║  Memory            │ Extra (ptrs)   │ Contiguous                             ║
/// ║  Cache friendly    │ No             │ Yes                                    ║
/// ║                                                                              ║
/// ║  * With tail pointer  ** After finding the position (finding is O(n))        ║
/// ║                                                                              ║
/// ║  USE CASES                                                                   ║
/// ║  ─────────                                                                   ║
/// ║  • Implementing stacks and queues                                            ║
/// ║  • When you need frequent insertions/deletions at beginning                  ║
/// ║  • When you don't know size upfront and memory is fragmented                 ║
/// ║  • Implementing LRU cache (with hash map)                                    ║
/// ║  • Undo functionality in applications                                        ║
/// ╚══════════════════════════════════════════════════════════════════════════════╝
/// </summary>


// ═══════════════════════════════════════════════════════════════════════════════
//                           SINGLY LINKED LIST
// ═══════════════════════════════════════════════════════════════════════════════

/// <summary>
/// Node for singly linked list - contains data and pointer to next node only.
/// </summary>
public class SinglyNode<T>
{
    public T Data { get; set; }
    public SinglyNode<T>? Next { get; set; }

    public SinglyNode(T data)
    {
        Data = data;
        Next = null;
    }
}

/// <summary>
/// Singly Linked List Implementation
/// </summary>
public class SinglyLinkedList<T>
{
    private SinglyNode<T>? _head;
    private SinglyNode<T>? _tail;
    private int _count;

    public int Count => _count;
    public bool IsEmpty => _count == 0;

    public SinglyLinkedList()
    {
        _head = null;
        _tail = null;
        _count = 0;
    }

    /// <summary>
    /// Add at the beginning - O(1)
    ///
    /// HOW IT WORKS:
    /// 1. Create new node
    /// 2. Point new node's next to current head
    /// 3. Update head to new node
    ///
    /// Before:  head → [A] → [B] → [C] → null
    /// After:   head → [X] → [A] → [B] → [C] → null
    /// </summary>
    public void AddFirst(T data)
    {
        var newNode = new SinglyNode<T>(data);
        newNode.Next = _head;
        _head = newNode;

        if (_tail == null) // List was empty
            _tail = newNode;

        _count++;
    }

    /// <summary>
    /// Add at the end - O(1) with tail pointer
    ///
    /// HOW IT WORKS:
    /// 1. Create new node
    /// 2. If list empty, set head and tail to new node
    /// 3. Otherwise, link current tail to new node, update tail
    ///
    /// Before:  head → [A] → [B] → [C] ← tail
    /// After:   head → [A] → [B] → [C] → [X] ← tail
    /// </summary>
    public void AddLast(T data)
    {
        var newNode = new SinglyNode<T>(data);

        if (_tail == null) // List is empty
        {
            _head = newNode;
            _tail = newNode;
        }
        else
        {
            _tail.Next = newNode;
            _tail = newNode;
        }

        _count++;
    }

    /// <summary>
    /// Insert at specific index - O(n)
    ///
    /// HOW IT WORKS:
    /// 1. Traverse to node at (index - 1)
    /// 2. Insert new node between (index-1) and (index)
    ///
    /// This is why linked lists are "good at insertion" - the actual
    /// insertion is O(1), but finding the position is O(n).
    /// </summary>
    public void InsertAt(int index, T data)
    {
        if (index < 0 || index > _count)
            throw new IndexOutOfRangeException();

        if (index == 0)
        {
            AddFirst(data);
            return;
        }

        if (index == _count)
        {
            AddLast(data);
            return;
        }

        // Traverse to node before insertion point
        var current = _head;
        for (int i = 0; i < index - 1; i++)
        {
            current = current!.Next;
        }

        // Insert new node
        var newNode = new SinglyNode<T>(data);
        newNode.Next = current!.Next;
        current.Next = newNode;
        _count++;
    }

    /// <summary>
    /// Remove first element - O(1)
    ///
    /// HOW IT WORKS:
    /// 1. Save head's data
    /// 2. Move head to next node
    /// 3. If list becomes empty, update tail too
    ///
    /// Before:  head → [A] → [B] → [C]
    /// After:   head → [B] → [C]    (A is removed)
    /// </summary>
    public T RemoveFirst()
    {
        if (_head == null)
            throw new InvalidOperationException("List is empty");

        T data = _head.Data;
        _head = _head.Next;
        _count--;

        if (_head == null) // List became empty
            _tail = null;

        return data;
    }

    /// <summary>
    /// Remove last element - O(n) for singly linked list!
    ///
    /// WHY O(n)?
    /// We need to find the second-to-last node to update its Next pointer.
    /// In singly linked list, we can only traverse forward, so we must
    /// start from head.
    ///
    /// This is where doubly linked list shines - it can do this in O(1).
    /// </summary>
    public T RemoveLast()
    {
        if (_head == null)
            throw new InvalidOperationException("List is empty");

        if (_head == _tail) // Only one element
        {
            T data = _head.Data;
            _head = null;
            _tail = null;
            _count--;
            return data;
        }

        // Find second-to-last node
        var current = _head;
        while (current!.Next != _tail)
        {
            current = current.Next;
        }

        T tailData = _tail!.Data;
        current.Next = null;
        _tail = current;
        _count--;

        return tailData;
    }

    /// <summary>
    /// Get element at index - O(n)
    ///
    /// WHY O(n)?
    /// Unlike arrays, we can't calculate memory address directly.
    /// We must traverse from head, following pointers one by one.
    /// </summary>
    public T GetAt(int index)
    {
        if (index < 0 || index >= _count)
            throw new IndexOutOfRangeException();

        var current = _head;
        for (int i = 0; i < index; i++)
        {
            current = current!.Next;
        }

        return current!.Data;
    }

    /// <summary>
    /// Search for element - O(n)
    /// </summary>
    public bool Contains(T data)
    {
        var current = _head;
        while (current != null)
        {
            if (EqualityComparer<T>.Default.Equals(current.Data, data))
                return true;
            current = current.Next;
        }
        return false;
    }

    /// <summary>
    /// Reverse the list - O(n)
    ///
    /// HOW IT WORKS:
    /// Use three pointers: prev, current, next
    /// At each step, reverse the direction of one pointer
    ///
    /// Step by step for [A] → [B] → [C]:
    ///
    /// Initial:   null ← prev   current → [A] → [B] → [C]
    /// Step 1:    null ← [A]    current → [B] → [C]
    /// Step 2:    null ← [A] ← [B]   current → [C]
    /// Step 3:    null ← [A] ← [B] ← [C]   current → null
    /// </summary>
    public void Reverse()
    {
        SinglyNode<T>? prev = null;
        SinglyNode<T>? current = _head;
        _tail = _head; // Old head becomes new tail

        while (current != null)
        {
            var next = current.Next;  // Save next
            current.Next = prev;      // Reverse pointer
            prev = current;           // Move prev forward
            current = next;           // Move current forward
        }

        _head = prev;
    }

    public override string ToString()
    {
        if (_head == null) return "Empty";

        var parts = new List<string>();
        var current = _head;
        while (current != null)
        {
            parts.Add(current.Data?.ToString() ?? "null");
            current = current.Next;
        }
        return string.Join(" → ", parts);
    }
}


// ═══════════════════════════════════════════════════════════════════════════════
//                           DOUBLY LINKED LIST
// ═══════════════════════════════════════════════════════════════════════════════

/// <summary>
/// Node for doubly linked list - contains pointers to both prev and next.
/// </summary>
public class DoublyNode<T>
{
    public T Data { get; set; }
    public DoublyNode<T>? Prev { get; set; }
    public DoublyNode<T>? Next { get; set; }

    public DoublyNode(T data)
    {
        Data = data;
        Prev = null;
        Next = null;
    }
}

/// <summary>
/// Doubly Linked List Implementation
///
/// ADVANTAGES OVER SINGLY LINKED LIST:
/// • Can traverse in both directions
/// • O(1) removal from end (no need to find previous node)
/// • O(1) removal when you have reference to the node
///
/// DISADVANTAGES:
/// • More memory per node (extra pointer)
/// • More complex insertion/deletion (more pointers to update)
/// </summary>
public class DoublyLinkedList<T>
{
    private DoublyNode<T>? _head;
    private DoublyNode<T>? _tail;
    private int _count;

    public int Count => _count;
    public bool IsEmpty => _count == 0;

    /// <summary>
    /// Add at beginning - O(1)
    /// </summary>
    public void AddFirst(T data)
    {
        var newNode = new DoublyNode<T>(data);

        if (_head == null)
        {
            _head = newNode;
            _tail = newNode;
        }
        else
        {
            newNode.Next = _head;
            _head.Prev = newNode;
            _head = newNode;
        }

        _count++;
    }

    /// <summary>
    /// Add at end - O(1)
    /// </summary>
    public void AddLast(T data)
    {
        var newNode = new DoublyNode<T>(data);

        if (_tail == null)
        {
            _head = newNode;
            _tail = newNode;
        }
        else
        {
            newNode.Prev = _tail;
            _tail.Next = newNode;
            _tail = newNode;
        }

        _count++;
    }

    /// <summary>
    /// Remove first - O(1)
    /// </summary>
    public T RemoveFirst()
    {
        if (_head == null)
            throw new InvalidOperationException("List is empty");

        T data = _head.Data;

        if (_head == _tail)
        {
            _head = null;
            _tail = null;
        }
        else
        {
            _head = _head.Next;
            _head!.Prev = null;
        }

        _count--;
        return data;
    }

    /// <summary>
    /// Remove last - O(1)  ← This is the KEY advantage over singly linked list!
    ///
    /// HOW IT WORKS:
    /// Because we have a prev pointer, we can directly access the
    /// second-to-last node without traversing from head!
    /// </summary>
    public T RemoveLast()
    {
        if (_tail == null)
            throw new InvalidOperationException("List is empty");

        T data = _tail.Data;

        if (_head == _tail)
        {
            _head = null;
            _tail = null;
        }
        else
        {
            _tail = _tail.Prev;
            _tail!.Next = null;
        }

        _count--;
        return data;
    }

    /// <summary>
    /// Remove specific node - O(1) when you have the node reference!
    ///
    /// This is very useful for LRU cache implementation where we store
    /// node references in a hash map.
    /// </summary>
    public void RemoveNode(DoublyNode<T> node)
    {
        if (node == _head)
        {
            RemoveFirst();
            return;
        }

        if (node == _tail)
        {
            RemoveLast();
            return;
        }

        // Node is in the middle
        node.Prev!.Next = node.Next;
        node.Next!.Prev = node.Prev;
        _count--;
    }

    /// <summary>
    /// Move node to front - O(1) with node reference
    /// Common operation in LRU cache!
    /// </summary>
    public void MoveToFront(DoublyNode<T> node)
    {
        if (node == _head) return;

        // Remove from current position
        if (node == _tail)
        {
            _tail = _tail.Prev;
            _tail!.Next = null;
        }
        else
        {
            node.Prev!.Next = node.Next;
            node.Next!.Prev = node.Prev;
        }

        // Add to front
        node.Prev = null;
        node.Next = _head;
        _head!.Prev = node;
        _head = node;
    }

    public DoublyNode<T>? GetHead() => _head;
    public DoublyNode<T>? GetTail() => _tail;

    public override string ToString()
    {
        if (_head == null) return "Empty";

        var parts = new List<string>();
        var current = _head;
        while (current != null)
        {
            parts.Add(current.Data?.ToString() ?? "null");
            current = current.Next;
        }
        return string.Join(" ↔ ", parts);
    }

    /// <summary>
    /// Traverse backwards (only possible with doubly linked list)
    /// </summary>
    public string ToStringReverse()
    {
        if (_tail == null) return "Empty";

        var parts = new List<string>();
        var current = _tail;
        while (current != null)
        {
            parts.Add(current.Data?.ToString() ?? "null");
            current = current.Prev;
        }
        return string.Join(" ↔ ", parts);
    }
}


// ═══════════════════════════════════════════════════════════════════════════════
//                              DEMONSTRATION
// ═══════════════════════════════════════════════════════════════════════════════

public static class LinkedListDemo
{
    public static void Demo()
    {
        Console.WriteLine("═══════════════════════════════════════════════════════════════");
        Console.WriteLine("                    LINKED LIST DEMONSTRATION");
        Console.WriteLine("═══════════════════════════════════════════════════════════════\n");

        DemoSinglyLinkedList();
        DemoDoublyLinkedList();
    }

    private static void DemoSinglyLinkedList()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│                    SINGLY LINKED LIST                       │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        var list = new SinglyLinkedList<string>();

        Console.WriteLine("Adding elements:");
        Console.WriteLine("─────────────────────────────────────────────────────────────");
        list.AddLast("B");
        Console.WriteLine($"  AddLast('B'): {list}");
        list.AddFirst("A");
        Console.WriteLine($"  AddFirst('A'): {list}");
        list.AddLast("D");
        Console.WriteLine($"  AddLast('D'): {list}");
        list.InsertAt(2, "C");
        Console.WriteLine($"  InsertAt(2, 'C'): {list}");

        Console.WriteLine($"\nList structure: head → {list}\n");

        Console.WriteLine("Accessing elements:");
        Console.WriteLine("─────────────────────────────────────────────────────────────");
        Console.WriteLine($"  GetAt(0): {list.GetAt(0)}");
        Console.WriteLine($"  GetAt(2): {list.GetAt(2)}");
        Console.WriteLine($"  Contains('C'): {list.Contains("C")}");
        Console.WriteLine($"  Contains('Z'): {list.Contains("Z")}");

        Console.WriteLine("\nReversing list:");
        Console.WriteLine("─────────────────────────────────────────────────────────────");
        Console.WriteLine($"  Before: {list}");
        list.Reverse();
        Console.WriteLine($"  After:  {list}");

        Console.WriteLine("\nRemoving elements:");
        Console.WriteLine("─────────────────────────────────────────────────────────────");
        Console.WriteLine($"  RemoveFirst(): {list.RemoveFirst()} → {list}");
        Console.WriteLine($"  RemoveLast():  {list.RemoveLast()} → {list}");
        Console.WriteLine();
    }

    private static void DemoDoublyLinkedList()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│                    DOUBLY LINKED LIST                       │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        var list = new DoublyLinkedList<int>();

        Console.WriteLine("Adding elements:");
        Console.WriteLine("─────────────────────────────────────────────────────────────");
        list.AddLast(1);
        list.AddLast(2);
        list.AddLast(3);
        list.AddLast(4);
        Console.WriteLine($"  Added 1, 2, 3, 4: {list}");

        Console.WriteLine("\nBidirectional traversal (unique to doubly linked):");
        Console.WriteLine("─────────────────────────────────────────────────────────────");
        Console.WriteLine($"  Forward:  {list}");
        Console.WriteLine($"  Backward: {list.ToStringReverse()}");

        Console.WriteLine("\nRemoveLast() is O(1) in doubly linked list:");
        Console.WriteLine("─────────────────────────────────────────────────────────────");
        Console.WriteLine($"  Before: {list}");
        list.RemoveLast();
        Console.WriteLine($"  After RemoveLast(): {list}");
        Console.WriteLine("  No traversal needed - we use the prev pointer!");

        Console.WriteLine("\nMoving node to front (useful for LRU cache):");
        Console.WriteLine("─────────────────────────────────────────────────────────────");
        Console.WriteLine($"  Current: {list}");
        var tail = list.GetTail();
        list.MoveToFront(tail!);
        Console.WriteLine($"  After moving tail to front: {list}");
        Console.WriteLine();
    }
}
