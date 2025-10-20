<Query Kind="Program" />

void Main()
{
    var names = new List<string> { "Charlie", "Alice", "Bob", "Eve", "David" };
    var sorted = names.OrderBy(n => n).ToList();

    sorted.Dump("Sorted Names (A–Z)");
}
