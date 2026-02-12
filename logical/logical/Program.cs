using System;

class Program
{
    static void Main()
    {
        bool A = true, B = false;

        Console.WriteLine("A && B: " + (A && B));
        Console.WriteLine("A || B: " + (A || B));
        Console.WriteLine("!A: " + (!A));
        Console.WriteLine("!B: " + (!B));

        Console.ReadLine();
    }
}