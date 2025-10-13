<Query Kind="Program" />

void Main()
{
    int[] numbers = Enumerable.Range(0, 10).ToArray();

    var evens = numbers.Where(n => n % 2 == 0);

    "Even numbers:".Dump();
    evens.Dump();
}
