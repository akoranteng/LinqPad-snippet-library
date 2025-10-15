<Query Kind="Statements" />

var customers = new[] {
    new { Id = 1, Name = "Alice" },
    new { Id = 2, Name = "Bob" },
    new { Id = 3, Name = "Charlie" },
    new { Id = 4, Name = "Diana" } // No orders
};

var orders = new[] {
    new { OrderId = 101, CustomerId = 1, Product = "Laptop" },
    new { OrderId = 102, CustomerId = 2, Product = "Tablet" },
    new { OrderId = 103, CustomerId = 1, Product = "Mouse" }
};

var result =
    from c in customers
    join o in orders on c.Id equals o.CustomerId into orderGroup
    from o in orderGroup.DefaultIfEmpty()
    select new {
        CustomerName = c.Name,
        Product = o?.Product ?? "No Orders"
    };

result.Dump();
