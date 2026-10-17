using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;

// https://codeforces.com/contest/2261/problem/A
#if ONLINE_JUDGE
int tests = Math.Clamp(int.Parse(Console.ReadLine()!), 1, 100);
for (var _ = 0; _ < tests; _++) {
    ReadInput(out char[] integers);
    Console.WriteLine(Result(integers));
}
#else
Debug.Enabled = true;
Assert.Throw = true;
// Test.StepEnabled = true;
// Test.From = "0000";
Test.Run(expected => {
    ReadInput(out char[] integers);
    Assert.ActualEqualsExpected(Result(integers).ToString(), expected());
});
#endif
return;

void ReadInput(out char[] integers) {
    Math.Clamp(int.Parse(Console.ReadLine()!), 2, 100); // integersLength
    integers = Debug.ReadLine()!.ToCharArray();
}

int Result(char[] _) => 0;

static class Test {
    const string CASES_FILE = "../problems/Test.Cases.txt";
    const string LOG_FILE = "../problems/Test.Log.txt";

    static readonly TextReader consoleIn = Console.In;
    public static bool StepEnabled { get; set; }
    public static string? From { get; set; }
    public static string? Until { get; set; }

    public static void Run(Action<Func<string>> action) {
        File.WriteAllText(LOG_FILE, null);
        string cases = File.ReadAllText(CASES_FILE);
        if (From != null) {
            cases = cases[cases.IndexOf(From, StringComparison.Ordinal)..];
        }
        if (Until != null) {
            cases = cases[..cases.IndexOf(Until, StringComparison.Ordinal)];
        }
        Console.SetIn(new StringReader(cases));
        var totalTime = 0L;
        while (Console.In.Peek() != -1) {
            var stopwatch = Stopwatch.StartNew();
            try {
                action(Expected);
            }
            finally {
                long time = stopwatch.ElapsedMilliseconds;
                totalTime += time;
                Log($"Test took {time}ms", debug: true);
            }
            Log(debug: true);
        }
        Log($"All tests took {totalTime}ms", debug: true);
        return;

        static string Expected() {
            List<string> lines = [];
            for (string line; !string.IsNullOrEmpty(line = Console.ReadLine()!);) {
                lines.Add(line);
            }
            return string.Join("\n", lines);
        }
    }

    public static void Step() {
        if (!StepEnabled) {
            return;
        }
        var current = Console.In;
        Console.SetIn(consoleIn);
        Console.ReadLine();
        Console.SetIn(current);
    }

    public static void Log(object? line = null, bool debug = false, ConsoleColor? color = null) {
        File.AppendAllText(LOG_FILE, $"{line}{Environment.NewLine}");
        if (!debug) {
            return;
        }
        if (color != null) {
            Console.ForegroundColor = color.Value;
        }
        Console.Error.WriteLine(line);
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
