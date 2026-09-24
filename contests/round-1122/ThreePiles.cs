using System;
using System.Linq;

// https://codeforces.com/contest/2266/problem/B
int tests = Math.Clamp(int.Parse(Console.ReadLine()!), 1, 10_000);
for (var _ = 0; _ < tests; _++) {
    long[] stones = [.. Console.ReadLine()!.Split(' ').Select(it => Math.Clamp(long.Parse(it), 0, 1_000_000_000))];
    long aliceStones = stones[0];
    long bobStones = stones[1];
    long freeStones = stones[2];
    for (var zeroTaken = 0; zeroTaken <= 4;) {
        long score = Score(aliceStones, bobStones);
        long stonesTaken = 0;
        for (long taken = freeStones; taken >= 0; taken--) {
            if (Score(aliceStones + taken, bobStones) > score) {
                stonesTaken = taken;
                break;
            }
        }
        if (stonesTaken == 0) {
            zeroTaken++;
        }
        aliceStones += stonesTaken;
        freeStones -= stonesTaken;
        score = Score(aliceStones, bobStones);
        stonesTaken = 0;
        for (long taken = 0; taken <= freeStones; taken++) {
            if (Score(aliceStones, bobStones + taken) < score) {
                stonesTaken = taken;
                break;
            }
        }
        if (stonesTaken == 0) {
            zeroTaken++;
        }
        bobStones += stonesTaken;
        freeStones -= stonesTaken;
    }
    Console.WriteLine(Score(aliceStones, bobStones));
}
return;

long Score(long aStones, long bStones) => Math.Abs(aStones - bStones);
