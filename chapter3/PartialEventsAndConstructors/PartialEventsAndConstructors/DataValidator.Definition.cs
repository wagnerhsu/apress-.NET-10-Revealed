namespace PartialEventsAndConstructors;

/// <summary>
/// DataValidator class - Defining declaration
/// Demonstrates partial constructor with multiple parameters and validation
/// </summary>
public partial class DataValidator
{
    // Defining declaration: constructor signature
    public partial DataValidator(int minLength, int maxLength);
    
    // Properties
    public int MinLength { get; private set; }
    public int MaxLength { get; private set; }
}
