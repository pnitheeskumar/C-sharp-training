
using System;

public class Calculator
{
    public static void Main(string[] args)
    {
        try
        {
            Console.Write("Enter first number: ");
            int a = int.Parse(Console.ReadLine());

            Console.Write("Enter second number: ");
            int b = int.Parse(Console.ReadLine());
            

            Console.Write("Enter operator (+, -, *, /): ");
            string op = Console.ReadLine();

            int result = 0;
            switch (op)
            {
                case "+":
                    result = a + b;
                    break;

                case "-":
                    result = a - b;
                    break;

                case "*":
                    result = a * b;
                    break;

                case "/":
                    if (b == 0)
                    {
                        throw new DivideByZeroException();
                    }
                    result = a / b;
                    break;

                default:
                    Console.WriteLine("Invalid operator");
                    return;
            }

            Console.WriteLine("Result: " + result);
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine("Cannot divide by zero");
        }
        catch (FormatException)
        {
            Console.WriteLine("Please enter valid numbers");
        }
        finally
        {
            Console.WriteLine("Calculation process has ended");
        }
    }
}
