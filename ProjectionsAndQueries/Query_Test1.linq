<Query Kind="Statements" />

void Main()
{
    
    var scores = new[] { 85, 92, 78, 90, 88 };

    var sorted = scores.OrderByDescending(s => s);

    sorted.Dump("Scores (High to Low)");
}
