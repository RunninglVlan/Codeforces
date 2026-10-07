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
int tests = Math.Clamp(int.Parse(Console.ReadLine()!), 1, 10_000);
for (var _ = 0; _ < tests; _++) {
    Math.Clamp(int.Parse(Console.ReadLine()!), 6, 2 * 100_000); // keys
    int[] unitsOfLove = [.. Debug.ReadLine()!.Split(' ').Select(it => Math.Clamp(int.Parse(it), -10_000, 10_000))];
    // Console.WriteLine(UniqueTriadPairs(unitsOfLove));
    Assert.ActualEqualsExpected(UniqueTriadPairs(unitsOfLove).ToString(), Console.ReadLine()!);
}
return;

int UniqueTriadPairs(int[] unitsOfLove) {
    HashSet<TriadPair> pairs = [];
    for (var x = 0; x < unitsOfLove.Length - 4; x++) {
        int xSum = unitsOfLove[x] + unitsOfLove[x + 2] - unitsOfLove[x + 4];
        for (var y = 0; y < unitsOfLove.Length - 4; y++) {
            if (y == x || y == x + 2 || y == x + 4 || y + 2 == x || y + 2 == x + 2 || y + 2 == x + 4 || y + 4 == x || y + 4 == x + 2 || y + 4 == x + 4) {
                continue;
            }
            int ySum = unitsOfLove[y] + unitsOfLove[y + 2] - unitsOfLove[y + 4];
            if (xSum == ySum && pairs.Add(new TriadPair(x, y))) {
                Debug.Log($"xSum: {xSum}, ySum: {ySum}, x1: {x}, x2: {x + 2}, x3: {x + 4}, y1: {y}, y2: {y + 2}, y3: {y + 4}");
            }
        }
    }
    return pairs.Count;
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

readonly record struct TriadPair(int X, int Y) {
    public bool Equals(TriadPair other) {
        return X == other.X && Y == other.Y || X == other.Y && Y == other.X;
    }

    public override int GetHashCode() => X.GetHashCode() + Y.GetHashCode();
}