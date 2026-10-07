using System;
using System.Linq;

// https://codeforces.com/contest/2267/problem/A
int tests = Math.Clamp(int.Parse(Console.ReadLine()!), 1, 500);
for (var _ = 0; _ < tests; _++) {
    string[] input = Console.ReadLine()!.Split(' ');
    Math.Clamp(int.Parse(input.First()), 1, 100); // letters
    char c = input.Last().First();
    char[] word = Console.ReadLine()!.ToCharArray();
    var isPalindrome = false;
    var coins = 0;
    while (!isPalindrome) {
        isPalindrome = true;
        for (var iStart = 0; iStart < word.Length / 2; iStart++) {
            int iEnd = word.Length - iStart - 1;
            char start = word[iStart];
            char end = word[iEnd];
            if (start != end) {
                coins++;
                isPalindrome = false;
                int i = start == c ? iEnd : iStart;
                word[i] = c;
            }
        }
    }
    Console.WriteLine(coins);
}
