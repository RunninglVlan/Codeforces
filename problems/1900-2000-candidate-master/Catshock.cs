using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

// https://codeforces.com/contest/2154/problem/D
int tests = Math.Clamp(int.Parse(Console.ReadLine()!), 1, 10_000);
for (var i = 0; i < tests; i++) {
    Debug.WriteLine($"test case {i + 1}");
    int treeSize = Math.Clamp(int.Parse(Console.ReadLine()!), 2, 200_000);
    var tree = new Tree(treeSize);
    tree.Read();
    tree.FindPath(1, treeSize, out var operations);
    Console.WriteLine(operations.Count);
    foreach (string operation in operations) {
        Console.WriteLine(operation);
    }
}

class Tree : IGrid<Node> {
    readonly Pathfinding<Node> pathfinding;
    readonly Dictionary<int, Node> nodes;

    public Tree(int size) {
        pathfinding = new(this);
        nodes = new Dictionary<int, Node>(size);
        for (var i = 0; i < size; i++) {
            int id = i + 1;
            nodes[id] = new Node(id);
        }
    }

    public void Read() {
        for (var _ = 0; _ < nodes.Count - 1; _++) {
            string[] edge = Console.ReadLine()!.Split(' ');
            int u = Math.Clamp(int.Parse(edge.First()), 1, nodes.Count);
            int v = Math.Clamp(int.Parse(edge.Last()), 1, nodes.Count);
            nodes[u].Connections.Add(v);
            nodes[v].Connections.Add(u);
        }
        PrintTree(1);
    }

    /// Created with Claude help
    void PrintTree(int current, int parent = -1, string prefix = "", bool isRoot = true, bool isLast = true) {
        if (isRoot) {
            Debug.WriteLine(current);
        } else {
            string currentLines = isLast ? "└─ " : "├─ ";
            Debug.WriteLine($"{prefix}{currentLines}{current}");
        }
        int[] children = [.. nodes[current].Connections.Where(it => it != parent)];
        string childLines = isLast ? "   " : "│  ";
        string childPrefix = isRoot ? "" : $"{prefix}{childLines}";
        for (var i = 0; i < children.Length; i++) {
            bool isLastChild = i == children.Length - 1;
            PrintTree(children[i], current, childPrefix, isRoot: false, isLastChild);
        }
    }

    [SuppressMessage("ReSharper", "LoopCanBeConvertedToQuery")]
    public void FindPath(int startId, int endId, out List<string> operations) {
        var start = nodes[startId];
        var path = pathfinding.Path(start, nodes[endId])!;
        operations = [];
        for (var i = 0; i < path.Count - 1; i++) {
            var current = path[i];
            var next = path[i + 1];
            if (current.Connections.Count == 1) {
                operations.Add(Operation.MOVE_TO_ADJACENT);
                continue;
            }
            int[] connections = [.. current.Connections.Where(it => it != next.Id)];
            for (var j = 0; j < connections.Length; j++) {
                int id = connections[j];
                operations.Add(Operation.DESTROY_NODE + id);
                operations.Add(Operation.MOVE_TO_ADJACENT);
                if (j == connections.Length - 1) {
                    continue;
                }
                operations.Add(Operation.MOVE_TO_ADJACENT);
            }
        }
    }

    IEnumerable<Node> IGrid<Node>.Next(Node current) {
        return current.Connections.Select(id => nodes[id]);
    }
}

record Node(int Id) {
    public List<int> Connections { get; } = [];
}

static class Operation {
    public const string MOVE_TO_ADJACENT = "1";
    public const string DESTROY_NODE = "2 ";
}

class Pathfinding<T>(IGrid<T> grid) where T : IEquatable<T> {
    /// BFS to end
    public List<T>? Path(T start, T end) {
        Queue<Node> queue = [];
        HashSet<T> visited = [];
        var startNode = new Node(start);
        queue.Enqueue(startNode);
        visited.Add(start);
        while (queue.TryDequeue(out var current)) {
            if (current.reference.Equals(end)) {
                return Reconstruct(current);
            }
            foreach (var next in grid.Next(current.reference)) {
                if (!visited.Add(next)) {
                    continue;
                }
                queue.Enqueue(new Node(next) { parent = current });
            }
        }
        return null;
    }

    static List<T> Reconstruct(Node end) {
        var path = new List<T>();
        var current = end;
        while (current != null) {
            path.Add(current.reference);
            current = current.parent;
        }
        path.Reverse();
        return path;
    }

    class Node(T reference) {
        public readonly T reference = reference;
        public Node? parent;
    }
}

interface IGrid<T> {
    IEnumerable<T> Next(T current);
}

static class Debug {
    /// Reads line from Console and also writes it to Console.Error
    public static string? ReadLine() {
        string? line = Console.ReadLine();
        Console.Error.WriteLine(line);
        return line;
    }

    public static void WriteLine(object line) {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.Error.WriteLine(line);
        Console.ResetColor();
    }
}
