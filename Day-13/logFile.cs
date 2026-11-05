
using System;
using System.IO;

class BankAccount
{
    private double balance = 5000;

    public double GetBalance()
    {
        return balance;
    }

    public void SetBalance(double amount)
    {
        balance = amount;
    }
}

public class Bank
{
    public static void Main(string[] args)
    {
        BankAccount account = new BankAccount();

        try
        {
            Console.WriteLine("Available Balance: " + account.GetBalance());

            Console.WriteLine("1. Deposit");
            Console.WriteLine("2. Withdraw");

            Console.Write("Enter your choice: ");
            int choice = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter amount: ");
            double amount = Convert.ToDouble(Console.ReadLine());

            if (choice == 1)
            {
                account.SetBalance(account.GetBalance() + amount);

                Console.WriteLine("Deposit Successful");
                Console.WriteLine("Updated Balance: " + account.GetBalance());

                StreamWriter sw = new StreamWriter("BankLog.txt", true);
                sw.WriteLine(DateTime.Now + " | SUCCESS | Deposit: " + amount);
                sw.Close();
            }
            else if (choice == 2)
            {
                if (amount <= account.GetBalance())
                {
                    account.SetBalance(account.GetBalance() - amount);

                    Console.WriteLine("Withdrawal Successful");
                    Console.WriteLine("Remaining Balance: " + account.GetBalance());

                    StreamWriter sw = new StreamWriter("BankLog.txt", true);
                    sw.WriteLine(DateTime.Now + " | SUCCESS | Withdrawal: " + amount);
                    sw.Close();
                }
                else
                {
                    Console.WriteLine("Insufficient Balance");

                    StreamWriter sw = new StreamWriter("BankLog.txt", true);
                    sw.WriteLine(DateTime.Now + " | FAILURE | Insufficient Balance");
                    sw.Close();
                }
            }
            else
            {
                throw new Exception("Invalid Choice");
            }
        }
        catch (FormatException)
        {
            Console.WriteLine("Please enter numbers only");

            StreamWriter sw = new StreamWriter("BankLog.txt", true);
            sw.WriteLine(DateTime.Now + " | FAILURE | Invalid Input");
            sw.Close();
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);

            StreamWriter sw = new StreamWriter("BankLog.txt", true);
            sw.WriteLine(DateTime.Now + " | FAILURE | " + ex.Message);
            sw.Close();
        }
        finally
        {
            Console.WriteLine("Program Completed");
        }
    }
}
