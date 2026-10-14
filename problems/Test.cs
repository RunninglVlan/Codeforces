Debug.Enabled = true;
Assert.Throw = true;
const string testCase = """
                        3
                        6 4
                        2
                        5 1
                        1
                        4 5
                        -1
                        """;
Console.SetIn(new StringReader(testCase));
// https://codeforces.com/contest/2276/problem/A
int tests = Math.Clamp(int.Parse(Console.ReadLine()!), 1, 10_000);
for (var _ = 0; _ < tests; _++) {
    string[] input = Console.ReadLine()!.Split(' ');
    int cheeseSlices = Math.Clamp(int.Parse(input.First()), 1, 100);
    int sausageSlices = Math.Clamp(int.Parse(input.Last()), 1, 100);
    Assert.ActualEqualsExpected(MaxSandwiches(cheeseSlices, sausageSlices).ToString(), Console.ReadLine()!);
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

static class Debug {
    const int TAB_LENGTH = 2;

    public static bool Enabled { get; set; }

    /// Reads the line from Console and also writes it to Console.Error
    public static string? ReadLine() {
        string? line = Console.ReadLine();
        Console.Error.WriteLine(line);
        return line;
    }

    public static void Log(object? line = null, int tab = 0, ConsoleColor? color = null) {
        if (!Enabled) {
            return;
        }
        Console.ForegroundColor = color ?? ConsoleColor.Red;
        var padding = new string(' ', tab * TAB_LENGTH);
        Console.Error.WriteLine($"{padding}{line}");
        Console.ResetColor();
    }
}

static class Assert {
    public static bool Throw { get; set; }

    public static void ActualEqualsExpected(string actual, string expected) {
        bool equals = Equals(actual, expected);
        Console.WriteLine(equals ? $"✅ {actual}" : $"❌ found {actual}, but expected {expected}");
        if (!equals && Throw) {
            throw new Exception();
        }
    }
}
