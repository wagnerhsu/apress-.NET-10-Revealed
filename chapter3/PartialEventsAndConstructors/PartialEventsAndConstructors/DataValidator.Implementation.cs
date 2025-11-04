namespace PartialEventsAndConstructors;

/// <summary>
/// DataValidator class - Implementation declaration
/// Provides validation logic for the constructor
/// </summary>
public partial class DataValidator
{
    // Implementing declaration: provides validation logic
    public partial DataValidator(int minLength, int maxLength)
    {
        // Validate parameters
        if (minLength < 0)
            throw new ArgumentException("Minimum length cannot be negative.", nameof(minLength));
        
        if (maxLength < 0)
            throw new ArgumentException("Maximum length cannot be negative.", nameof(maxLength));
        
        if (minLength > maxLength)
            throw new ArgumentException("Minimum length cannot exceed maximum length.");
        
        MinLength = minLength;
        MaxLength = maxLength;
        
        Console.WriteLine($"DataValidator created: Min={MinLength}, Max={MaxLength}");
    }
    
    // Validation method
    public bool Validate(string input)
    {
        if (input == null) return false;
        return input.Length >= MinLength && input.Length <= MaxLength;
    }
}
