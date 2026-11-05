using System;
//create 2 class add and subtract with each 3 secnds gap and call them in main method using multi threading
using System.Threading;
class Calculator
{
    public void Add()
    {
        Console.WriteLine("Addition started");
        Thread.Sleep(3000);
        Console.WriteLine("Addition Completed");
    }
    public void Subtract()
    {
        Console.WriteLine("Subtraction started");
        Thread.Sleep(3000);
        Console.WriteLine("Subtraction Completed");
    }
}
class Program
{
    static void Main()
    {
        Calculator calc = new Calculator();
        Thread t1 = new Thread(calc.Add);
        Thread t2 = new Thread(calc.Subtract);
        t1.Start();
        t2.Start();
        Console.WriteLine("Main thread is also running");
    }
}