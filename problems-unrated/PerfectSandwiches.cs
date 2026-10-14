using System;
using System.Linq;

// https://codeforces.com/contest/2276/problem/A
int tests = Math.Clamp(int.Parse(Console.ReadLine()!), 1, 10_000);
for (var _ = 0; _ < tests; _++) {
    string[] input = Console.ReadLine()!.Split(' ');
    int cheeseSlices = Math.Clamp(int.Parse(input.First()), 1, 100);
    int sausageSlices = Math.Clamp(int.Parse(input.Last()), 1, 100);
    Console.WriteLine(MaxSandwiches(cheeseSlices, sausageSlices));
}
return;

int MaxSandwiches(int cheeseSlices, int sausageSlices) {
    return -1;
}
