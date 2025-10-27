<Query Kind="Program" />

void Main()
{
    // Sample data: List of parents, each with a list of children
    var parents = new List<Parent>
    {
        new Parent { Id = 1, Name = "Alex", Children = new List<Child>
            {
                new Child { Id = 1, Name = "Sam", ParentId = 1 },
                new Child { Id = 2, Name = "Taylor", ParentId = 1 }
            }
        },
        new Parent { Id = 2, Name = "Jordan", Children = new List<Child>
            {
                new Child { Id = 3, Name = "Casey", ParentId = 2 }
            }
        },
        new Parent { Id = 3, Name = "Morgan" } // No children
    };

    // Flattening all children from all parents into a single list
    // Each child retains its ParentId for reference
    var flatChildren = parents
        .SelectMany(p => p.Children)
        .Select(c => new { c.Name, c.ParentId });

    flatChildren.Dump("Flat List via SelectMany");
}

public class Parent
{
    public int Id { get; set; }
    public string Name { get; set; }
    public List<Child> Children { get; set; } = new();
}

public class Child
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int ParentId { get; set; }
}
