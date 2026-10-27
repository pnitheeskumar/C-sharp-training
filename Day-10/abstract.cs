using System;
abstract class Calculator
{
    public abstract int Add();
    public abstract int Subtract();
    public void divide(int a,int b)
    {
        Console.WriteLine("Division of two numbers: "+(a/b));
    }
    public void multiply(int a, int b)
    {
        Console.WriteLine("Multiplication of two numbers: "+(a*b));
    }


}
class Program: Calculator
{
    public override int Add()
    {
        int a = 10;
        int b = 5;
        return a + b;
    }
    public override int Subtract()
    {
        int a = 10;
        int b = 5;
        return a - b;
    }
    public static void Main(String[] args)
    {
        Program p = new Program();
        Console.WriteLine("Addition of two numbers: "+p.Add());
        Console.WriteLine("Subtraction of two numbers: "+p.Subtract());
        p.divide(10,5);
        p.multiply(10,5);
    }
}