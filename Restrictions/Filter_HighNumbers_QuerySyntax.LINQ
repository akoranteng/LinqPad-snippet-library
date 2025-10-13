<Query Kind="Program" />

void Main()
{
    HighNumbers();
}

void HighNumbers()
{
    #region where-syntax
    int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

    var highNums = from num in numbers
                   where num > 5
                   select num;

    "Numbers > 5:".Dump();
    highNums.Dump();
    #endregion
}
