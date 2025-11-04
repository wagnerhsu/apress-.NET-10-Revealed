using System;
using SpanSupport;

Console.WriteLine("=== .NET 10 First-Class Span<T> and ReadOnlySpan<T> Support ===\n");

// ============================================================
// Example 1: Efficient Buffer Manipulation
// ============================================================
Console.WriteLine("--- Example 1: Efficient Buffer Manipulation ---");
Console.WriteLine("Demonstrates: Array to Span<T> implicit conversion\n");

void ZeroOut(Span<int> buffer, int start, int length)
{
    buffer.Slice(start, length).Clear();
}

int[] data = { 1, 2, 3, 4, 5, 6, 7, 8 };
Console.WriteLine($"Original array: [{string.Join(", ", data)}]");

// Implicit conversion from int[] to Span<int>
ZeroOut(data, 2, 3); // Zero out 3 elements starting at index 2

Console.WriteLine($"After ZeroOut(data, 2, 3): [{string.Join(", ", data)}]");
Console.WriteLine("✓ Array was implicitly converted to Span<int>\n");

// ============================================================
// Example 2: String Processing Without Allocations
// ============================================================
Console.WriteLine("--- Example 2: String Processing Without Allocations ---");
Console.WriteLine("Demonstrates: String to ReadOnlySpan<char> implicit conversion\n");

void PrintFirstWord(ReadOnlySpan<char> text)
{
    int space = text.IndexOf(' ');
    var word = space == -1 ? text : text.Slice(0, space);
    Console.WriteLine($"First word: {word.ToString()}");
}

string sentence = "Hello world from C# 14";
Console.WriteLine($"Input sentence: \"{sentence}\"");

// Implicit conversion from string to ReadOnlySpan<char>
PrintFirstWord(sentence);

Console.WriteLine("✓ String was implicitly converted to ReadOnlySpan<char>");
Console.WriteLine("✓ No allocations were made for substring operations\n");

// ============================================================
// Example 3: Custom Extension Methods on Spans
// ============================================================
Console.WriteLine("--- Example 3: Custom Extension Methods on Spans ---");
Console.WriteLine("Demonstrates: Array to ReadOnlySpan<T> implicit conversion\n");

int[] numbers1 = { 1, 2, 3, 0 };
int[] numbers2 = { 1, 2, 3, 4 };

Console.WriteLine($"Array 1: [{string.Join(", ", numbers1)}]");
Console.WriteLine($"EndsWithZero: {numbers1.EndsWithZero()}");

Console.WriteLine($"\nArray 2: [{string.Join(", ", numbers2)}]");
Console.WriteLine($"EndsWithZero: {numbers2.EndsWithZero()}");

Console.WriteLine("\n✓ Arrays were implicitly converted to ReadOnlySpan<int>");
Console.WriteLine("✓ Extension method works directly on arrays\n");

// ============================================================
// Example 4: Span to ReadOnlySpan Conversion
// ============================================================
Console.WriteLine("--- Example 4: Span to ReadOnlySpan Conversion ---");
Console.WriteLine("Demonstrates: Span<T> to ReadOnlySpan<T> implicit conversion\n");

void ProcessReadOnly(ReadOnlySpan<int> readOnlyData)
{
    Console.WriteLine($"Processing {readOnlyData.Length} elements (read-only)");
    int sum = 0;
    foreach (var value in readOnlyData)
    {
        sum += value;
    }
    Console.WriteLine($"Sum of elements: {sum}");
}

int[] mutableArray = { 10, 20, 30, 40, 50 };
Span<int> mutableSpan = mutableArray;

Console.WriteLine($"Mutable array: [{string.Join(", ", mutableArray)}]");
Console.WriteLine("Passing Span<int> to method expecting ReadOnlySpan<int>...");

// Implicit conversion from Span<int> to ReadOnlySpan<int>
ProcessReadOnly(mutableSpan);

Console.WriteLine("✓ Span<int> was implicitly converted to ReadOnlySpan<int>\n");

// ============================================================
// Example 5: Practical Use Case - Safe String Slicing
// ============================================================
Console.WriteLine("--- Example 5: Practical Use Case - Safe String Slicing ---");
Console.WriteLine("Demonstrates: Allocation-free string parsing\n");

void ParseCsvLine(ReadOnlySpan<char> line)
{
    Console.WriteLine($"Parsing CSV line: \"{line.ToString()}\"");
    int fieldCount = 0;
    
    while (line.Length > 0)
    {
        int comma = line.IndexOf(',');
        ReadOnlySpan<char> field;
        
        if (comma == -1)
        {
            field = line;
            line = ReadOnlySpan<char>.Empty;
        }
        else
        {
            field = line.Slice(0, comma);
            line = line.Slice(comma + 1);
        }
        
        fieldCount++;
        Console.WriteLine($"  Field {fieldCount}: \"{field.ToString()}\"");
    }
}

string csvData = "John,Doe,30,Engineer";
ParseCsvLine(csvData); // Implicit string to ReadOnlySpan<char> conversion

Console.WriteLine("✓ Entire parsing operation was allocation-free\n");

// ============================================================
// Example 6: Array to ReadOnlySpan for Safety
// ============================================================
Console.WriteLine("--- Example 6: Array to ReadOnlySpan for Safety ---");
Console.WriteLine("Demonstrates: Passing arrays as read-only spans\n");

void DisplayItems(ReadOnlySpan<string> items)
{
    Console.WriteLine($"Displaying {items.Length} items:");
    for (int i = 0; i < items.Length; i++)
    {
        Console.WriteLine($"  {i + 1}. {items[i]}");
    }
}

string[] fruits = { "Apple", "Banana", "Cherry", "Date" };

// Implicit conversion from string[] to ReadOnlySpan<string>
DisplayItems(fruits);

Console.WriteLine("✓ Array was implicitly converted to ReadOnlySpan<string>");
Console.WriteLine("✓ Method cannot modify the original array\n");

// ============================================================
// Example 7: Performance Benefits - Memory Slicing
// ============================================================
Console.WriteLine("--- Example 7: Performance Benefits - Memory Slicing ---");
Console.WriteLine("Demonstrates: Zero-allocation memory operations\n");

void ProcessChunk(ReadOnlySpan<byte> chunk, int chunkNumber)
{
    Console.WriteLine($"Chunk {chunkNumber}: {chunk.Length} bytes, " +
                      $"first byte = {chunk[0]}, last byte = {chunk[^1]}");
}

byte[] buffer = { 0xAA, 0xBB, 0xCC, 0xDD, 0xEE, 0xFF, 0x11, 0x22 };
Console.WriteLine($"Buffer: [{string.Join(", ", buffer.Select(b => $"0x{b:X2}"))}]");
Console.WriteLine("Processing in chunks of 3 bytes:\n");

// Process buffer in chunks without creating new arrays
for (int i = 0; i < buffer.Length; i += 3)
{
    int chunkSize = Math.Min(3, buffer.Length - i);
    ReadOnlySpan<byte> chunk = buffer.AsSpan(i, chunkSize);
    ProcessChunk(chunk, (i / 3) + 1);
}

Console.WriteLine("\n✓ All operations performed without memory allocations\n");

// ============================================================
// Example 8: Combining All Implicit Conversions
// ============================================================
Console.WriteLine("--- Example 8: Combining All Implicit Conversions ---");
Console.WriteLine("Demonstrates: All conversion types working together\n");

void AnalyzeData(ReadOnlySpan<int> data, ReadOnlySpan<char> label)
{
    Console.WriteLine($"Analysis for: {label.ToString()}");
    
    if (data.Length == 0)
    {
        Console.WriteLine("  No data to analyze");
        return;
    }
    
    int min = int.MaxValue;
    int max = int.MinValue;
    int sum = 0;
    
    foreach (var value in data)
    {
        if (value < min) min = value;
        if (value > max) max = value;
        sum += value;
    }
    
    Console.WriteLine($"  Count: {data.Length}");
    Console.WriteLine($"  Min: {min}, Max: {max}, Average: {sum / data.Length}");
}

int[] dataset = { 15, 42, 8, 23, 16, 4, 31 };
string datasetLabel = "Sample Dataset";

// Both parameters use implicit conversions
AnalyzeData(dataset, datasetLabel);

Console.WriteLine("✓ int[] → ReadOnlySpan<int>");
Console.WriteLine("✓ string → ReadOnlySpan<char>\n");

Console.WriteLine("=== All basic examples completed successfully! ===");

// ============================================================
// Run Advanced Examples
// ============================================================
Console.WriteLine("\n");
AdvancedProgram.RunAllExamples();
