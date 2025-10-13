<Query Kind="Program" />

void Main()
{
    string[] names = { "Alice", "Bob", "Charlie", "David", "Angela", "Brian" };

    var filtered = from name in names
                   where name.StartsWith("A")
                   select name;

    "Names starting with 'A':".Dump();
    filtered.Dump();
}
