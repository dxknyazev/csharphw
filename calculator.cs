using System;

public class Calculator
{
    public static void Main()
    {
        while (true)
        {
            Console.WriteLine("Enter operation +, -, *, / or q to quit:");
            string op = Console.ReadLine();
            if (op == "q") break;

            double a = ReadNumber();
            if (double.IsNaN(a)) return;

            double b = ReadNumber();
            if (double.IsNaN(b)) return;

            double result = 0;
            bool valid = true;

            switch (op)
            {
                case "+": result = a + b; break;
                case "-": result = a - b; break;
                case "*": result = a * b; break;
                case "/":
                    if (b == 0)
                    {
                        Console.WriteLine("I don't wanna divide by zero");
                        valid = false;
                    }
                    else result = a / b;
                    break;
                default:
                    Console.WriteLine("Invalid operation");
                    valid = false;
                    break;
            }

            if (valid)
                Console.WriteLine("Result: " + result);
        }
    }

    static double ReadNumber()
    {
        while (true)
        {
            Console.WriteLine("Enter a number (or q to quit):");
            string input = Console.ReadLine();
            if (input == "q") return double.NaN;

            double number;
            if (double.TryParse(input, out number))
                return number;

            Console.WriteLine("Invalid number. Try again");
        }
    }
}
