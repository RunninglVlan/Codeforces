using System;

// https://codeforces.com/contest/2261/problem/A
int tests = Math.Clamp(int.Parse(Console.ReadLine()!), 1, 100);
var game = new Game();
for (var _ = 0; _ < tests; _++) {
    ReadInput(out char[] integers);
    game.Integers = integers;
    game.Play();
    Console.WriteLine(game.OneScore());
}
return;

void ReadInput(out char[] integers) {
    Math.Clamp(int.Parse(Console.ReadLine()!), 2, 100); // integersLength
    integers = Console.ReadLine()!.ToCharArray();
}

class Game {
    public char[] Integers { get; set; } = null!;

    public void Play() {
        // Souvlakity
        (int i, int score) max = (-1, int.MinValue);
        for (var i = 0; i < Integers.Length; i++) {
            if (Integers[i] != '1') {
                continue;
            }
            Integers[i] = '0';
            int score = OneScore();
            if (score > max.score) {
                max = (i, score);
            }
            Integers[i] = '1';
        }
        Integers[max.i] = '0';
        // Kalamakity
        (int i, int score) min = (-1, int.MaxValue);
        for (var i = 0; i < Integers.Length; i++) {
            if (Integers[i] != '0') {
                continue;
            }
            Integers[i] = '1';
            int score = OneScore();
            if (score < min.score) {
                min = (i, score);
            }
            Integers[i] = '0';
        }
        Integers[min.i] = '1';
    }

    public int OneScore() {
        var maxOne = int.MinValue;
        var minOne = int.MaxValue;
        for (var i = 0; i < Integers.Length; i++) {
            if (minOne == int.MaxValue && Integers[i] == '1') {
                minOne = i;
            }
            if (Integers[i] == '1') {
                maxOne = i;
            }
        }
        return maxOne - minOne;
    }
}
