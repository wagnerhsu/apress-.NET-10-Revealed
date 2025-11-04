namespace PartialEventsAndConstructors;

/// <summary>
/// Notifier class - Implementation declaration (developer-maintained code)
/// This part provides custom add/remove logic for the event
/// </summary>
public partial class Notifier
{
    // Custom storage for event subscribers
    private List<EventHandler> _subscribers = new();
    
    // Implementing declaration: custom add/remove logic
    // This provides the actual implementation of how subscribers are managed
    public partial event EventHandler? Alert
    {
        add
        {
            if (value != null && !_subscribers.Contains(value))
            {
                _subscribers.Add(value);
                Console.WriteLine($"Handler added. Total subscribers: {_subscribers.Count}");
            }
            else if (value != null)
            {
                Console.WriteLine("Handler already exists. Duplicate not added.");
            }
        }
        remove
        {
            if (value != null && _subscribers.Remove(value))
            {
                Console.WriteLine($"Handler removed. Total subscribers: {_subscribers.Count}");
            }
        }
    }
    
    // Additional helper method
    public int GetSubscriberCount() => _subscribers.Count;
}
