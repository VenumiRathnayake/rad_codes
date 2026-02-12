using System;

class Program
{
    static void Main()
    {
        int a = 10;
        int b = 5;
        int result;

        // Addition
        result = a + b;
        Console.WriteLine("Addition: " + result);  // Output: 15

        // Subtraction
        result = a - b;
        Console.WriteLine("Subtraction: " + result);  // Output: 5

        // Multiplication
        result = a * b;
        Console.WriteLine("Multiplication: " + result);  // Output: 50

        // Division
        result = a / b;
        Console.WriteLine("Division: " + result);  // Output: 2

        // Modulus
        result = a % b;
        Console.WriteLine("Modulus: " + result);  // Output: 0

        // Increment (pre-increment)
        Console.WriteLine("Increment a: " + (++a));  // Output: 11

        // Decrement (pre-decrement)
        Console.WriteLine("Decrement a: " + (--a));  // Output: 10

        // Post-increment
        result = a++;
        Console.WriteLine("Post-increment a: " + result);

        // Post-decrement
        result = a--;
        Console.WriteLine("Post-decrement a: " + result);

        Console.ReadLine();
    }
}
