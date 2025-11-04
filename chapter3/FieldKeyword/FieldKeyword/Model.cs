namespace FieldKeyword;

public class Model
{
    public string Message
    {
        get;
        set => field = value ?? throw new ArgumentNullException(nameof(value));
    }
    
    public int Age
    {
        get => field;
        set => field = value > 0 ? value : throw new ArgumentOutOfRangeException
            (nameof(value), "Age must be positive.");
    }
}