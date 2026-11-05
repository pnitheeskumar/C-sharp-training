
using System;

static class StringExtensions
{
    public static int CountSentences(this string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return 0;
        }

        string[] sentences = text.Split(
            new char[] { '.', '?', '!' },
            StringSplitOptions.RemoveEmptyEntries
        );

        return sentences.Length;
    }
    public static int CountVowels(this string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return 0;
        }

        int vowelCount = 0;
        foreach (char c in text.ToLower())
        {
            if ("aeiou".Contains(c))
            {
                vowelCount++;
            }
        }

        return vowelCount;
    }
    public static String Printurname(this string text, string middlename, string lastname)
    {
        return text + " " + middlename + " " + lastname;
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Enter a paragraph:");
        string paragraph = Console.ReadLine();

        int count = paragraph.CountSentences();

        Console.WriteLine("Paragraph: " + paragraph);
        Console.WriteLine("Sentence Count: " + count);
        Console.WriteLine("Vowel Count: " + paragraph.CountVowels());
        Console.WriteLine("Full name:"+ paragraph.Printurname("Nithees","Shalini"));
    }
}
