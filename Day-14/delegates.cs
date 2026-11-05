
using System;

class Program
{
    static int calculateSum(int x, int y)
    {
        return x + y;
    }

    static int calculateDifference(int x, int y)
    {
        return x - y;
    }

    // Delegate declaration
    public delegate int myDelegate(int num1, int num2);

    static void Main()
    {
        myDelegate d = new myDelegate(calculateSum);

        int result = d(65, 75);
        Console.WriteLine("Sum: " + result);

        d = calculateDifference;

        int result2 = d(85, 75);
        Console.WriteLine("Difference: " + result2);
    }
}
