using System;

Console.WriteLine("1. REF - In-place updates to caller data");

ApplyDiscount discount = (ref total) =>
{
    if (total > 100m) total -= 10m;
};

decimal due = 125m;
Console.WriteLine($"Order total before discount: ${due}");
discount(ref due);
Console.WriteLine($"Order total after discount: ${due}");
Console.WriteLine();

Console.WriteLine("2. OUT - Try-parse flow without repeating types");

TryParse<int> parsePort = (text, out value) => int.TryParse(text, out value);

if (parsePort("8080", out var port))
{
    Console.WriteLine($"Successfully parsed port: {port}");
}
else
{
    Console.WriteLine("Failed to parse port");
}

if (parsePort("invalid", out var invalidPort))
{
    Console.WriteLine($"Parsed: {invalidPort}");
}
else
{
    Console.WriteLine("Failed to parse 'invalid' as port (expected)");
}
Console.WriteLine();

Console.WriteLine("3. IN - Read-only reference for large structs");

Metrics currentMetrics = new Metrics(45.3, 78.9);

LogMetrics log = (in m) =>
{
    Console.WriteLine($"CPU={m.Cpu:F1}% MEM={m.Mem:F1}%");
};

Console.Write("Current metrics: ");
log(in currentMetrics);
Console.WriteLine();

Console.WriteLine("4. REF READONLY - Reference semantics without mutation");

Score avg = (ref readonly window) =>
{
    double sum = 0;
    foreach (var x in window) sum += x;
    return window.Length == 0 ? 0 : sum / window.Length;
};

ReadOnlySpan<double> dataWindow = new double[] { 10.5, 20.3, 15.7, 30.1, 25.4 };
double average = avg(ref dataWindow);
Console.WriteLine($"Average of data window: {average:F2}");
Console.WriteLine();

Console.WriteLine("5. SCOPED - Enforce lifetime rules for stack-only data");

Sum sum = (scoped data) =>
{
    var total = 0;
    foreach (var n in data) total += n;
    return total;
};

Span<int> numbers = stackalloc int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
int total = sum(numbers);
Console.WriteLine($"Sum of numbers: {total}");
Console.WriteLine();


Console.WriteLine("6. BONUS - Real-world scenarios");

// Multiple ref parameters
SwapValues swap = (ref a, ref b) =>
{
    var temp = a;
    a = b;
    b = temp;
};

int x = 10, y = 20;
Console.WriteLine($"Before swap: x={x}, y={y}");
swap(ref x, ref y);
Console.WriteLine($"After swap: x={x}, y={y}");
Console.WriteLine();

// Out parameter for complex parsing
TryParseConfig parseConfig = (input, out key, out value) =>
{
    var parts = input.Split('=');
    if (parts.Length == 2)
    {
        key = parts[0].Trim();
        value = parts[1].Trim();
        return true;
    }
    key = value = string.Empty;
    return false;
};

if (parseConfig("timeout=30", out var configKey, out var configValue))
{
    Console.WriteLine($"Config parsed: {configKey} = {configValue}");
}

// Delegate declarations for lambda parameter modifiers
delegate void ApplyDiscount(ref decimal total);
delegate bool TryParse<T>(string text, out T value);
delegate void LogMetrics(in Metrics m);
delegate double Score(ref readonly ReadOnlySpan<double> window);
delegate int Sum(scoped Span<int> data);
delegate void SwapValues(ref int a, ref int b);
delegate bool TryParseConfig(string input, out string key, out string value);

// Supporting type for IN example
public readonly struct Metrics
{
    public readonly double Cpu;
    public readonly double Mem;
    
    public Metrics(double cpu, double mem) 
    { 
        Cpu = cpu; 
        Mem = mem; 
    }
}