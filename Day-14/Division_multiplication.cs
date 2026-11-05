using System;
using System.Threading;
public class Division
{
    public static void Divide(int a, int b)
    {
        try
        {
            int result = a/b;
            Console.WriteLine("Division completed:"+ result);
        }
        catch
        {
            Console.WriteLine("Division by zero is not allowed");

        }
        Thread.Sleep(2000);
        Console.WriteLine("Current thread: " + Thread.CurrentThread.Name);
    }
}
class Multiplication
{
    public void Multiply(int a, int b)
    {
        int result = a*b;
        Console.WriteLine("Multiplication completed:"+ result);
        Thread.Sleep(2000);
        Console.WriteLine("Current thread: " + Thread.CurrentThread.Name);

    }
}
class program
{
    static void Main()
    {
        Multiplication m = new Multiplication();
        Thread t1 =  new Thread(()=> Division.Divide(20, 20));
        Thread t2  = new Thread(()=> m.Multiply(10,20));
        t1.Name= "Nithees";
        t2.Name = "Shalini";
        t1.Start();
        t2.Start();
        Console.WriteLine("Main thread is also running");
    }
}