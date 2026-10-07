using System;
using System.Collections.Generic;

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

Point PlaceDesk(Point start, int coverageRadius) {
    Queue<Point> queue = [];
    HashSet<Point> visited = [];
    queue.Enqueue(start);
    visited.Add(start);
    while (queue.TryDequeue(out var current)) {
        if (Point.ManhattanDistance(start, current) == coverageRadius) {
            return current;
        }
        foreach (var direction in Point.Directions4) {
            var next = current + direction;
            if (!visited.Add(next)) {
                continue;
            }
            queue.Enqueue(next);
        }
    }
    throw new Exception("No solution found");
}

readonly record struct Point(int X, int Y) {
    static readonly Point UP = new(0, 1);
    static readonly Point DOWN = new(0, -1);
    static readonly Point LEFT = new(-1, 0);
    static readonly Point RIGHT = new(1, 0);

    public static Point[] Directions4 { get; } = [RIGHT, LEFT, UP, DOWN];

    public static int ManhattanDistance(Point a, Point b) {
        return Math.Abs(a.X - b.X) + Math.Abs(a.Y - b.Y);
    }

    public static Point operator +(Point a, Point b) => new(a.X + b.X, a.Y + b.Y);

    public override string ToString() => $"{X} {Y}";
}
