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
        long stonesTaken = AliceTakes(aliceStones, bobStones, freeStones);
        zeroTaken += stonesTaken == 0 ? 1 : 0;
        aliceStones += stonesTaken;
        freeStones -= stonesTaken;
        stonesTaken = BobTakes(aliceStones, bobStones, freeStones);
        zeroTaken += stonesTaken == 0 ? 1 : 0;
        bobStones += stonesTaken;
        freeStones -= stonesTaken;
    }
    Console.WriteLine(Score(aliceStones, bobStones));
}
return;

// Alice maximizes score
long AliceTakes(long aStones, long bStones, long fStones) {
    long score = Score(aStones, bStones);
    for (long max = fStones; max > 0;) {
        if (Score(aStones + max, bStones) > score) {
            return max;
        }
        long min = max / 2;
        if (Score(aStones + min, bStones) > score) {
            for (long taken = max - 1; taken > min; taken--) {
                if (Score(aStones + taken, bStones) > score) {
                    return taken;
                }
            }
        }
        max = min - 1;
    }
    return 0;
}

// Bob minimizes score
long BobTakes(long aStones, long bStones, long fStones) {
    long score = Score(aStones, bStones);
    for (long min = 0; min <= fStones;) {
        if (Score(aStones, bStones + min) < score) {
            return min;
        }
        long max = min * 2;
        if (Score(aStones, bStones + max) < score) {
            for (long taken = min + 1; taken < max; taken++) {
                if (Score(aStones, bStones + taken) < score) {
                    return taken;
                }
            }
        }
        min = max + 1;
    }
    return 0;
}

long Score(long aStones, long bStones) => Math.Abs(aStones - bStones);
