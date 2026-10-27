using System;
public class Program
{
    public class Subtract
    {
        public int SubtractNumbers(int a, int b)
        {
            return a - b;
        }
        public double SubtractNumbers(double a, double b)
        {
            return a - b;
        }
        public float SubtractNumbers(float a, float b)
        {
            return a - b;
        }
        public long SubtractNumbers(long a,long b)
        {
            return a-b;
        }


    }
    public static void Main(String[] args){
        Subtract s = new Subtract();
        Console.WriteLine("Subtraction of two integers: " + s.SubtractNumbers(10, 5));
        Console.WriteLine("Subtraction of two doubles: " + s.SubtractNumbers(10.5, 5.2));
        Console.WriteLine("Subtraction of two floats: " + s.SubtractNumbers(10.5f, 5.2f));
        Console.WriteLine("Subtraction of two longs: " + s.SubtractNumbers(10000000000, 5000000000));
        
    }
}