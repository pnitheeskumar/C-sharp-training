using System;

static class Calculator
{
    public static void Add(int a, int b)
    {
        Console.WriteLine(a + b);
    }
    public static void Subtract(int a,int b)
    {
        Console.WriteLine(a-b);
    }
}

class Program
{
    static void Main()
    {
        Calculator.Add(10, 20);
    }
}
