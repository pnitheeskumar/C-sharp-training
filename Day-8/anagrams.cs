
using System;

public class Program
{
    public static void Main(string[] args)
    {
        Console.Write("Enter first string: ");
        string str1 = Console.ReadLine();

        Console.Write("Enter second string: ");
        string str2 = Console.ReadLine();

        char[] a = str1.ToLower().ToCharArray();
        char[] b = str2.ToLower().ToCharArray();

        Array.Sort(a);
        Array.Sort(b);

        string s1 = new string(a);
        string s2 = new string(b);

        if (s1 == s2)
        {
            Console.WriteLine("Anagrams");
        }
        else
        {
            Console.WriteLine("Not Anagrams");
        }
    }
}
