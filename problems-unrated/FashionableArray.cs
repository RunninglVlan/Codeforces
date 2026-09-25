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
    var counts = Counts(ordered);
    var newCounts = new Dictionary<int, int>();
    while (ordered.Count > 0) {
        int max = ordered.First();
        if (optimized.Count == 0) {
            optimized.Add(max);
            ordered.Remove(max);
            newCounts[max] = newCounts.GetValueOrDefault(max, 0) + 1;
            continue;
        }
        if (optimized.Last() == max) {
            if (newCounts[max] < counts[optimized.First()]) {
                optimized.Add(max);
                ordered.Remove(max);
                newCounts[max] = newCounts.GetValueOrDefault(max, 0) + 1;
                continue;
            }
            for (var i = 0; i < counts[max] - newCounts[max]; i++) {
                ordered.Remove(max);
                ordered.Add(max);
            }
        }
        List<int> prefix = [.. optimized, 0];
        List<(int index, int mode)> nextModes = [];
        for (var i = 0; i < ordered.Count; i++) {
            int next = ordered[i];
            prefix[^1] = next;
            int mode = Mode(prefix);
            nextModes.Add((i, mode));
        }
        var best = nextModes.MaxBy(it => it.mode);
        int number = ordered[best.index];
        optimized.Add(number);
        ordered.RemoveAt(best.index);
        newCounts[number] = newCounts.GetValueOrDefault(number, 0) + 1;
    }
    return optimized;
}

Dictionary<int, int> Counts(List<int> list) {
    var counts = new Dictionary<int, int>();
    foreach (int number in list) {
        counts[number] = counts.GetValueOrDefault(number, 0) + 1;
    }
    return counts;
}

int Mode(List<int> list) => Counts(list).MaxBy(it => it.Value).Key;
