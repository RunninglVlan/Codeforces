using System;
using System.Collections.Generic;
using System.Linq;

// https://codeforces.com/contest/2275/problem/C
int tests = Math.Clamp(int.Parse(Console.ReadLine()!), 1, 10_000);
for (var _ = 0; _ < tests; _++) {
    Math.Clamp(int.Parse(Console.ReadLine()!), 6, 2 * 100_000); // keys
    int[] unitsOfLove = [.. Console.ReadLine()!.Split(' ').Select(it => Math.Clamp(int.Parse(it), -10_000, 10_000))];
    Console.WriteLine(UniqueTriadPairs(unitsOfLove));
}
return;

long UniqueTriadPairs(int[] unitsOfLove) {
    long count = 0;
    Dictionary<long, List<int>> sumKeys = [];
    for (var x = 0; x < unitsOfLove.Length - 4; x++) {
        long sum = (long)unitsOfLove[x] + unitsOfLove[x + 2] - unitsOfLove[x + 4];
        if (!sumKeys.TryGetValue(sum, out var keys)) {
            sumKeys[sum] = keys = [];
        }
        keys.Add(x);
    }
    foreach (var keys in sumKeys.Values) {
        for (var i = 0; i < keys.Count; i++) {
            count += keys.Count - (i + 1);
            int x = keys[i];
            for (int j = i + 1; j < keys.Count && j < i + 5; j++) {
                int y = keys[j];
                if (y == x + 2 || y == x + 4) {
                    count--;
                }
            }
        }
    }
    return count;
}
