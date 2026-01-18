namespace LeetCodePatterns.DataStructures.Implementations;

/// <summary>
/// ╔══════════════════════════════════════════════════════════════════════════════╗
/// ║                                 GRAPH                                        ║
/// ║                    (Adjacency List & Adjacency Matrix)                       ║
/// ╠══════════════════════════════════════════════════════════════════════════════╣
/// ║                                                                              ║
/// ║  WHAT IS IT?                                                                  ║
/// ║  -----------                                                                  ║
/// ║  A collection of vertices (nodes) connected by edges (links).                ║
/// ║  Graphs model relationships and connections between objects.                 ║
/// ║                                                                              ║
/// ║  TYPES OF GRAPHS                                                             ║
/// ║  ───────────────                                                             ║
/// ║                                                                              ║
/// ║  DIRECTED vs UNDIRECTED:                                                     ║
/// ║                                                                              ║
/// ║  Undirected:        Directed:                                                ║
/// ║    A ─── B            A ───► B                                               ║
/// ║    │     │            │      │                                               ║
/// ║    │     │            ▼      ▼                                               ║
/// ║    C ─── D            C ◄─── D                                               ║
/// ║                                                                              ║
/// ║  WEIGHTED vs UNWEIGHTED:                                                     ║
/// ║                                                                              ║
/// ║  Unweighted:        Weighted:                                                ║
/// ║    A ─── B            A ──5── B                                              ║
/// ║    │     │            │       │                                              ║
/// ║    │     │           3│       │2                                             ║
/// ║    C ─── D            C ──4── D                                              ║
/// ║                                                                              ║
/// ║  GRAPH REPRESENTATIONS                                                       ║
/// ║  ─────────────────────                                                       ║
/// ║                                                                              ║
/// ║  1. ADJACENCY LIST:                                                          ║
/// ║     Each vertex stores list of its neighbors                                 ║
/// ║                                                                              ║
/// ║     Graph:    A ─── B         List representation:                           ║
/// ║               │     │         A: [B, C]                                      ║
/// ║               │     │         B: [A, D]                                      ║
/// ║               C ─── D         C: [A, D]                                      ║
/// ║                               D: [B, C]                                      ║
/// ║                                                                              ║
/// ║     Space: O(V + E)                                                          ║
/// ║     Check edge exists: O(degree)                                             ║
/// ║     Get all neighbors: O(1) to access, O(degree) to iterate                  ║
/// ║     Better for: SPARSE graphs (few edges)                                    ║
/// ║                                                                              ║
/// ║  2. ADJACENCY MATRIX:                                                        ║
/// ║     2D array where matrix[i][j] = 1 if edge exists                           ║
/// ║                                                                              ║
/// ║     Graph:    A ─── B         Matrix (A=0, B=1, C=2, D=3):                    ║
/// ║               │     │            A  B  C  D                                  ║
/// ║               │     │         A[ 0  1  1  0 ]                                ║
/// ║               C ─── D         B[ 1  0  0  1 ]                                ║
/// ║                               C[ 1  0  0  1 ]                                ║
/// ║                               D[ 0  1  1  0 ]                                ║
/// ║                                                                              ║
/// ║     Space: O(V²)                                                             ║
/// ║     Check edge exists: O(1)                                                  ║
/// ║     Get all neighbors: O(V)                                                  ║
/// ║     Better for: DENSE graphs (many edges)                                    ║
/// ║                                                                              ║
/// ║  COMMON OPERATIONS                                                           ║
/// ║  ─────────────────                                                           ║
/// ║                          Adjacency List    Adjacency Matrix                  ║
/// ║  Add vertex:             O(1)              O(V²) - need to resize            ║
/// ║  Add edge:               O(1)              O(1)                              ║
/// ║  Remove edge:            O(E)              O(1)                              ║
/// ║  Check edge:             O(degree)         O(1)                              ║
/// ║  Storage:                O(V + E)          O(V²)                             ║
/// ║                                                                              ║
/// ║  USE CASES                                                                   ║
/// ║  ─────────                                                                   ║
/// ║  • Social networks (friends, followers)                                      ║
/// ║  • Maps and navigation (cities, roads)                                       ║
/// ║  • Web pages (links)                                                         ║
/// ║  • Dependencies (build systems, package managers)                            ║
/// ║  • Recommendations                                                           ║
/// ║  • Network routing                                                           ║
/// ║                                                                              ║
/// ╚══════════════════════════════════════════════════════════════════════════════╝
/// </summary>


// ═══════════════════════════════════════════════════════════════════════════════
//                          ADJACENCY LIST IMPLEMENTATION
// ═══════════════════════════════════════════════════════════════════════════════

/// <summary>
/// Graph using Adjacency List representation
/// Best for sparse graphs where E << V²
/// </summary>
public class GraphAdjList<T> where T : notnull
{
    // Dictionary maps each vertex to its list of neighbors
    private readonly Dictionary<T, List<T>> _adjacencyList;
    private readonly bool _isDirected;

    public int VertexCount => _adjacencyList.Count;
    public bool IsDirected => _isDirected;

    public GraphAdjList(bool isDirected = false)
    {
        _adjacencyList = new Dictionary<T, List<T>>();
        _isDirected = isDirected;
    }

    /// <summary>
    /// Add a vertex - O(1)
    /// </summary>
    public void AddVertex(T vertex)
    {
        if (!_adjacencyList.ContainsKey(vertex))
        {
            _adjacencyList[vertex] = new List<T>();
        }
    }

    /// <summary>
    /// Add an edge - O(1)
    ///
    /// For undirected graph: adds edge both ways
    /// For directed graph: adds edge from source to destination only
    /// </summary>
    public void AddEdge(T source, T destination)
    {
        // Ensure both vertices exist
        AddVertex(source);
        AddVertex(destination);

        // Add edge from source to destination
        if (!_adjacencyList[source].Contains(destination))
        {
            _adjacencyList[source].Add(destination);
        }

        // For undirected graph, add reverse edge too
        if (!_isDirected && !_adjacencyList[destination].Contains(source))
        {
            _adjacencyList[destination].Add(source);
        }
    }

    /// <summary>
    /// Remove an edge - O(E)
    /// </summary>
    public bool RemoveEdge(T source, T destination)
    {
        if (!_adjacencyList.ContainsKey(source))
            return false;

        bool removed = _adjacencyList[source].Remove(destination);

        if (!_isDirected && _adjacencyList.ContainsKey(destination))
        {
            _adjacencyList[destination].Remove(source);
        }

        return removed;
    }

    /// <summary>
    /// Check if edge exists - O(degree)
    /// </summary>
    public bool HasEdge(T source, T destination)
    {
        return _adjacencyList.ContainsKey(source) &&
               _adjacencyList[source].Contains(destination);
    }

    /// <summary>
    /// Get all neighbors of a vertex - O(1)
    /// </summary>
    public IEnumerable<T> GetNeighbors(T vertex)
    {
        if (_adjacencyList.TryGetValue(vertex, out var neighbors))
        {
            return neighbors;
        }
        return Enumerable.Empty<T>();
    }

    /// <summary>
    /// Get degree of a vertex (number of edges)
    /// </summary>
    public int GetDegree(T vertex)
    {
        return _adjacencyList.TryGetValue(vertex, out var neighbors) ? neighbors.Count : 0;
    }

    /// <summary>
    /// Get all vertices
    /// </summary>
    public IEnumerable<T> GetVertices()
    {
        return _adjacencyList.Keys;
    }

    /// <summary>
    /// BFS Traversal - O(V + E)
    ///
    /// HOW IT WORKS:
    /// 1. Start from source vertex, mark as visited
    /// 2. Add to queue
    /// 3. While queue not empty:
    ///    - Dequeue vertex
    ///    - Visit all unvisited neighbors, add to queue
    ///
    /// Use cases: Shortest path (unweighted), level-order traversal
    /// </summary>
    public IEnumerable<T> BFS(T start)
    {
        if (!_adjacencyList.ContainsKey(start))
            yield break;

        var visited = new HashSet<T>();
        var queue = new Queue<T>();

        visited.Add(start);
        queue.Enqueue(start);

        while (queue.Count > 0)
        {
            T current = queue.Dequeue();
            yield return current;

            foreach (T neighbor in GetNeighbors(current))
            {
                if (!visited.Contains(neighbor))
                {
                    visited.Add(neighbor);
                    queue.Enqueue(neighbor);
                }
            }
        }
    }

    /// <summary>
    /// DFS Traversal (Iterative) - O(V + E)
    ///
    /// HOW IT WORKS:
    /// 1. Start from source vertex
    /// 2. Add to stack
    /// 3. While stack not empty:
    ///    - Pop vertex
    ///    - If not visited, mark visited and process
    ///    - Push all unvisited neighbors to stack
    ///
    /// Use cases: Path finding, cycle detection, topological sort
    /// </summary>
    public IEnumerable<T> DFS(T start)
    {
        if (!_adjacencyList.ContainsKey(start))
            yield break;

        var visited = new HashSet<T>();
        var stack = new Stack<T>();

        stack.Push(start);

        while (stack.Count > 0)
        {
            T current = stack.Pop();

            if (visited.Contains(current))
                continue;

            visited.Add(current);
            yield return current;

            // Add neighbors in reverse to maintain left-to-right order
            var neighbors = GetNeighbors(current).ToList();
            for (int i = neighbors.Count - 1; i >= 0; i--)
            {
                if (!visited.Contains(neighbors[i]))
                {
                    stack.Push(neighbors[i]);
                }
            }
        }
    }

    /// <summary>
    /// DFS Traversal (Recursive) - O(V + E)
    /// </summary>
    public IEnumerable<T> DFSRecursive(T start)
    {
        var visited = new HashSet<T>();
        var result = new List<T>();
        DFSHelper(start, visited, result);
        return result;
    }

    private void DFSHelper(T vertex, HashSet<T> visited, List<T> result)
    {
        if (!_adjacencyList.ContainsKey(vertex) || visited.Contains(vertex))
            return;

        visited.Add(vertex);
        result.Add(vertex);

        foreach (T neighbor in GetNeighbors(vertex))
        {
            DFSHelper(neighbor, visited, result);
        }
    }

    /// <summary>
    /// Find shortest path using BFS (unweighted graph)
    /// Returns null if no path exists
    /// </summary>
    public List<T>? FindShortestPath(T start, T end)
    {
        if (!_adjacencyList.ContainsKey(start) || !_adjacencyList.ContainsKey(end))
            return null;

        var visited = new HashSet<T>();
        var queue = new Queue<T>();
        var parent = new Dictionary<T, T>();

        visited.Add(start);
        queue.Enqueue(start);

        while (queue.Count > 0)
        {
            T current = queue.Dequeue();

            if (current.Equals(end))
            {
                // Reconstruct path
                var path = new List<T>();
                T node = end;
                while (!node.Equals(start))
                {
                    path.Add(node);
                    node = parent[node];
                }
                path.Add(start);
                path.Reverse();
                return path;
            }

            foreach (T neighbor in GetNeighbors(current))
            {
                if (!visited.Contains(neighbor))
                {
                    visited.Add(neighbor);
                    parent[neighbor] = current;
                    queue.Enqueue(neighbor);
                }
            }
        }

        return null; // No path found
    }

    /// <summary>
    /// Detect cycle in graph
    /// </summary>
    public bool HasCycle()
    {
        var visited = new HashSet<T>();
        var recursionStack = new HashSet<T>(); // For directed graphs

        foreach (var vertex in _adjacencyList.Keys)
        {
            if (_isDirected)
            {
                if (HasCycleDirectedDFS(vertex, visited, recursionStack))
                    return true;
            }
            else
            {
                if (HasCycleUndirectedDFS(vertex, default!, visited))
                    return true;
            }
        }

        return false;
    }

    private bool HasCycleDirectedDFS(T vertex, HashSet<T> visited, HashSet<T> recursionStack)
    {
        if (recursionStack.Contains(vertex))
            return true;
        if (visited.Contains(vertex))
            return false;

        visited.Add(vertex);
        recursionStack.Add(vertex);

        foreach (var neighbor in GetNeighbors(vertex))
        {
            if (HasCycleDirectedDFS(neighbor, visited, recursionStack))
                return true;
        }

        recursionStack.Remove(vertex);
        return false;
    }

    private bool HasCycleUndirectedDFS(T vertex, T parent, HashSet<T> visited)
    {
        if (visited.Contains(vertex))
            return true;

        visited.Add(vertex);

        foreach (var neighbor in GetNeighbors(vertex))
        {
            if (!neighbor.Equals(parent))
            {
                if (HasCycleUndirectedDFS(neighbor, vertex, visited))
                    return true;
            }
        }

        return false;
    }

    public override string ToString()
    {
        var lines = new List<string>();
        lines.Add($"Graph ({(_isDirected ? "Directed" : "Undirected")}, {VertexCount} vertices)");
        lines.Add(new string('─', 50));

        foreach (var kvp in _adjacencyList)
        {
            string neighbors = kvp.Value.Count > 0
                ? string.Join(", ", kvp.Value)
                : "(no neighbors)";
            lines.Add($"  {kvp.Key} → [{neighbors}]");
        }

        return string.Join("\n", lines);
    }
}


// ═══════════════════════════════════════════════════════════════════════════════
//                         ADJACENCY MATRIX IMPLEMENTATION
// ═══════════════════════════════════════════════════════════════════════════════

/// <summary>
/// Graph using Adjacency Matrix representation
/// Best for dense graphs where E approaches V²
/// Uses integer indices for vertices
/// </summary>
public class GraphAdjMatrix
{
    private int[,] _matrix;        // The adjacency matrix
    private readonly bool _isDirected;
    private readonly bool _isWeighted;
    private int _vertexCount;

    public int VertexCount => _vertexCount;
    public bool IsDirected => _isDirected;
    public bool IsWeighted => _isWeighted;

    public GraphAdjMatrix(int vertexCount, bool isDirected = false, bool isWeighted = false)
    {
        _vertexCount = vertexCount;
        _isDirected = isDirected;
        _isWeighted = isWeighted;
        _matrix = new int[vertexCount, vertexCount];

        // Initialize with 0 (no edge) or infinity for weighted graphs
        int noEdge = isWeighted ? int.MaxValue : 0;
        for (int i = 0; i < vertexCount; i++)
        {
            for (int j = 0; j < vertexCount; j++)
            {
                _matrix[i, j] = i == j ? 0 : noEdge;
            }
        }
    }

    /// <summary>
    /// Add an edge - O(1)
    /// </summary>
    public void AddEdge(int source, int destination, int weight = 1)
    {
        ValidateVertex(source);
        ValidateVertex(destination);

        _matrix[source, destination] = weight;

        if (!_isDirected)
        {
            _matrix[destination, source] = weight;
        }
    }

    /// <summary>
    /// Remove an edge - O(1)
    /// </summary>
    public void RemoveEdge(int source, int destination)
    {
        ValidateVertex(source);
        ValidateVertex(destination);

        int noEdge = _isWeighted ? int.MaxValue : 0;
        _matrix[source, destination] = noEdge;

        if (!_isDirected)
        {
            _matrix[destination, source] = noEdge;
        }
    }

    /// <summary>
    /// Check if edge exists - O(1)
    /// </summary>
    public bool HasEdge(int source, int destination)
    {
        ValidateVertex(source);
        ValidateVertex(destination);

        if (_isWeighted)
        {
            return _matrix[source, destination] != int.MaxValue && source != destination;
        }
        return _matrix[source, destination] != 0;
    }

    /// <summary>
    /// Get edge weight - O(1)
    /// </summary>
    public int GetWeight(int source, int destination)
    {
        ValidateVertex(source);
        ValidateVertex(destination);
        return _matrix[source, destination];
    }

    /// <summary>
    /// Get all neighbors of a vertex - O(V)
    /// </summary>
    public IEnumerable<int> GetNeighbors(int vertex)
    {
        ValidateVertex(vertex);

        for (int i = 0; i < _vertexCount; i++)
        {
            if (HasEdge(vertex, i))
            {
                yield return i;
            }
        }
    }

    /// <summary>
    /// Get degree of a vertex
    /// </summary>
    public int GetDegree(int vertex)
    {
        ValidateVertex(vertex);
        return GetNeighbors(vertex).Count();
    }

    /// <summary>
    /// BFS Traversal - O(V²) due to neighbor lookup
    /// </summary>
    public IEnumerable<int> BFS(int start)
    {
        ValidateVertex(start);

        var visited = new bool[_vertexCount];
        var queue = new Queue<int>();

        visited[start] = true;
        queue.Enqueue(start);

        while (queue.Count > 0)
        {
            int current = queue.Dequeue();
            yield return current;

            foreach (int neighbor in GetNeighbors(current))
            {
                if (!visited[neighbor])
                {
                    visited[neighbor] = true;
                    queue.Enqueue(neighbor);
                }
            }
        }
    }

    /// <summary>
    /// DFS Traversal - O(V²)
    /// </summary>
    public IEnumerable<int> DFS(int start)
    {
        ValidateVertex(start);

        var visited = new bool[_vertexCount];
        var stack = new Stack<int>();

        stack.Push(start);

        while (stack.Count > 0)
        {
            int current = stack.Pop();

            if (visited[current])
                continue;

            visited[current] = true;
            yield return current;

            // Add neighbors in reverse order
            var neighbors = GetNeighbors(current).ToList();
            for (int i = neighbors.Count - 1; i >= 0; i--)
            {
                if (!visited[neighbors[i]])
                {
                    stack.Push(neighbors[i]);
                }
            }
        }
    }

    private void ValidateVertex(int vertex)
    {
        if (vertex < 0 || vertex >= _vertexCount)
        {
            throw new ArgumentOutOfRangeException(nameof(vertex),
                $"Vertex must be between 0 and {_vertexCount - 1}");
        }
    }

    /// <summary>
    /// Get visual representation of the matrix
    /// </summary>
    public override string ToString()
    {
        var lines = new List<string>();
        lines.Add($"Adjacency Matrix ({(_isDirected ? "Directed" : "Undirected")}" +
                  $"{(_isWeighted ? ", Weighted" : "")}, {_vertexCount} vertices)");
        lines.Add(new string('─', 50));

        // Header row
        string header = "    ";
        for (int i = 0; i < _vertexCount; i++)
        {
            header += $"{i,4}";
        }
        lines.Add(header);

        // Matrix rows
        for (int i = 0; i < _vertexCount; i++)
        {
            string row = $"{i,3}[";
            for (int j = 0; j < _vertexCount; j++)
            {
                if (_isWeighted && _matrix[i, j] == int.MaxValue)
                {
                    row += "   ∞";
                }
                else
                {
                    row += $"{_matrix[i, j],4}";
                }
            }
            row += " ]";
            lines.Add(row);
        }

        return string.Join("\n", lines);
    }
}


// ═══════════════════════════════════════════════════════════════════════════════
//                    WEIGHTED GRAPH (ADJACENCY LIST WITH WEIGHTS)
// ═══════════════════════════════════════════════════════════════════════════════

/// <summary>
/// Weighted edge for weighted graph
/// </summary>
public class WeightedEdge<T>
{
    public T Destination { get; }
    public int Weight { get; }

    public WeightedEdge(T destination, int weight)
    {
        Destination = destination;
        Weight = weight;
    }
}

/// <summary>
/// Weighted Graph using Adjacency List
/// Useful for shortest path algorithms (Dijkstra, Bellman-Ford)
/// </summary>
public class WeightedGraph<T> where T : notnull
{
    private readonly Dictionary<T, List<WeightedEdge<T>>> _adjacencyList;
    private readonly bool _isDirected;

    public int VertexCount => _adjacencyList.Count;

    public WeightedGraph(bool isDirected = false)
    {
        _adjacencyList = new Dictionary<T, List<WeightedEdge<T>>>();
        _isDirected = isDirected;
    }

    public void AddVertex(T vertex)
    {
        if (!_adjacencyList.ContainsKey(vertex))
        {
            _adjacencyList[vertex] = new List<WeightedEdge<T>>();
        }
    }

    public void AddEdge(T source, T destination, int weight)
    {
        AddVertex(source);
        AddVertex(destination);

        _adjacencyList[source].Add(new WeightedEdge<T>(destination, weight));

        if (!_isDirected)
        {
            _adjacencyList[destination].Add(new WeightedEdge<T>(source, weight));
        }
    }

    public IEnumerable<WeightedEdge<T>> GetEdges(T vertex)
    {
        return _adjacencyList.TryGetValue(vertex, out var edges)
            ? edges
            : Enumerable.Empty<WeightedEdge<T>>();
    }

    public IEnumerable<T> GetVertices() => _adjacencyList.Keys;

    /// <summary>
    /// Dijkstra's Algorithm - O((V + E) log V) with priority queue
    ///
    /// HOW IT WORKS:
    /// 1. Set distance to source = 0, all others = infinity
    /// 2. Use priority queue ordered by distance
    /// 3. For each vertex, relax all edges (update if shorter path found)
    /// 4. Continue until all vertices processed
    ///
    /// LIMITATION: Doesn't work with negative weights!
    /// </summary>
    public Dictionary<T, int> Dijkstra(T source)
    {
        var distances = new Dictionary<T, int>();
        var visited = new HashSet<T>();

        // Initialize all distances to infinity
        foreach (var vertex in _adjacencyList.Keys)
        {
            distances[vertex] = int.MaxValue;
        }
        distances[source] = 0;

        // Priority queue: (distance, vertex)
        var pq = new PriorityQueue<T, int>();
        pq.Enqueue(source, 0);

        while (pq.Count > 0)
        {
            T current = pq.Dequeue();

            if (visited.Contains(current))
                continue;

            visited.Add(current);

            foreach (var edge in GetEdges(current))
            {
                if (visited.Contains(edge.Destination))
                    continue;

                int newDistance = distances[current] + edge.Weight;

                if (newDistance < distances[edge.Destination])
                {
                    distances[edge.Destination] = newDistance;
                    pq.Enqueue(edge.Destination, newDistance);
                }
            }
        }

        return distances;
    }

    public override string ToString()
    {
        var lines = new List<string>();
        lines.Add($"Weighted Graph ({(_isDirected ? "Directed" : "Undirected")}, {VertexCount} vertices)");
        lines.Add(new string('─', 50));

        foreach (var kvp in _adjacencyList)
        {
            var edges = kvp.Value.Select(e => $"{e.Destination}({e.Weight})");
            string edgeStr = edges.Any() ? string.Join(", ", edges) : "(no edges)";
            lines.Add($"  {kvp.Key} → [{edgeStr}]");
        }

        return string.Join("\n", lines);
    }
}


// ═══════════════════════════════════════════════════════════════════════════════
//                              DEMONSTRATION
// ═══════════════════════════════════════════════════════════════════════════════

public static class GraphDemo
{
    public static void Demo()
    {
        Console.WriteLine("═══════════════════════════════════════════════════════════════");
        Console.WriteLine("                      GRAPH DEMONSTRATION");
        Console.WriteLine("═══════════════════════════════════════════════════════════════\n");

        DemoAdjacencyList();
        DemoAdjacencyMatrix();
        DemoWeightedGraph();
    }

    private static void DemoAdjacencyList()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│              ADJACENCY LIST REPRESENTATION                   │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        Console.WriteLine("Creating an undirected graph:");
        Console.WriteLine("    A ─── B");
        Console.WriteLine("    │ \\   │");
        Console.WriteLine("    │  \\  │");
        Console.WriteLine("    C ─── D\n");

        var graph = new GraphAdjList<string>();

        // Add edges (vertices are added automatically)
        graph.AddEdge("A", "B");
        graph.AddEdge("A", "C");
        graph.AddEdge("A", "D");
        graph.AddEdge("B", "D");
        graph.AddEdge("C", "D");

        Console.WriteLine(graph);

        Console.WriteLine("\n\nTraversals from vertex A:");
        Console.WriteLine("─────────────────────────────────────────────────────────────");
        Console.WriteLine($"  BFS: [{string.Join(" → ", graph.BFS("A"))}]");
        Console.WriteLine($"  DFS: [{string.Join(" → ", graph.DFS("A"))}]");

        Console.WriteLine("\nShortest path from A to D:");
        var path = graph.FindShortestPath("A", "D");
        Console.WriteLine($"  Path: [{string.Join(" → ", path ?? new List<string>())}]");

        Console.WriteLine($"\nHas cycle: {graph.HasCycle()}");

        // Directed graph example
        Console.WriteLine("\n\nCreating a directed graph:");
        Console.WriteLine("    A ───► B");
        Console.WriteLine("    │      │");
        Console.WriteLine("    ▼      ▼");
        Console.WriteLine("    C ◄─── D\n");

        var directedGraph = new GraphAdjList<string>(isDirected: true);
        directedGraph.AddEdge("A", "B");
        directedGraph.AddEdge("A", "C");
        directedGraph.AddEdge("B", "D");
        directedGraph.AddEdge("D", "C");

        Console.WriteLine(directedGraph);
        Console.WriteLine($"\nDFS from A: [{string.Join(" → ", directedGraph.DFS("A"))}]");
        Console.WriteLine();
    }

    private static void DemoAdjacencyMatrix()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│             ADJACENCY MATRIX REPRESENTATION                  │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        Console.WriteLine("Creating the same undirected graph with matrix:");
        Console.WriteLine("    0 ─── 1    (vertices as numbers 0-3)");
        Console.WriteLine("    │ \\   │");
        Console.WriteLine("    │  \\  │");
        Console.WriteLine("    2 ─── 3\n");

        var matrix = new GraphAdjMatrix(4, isDirected: false);

        matrix.AddEdge(0, 1);
        matrix.AddEdge(0, 2);
        matrix.AddEdge(0, 3);
        matrix.AddEdge(1, 3);
        matrix.AddEdge(2, 3);

        Console.WriteLine(matrix);

        Console.WriteLine("\nEdge queries (O(1) lookup!):");
        Console.WriteLine("─────────────────────────────────────────────────────────────");
        Console.WriteLine($"  HasEdge(0, 1): {matrix.HasEdge(0, 1)}");
        Console.WriteLine($"  HasEdge(1, 2): {matrix.HasEdge(1, 2)}");
        Console.WriteLine($"  Degree of vertex 0: {matrix.GetDegree(0)}");

        Console.WriteLine($"\nBFS from 0: [{string.Join(" → ", matrix.BFS(0))}]");
        Console.WriteLine($"DFS from 0: [{string.Join(" → ", matrix.DFS(0))}]");
        Console.WriteLine();
    }

    private static void DemoWeightedGraph()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│                    WEIGHTED GRAPH                            │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘\n");

        Console.WriteLine("Creating a weighted graph (for shortest paths):");
        Console.WriteLine("         2");
        Console.WriteLine("    A ─────── B");
        Console.WriteLine("    │ \\       │");
        Console.WriteLine("   4│  \\1     │3");
        Console.WriteLine("    │   \\     │");
        Console.WriteLine("    C ─────── D");
        Console.WriteLine("         5\n");

        var weighted = new WeightedGraph<string>();
        weighted.AddEdge("A", "B", 2);
        weighted.AddEdge("A", "C", 4);
        weighted.AddEdge("A", "D", 1);
        weighted.AddEdge("B", "D", 3);
        weighted.AddEdge("C", "D", 5);

        Console.WriteLine(weighted);

        Console.WriteLine("\n\nDijkstra's Algorithm from A:");
        Console.WriteLine("─────────────────────────────────────────────────────────────");
        var distances = weighted.Dijkstra("A");

        foreach (var kvp in distances.OrderBy(k => k.Value))
        {
            Console.WriteLine($"  Distance to {kvp.Key}: {kvp.Value}");
        }

        Console.WriteLine("\nExplanation:");
        Console.WriteLine("  A→A: 0 (itself)");
        Console.WriteLine("  A→D: 1 (direct edge)");
        Console.WriteLine("  A→B: 2 (direct edge, or A→D→B = 1+3 = 4, direct is shorter)");
        Console.WriteLine("  A→C: 4 (direct edge, or A→D→C = 1+5 = 6, direct is shorter)");
        Console.WriteLine();
    }
}
