using System;
using System.Linq;

// https://codeforces.com/contest/2266/problem/A
int tests = Math.Clamp(int.Parse(Console.ReadLine()!), 1, 3000);
for (var _ = 0; _ < tests; _++) {
    int participants = Math.Clamp(int.Parse(Console.ReadLine()!), 1, 9);
    var solved = Console.ReadLine()!.Split(' ').Select(it => Math.Clamp(int.Parse(it), 0, participants));
    Console.WriteLine(participants - solved.Min());
}
