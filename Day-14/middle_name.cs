
using System;

static class StringExtensions
{
    public static void Printurname(this string text, string middlename, string lastname)
    {
        Console.WriteLine(text + " " + middlename + " " + lastname);
    }

    public static void Printurname(this string text, string lastname)
    {
        Console.WriteLine(text + " " + lastname);
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Enter First Name:");
        string firstName = Console.ReadLine();

        Console.WriteLine("Enter Middle Name:");
        string middleName = Console.ReadLine();

        Console.WriteLine("Enter Last Name:");
        string lastName = Console.ReadLine();

        Console.Write("Full Name: ");
        firstName.Printurname(lastName);

        Console.Write("Full Name with Middle Name: ");
        firstName.Printurname(middleName, lastName);
    }
}
