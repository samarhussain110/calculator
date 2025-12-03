using System;

class Program
{
    static void Main()
    {
        double num1 = 10;
        double num2 = 5;   

        Console.WriteLine("Simple Calculator");
        Console.WriteLine("First Number: " + num1);
        Console.WriteLine("Second Number: " + num2);

        double add = num1 + num2;
        double subtract = num1 - num2;
        double multiply = num1 * num2;
        double divide = num1 / num2;

        Console.WriteLine("\nResults:");
        Console.WriteLine("Addition: " + add);
        Console.WriteLine("Subtraction: " + subtract);
        Console.WriteLine("Multiplication: " + multiply);
        Console.WriteLine("Division: " + divide);

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}