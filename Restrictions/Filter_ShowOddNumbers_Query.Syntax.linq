<Query Kind="Program" />

void Main()
{
    int[] numbers = Enumerable.Range(0, 20).ToArray();

    var odds = numbers.Where(n => n % 2 != 0);

    "Odd numbers:".Dump();
    odds.Dump();
}
