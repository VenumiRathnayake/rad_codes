using System;

class Program
{
    static void Main()
    {
        int a = 10;
        int b = 5;

        Console.WriteLine("a = " + a);
        Console.WriteLine("b = " + b);

        a += 5;
        b *= 2;

        Console.WriteLine("a += 5: " + a);
        Console.WriteLine("b *= 2: " + b);

        a -= 3;
        b /= 2;

        Console.WriteLine("a -= 3: " + a);
        Console.WriteLine("b /= 2: " + b);

        a %= 4;
        Console.WriteLine("a %= 4: " + a);

        Console.ReadLine();
    }
}
