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

/*
Monocarp is very thrifty, so he must use all a slices of cheese and all b slices of sausage without any leftovers to make the sandwiches. In addition, he has the following rules for making sandwiches:
- each sandwich must contain at least one slice of cheese and at least one slice of sausage.
 */
int MaxSandwiches(int cheeseSlices, int sausageSlices) {
    int maxSandwiches = Sandwiches(cheeseSlices, sausageSlices, 1);
    if (maxSandwiches == -1) {
        maxSandwiches = Sandwiches(cheeseSlices, sausageSlices, 2);
    }
    return maxSandwiches;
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
