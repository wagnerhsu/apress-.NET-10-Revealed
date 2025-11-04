namespace NullConditionalAssignment;

// Models for demonstrating null-conditional assignment
public class Customer
{
    public string? Name { get; set; }
    public Order? Order { get; set; }
    public decimal Total { get; set; }
}

public class Order
{
    public int OrderId { get; set; }
    public string? ProductName { get; set; }
    public decimal Amount { get; set; }
}

// Models for demonstrating deeply nested null-conditional assignment
public class ModelA
{
    public ModelB? B { get; set; }
}

public class ModelB
{
    public ModelC? C { get; set; }
}

public class ModelC
{
    public ModelD? D { get; set; }
}

public class ModelD
{
    public string? Value { get; set; }
}

public class Container
{
    public ModelA? A { get; set; }
}
