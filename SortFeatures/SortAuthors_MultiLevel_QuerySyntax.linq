<Query Kind="Program" />

void Main()
{
    var authors = new List<(string First, string Last)>
    {
        ("Alice", "Smith"),
        ("Bob", "Jones"),
        ("Charlie", "Jones"),
        ("David", "Smith")
    };

    var sorted =
        from a in authors
        orderby a.Last, a.First
        select a;

    sorted.Dump("Sorted Authors by Last, then First (Query Syntax)");
}
