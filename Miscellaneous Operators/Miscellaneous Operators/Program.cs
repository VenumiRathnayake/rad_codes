using System;

class Program
{
    static void Main()
    {
        // 1. Ternary Operator
        int age = 18;
        string result = (age >= 18) ? "Adult" : "Minor";
        Console.WriteLine("Ternary Operator result: " + result);

        // 2. Increment separately (C# does NOT support comma operator like C++)
        int a = 5, b = 10;
        a++;
        b++;
        Console.WriteLine("After Increment: a = " + a + ", b = " + b);

        // 3. Null-Coalescing Operator
        string name = null;
        string defaultName = "Guest";
        string finalName = name ?? defaultName;
        Console.WriteLine("Null-Coalescing Operator result: " + finalName);

        Console.ReadLine();
    }
}