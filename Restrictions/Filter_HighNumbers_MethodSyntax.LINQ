<Query Kind="Program" />

void Main()
{
    int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

    var highNums = numbers.Where(n => n > 5);

    "Numbers > 5:".Dump();
    highNums.Dump();
}
