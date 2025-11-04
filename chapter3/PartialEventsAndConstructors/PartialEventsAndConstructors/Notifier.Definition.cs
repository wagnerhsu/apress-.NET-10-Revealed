namespace PartialEventsAndConstructors;

/// <summary>
/// Notifier class - Defining declaration (simulates auto-generated code)
/// This part declares what events must exist
/// </summary>
public partial class Notifier
{
    // Defining declaration: just the event signature
    // This is a field-like event declaration without implementation
    public partial event EventHandler? Alert;
    
    // Method to trigger the event
    public void RaiseAlert()
    {
        Console.WriteLine($"Raising alert to {_subscribers.Count} subscriber(s)...");
        foreach (var handler in _subscribers)
        {
            handler?.Invoke(this, EventArgs.Empty);
        }
    }
}
