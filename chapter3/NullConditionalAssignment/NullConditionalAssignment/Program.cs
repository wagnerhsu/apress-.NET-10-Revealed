using NullConditionalAssignment;

// Example 1: Basic null-conditional assignment with property
Console.WriteLine("1. Basic Property Assignment:");
Customer? customer = new Customer { Name = "John Doe" };
Customer? nullCustomer = null;

// Old way (pre C# 14)
if (customer is not null)
    customer.Order = GetCurrentOrder();

Console.WriteLine($"Customer order (not null): {customer.Order?.ProductName}");

// New way (C# 14) - only assigns if customer is not null
nullCustomer?.Order = GetCurrentOrder(); // GetCurrentOrder() is never called
Console.WriteLine($"Null customer order: {nullCustomer?.Order?.ProductName ?? "None"}");

Console.WriteLine();

// Example 2: Null-conditional assignment with indexers
Console.WriteLine("2. Indexer Assignment:");
Dictionary<string, int>? scores = new Dictionary<string, int>
{
    ["english"] = 85,
    ["science"] = 90
};
Dictionary<string, int>? nullScores = null;

// C# 14: Assignment only happens if dictionary is not null
scores?["math"] = 95;
nullScores?["math"] = 95; // Nothing happens, nullScores is null

Console.WriteLine($"Math score (not null): {scores?["math"]}");
Console.WriteLine($"Math score (null): {(nullScores != null ? nullScores["math"].ToString() : "Dictionary is null")}");

Console.WriteLine();

// Example 3: Compound assignments (+=, -=, *=)
Console.WriteLine("3. Compound Assignment:");
Customer? customer2 = new Customer { Name = "Jane Smith", Total = 100 };
Customer? nullCustomer2 = null;

// C# 14: Compound assignment with null-conditional
customer2?.Total += 10;
nullCustomer2?.Total += 10; // Nothing happens

Console.WriteLine($"Customer total (not null): ${customer2?.Total}");
Console.WriteLine($"Customer total (null): {nullCustomer2?.Total ?? 0}");

Console.WriteLine();

// Example 4: More compound assignment operators
Console.WriteLine("4. Various Compound Operators:");
Customer? customer3 = new Customer { Total = 50 };

customer3?.Total -= 5;  // Subtraction
Console.WriteLine($"After subtraction: ${customer3?.Total}");

customer3?.Total *= 2;  // Multiplication
Console.WriteLine($"After multiplication: ${customer3?.Total}");

Console.WriteLine();

// Example 5: Deeply nested null-conditional assignment
Console.WriteLine("5. Deeply Nested Assignment:");

// All objects in chain exist
Container m1 = new Container
{
    A = new ModelA
    {
        B = new ModelB
        {
            C = new ModelC
            {
                D = new ModelD()
            }
        }
    }
};

m1?.A?.B?.C?.D.Value = "Foo Bar";
Console.WriteLine($"Deep assignment (all not null): {m1?.A?.B?.C?.D?.Value}");

// Chain is broken at B
Container m2 = new Container
{
    A = new ModelA { B = null }
};

m2?.A?.B?.C?.D.Value = "This won't be assigned";
Console.WriteLine($"Deep assignment (B is null): {m2?.A?.B?.C?.D?.Value ?? "Not assigned"}");

// Entire container is null
Container? m3 = null;
m3?.A?.B?.C?.D.Value = "This won't be assigned either";
Console.WriteLine($"Deep assignment (container is null): {m3?.A?.B?.C?.D?.Value ?? "Not assigned"}");

Console.WriteLine();

// Example 6: Practical scenario - updating optional objects
Console.WriteLine("6. Practical Scenario:");
var customers = new List<Customer?>
{
    new Customer { Name = "Alice", Total = 200 },
    null,
    new Customer { Name = "Bob", Total = 150 },
    null
};

Console.WriteLine("Applying 10% discount to all customers:");
foreach (var cust in customers)
{
    // Only applies discount if customer is not null
    cust?.Total -= cust.Total * 0.1m;
    Console.WriteLine($"Customer: {cust?.Name ?? "null"}, Total: ${cust?.Total ?? 0}");
}

Console.WriteLine();

// Example 7: Combining with collections
Console.WriteLine("7. Collection Assignment:");
List<string>? items = new List<string> { "Apple", "Banana" };
List<string>? nullItems = null;

items?[0] = "Orange"; // Works - replaces "Apple" with "Orange"
nullItems?[0] = "Orange"; // Nothing happens

Console.WriteLine($"First item (not null): {items?[0]}");
Console.WriteLine($"Items in null list: {(nullItems?.Count ?? 0)}");

Console.WriteLine("\n=== End of Examples ===");

// Helper method
static Order GetCurrentOrder()
{
    Console.WriteLine("  [GetCurrentOrder() called]");
    return new Order
    {
        OrderId = 12345,
        ProductName = "Laptop",
        Amount = 999.99m
    };
}