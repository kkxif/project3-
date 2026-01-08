using System;
using System.Collections.Generic;
using System.IO;

class Graph
{
    public Dictionary<string, List<(string neighbor, int weight)>> AdjacencyList;

    public Graph()
    {
        AdjacencyList = new Dictionary<string, List<(string, int)>>();
    }

    public void AddEdge(string from, string to, int weight)
    {
        if (!AdjacencyList.ContainsKey(from))
            AdjacencyList[from] = new List<(string, int)>();

        if (!AdjacencyList.ContainsKey(to))
            AdjacencyList[to] = new List<(string, int)>();

        AdjacencyList[from].Add((to, weight));
        AdjacencyList[to].Add((from, weight)); // undirected graph
    }
}

class Program
{
    static void Main()
    {
        
        string unweightedPath = "unweighted_network.csv";
        string weightedPath = "weighted_network.csv";

        Graph unweightedGraph = LoadUnweightedGraph(unweightedPath);
        Graph weightedGraph = LoadWeightedGraph(weightedPath);

        Console.WriteLine("--- Unweighted Network Influence Scores ---");
        foreach (var node in unweightedGraph.AdjacencyList.Keys)
        {
            double score = CalculateInfluenceScoreUnweighted(unweightedGraph, node);
            
            Console.WriteLine($"{node}: {score:F4}");
        }

        Console.WriteLine("\n--- Weighted Network Influence Scores ---");
        foreach (var node in weightedGraph.AdjacencyList.Keys)
        {
            double score = CalculateInfluenceScoreWeighted(weightedGraph, node);
            
            Console.WriteLine($"{node}: {score:F4}");
        }
    }

    static Graph LoadUnweightedGraph(string filePath)
    {
        Graph graph = new Graph();
        if (!File.Exists(filePath))
        {
            Console.WriteLine($"Error: {filePath} not found.");
            return graph;
        }

        var lines = File.ReadAllLines(filePath);

       
        for (int i = 0; i < lines.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(lines[i])) continue;

            var parts = lines[i].Split(',');
          
            if (parts.Length >= 2)
            {
                graph.AddEdge(parts[0].Trim(), parts[1].Trim(), 1);
            }
        }

        return graph;
    }

    static Graph LoadWeightedGraph(string filePath)
    {
        Graph graph = new Graph();
        if (!File.Exists(filePath))
        {
            Console.WriteLine($"Error: {filePath} not found.");
            return graph;
        }

        var lines = File.ReadAllLines(filePath);

        
        for (int i = 1; i < lines.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(lines[i])) continue;

            var parts = lines[i].Split(',');
            if (parts.Length >= 3)
            {
                graph.AddEdge(parts[0].Trim(), parts[1].Trim(), int.Parse(parts[2]));
            }
        }

        return graph;
    }

    static double CalculateInfluenceScoreUnweighted(Graph graph, string startNode)
    {
        var distances = new Dictionary<string, int>();
        var queue = new Queue<string>();

        foreach (var node in graph.AdjacencyList.Keys)
            distances[node] = int.MaxValue;

        distances[startNode] = 0;
        queue.Enqueue(startNode);

        while (queue.Count > 0)
        {
            string current = queue.Dequeue();

            foreach (var (neighbor, _) in graph.AdjacencyList[current])
            {
                if (distances[neighbor] == int.MaxValue)
                {
                    distances[neighbor] = distances[current] + 1;
                    queue.Enqueue(neighbor);
                }
            }
        }

        double sumDistances = 0;
        int n = distances.Count;

        foreach (var node in distances.Keys)
        {
            if (node != startNode && distances[node] != int.MaxValue)
                sumDistances += distances[node];
        }

      
        if (sumDistances == 0) return 0.0;

        return (double)(n - 1) / sumDistances;
    }

    static double CalculateInfluenceScoreWeighted(Graph graph, string startNode)
    {
        var distances = new Dictionary<string, int>();
        
        var pq = new PriorityQueue<string, int>();

        foreach (var node in graph.AdjacencyList.Keys)
            distances[node] = int.MaxValue;

        distances[startNode] = 0;
        pq.Enqueue(startNode, 0);

        while (pq.Count > 0)
        {
          
            string current = pq.Dequeue();

            foreach (var (neighbor, weight) in graph.AdjacencyList[current])
            {
                int newDistance = distances[current] + weight;

                if (newDistance < distances[neighbor])
                {
                    distances[neighbor] = newDistance;
                    pq.Enqueue(neighbor, newDistance);
                }
            }
        }

        double sumDistances = 0;
        int n = distances.Count;

        foreach (var node in distances.Keys)
        {
            if (node != startNode && distances[node] != int.MaxValue)
                sumDistances += distances[node];
        }

        if (sumDistances == 0) return 0.0;

        return (double)(n - 1) / sumDistances;
    }
}