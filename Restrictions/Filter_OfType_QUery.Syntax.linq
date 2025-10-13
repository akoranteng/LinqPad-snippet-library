<Query Kind="Program" />

void Main()
{
    object[] mixed = { "Alex", 42, true, "Blazor", 3.14, "LINQPad" };

    var stringsOnly = mixed.OfType<string>();

    "Filtered strings:".Dump();
    stringsOnly.Dump();
}
