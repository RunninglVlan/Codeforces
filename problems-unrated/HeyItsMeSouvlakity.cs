// #:property DefineConstants=$(DefineConstants);ONLINE_JUDGE
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;

// https://codeforces.com/contest/2261/problem/A
#if ONLINE_JUDGE
int tests = Math.Clamp(int.Parse(Console.ReadLine()!), 1, 100);
for (var _ = 0; _ < tests; _++) {
    ReadInput(out char[] integers);
    var game = new Game(integers);
    game.Play();
    Console.WriteLine(game.OneScore());
}
#else
Assert.Throw = true;
Test.Run(expected => {
    ReadInput(out char[] integers);
    var game = new Game(integers);
    game.Play();
    Assert.ActualEqualsExpected(game.OneScore().ToString(), expected());
});
#endif
return;

void ReadInput(out char[] integers) {
    Math.Clamp(int.Parse(Console.ReadLine()!), 2, 100); // integersLength
    integers = Debug.ReadLine()!.ToCharArray();
}

class Game(char[] integers) {
    public void Play() {
        const int maxTurns = 10;
        for (var turn = 0; turn < maxTurns; turn += 2) {
            // Souvlakity
            (int i, int score) max = (-1, int.MinValue);
            for (var i = 0; i < integers.Length; i++) {
                if (integers[i] != '1') {
                    continue;
                }
                integers[i] = '0';
                int score = OneScore();
                if (score > max.score) {
                    max = (i, score);
                }
                integers[i] = '1';
            }
            integers[max.i] = '0';
            // Kalamakity
            (int i, int score) min = (-1, int.MaxValue);
            for (var i = 0; i < integers.Length; i++) {
                if (integers[i] != '0') {
                    continue;
                }
                integers[i] = '1';
                int score = OneScore();
                if (score < min.score) {
                    min = (i, score);
                }
                integers[i] = '0';
            }
            integers[min.i] = '1';
        }
    }

    public int OneScore() {
        var maxOne = int.MinValue;
        var minOne = int.MaxValue;
        for (var i = 0; i < integers.Length; i++) {
            if (minOne == int.MaxValue && integers[i] == '1') {
                minOne = i;
            }
            if (integers[i] == '1') {
                maxOne = i;
            }
        }
        return maxOne - minOne;
    }
}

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
