using System;

// https://codeforces.com/contest/2275/problem/A
int tests = Math.Clamp(int.Parse(Console.ReadLine()!), 1, 10_000);
for (var _ = 0; _ < tests; _++) {
    string[] input = Console.ReadLine()!.Split(' ');
    int x = Math.Clamp(int.Parse(input[0]), -10, 10);
    int y = Math.Clamp(int.Parse(input[1]), -10, 10);
    var router = new Point(x, y);
    int coverageRadius = Math.Clamp(int.Parse(input[2]), 1, 25);
    Console.WriteLine(PlaceDesk(router, coverageRadius));
}
return;

Point PlaceDesk(Point start, int radius) => start with { X = start.X + radius };

readonly record struct Point(int X, int Y) {
    public static Point operator +(Point a, Point b) => new(a.X + b.X, a.Y + b.Y);

    public override string ToString() => $"{X} {Y}";
}
