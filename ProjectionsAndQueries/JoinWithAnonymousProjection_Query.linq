<Query Kind="Statements" />


var customers = new[] {
    new { Id = 1, Name = "Alice" },
    new { Id = 2, Name = "Bob" },
    new { Id = 3, Name = "Charlie" }
};

var orders = new[] {
    new { OrderId = 101, CustomerId = 1, Product = "Laptop", Quantity = 1 },
    new { OrderId = 102, CustomerId = 2, Product = "Tablet", Quantity = 2 },
    new { OrderId = 103, CustomerId = 1, Product = "Mouse", Quantity = 3 }
};

// Same join using method syntax with anonymous projection
var result = customers.Join(
    orders,
    c => c.Id,
    o => o.CustomerId,
    (c, o) => new {
        c.Name,
        o.Product,
        o.Quantity
    }
);

result.Dump();