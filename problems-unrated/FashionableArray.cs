using System;
using System.Collections.Generic;
using System.Linq;

// https://codeforces.com/contest/2267/problem/B
int tests = Math.Clamp(int.Parse(Console.ReadLine()!), 1, 500);
for (var _ = 0; _ < tests; _++) {
    Math.Clamp(int.Parse(Console.ReadLine()!), 1, 100); // size
    var list = Console.ReadLine()!.Split(' ').Select(s => Math.Clamp(int.Parse(s), 1, 100));
    var optimized = OptimizeModeOfAllPrefixes([.. list.OrderByDescending(it => it)]);
    Console.WriteLine(string.Join(' ', optimized));
}
return;

List<int> OptimizeModeOfAllPrefixes(List<int> ordered) {
    List<int> optimized = [];
    while (ordered.Count > 0) {
        List<int> prefix = [.. optimized, 0];
        List<(int index, int mode)> nextModes = [];
        for (var i = 0; i < ordered.Count; i++) {
            int next = ordered[i];
            prefix[^1] = next;
            int mode = Mode(prefix);
            nextModes.Add((i, mode));
        }
        var best = nextModes.MaxBy(it => it.mode);
        optimized.Add(ordered[best.index]);
        ordered.RemoveAt(best.index);
    }
    return optimized;
}

int Mode(List<int> list) {
    var counts = new Dictionary<int, int>();
    foreach (int number in list) {
        int count = counts.GetValueOrDefault(number, 0);
        counts[number] = count + 1;
    }
    return counts.MaxBy(it => it.Value).Key;
}
