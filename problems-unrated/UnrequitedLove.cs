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

int UniqueTriadPairs(int[] unitsOfLove) {
    HashSet<TriadPair> pairs = [];
    for (var x = 0; x < unitsOfLove.Length - 4; x++) {
        int xSum = unitsOfLove[x] + unitsOfLove[x + 2] - unitsOfLove[x + 4];
        for (var y = 0; y < unitsOfLove.Length - 4; y++) {
            if (y == x || y == x + 2 || y == x + 4
                    || y + 2 == x || y + 2 == x + 2 || y + 2 == x + 4
                    || y + 4 == x || y + 4 == x + 2 || y + 4 == x + 4) {
                continue;
            }
            int ySum = unitsOfLove[y] + unitsOfLove[y + 2] - unitsOfLove[y + 4];
            if (xSum == ySum && pairs.Add(new TriadPair(x, y))) { }
        }
    }
    return pairs.Count;
}

readonly record struct TriadPair(int X, int Y) {
    public bool Equals(TriadPair other) {
        return X == other.X && Y == other.Y || X == other.Y && Y == other.X;
    }

    public override int GetHashCode() => X.GetHashCode() + Y.GetHashCode();
}
