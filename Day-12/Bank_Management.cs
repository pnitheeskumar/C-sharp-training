
using System;

class InsufficientBalanceException : Exception
{
    public InsufficientBalanceException(string message) : base(message)
    {
    }
}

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

            if (amount <= 0)
            {
                Console.WriteLine("Enter a valid amount");
            }
            else if (choice == 1)
            {
                
                Console.WriteLine("balance before Deposit: "+account.GetBalance());
                account.SetBalance(account.GetBalance() + amount);

                // Console.WriteLine("Deposit successful");
                Console.WriteLine("Updated Balance: " + account.GetBalance());
            }
            else if (choice == 2)
            {
                if (amount > account.GetBalance())
                {
                    throw new InsufficientBalanceException("Insufficient bank balance");
                }
                else
                {
                    account.SetBalance(account.GetBalance() - amount);

                    Console.WriteLine("Withdrawal successful");
                    Console.WriteLine("Remaining Balance: " + account.GetBalance());
                }
            }
            else
            {
                Console.WriteLine("Invalid choice");
            }
        }
        catch (InsufficientBalanceException ex)
        {
            Console.WriteLine(ex.Message);
        }
        catch (FormatException)
        {
            Console.WriteLine("Please enter a valid number");
        }
        finally
        {
            Console.WriteLine("OK this will run definitely");
            Console.WriteLine("Program is Completed");
        }
    }
}
