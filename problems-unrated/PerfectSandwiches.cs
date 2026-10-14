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
    for (var step = 1; step <= sausageSlices; step++) {
        int sandwiches = Sandwiches(cheeseSlices, sausageSlices, step);
        if (sandwiches != -1) {
            return sandwiches;
        }
    }
    return -1;
}

int Sandwiches(int cheeseSlices, int sausageSlices, int step) {
    var sandwiches = 0;
    while (sausageSlices > 0) {
        if (cheeseSlices < sausageSlices) {
            return -1;
        }
        cheeseSlices -= step + 1;
        sausageSlices -= step;
        sandwiches++;
    }
    return sandwiches;
}
