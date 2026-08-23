using System;
using System.Collections.Generic;
using System.Linq;

// https://codeforces.com/contest/2154/problem/D
int tests = Math.Clamp(int.Parse(Console.ReadLine()!), 1, 10_000);
for (var _ = 0; _ < tests; _++) {
    int treeSize = Math.Clamp(int.Parse(Console.ReadLine()!), 2, 200_000);
    for (var __ = 0; __ < treeSize - 1; __++) {
        string[] edge = Console.ReadLine()!.Split(' ');
        int nodeU = Math.Clamp(int.Parse(edge.First()), 1, treeSize);
        int nodeV = Math.Clamp(int.Parse(edge.Last()), 1, treeSize);
    }
    List<string> operations = [Operation.MOVE_TO_ADJACENT];
    Console.WriteLine(operations.Count);
    foreach (string operation in operations) {
        Console.WriteLine(operation);
    }
}

static class Operation {
    public const string MOVE_TO_ADJACENT = "1";
    public const string DESTROY_NODE = "2";
}
