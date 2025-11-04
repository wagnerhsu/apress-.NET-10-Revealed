using PartialEventsAndConstructors;


// Example 1: Partial Constructor for Plugin Initialization
Console.WriteLine("--- Example 1: Partial Constructor for Plugin System ---");
try
{
    var plugin1 = new Plugin("DatabaseConnector", "2.1.0");
    var plugin2 = new Plugin("CacheManager", "1.0.0"); // Using explicit version instead of null
    
    // This will throw an exception
    try
    {
        var plugin3 = new Plugin("", "1.0.0");
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine($"Expected error: {ex.Message}");
    }
}
catch (Exception ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}

Console.WriteLine("\n--- Example 2: Partial Event for Custom Notification Handling ---");

var notifier = new Notifier();

// Subscribe to the Alert event
EventHandler handler1 = (sender, args) => Console.WriteLine("Handler 1: Alert received!");
EventHandler handler2 = (sender, args) => Console.WriteLine("Handler 2: Alert received!");
EventHandler handler3 = (sender, args) => Console.WriteLine("Handler 3: Alert received!");

notifier.Alert += handler1;
notifier.Alert += handler2;
notifier.Alert += handler3;

Console.WriteLine("\nRaising alert with all handlers:");
notifier.RaiseAlert();

// Try adding the same handler again (should not duplicate)
notifier.Alert += handler1;
Console.WriteLine("\nRaising alert after attempting to add duplicate handler:");
notifier.RaiseAlert();

// Remove a handler
notifier.Alert -= handler2;
Console.WriteLine("\nRaising alert after removing handler 2:");
notifier.RaiseAlert();

Console.WriteLine("\n--- Example 3: Advanced Partial Constructor with Validation ---");

var validator = new DataValidator(minLength: 5, maxLength: 20);
Console.WriteLine($"Validator created with range: {validator.MinLength}-{validator.MaxLength}");

try
{
    var invalidValidator = new DataValidator(minLength: 25, maxLength: 10);
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Expected validation error: {ex.Message}");
}

Console.WriteLine("\n=== Demo Complete ===");