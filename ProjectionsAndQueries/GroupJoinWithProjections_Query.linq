<Query Kind="Statements" />

var customers = new[] {
    new { Id = 1, Name = "Alice" },
    new { Id = 2, Name = "Bob" },
    new { Id = 3, Name = "Charlie" }
};

var orders = new[] {
    new { OrderId = 101, CustomerId = 1, Product = "Laptop" },
    new { OrderId = 102, CustomerId = 1, Product = "Mouse" },
    new { OrderId = 103, CustomerId = 2, Product = "Tablet" }
};

var result =
    from c in customers
    join o in orders on c.Id equals o.CustomerId into orderGroup
    select new {
        CustomerName = c.Name,
        Orders = orderGroup.Select(o => o.Product).ToList()
    };

result.Dump();
