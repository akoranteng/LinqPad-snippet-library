<Query Kind="Program" />

void Main()
{
    string[] names = { "Alice", "Bob", "Charlie", "David", "Angela", "Brian" };

    var filtered = names.Where(name => name.StartsWith("A"));

    "Names starting with 'A':".Dump();
    filtered.Dump();
}
