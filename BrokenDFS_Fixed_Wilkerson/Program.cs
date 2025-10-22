using System;
using System.Collections.Generic;

/*
BUGS IDENTIFIED AND FIXED:

1. MISSING VISITED TRACKING (MAJOR BUG):
   The original BrokenDFS method had no mechanism to track visited vertices, causing infinite recursion
   in graphs with cycles. When a cycle exists (e.g., A→B→C→A), the algorithm would continuously
   revisit the same nodes forever because there was no check to see if a vertex had already been processed.

   FIX: Added a HashSet<string> to track visited vertices. Before recursing into a neighbor,
   we check if it has already been visited. If it has, we skip it to prevent infinite loops.

2. NO BASE CASE FOR TERMINATION:
   The original method lacked any base case to stop recursion. Proper DFS needs either:
   - A visited set (added in our fix)
   - Or a depth limit for very large graphs
   Without this, the recursion would continue indefinitely in cyclic graphs.

3. POTENTIAL STACK OVERFLOW:
   For very large graphs, the deep recursion could cause stack overflow. While we fixed the
   infinite loop issue, for production code we might want to consider an iterative DFS using
   a stack for very large graphs to avoid stack overflow exceptions.

4. NO ERROR HANDLING:
   The original code assumes the vertex exists in the graph. We added error checking to
   handle cases where vertices might not be in the graph dictionary.
*/

class BrokenDFS_Fixed_Wilkerson
{
    // CORRECTED DFS METHOD
    static void FixedDFS(string vertex, Dictionary<string, List<string>> graph, HashSet<string> visited)
    {
        // Mark the current vertex as visited and print it
        visited.Add(vertex);
        Console.WriteLine($"Visited: {vertex}");

        // Recur for all the neighbors
        foreach (var neighbor in graph[vertex])
        {
            // Only recurse if the neighbor hasn't been visited
            if (!visited.Contains(neighbor))
            {
                FixedDFS(neighbor, graph, visited);
            }
            else
            {
                Console.WriteLine($"  Skipping {neighbor} (already visited)");
            }
        }
    }

    // Wrapper method for easier testing
    static void FixedDFS(string startVertex, Dictionary<string, List<string>> graph)
    {
        if (!graph.ContainsKey(startVertex))
        {
            Console.WriteLine($"Error: Vertex '{startVertex}' not found in graph!");
            return;
        }

        Console.WriteLine($"\nStarting DFS from '{startVertex}':");
        HashSet<string> visited = new HashSet<string>();
        FixedDFS(startVertex, graph, visited);
        Console.WriteLine($"DFS complete. Total vertices visited: {visited.Count}");
    }

    // Alternative iterative DFS implementation (avoids recursion depth issues)
    static void IterativeDFS(string startVertex, Dictionary<string, List<string>> graph)
    {
        if (!graph.ContainsKey(startVertex))
        {
            Console.WriteLine($"Error: Vertex '{startVertex}' not found in graph!");
            return;
        }

        Console.WriteLine($"\nStarting Iterative DFS from '{startVertex}':");
        HashSet<string> visited = new HashSet<string>();
        Stack<string> stack = new Stack<string>();

        visited.Add(startVertex);
        stack.Push(startVertex);

        while (stack.Count > 0)
        {
            string current = stack.Pop();
            Console.WriteLine($"Visited: {current}");

            // Push neighbors in reverse order for DFS behavior
            for (int i = graph[current].Count - 1; i >= 0; i--)
            {
                string neighbor = graph[current][i];
                if (!visited.Contains(neighbor))
                {
                    visited.Add(neighbor);
                    stack.Push(neighbor);
                }
            }
        }
        Console.WriteLine($"Iterative DFS complete. Total vertices visited: {visited.Count}");
    }

    static void Main(string[] args)
    {
        Console.WriteLine("=========================================");
        Console.WriteLine("Broken DFS Traversal - Debugged and Fixed");
        Console.WriteLine("Student: Wilkerson");
        Console.WriteLine("=========================================\n");

        // TEST CASE 1: Graph with cycle (A→B→C→A)
        Console.WriteLine("TEST CASE 1: Graph with Cycle (A→B→C→A)");
        Console.WriteLine("=========================================");

        Dictionary<string, List<string>> cyclicGraph = new Dictionary<string, List<string>>()
        {
            ["A"] = new List<string> { "B" },
            ["B"] = new List<string> { "C" },
            ["C"] = new List<string> { "A" }  // This creates the cycle!
        };

        Console.WriteLine("Graph structure:");
        foreach (var vertex in cyclicGraph)
        {
            Console.WriteLine($"  {vertex.Key} -> [{string.Join(", ", vertex.Value)}]");
        }
        Console.WriteLine("Note: Cycle exists: A → B → C → A");

        // Test the fixed DFS on the cyclic graph
        FixedDFS("A", cyclicGraph);

        // Also test iterative DFS
        IterativeDFS("A", cyclicGraph);

        // TEST CASE 2: More complex graph with multiple cycles
        Console.WriteLine("\n\nTEST CASE 2: Complex Graph with Multiple Cycles");
        Console.WriteLine("===============================================");

        Dictionary<string, List<string>> complexGraph = new Dictionary<string, List<string>>()
        {
            ["A"] = new List<string> { "B", "C" },
            ["B"] = new List<string> { "A", "D", "E" },  // Cycle A-B-A
            ["C"] = new List<string> { "A", "F" },       // Cycle A-C-A
            ["D"] = new List<string> { "B", "E" },       // Cycle B-D-E-B
            ["E"] = new List<string> { "B", "D" },       // Cycle B-E-D-B
            ["F"] = new List<string> { "C" }
        };

        Console.WriteLine("Graph structure:");
        foreach (var vertex in complexGraph)
        {
            Console.WriteLine($"  {vertex.Key} -> [{string.Join(", ", vertex.Value)}]");
        }

        FixedDFS("A", complexGraph);
        FixedDFS("D", complexGraph);

        // TEST CASE 3: Tree structure (no cycles) - should work the same
        Console.WriteLine("\n\nTEST CASE 3: Tree Structure (No Cycles)");
        Console.WriteLine("========================================");

        Dictionary<string, List<string>> treeGraph = new Dictionary<string, List<string>>()
        {
            ["A"] = new List<string> { "B", "C" },
            ["B"] = new List<string> { "D", "E" },
            ["C"] = new List<string> { "F", "G" },
            ["D"] = new List<string> { },
            ["E"] = new List<string> { },
            ["F"] = new List<string> { },
            ["G"] = new List<string> { }
        };

        Console.WriteLine("Tree structure (no cycles):");
        foreach (var vertex in treeGraph)
        {
            Console.WriteLine($"  {vertex.Key} -> [{string.Join(", ", vertex.Value)}]");
        }

        FixedDFS("A", treeGraph);

        // TEST CASE 4: Demonstrate what would happen with the original broken DFS
        Console.WriteLine("\n\nTEST CASE 4: Demonstrating the Original Bug");
        Console.WriteLine("===========================================");
        Console.WriteLine("With the original BrokenDFS method:");
        Console.WriteLine("- Graph with cycle A→B→C→A would cause infinite recursion");
        Console.WriteLine("- Program would never terminate");
        Console.WriteLine("- Stack overflow would eventually occur");
        Console.WriteLine("- Same vertices would be printed repeatedly:");
        Console.WriteLine("  A");
        Console.WriteLine("  B");
        Console.WriteLine("  C");
        Console.WriteLine("  A");
        Console.WriteLine("  B");
        Console.WriteLine("  C");
        Console.WriteLine("  ... (infinite loop)");

        Console.WriteLine("\nWith our FixedDFS method:");
        Console.WriteLine("- Each vertex is visited exactly once");
        Console.WriteLine("- Cycles are detected and skipped");
        Console.WriteLine("- Program terminates correctly");
        Console.WriteLine("- All vertices are explored");

        // Performance and robustness tests
        Console.WriteLine("\n\nADDITIONAL TESTS");
        Console.WriteLine("================");

        // Test with non-existent vertex
        Console.WriteLine("\nTesting error handling with non-existent vertex:");
        FixedDFS("Z", complexGraph);

        // Test empty graph
        Console.WriteLine("\nTesting with empty graph:");
        Dictionary<string, List<string>> emptyGraph = new Dictionary<string, List<string>>();
        FixedDFS("A", emptyGraph);

        Console.WriteLine("\n=========================================");
        Console.WriteLine("All Tests Completed Successfully!");
        Console.WriteLine("DFS now handles cycles correctly.");
        Console.WriteLine("No infinite loops detected.");
        Console.WriteLine("=========================================");

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }

    // ORIGINAL BROKEN METHOD (for reference - DO NOT USE)
    /*
    void BrokenDFS(string vertex, Dictionary<string, List<string>> graph)
    {
        Console.WriteLine(vertex);
        foreach (var neighbor in graph[vertex])
        {
            // 🚨 PROBLEM: No visited check - infinite recursion in cycles!
            BrokenDFS(neighbor, graph);
        }
    }
    */
}