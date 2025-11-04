namespace SpanSupport;

/// <summary>
/// Alternative entry point for running advanced span examples interactively.
/// To use this instead of the main Program.cs, comment out the code in Program.cs
/// and uncomment the Main method below.
/// </summary>
public class AdvancedProgram
{
    /*
    public static void Main(string[] args)
    {
        Console.WriteLine("=== Advanced Span<T> Examples ===\n");
        Console.WriteLine("Press Enter to continue between examples...\n");

        // Example 1: String Manipulation Comparison
        AdvancedSpanExamples.StringManipulationComparison();
        Console.WriteLine("\nPress Enter to continue...");
        Console.ReadLine();

        // Example 2: Safe Buffer Modification
        AdvancedSpanExamples.SafeBufferModification();
        Console.WriteLine("\nPress Enter to continue...");
        Console.ReadLine();

        // Example 3: Matrix Operations
        AdvancedSpanExamples.MatrixOperations();
        Console.WriteLine("\nPress Enter to continue...");
        Console.ReadLine();

        // Example 4: Stack-Allocated Spans
        AdvancedSpanExamples.StackAllocatedSpans();
        Console.WriteLine("\nPress Enter to continue...");
        Console.ReadLine();

        // Example 5: Pattern Matching
        AdvancedSpanExamples.PatternMatching();
        Console.WriteLine("\nPress Enter to continue...");
        Console.ReadLine();

        // Example 6: Data Transformation
        AdvancedSpanExamples.DataTransformation();
        Console.WriteLine("\nPress Enter to continue...");
        Console.ReadLine();

        // Example 7: Input Validation
        AdvancedSpanExamples.InputValidation();
        Console.WriteLine("\nPress Enter to continue...");
        Console.ReadLine();

        // Example 8: Binary Data Parsing
        AdvancedSpanExamples.BinaryDataParsing();

        Console.WriteLine("\n=== All advanced examples completed! ===");
    }
    */
    
    /// <summary>
    /// Run all advanced examples without pausing.
    /// </summary>
    public static void RunAllExamples()
    {
        Console.WriteLine("\n=== Advanced Span<T> Examples ===\n");
        
        AdvancedSpanExamples.StringManipulationComparison();
        AdvancedSpanExamples.SafeBufferModification();
        AdvancedSpanExamples.MatrixOperations();
        AdvancedSpanExamples.StackAllocatedSpans();
        AdvancedSpanExamples.PatternMatching();
        AdvancedSpanExamples.DataTransformation();
        AdvancedSpanExamples.InputValidation();
        AdvancedSpanExamples.BinaryDataParsing();
        
        Console.WriteLine("\n=== All advanced examples completed! ===");
    }
}

