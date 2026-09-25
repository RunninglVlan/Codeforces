using System;
using System.Linq;

// https://codeforces.com/contest/2266/problem/B
int tests = Math.Clamp(int.Parse(Console.ReadLine()!), 1, 10_000);
for (var _ = 0; _ < tests; _++) {
    long[] stones = [.. Console.ReadLine()!.Split(' ').Select(it => Math.Clamp(long.Parse(it), 0, 1_000_000_000))];
    long aliceStones = stones[0];
    long bobStones = stones[1];
    long freeStones = stones[2];
    for (var onlyZerosTaken = false; !onlyZerosTaken;) {
        // Alice maximizes score
        long aliceTakes = Score(aliceStones + freeStones, bobStones) > Score(aliceStones, bobStones) ? freeStones : 0;
        aliceStones += aliceTakes;
        freeStones -= aliceTakes;
        // Bob minimizes score
        long bobTakes = aliceStones <= bobStones ? 0 : Math.Min(freeStones, aliceStones - bobStones);
        bobStones += bobTakes;
        freeStones -= bobTakes;
        onlyZerosTaken = aliceTakes == 0 && bobTakes == 0;
    }
    Console.WriteLine(Score(aliceStones, bobStones));
}
return;

long Score(long aStones, long bStones) => Math.Abs(aStones - bStones);
