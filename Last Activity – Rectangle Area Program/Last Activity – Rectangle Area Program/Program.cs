// Seusing System;

class Program
{
    static void Main()
    {
        double height, width, area;

        Console.Write("Enter height: ");
        height = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter width: ");
        width = Convert.ToDouble(Console.ReadLine());

        area = height * width;

        Console.WriteLine("Area of Rectangle: " + area);

        Console.ReadLine();
    }
}