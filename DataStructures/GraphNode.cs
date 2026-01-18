namespace LeetCodePatterns.DataStructures;

/// <summary>
/// Graph node for adjacency list representation.
/// Used in graph traversal problems.
/// </summary>
public class GraphNode
{
    public int Val { get; set; }
    public List<GraphNode> Neighbors { get; set; }

    public GraphNode(int val = 0)
    {
        Val = val;
        Neighbors = new List<GraphNode>();
    }

    /// <summary>
    /// Creates a graph from adjacency list representation.
    /// Example: [[2,4],[1,3],[2,4],[1,3]] creates a graph where:
    /// - Node 1 connects to 2, 4
    /// - Node 2 connects to 1, 3
    /// - Node 3 connects to 2, 4
    /// - Node 4 connects to 1, 3
    /// </summary>
    public static GraphNode? FromAdjacencyList(int[][] adjList)
    {
        if (adjList.Length == 0) return null;

        // Create all nodes first (1-indexed as per LeetCode convention)
        var nodes = new Dictionary<int, GraphNode>();
        for (int i = 1; i <= adjList.Length; i++)
        {
            nodes[i] = new GraphNode(i);
        }

        // Connect neighbors
        for (int i = 0; i < adjList.Length; i++)
        {
            int nodeVal = i + 1;
            foreach (int neighborVal in adjList[i])
            {
                nodes[nodeVal].Neighbors.Add(nodes[neighborVal]);
            }
        }

        return nodes[1];
    }
}
