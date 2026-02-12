using System;

class Program
{
    static void Main()
    {
        int a = 5, b = 3; // 5 = 0101, 3 = 0011

        Console.WriteLine("a & b: " + (a & b));
        Console.WriteLine("a | b: " + (a | b));
        Console.WriteLine("a ^ b: " + (a ^ b));
        Console.WriteLine("~a: " + (~a));
        Console.WriteLine("a << 1: " + (a << 1));
        Console.WriteLine("a >> 1: " + (a >> 1));

        Console.ReadLine();
    }
}
