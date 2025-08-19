using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");
        Console.WriteLine("This is a simple C# program.");
        string readInput = Console.ReadLine(); // Wait for user input before closing
        Console.WriteLine($"You entered: {readInput}");
    }
}