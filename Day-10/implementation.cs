using System;
public class InterfaceExample
{
    public interface IA1
    {
        void add();
    }
    public interface IA2
    {
        void sub();
    }
    public class A : IA1, IA2
    {
        public void add()
        {
            int a = 10;
            int b = 5;
            Console.WriteLine("Addition of two numbers: "+(a+b));
        }
        public void sub()
        {
            int a = 10;
            int b = 5;
            Console.WriteLine("Subtraction of two numbers: "+(a-b));
        }
    }
    public static void Main(String[] args)
    {
        A a = new A();
        a.add();
        a.sub();
    }
}