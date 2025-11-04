namespace FieldKeyword;

public class PreCSharp14Model
{
    private string _message;
    private int _age;

    public string Message
    {
        get => _message;
        set => _message = value ?? throw new ArgumentNullException(nameof(value));
    }
    
    public int Age
    {
        get => _age;
        set => _age = value > 0 ? value : throw new ArgumentOutOfRangeException
            (nameof(value), "Age must be positive.");
    }
}