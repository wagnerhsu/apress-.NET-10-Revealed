#!/usr/bin/env dotnet
using System;

const string Version = "1.0.0";

PrintVersion(Version);

Console.WriteLine("Hello from a C# script!");
void PrintVersion(string version)
{
    // Check for version flags: -v or --version
    if (Array.Exists(args, a => a == "-v" || a == "--version"))
    {
        Console.WriteLine($"greet {Version}");
        Environment.Exit(0);
    }
}