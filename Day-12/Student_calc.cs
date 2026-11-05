
using System;

public class Student
{
    public static void Main(string[] args)
    {
        try
        {
            int[] marks = new int[5];
            int total = 0;
            bool pass = true;

            for (int i = 0; i < 5; i++)
            {
                Console.Write("Enter subject " + (i + 1) + " mark: ");
                marks[i] = int.Parse(Console.ReadLine());

                if (marks[i] < 0 || marks[i] > 100)
                {
                    throw new Exception("Marks must be between 0 and 100");
                }

                total = total + marks[i];

                if (marks[i] < 35)
                {
                    pass = false;
                }
            }

            double average = total / 5.0;

            Console.WriteLine("Total: " + total);
            Console.WriteLine("Average: " + average);

            if (pass)
            {
                Console.WriteLine("Result: Pass");
            }
            else
            {
                Console.WriteLine("Result: Fail");
            }
        }
        catch (FormatException)
        {
            Console.WriteLine("Please enter numeric marks only");
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
        finally
        {
            Console.WriteLine("Calculation process has ended");
        }
    }
}
