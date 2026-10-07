using System;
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
    for (var x = 0; x < unitsOfLove.Length - 4; x++) {
        long xSum = (long)unitsOfLove[x] + unitsOfLove[x + 2] - unitsOfLove[x + 4];
        for (int y = x + 1; y < unitsOfLove.Length - 4; y++) {
            if (y == x + 2 || y == x + 4) {
                continue;
            }
            long ySum = (long)unitsOfLove[y] + unitsOfLove[y + 2] - unitsOfLove[y + 4];
            if (xSum == ySum) {
                count++;
            }
        }
    }
    return count;
}
