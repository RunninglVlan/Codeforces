using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

// https://codeforces.com/contest/2275/problem/B
int tests = Math.Clamp(int.Parse(Console.ReadLine()!), 1, 10_000);
for (var _ = 0; _ < tests; _++) {
    int documents = Math.Clamp(int.Parse(Console.ReadLine()!), 1, 2 * 100_000);
    string commands = Console.ReadLine()!;
    Decode(commands);
    Console.WriteLine("actual");
}
return;

[SuppressMessage("ReSharper", "ConvertIfStatementToConditionalTernaryExpression")]
void Decode(string commands) {
    var document = 1;
    Stack<int> memory = new();
    foreach (char command in commands) {
        switch (command) {
            case '1':
                Console.WriteLine($"scan: {document}");
                memory.Push(document++);
                break;
            case '2':
                if (memory.TryPop(out int memoryDocument)) {
                    Console.WriteLine($"print from memory: {memoryDocument}");
                } else {
                    Console.WriteLine($"print: {document++}");
                }
                break;
            case '3':
                Console.WriteLine($"quick print: {document++}");
                break;
        }
    }
}
