using System.Diagnostics;

const string testCase2 = """
                         3
                         6
                         5 1 4 2 2 -4
                         1
                         7
                         0 0 0 0 0 0 0
                         2
                         12
                         -4 3 0 -4 -4 -1 -4 1 -3 -2 -2 -1
                         5
                         """;
Console.SetIn(new StringReader(testCase2));
// https://codeforces.com/contest/2275/problem/C
{
    var stopwatch = Stopwatch.StartNew();
    var unitsOfLove = new int[30_000];
    Assert.ActualEqualsExpected(UniqueTriadPairs(unitsOfLove).ToString(), "449805024");
    Debug.Log($"Elapsed: {stopwatch.ElapsedMilliseconds}ms");
    return;
}
int tests = Math.Clamp(int.Parse(Console.ReadLine()!), 1, 10_000);
for (var _ = 0; _ < tests; _++) {
    Math.Clamp(int.Parse(Console.ReadLine()!), 6, 2 * 100_000); // keys
    int[] unitsOfLove = [.. Debug.ReadLine()!.Split(' ').Select(it => Math.Clamp(int.Parse(it), -10_000, 10_000))];
    Assert.ActualEqualsExpected(UniqueTriadPairs(unitsOfLove).ToString(), Console.ReadLine()!);
}
return;

long UniqueTriadPairs(int[] unitsOfLove) {
    long count = 0;
    Dictionary<long, List<int>> sums = [];
    for (var x = 0; x < unitsOfLove.Length - 4; x++) {
        long sum = (long)unitsOfLove[x] + unitsOfLove[x + 2] - unitsOfLove[x + 4];
        if (!sums.TryGetValue(sum, out var list)) {
            sums[sum] = list = [];
        }
        list.Add(x);
    }
    foreach (var list in sums.Values) {
        for (var i = 0; i < list.Count; i++) {
            int x = list[i];
            for (int j = i + 1; j < list.Count; j++) {
                int y = list[j];
                if (y == x + 2 || y == x + 4) {
                    continue;
                }
                count++;
            }
        }
    }
    return count;
}

long UniqueTriadPairsOld(int[] unitsOfLove) {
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

static class Debug {
    const int TAB_LENGTH = 2;

    /// Reads the line from Console and also writes it to Console.Error
    public static string? ReadLine() {
        string? line = Console.ReadLine();
        Console.Error.WriteLine(line);
        return line;
    }

    public static void Log(object? line = null, int tab = 0, ConsoleColor? color = null) {
        Console.ForegroundColor = color ?? ConsoleColor.Red;
        var padding = new string(' ', tab * TAB_LENGTH);
        Console.Error.WriteLine($"{padding}{line}");
        Console.ResetColor();
    }
}

static class Assert {
    public static void ActualEqualsExpected(string actual, string expected) {
        Console.WriteLine(Equals(actual, expected) ? $"✅ {actual}" : $"❌ found {actual}, but expected {expected}");
    }
}