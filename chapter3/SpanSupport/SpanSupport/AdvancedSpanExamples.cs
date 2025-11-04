namespace SpanSupport;

/// <summary>
/// Demonstrates advanced span usage patterns and performance benefits in C# 14.
/// </summary>
public static class AdvancedSpanExamples
{
    /// <summary>
    /// Compares traditional string manipulation vs span-based approach.
    /// </summary>
    public static void StringManipulationComparison()
    {
        string input = "Hello, World! This is C# 14 with spans!";
        
        Console.WriteLine("--- String Manipulation Comparison ---\n");
        
        // Traditional approach (creates new strings)
        Console.WriteLine("Traditional approach (creates allocations):");
        string[] parts = input.Split(' ');
        foreach (var part in parts)
        {
            Console.WriteLine($"  Word: {part}");
        }
        
        Console.WriteLine("\nSpan-based approach (zero allocations):");
        ReadOnlySpan<char> span = input; // Implicit conversion!
        
        while (span.Length > 0)
        {
            int space = span.IndexOf(' ');
            ReadOnlySpan<char> word;
            
            if (space == -1)
            {
                word = span;
                span = ReadOnlySpan<char>.Empty;
            }
            else
            {
                word = span.Slice(0, space);
                span = span.Slice(space + 1);
            }
            
            Console.WriteLine($"  Word: {word.ToString()}");
        }
    }

    /// <summary>
    /// Demonstrates safe buffer modifications using Span<T>.
    /// </summary>
    public static void SafeBufferModification()
    {
        Console.WriteLine("\n--- Safe Buffer Modification ---\n");
        
        byte[] buffer = new byte[10];
        
        // Fill different sections with different values
        Span<byte> span = buffer; // Implicit conversion
        
        span.Slice(0, 3).Fill(0xFF);
        span.Slice(3, 4).Fill(0xAA);
        span.Slice(7, 3).Fill(0x55);
        
        Console.WriteLine($"Buffer: [{string.Join(", ", buffer.Select(b => $"0x{b:X2}"))}]");
        Console.WriteLine("✓ Modified different sections safely without bounds checking overhead");
    }

    /// <summary>
    /// Shows how to work with multidimensional data using spans.
    /// </summary>
    public static void MatrixOperations()
    {
        Console.WriteLine("\n--- Matrix Operations with Spans ---\n");
        
        int[,] matrix = new int[3, 3]
        {
            { 1, 2, 3 },
            { 4, 5, 6 },
            { 7, 8, 9 }
        };
        
        // Flatten to 1D array for span operations
        int[] flattened = new int[9];
        Buffer.BlockCopy(matrix, 0, flattened, 0, sizeof(int) * 9);
        
        Console.WriteLine("Original matrix (flattened):");
        Console.WriteLine($"[{string.Join(", ", flattened)}]");
        
        // Process each "row" (3 elements) using spans
        Span<int> flatSpan = flattened; // Implicit conversion
        
        Console.WriteLine("\nProcessing rows:");
        for (int row = 0; row < 3; row++)
        {
            Span<int> rowSpan = flatSpan.Slice(row * 3, 3);
            int sum = 0;
            foreach (var value in rowSpan)
            {
                sum += value;
            }
            Console.WriteLine($"  Row {row + 1} sum: {sum}");
        }
    }

    /// <summary>
    /// Demonstrates working with stack-allocated memory using Span.
    /// </summary>
    public static void StackAllocatedSpans()
    {
        Console.WriteLine("\n--- Stack-Allocated Spans ---\n");
        
        // Allocate small buffer on the stack (no heap allocation!)
        Span<int> numbers = stackalloc int[5] { 10, 20, 30, 40, 50 };
        
        Console.WriteLine("Stack-allocated numbers:");
        Console.WriteLine($"[{string.Join(", ", numbers.ToArray())}]");
        
        // Modify in place
        for (int i = 0; i < numbers.Length; i++)
        {
            numbers[i] *= 2;
        }
        
        Console.WriteLine("After doubling:");
        Console.WriteLine($"[{string.Join(", ", numbers.ToArray())}]");
        Console.WriteLine("✓ Entire operation used stack memory only - no GC pressure!");
    }

    /// <summary>
    /// Shows pattern matching and searching with spans.
    /// </summary>
    public static void PatternMatching()
    {
        Console.WriteLine("\n--- Pattern Matching with Spans ---\n");
        
        string text = "The quick brown fox jumps over the lazy dog";
        ReadOnlySpan<char> textSpan = text; // Implicit conversion
        
        ReadOnlySpan<char> pattern = "the";
        int matchCount = 0;
        int position = 0;
        
        Console.WriteLine($"Searching for '{pattern.ToString()}' in:");
        Console.WriteLine($"'{text}'");
        Console.WriteLine();
        
        while (position < textSpan.Length)
        {
            int index = textSpan.Slice(position).IndexOf(pattern, StringComparison.OrdinalIgnoreCase);
            
            if (index == -1)
                break;
            
            matchCount++;
            int absolutePosition = position + index;
            Console.WriteLine($"  Match {matchCount} found at position {absolutePosition}");
            position = absolutePosition + pattern.Length;
        }
        
        Console.WriteLine($"\nTotal matches: {matchCount}");
        Console.WriteLine("✓ Search performed without creating substrings");
    }

    /// <summary>
    /// Demonstrates memory-efficient data transformation.
    /// </summary>
    public static void DataTransformation()
    {
        Console.WriteLine("\n--- Data Transformation ---\n");
        
        int[] source = { 1, 2, 3, 4, 5, 6, 7, 8 };
        int[] destination = new int[source.Length];
        
        Console.WriteLine($"Source: [{string.Join(", ", source)}]");
        
        // Transform data using spans (squares each number)
        Span<int> srcSpan = source;
        Span<int> dstSpan = destination;
        
        for (int i = 0; i < srcSpan.Length; i++)
        {
            dstSpan[i] = srcSpan[i] * srcSpan[i];
        }
        
        Console.WriteLine($"Destination (squared): [{string.Join(", ", destination)}]");
        Console.WriteLine("✓ Transformation with optimal memory access patterns");
    }

    /// <summary>
    /// Shows how to validate and sanitize input using spans.
    /// </summary>
    public static void InputValidation()
    {
        Console.WriteLine("\n--- Input Validation ---\n");
        
        string[] inputs = 
        {
            "ValidInput123",
            "Invalid Input!",
            "Another-Valid_Input",
            "Bad@Input"
        };
        
        foreach (var input in inputs)
        {
            bool isValid = IsValidIdentifier(input); // Implicit string to span
            Console.WriteLine($"'{input}' → {(isValid ? "✓ Valid" : "✗ Invalid")}");
        }
    }

    private static bool IsValidIdentifier(ReadOnlySpan<char> input)
    {
        if (input.Length == 0)
            return false;
        
        // First character must be letter or underscore
        if (!char.IsLetter(input[0]) && input[0] != '_')
            return false;
        
        // Rest must be letters, digits, or underscores
        for (int i = 1; i < input.Length; i++)
        {
            if (!char.IsLetterOrDigit(input[i]) && input[i] != '_' && input[i] != '-')
                return false;
        }
        
        return true;
    }

    /// <summary>
    /// Demonstrates binary data parsing.
    /// </summary>
    public static void BinaryDataParsing()
    {
        Console.WriteLine("\n--- Binary Data Parsing ---\n");
        
        // Simulate a binary packet: [Header(4 bytes)][Length(4 bytes)][Data(n bytes)]
        byte[] packet = 
        {
            0x48, 0x44, 0x52, 0x31,  // Header: "HDR1"
            0x00, 0x00, 0x00, 0x08,  // Length: 8 bytes
            0x01, 0x02, 0x03, 0x04,  // Data
            0x05, 0x06, 0x07, 0x08
        };
        
        ReadOnlySpan<byte> packetSpan = packet; // Implicit conversion
        
        // Parse header
        ReadOnlySpan<byte> header = packetSpan.Slice(0, 4);
        Console.WriteLine($"Header: {System.Text.Encoding.ASCII.GetString(header)}");
        
        // Parse length (big-endian)
        ReadOnlySpan<byte> lengthBytes = packetSpan.Slice(4, 4);
        int length = (lengthBytes[0] << 24) | (lengthBytes[1] << 16) | 
                     (lengthBytes[2] << 8) | lengthBytes[3];
        Console.WriteLine($"Data length: {length} bytes");
        
        // Parse data
        ReadOnlySpan<byte> data = packetSpan.Slice(8, length);
        Console.WriteLine($"Data: [{string.Join(", ", data.ToArray().Select(b => $"0x{b:X2}"))}]");
        
        Console.WriteLine("✓ Parsed binary data without any allocations");
    }
}
