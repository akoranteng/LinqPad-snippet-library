<Query Kind="Statements" />

var customers = new[] {
    new { Id = 1, Name = "Alice" },
    new { Id = 2, Name = "Bob" },
    new { Id = 3, Name = "Charlie" }
};

var orders = new[] {
    new { OrderId = 101, CustomerId = 1, Product = "Laptop" },
    new { OrderId = 102, CustomerId = 2, Product = "Tablet" },
    new { OrderId = 103, CustomerId = 1, Product = "Mouse" }
};

var result = customers.Join(
    orders,
    c => c.Id,
    o => o.CustomerId,
    (c, o) => new {
        CustomerName = c.Name,
        o.Product
    }
);

result.Dump();
