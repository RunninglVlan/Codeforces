using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;

const string testCase2 = """
                        10000
                        2
                        1 2
                        3
                        2 1
                        1 3
                        3
                        1 2
                        2 3
                        3
                        1 3
                        2 3
                        4
                        2 1
                        3 1
                        1 4
                        4
                        3 1
                        1 2
                        2 4
                        4
                        2 1
                        1 3
                        3 4
                        4
                        2 1
                        1 4
                        3 4
                        4
                        3 2
                        2 1
                        1 4
                        4
                        1 2
                        3 2
                        2 4
                        4
                        1 2
                        2 3
                        3 4
                        4
                        1 2
                        2 4
                        3 4
                        4
                        2 3
                        3 1
                        1 4
                        4
                        1 3
                        3 2
                        2 4
                        4
                        1 3
                        2 3
                        3 4
                        4
                        1 3
                        2 4
                        3 4
                        4
                        2 4
                        3 1
                        1 4
                        4
                        1 4
                        3 2
                        2 4
                        4
                        1 4
                        2 3
                        3 4
                        4
                        1 4
                        2 4
                        3 4
                        5
                        2 1
                        3 1
                        4 1
                        1 5
                        5
                        3 1
                        4 1
                        1 2
                        2 5
                        5
                        2 1
                        4 1
                        1 3
                        3 5
                        5
                        2 1
                        3 1
                        1 4
                        4 5
                        5
                        2 1
                        3 1
                        1 5
                        4 5
                        5
                        3 1
                        4 2
                        2 1
                        1 5
                        5
                        3 1
                        1 2
                        4 2
                        2 5
                        5
                        4 1
                        ...
                        """;
Console.SetIn(new StringReader(testCase2));

// https://codeforces.com/contest/2154/problem/D
var stopwatch = Stopwatch.StartNew();
int tests = Math.Clamp(int.Parse(Debug.ReadLine()!), 1, 10_000);
var trees = new Trees();
for (var i = 0; i < tests; i++) {
    Debug.Log($"test case {i + 1}");
    if (!trees.ReadStartState()) {
        break;
    }
    if (i != 2) {
        // Debug.Log();
        // continue;
    }
    trees.PrintStartState();
    var operations = trees.FindBestPath();
    Console.WriteLine(operations.Count);
    foreach (string operation in operations) {
        Console.WriteLine(operation);
    }
    Debug.Log();
}
Debug.Log($"Elapsed: {stopwatch.ElapsedMilliseconds}");

class TreeState : IState<TreeState>, IGrid<Node> {
    public Dictionary<int, Node> Nodes { get; }
    public HashSet<int> LocationIds { get; } = [];
    public IEnumerable<Node> Locations => LocationIds.Select(it => Nodes[it]);
    public List<string> Operations { get; }
    public int[] Path { get; set; } = null!;

    public TreeState(int size) {
        Nodes = new Dictionary<int, Node>(size);
        for (var i = 0; i < size; i++) {
            int id = i + 1;
            Nodes[id] = new Node(id);
        }
        LocationIds.Add(1);
        Operations = [];
    }

    TreeState(TreeState state) {
        Nodes = state.Nodes.ToDictionary(it => it.Key, it => {
            var node = new Node(it.Value.Id);
            node.Connections.AddRange(it.Value.Connections);
            return node;
        });
        LocationIds.UnionWith(state.LocationIds);
        Operations = [.. state.Operations];
        Path = state.Path;
    }

    public void PrintTree() => PrintTree(1);

    void PrintTree(int current, int parent = -1, string prefix = "", bool isRoot = true, bool isLast = true) {
        if (isRoot) {
            Debug.Log(current);
        } else {
            string currentLines = isLast ? "└─ " : "├─ ";
            Debug.Log($"{prefix}{currentLines}{current}");
        }
        int[] children = [.. Nodes[current].Connections.Where(it => it != parent)];
        string childLines = isLast ? "   " : "│  ";
        string childPrefix = isRoot ? "" : $"{prefix}{childLines}";
        for (var i = 0; i < children.Length; i++) {
            bool isLastChild = i == children.Length - 1;
            PrintTree(children[i], current, childPrefix, isRoot: false, isLastChild);
        }
    }

    public bool IsBetterThan(TreeState previous) {
        return Operations.Count < previous.Operations.Count;
    }

    public TreeState MoveToConnections() {
        var next = new TreeState(this);
        next.Operations.Add(Operation.MOVE_TO_ADJACENT);
        next.LocationIds.Clear();
        next.LocationIds.UnionWith(LocationIds.SelectMany(it => next.Nodes[it].Connections));
        return next;
    }

    public TreeState Destroy(int id) {
        var next = new TreeState(this);
        next.Operations.Add(Operation.DESTROY_NODE + id);
        var node = next.Nodes[id];
        foreach (var child in node.Connections.Select(it => next.Nodes[it])) {
            child.Connections.Remove(id);
        }
        next.Nodes.Remove(id);
        return next;
    }

    public IEnumerable<Node> Next(Node current) {
        return current.Connections.Select(id => Nodes[id]);
    }

    public override string ToString() => string.Join(", ", Operations);
}

class Trees : ISearchSpace<TreeState> {
    readonly Pathfinding<Node> pathfinding = new();
    readonly StatePathfinding<TreeState> statePathfinding;
    TreeState startState = null!;

    public Trees() {
        statePathfinding = new(this, 10);
    }

    public bool ReadStartState() {
        int size = Math.Clamp(int.Parse(Debug.ReadLine()!), 2, 200_000);
        startState = new TreeState(size);
        for (var _ = 0; _ < size - 1; _++) {
            string line = Debug.ReadLine()!;
            if (line == "...") {
                return false;
            }
            string[] edge = line.Split(' ');
            int u = Math.Clamp(int.Parse(edge.First()), 1, size);
            int v = Math.Clamp(int.Parse(edge.Last()), 1, size);
            startState.Nodes[u].Connections.Add(v);
            startState.Nodes[v].Connections.Add(u);
        }
        var path = pathfinding.Path(startState.Nodes[1], startState.Nodes[size], startState);
        startState.Path = [.. path!.Select(it => it.Id)];
        return true;
    }

    public void PrintStartState() => startState.PrintTree();

    public List<string> FindBestPath() {
        return statePathfinding.FindBest(startState)!.Operations;
    }

    [SuppressMessage("ReSharper", "ForeachCanBePartlyConvertedToQueryUsingAnotherGetEnumerator")]
    public IEnumerable<TreeState> Next(TreeState current) {
        // can't destroy 2 times in a row
        if (current.Operations.Count <= 0 || !current.Operations.Last().StartsWith(Operation.DESTROY_NODE)) {
            foreach (int id in current.Nodes.Keys) {
                // ignore ambiguous locations
                if (current.LocationIds.Contains(id) || id == current.Path.Last()) {
                    continue;
                }
                var next = current.Destroy(id);
                var target = next.Nodes[next.Path.Last()];
                if (!pathfinding.HasPath(next.Locations.First(), target, next)) {
                    continue;
                }
                yield return next;
            }
        }
        if (current.Locations.Any(it => it.Connections.Count > 0)) {
            yield return current.MoveToConnections();
        }
    }

    public bool HasReachedEnd(TreeState state) {
        if (state.LocationIds.Count > 1) {
            return false;
        }
        return state.LocationIds.First() == state.Path.Last() && state.Nodes.Count == 1;
    }
}

record Node(int Id) {
    public List<int> Connections { get; } = [];
}

static class Operation {
    public const string MOVE_TO_ADJACENT = "1";
    public const string DESTROY_NODE = "2 ";
}

class Pathfinding<T> where T : IEquatable<T> {
    readonly Queue<Node> queue = [];
    readonly HashSet<T> visited = [];

    /// BFS to end
    public List<T>? Path(T start, T end, IGrid<T> grid) {
        queue.Clear();
        visited.Clear();
        queue.Enqueue(new Node(start));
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

    public bool HasPath(T start, T end, IGrid<T> grid) {
        queue.Clear();
        visited.Clear();
        queue.Enqueue(new Node(start));
        visited.Add(start);
        while (queue.TryDequeue(out var current)) {
            if (current.reference.Equals(end)) {
                return true;
            }
            foreach (var next in grid.Next(current.reference)) {
                if (!visited.Add(next)) {
                    continue;
                }
                queue.Enqueue(new Node(next) { parent = current });
            }
        }
        return false;
    }

    class Node(T reference) {
        public readonly T reference = reference;
        public Node? parent;
    }
}

interface IGrid<T> {
    IEnumerable<T> Next(T current);
}

class StatePathfinding<T>(ISearchSpace<T> space, int depthMax) where T : IState<T> {
    /// DFS/Backtracking
    public T? FindBest(T current, int depth = 0) {
        if (space.HasReachedEnd(current)) {
            return current;
        }
        if (depth > depthMax) {
            return default;
        }
        T? best = default;
        foreach (var next in space.Next(current)) {
            var nextBest = FindBest(next, depth + 1);
            if (nextBest == null) {
                continue;
            }
            if (best == null) {
                best = nextBest;
                //Debug.Log($"{new string(' ', depth)}First best: {best}");
            } else if (nextBest.IsBetterThan(best)) {
                //Debug.Log($"{new string(' ', depth)}New best: {nextBest}, better than: {best}");
                best = nextBest;
            }
        }
        if (best != null) {
            //Debug.Log($"{new string(' ', depth)}Returning best: {best}");
        }
        return best;
    }
}

interface ISearchSpace<TState> {
    IEnumerable<TState> Next(TState current);
    bool HasReachedEnd(TState state);
}

interface IState<in T> where T : IState<T> {
    bool IsBetterThan(T previous);
}

static class Debug {
    /// Reads line from Console and also writes it to Console.Error
    public static string? ReadLine() {
        string? line = Console.ReadLine();
        Console.Error.WriteLine(line);
        return line;
    }

    public static void Log(object? line = null) {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.Error.WriteLine(line);
        Console.ResetColor();
    }
}
