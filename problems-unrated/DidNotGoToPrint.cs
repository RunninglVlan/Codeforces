using System;
using System.Collections.Generic;
using System.Linq;

// https://codeforces.com/contest/2275/problem/B
int tests = Math.Clamp(int.Parse(Console.ReadLine()!), 1, 10_000);
for (var _ = 0; _ < tests; _++) {
    int documents = Math.Clamp(int.Parse(Console.ReadLine()!), 1, 2 * 100_000);
    string commands = Console.ReadLine()!;
    var notPrintedDocuments = Process(commands, documents);
    Console.WriteLine(notPrintedDocuments.Count);
    Console.WriteLine(string.Join(' ', notPrintedDocuments));
}
return;

List<int> Process(string commands, int documentCount) {
    List<bool> documents = [.. Enumerable.Range(0, documentCount).Select(_ => false)];
    Stack<int> memory = new();
    for (var i = 0; i < commands.Length; i++) {
        char command = commands[i];
        switch (command) {
            case Commands.SCAN:
                memory.Push(i);
                break;
            case Commands.PRINT:
                if (memory.TryPop(out int memoryDocument)) {
                    documents[memoryDocument] = true;
                } else {
                    documents[i] = true;
                }
                break;
            case Commands.QUICK_PRINT:
                documents[i] = true;
                break;
        }
    }
    return [.. documents.Select((printed, i) => !printed ? i + 1 : -1).Where(i => i != -1)];
}

static class Commands {
    public const char SCAN = '1';
    public const char PRINT = '2';
    public const char QUICK_PRINT = '3';
}
