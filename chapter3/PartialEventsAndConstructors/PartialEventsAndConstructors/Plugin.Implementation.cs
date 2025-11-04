namespace PartialEventsAndConstructors;

/// <summary>
/// Plugin class - Implementation declaration (developer-maintained code)
/// This part provides the actual implementation logic
/// </summary>
public partial class Plugin
{
    // Implementing declaration: provides the actual logic
    // This must match the signature in the defining declaration exactly
    public partial Plugin(string pluginName, string version)
    {
        // Custom validation logic
        if (string.IsNullOrWhiteSpace(pluginName))
            throw new ArgumentException("Plugin name cannot be empty.", nameof(pluginName));
        
        PluginName = pluginName;
        Version = version ?? "1.0.0"; // Default version if not provided
        
        Console.WriteLine($"Plugin '{PluginName}' initialized with version {Version}.");
    }
    
    // Additional methods can be added in the implementation part
    public void DisplayInfo()
    {
        Console.WriteLine($"Plugin: {PluginName}, Version: {Version}");
    }
}
