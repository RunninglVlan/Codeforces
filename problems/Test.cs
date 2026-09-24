const string testCase2 = """
                         5
                         3 6 3
                         3
                         3 6 10
                         7
                         5 5 4
                         4
                         2 5 6
                         3
                         67676767 41414141 998244353
                         1024506979
                         """;
Console.SetIn(new StringReader(testCase2));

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
        for (long max = freeStones; max >= 0;) {
            if (Score(aliceStones + max, bobStones) > score) {
                stonesTaken = max;
                break;
            }
            long min = max / 2;
            if (Score(aliceStones + min, bobStones) > score) {
                for (long taken = max - 1; taken > min; taken--) {
                    if (Score(aliceStones + taken, bobStones) > score) {
                        stonesTaken = taken;
                        break;
                    }
                }
                break;
            }
            max = min - 1;
        }
        if (stonesTaken == 0) {
            zeroTaken++;
        }
        aliceStones += stonesTaken;
        freeStones -= stonesTaken;
        score = Score(aliceStones, bobStones);
        stonesTaken = 0;
        for (long min = 0; min <= freeStones;) {
            if (Score(aliceStones, bobStones + min) < score) {
                stonesTaken = min;
                break;
            }
            long max = min * 2;
            if (Score(aliceStones, bobStones + max) < score) {
                for (long taken = min + 1; taken < max; taken++) {
                    if (Score(aliceStones, bobStones + taken) < score) {
                        stonesTaken = taken;
                        break;
                    }
                }
                break;
            }
            min = max + 1;
        }
        if (stonesTaken == 0) {
            zeroTaken++;
        }
        bobStones += stonesTaken;
        freeStones -= stonesTaken;
    }
    long expected = long.Parse(Console.ReadLine()!);
    long actual = Score(aliceStones, bobStones);
    Console.WriteLine(expected == actual ? $"✅ {actual}" : $"❌ found {actual}, but expected {expected}");
}
return;

long Score(long aStones, long bStones) => Math.Abs(aStones - bStones);
