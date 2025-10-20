<Query Kind="Program" />

void Main()
{
    var names = new[] { "Charlie", "Alice", "Bob", "Eve", "David" };

    var sorted = from name in names
                 orderby name
                 select name;

    sorted.Dump("Sorted Names (Query Syntax)");
}
