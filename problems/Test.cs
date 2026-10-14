Debug.Enabled = true;
Assert.Throw = true;
Test.Cases(File.ReadAllText("test_cases.txt"));
// https://codeforces.com/contest/2276/problem/A
while (Console.In.Peek() != -1) {
    string[] input = Debug.ReadLine()!.Split(' ');
    int cheeseSlices = Math.Clamp(int.Parse(input.First()), 1, 100);
    int sausageSlices = Math.Clamp(int.Parse(input.Last()), 1, 100);
    Assert.ActualEqualsExpected(MaxSandwiches(cheeseSlices, sausageSlices).ToString(), Console.ReadLine()!);
}
return;

int MaxSandwiches(int cheeseSlices, int sausageSlices) {
    if (cheeseSlices < sausageSlices) {
        return -1;
    }
    for (int amount = sausageSlices; amount > 0; amount--) {
        if (cheeseSlices - cheeseSlices / amount * amount == sausageSlices - sausageSlices / amount * amount) {
            return amount;
        }
        continue;
        if (amount == sausageSlices && cheeseSlices >= sausageSlices * 2) {
            return amount;
        }
        if (amount == 3 && cheeseSlices - cheeseSlices / 3 * 3 >= sausageSlices - sausageSlices / 3 * 3) {
            return amount;
        }
        if (amount == 2 && cheeseSlices / 2 > sausageSlices / 2) {
            return amount;
        }
        if (amount == 1 && cheeseSlices > sausageSlices) {
            return amount;
        }
    }
    return -1;
}

bool TryMakeSandwiches(int cheeseSlices, int sausageSlices, int step) {
    while (sausageSlices > 0) {
        if (cheeseSlices < sausageSlices) {
            return false;
        }
        cheeseSlices -= step + 1;
        sausageSlices -= step;
    }
    return cheeseSlices >= sausageSlices;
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

static class Test {
    const string FILE = "test_log.txt";

    static TextReader consoleIn = null!;
    static StringReader stringIn = null!;

    static Test() => File.WriteAllText(FILE, null);

    public static void Cases(string cases) {
        consoleIn = Console.In;
        Console.SetIn(stringIn = new StringReader(cases));
    }

    public static void ReadLine() {
        Console.SetIn(consoleIn);
        Console.ReadLine();
        Console.SetIn(stringIn);
    }

    public static void Log(object line) => File.AppendAllText(FILE, $"{line}{Environment.NewLine}");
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
