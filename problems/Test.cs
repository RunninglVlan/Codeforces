using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

const string testCase = """
                        4
                        5
                        1 2
                        2 3
                        1 5
                        5 4
                        2
                        1 2
                        4
                        1 2
                        1 3
                        1 4
                        6
                        1 2
                        1 3
                        3 4
                        4 5
                        4 6
                        """;
Console.SetIn(new StringReader(testCase));

// https://codeforces.com/contest/2154/problem/D
int tests = Math.Clamp(int.Parse(Console.ReadLine()!), 1, 10_000);
for (var _ = 0; _ < tests; _++) {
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
    }

    public void FindPath(int start, int end, out List<string> operations) {
        var path = pathfinding.Path(nodes[start], nodes[end])!;
        operations = [Operation.MOVE_TO_ADJACENT];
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
    public const string DESTROY_NODE = "2";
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
                return Reconstruct(startNode, current);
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

    static List<T> Reconstruct(Node start, Node end) {
        var path = new List<T>();
        var current = end;
        while (current != start) {
            path.Add(current!.reference);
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
