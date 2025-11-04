using System.Collections.Concurrent;

// Example 1: Basic unbound generic types
Console.WriteLine("1. Basic Unbound Generic Types:");
Console.WriteLine($"nameof(List<>) = {nameof(List<>)}");
Console.WriteLine($"nameof(Dictionary<,>) = {nameof(Dictionary<,>)}");
Console.WriteLine($"nameof(HashSet<>) = {nameof(HashSet<>)}");
Console.WriteLine($"nameof(Queue<>) = {nameof(Queue<>)}");
Console.WriteLine($"nameof(Stack<>) = {nameof(Stack<>)}");

Console.WriteLine();

// Example 2: Comparison with closed generic types
Console.WriteLine("2. Unbound vs Closed Generic Types:");
Console.WriteLine($"nameof(List<>) = {nameof(List<>)}");
Console.WriteLine($"nameof(List<int>) = {nameof(List<int>)}");
Console.WriteLine($"nameof(Dictionary<,>) = {nameof(Dictionary<,>)}");
Console.WriteLine($"nameof(Dictionary<string, int>) = {nameof(Dictionary<string, int>)}");

Console.WriteLine();

// Example 3: Generic types with multiple type parameters
Console.WriteLine("3. Generic Types with Multiple Type Parameters:");
Console.WriteLine($"nameof(Dictionary<,>) = {nameof(Dictionary<,>)}");
Console.WriteLine($"nameof(KeyValuePair<,>) = {nameof(KeyValuePair<,>)}");
Console.WriteLine($"nameof(Tuple<,>) = {nameof(Tuple<,>)}");
Console.WriteLine($"nameof(Tuple<,,,>) = {nameof(Tuple<,,,>)}");
Console.WriteLine($"nameof(ConcurrentDictionary<,>) = {nameof(ConcurrentDictionary<,>)}");

Console.WriteLine();

// Example 4: Accessing members of unbound generic types
Console.WriteLine("4. Members of Unbound Generic Types:");
Console.WriteLine($"nameof(MyGeneric<>.Count) = {nameof(MyGeneric<>.Count)}");
Console.WriteLine($"nameof(MyGeneric<>.Value) = {nameof(MyGeneric<>.Value)}");
Console.WriteLine($"nameof(MyGeneric<>.GetValue) = {nameof(MyGeneric<>.GetValue)}");
Console.WriteLine($"nameof(List<>.Count) = {nameof(List<>.Count)}");
Console.WriteLine($"nameof(Dictionary<,>.Keys) = {nameof(Dictionary<,>.Keys)}");
Console.WriteLine($"nameof(Dictionary<,>.Values) = {nameof(Dictionary<,>.Values)}");

Console.WriteLine();

// Example 5: Custom generic types
Console.WriteLine("5. Custom Generic Types:");
Console.WriteLine($"nameof(Repository<>) = {nameof(Repository<>)}");
Console.WriteLine($"nameof(Result<,>) = {nameof(Result<,>)}");
Console.WriteLine($"nameof(GenericService<,>) = {nameof(GenericService<,>)}");

Console.WriteLine();

// Example 6: Practical use case - Logging
Console.WriteLine("6. Practical Use Case - Logging:");
LogGenericTypeOperation<string>();
LogGenericTypeOperation<int>();
LogDictionaryOperation<string, int>();

Console.WriteLine();

// Example 7: Practical use case - Error messages
Console.WriteLine("7. Practical Use Case - Error Messages:");
try
{
    ThrowExceptionWithGenericType<Customer>();
}
catch (Exception ex)
{
    Console.WriteLine($"Caught: {ex.Message}");
}

// Helper methods for practical examples
static void LogGenericTypeOperation<T>()
{
    // Using nameof with unbound generic type for logging
    Console.WriteLine($"  [LOG] Performing operation on {nameof(List<>)}<{typeof(T).Name}>");
}

static void LogDictionaryOperation<TKey, TValue>()
{
    // Using nameof with unbound generic type with multiple parameters
    Console.WriteLine($"  [LOG] Initializing {nameof(Dictionary<,>)}<{typeof(TKey).Name}, {typeof(TValue).Name}>");
}

static void ThrowExceptionWithGenericType<T>()
{
    // Using nameof in error messages - refactor-safe!
    throw new InvalidOperationException(
        $"Cannot process {nameof(Repository<>)} for type {typeof(T).Name}");
}

static void GenerateMetadata<T>()
{
    // Simulate code generation or metadata extraction
    var typeName = typeof(T).Name;
    var cleanName = typeName.Contains('`') 
        ? typeName.Substring(0, typeName.IndexOf('`'))
        : typeName;
    
    Console.WriteLine($"  // Generated metadata for {cleanName}");
    Console.WriteLine($"  // Type: {typeof(T)}");
    Console.WriteLine($"  // IsGenericTypeDefinition: {typeof(T).IsGenericTypeDefinition}");
}

// Custom generic classes for demonstration
class MyGeneric<T>
{
    public int Count { get; set; }
    public T? Value { get; set; }
    
    public T? GetValue() => Value;
}

class Repository<T>
{
    private readonly List<T> _items = new();
    
    public void Add(T item) => _items.Add(item);
    public IEnumerable<T> GetAll() => _items;
}

class Result<TSuccess, TError>
{
    public TSuccess? Success { get; set; }
    public TError? Error { get; set; }
    public bool IsSuccess { get; set; }
}

class GenericService<TInput, TOutput>
{
    public TOutput? Process(TInput input) => default;
}

class Customer
{
    public string Name { get; set; } = string.Empty;
}