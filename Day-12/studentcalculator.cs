
using System;

public class Grade
{
    public static void Main(string[] args)
    {
        try
        {
            // Percentage calculation
            Console.WriteLine("Enter the Obtained marks and Total marks:");

            int Obtained_marks = Convert.ToInt32(Console.ReadLine());
            int Total_marks = Convert.ToInt32(Console.ReadLine());

            if (Obtained_marks < 0 || Total_marks < 0 ||
                Obtained_marks > Total_marks)
            {
                Console.WriteLine("Please enter valid marks");
                return;
            }

            double percentage = (Obtained_marks * 100.0) / Total_marks;

            Console.WriteLine("Percentage: " + percentage);

            if (percentage >= 90)
            {
                Console.WriteLine("S grade");
            }
            else if (percentage >= 80)
            {
                Console.WriteLine("A grade");
            }
            else if (percentage >= 70)
            {
                Console.WriteLine("B grade");
            }
            else if (percentage >= 60)
            {
                Console.WriteLine("C grade");
            }
            else if (percentage >= 50)
            {
                Console.WriteLine("D grade");
            }
            else
            {
                Console.WriteLine("Fail");
            }
        }
        catch (FormatException)
        {
            Console.WriteLine("Please enter valid numbers");
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine("Total marks cannot be zero");
        }
        
        finally
        {
            Console.WriteLine("Program execution completed");
        
        }
    }
}