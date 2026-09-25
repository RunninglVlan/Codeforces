using System;
using System.Collections.Generic;
using System.Linq;

// https://codeforces.com/contest/2267/problem/B
int tests = Math.Clamp(int.Parse(Console.ReadLine()!), 1, 500);
for (var _ = 0; _ < tests; _++) {
    Math.Clamp(int.Parse(Console.ReadLine()!), 1, 100); // size
    var list = Console.ReadLine()!.Split(' ').Select(s => Math.Clamp(int.Parse(s), 1, 100)).ToList();
    var optimized = Permutations(list).MaxBy(ModesOfAllPrefixes);
    Console.WriteLine(string.Join(' ', optimized!));
}
return;

Dictionary<int, int> Counts(List<int> list) {
    var counts = new Dictionary<int, int>();
    foreach (int number in list) {
        int count = counts.GetValueOrDefault(number, 0);
        counts[number] = count + 1;
    }
    return counts;
}

int ModesOfAllPrefixes(List<int> list) {
    var sum = 0;
    for (var i = 1; i <= list.Count; i++) {
        var prefix = list[..i];
        int mode = Mode(prefix);
        sum += mode;
    }
    return sum;
}

int Mode(List<int> list) => Counts(list).MaxBy(it => it.Value).Key;

static IEnumerable<List<T>> Permutations<T>(List<T> items) {
    if (items.Count <= 1) {
        yield return items;
        yield break;
    }
    for (var i = 0; i < items.Count; i++) {
        var rest = items.Where((_, index) => index != i).ToList();
        foreach (var permutation in Permutations(rest)) {
            yield return permutation.Prepend(items[i]).ToList();
        }
    }
}
