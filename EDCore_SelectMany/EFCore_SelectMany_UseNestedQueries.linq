<Query Kind="Program" />

void Main()
{
    // Sample data: a list of Parent objects, each with a list of Child objects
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

    // Manual flattening using nested loops
    // We iterate through each parent, then through each of their children
    // For each child, we create a new anonymous object with Name and ParentId
    var flatChildren = new List<object>();

    foreach (var parent in parents)
    {
        // Skip parents with no children to avoid null reference
        if (parent.Children != null)
        {
            foreach (var child in parent.Children)
            {
                flatChildren.Add(new { child.Name, child.ParentId });
            }
        }
    }

    // Dump the result to LINQPad output window
    // This shows a flat list of children with their associated ParentId
    flatChildren.Dump("Flat List via Nested Loops (No SelectMany)");
}

// Class definitions for Parent and Child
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
