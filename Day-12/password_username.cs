
using System;

class MyownException : Exception
{
    public MyownException(string message) : base(message)
    {
    }
}

class login_credentials
{
    public static void Main(string[] args)
    {
        string username = "Nithees";
        string password = "1234";
        int attempt = 0;

        try
        {
            while (attempt < 3)
            {
                Console.Write("Enter Username: ");
                string userinput = Console.ReadLine();

                Console.Write("Enter Password: ");
                string passinput = Console.ReadLine();

                if (userinput == username && passinput == password)
                {
                    Console.WriteLine("Login Successful");
                    return;
                }
                else
                {
                    attempt++;
                    Console.WriteLine("Invalid Username or Password");
                    Console.WriteLine("Attempts: " + attempt);
                    Console.WriteLine("Add this attempt as counted");
                }

                if (attempt >= 3)
                {
                    throw new MyownException(" Too many failed attempts");
                }
            }
        }
        catch (MyownException ex)
        {
            Console.WriteLine(ex.Message);
        }
        finally
        {
            Console.WriteLine("Login process completed");
        }
    }
}
