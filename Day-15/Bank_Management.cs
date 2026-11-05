
using System;

class Bank
{
    public string BranchName;
    public string BranchCode;

    public void DisplayBranchDetails()
    {
        Console.WriteLine("Branch Name: " + BranchName);
        Console.WriteLine("Branch Code: " + BranchCode);
    }
}

class SBI : Bank
{
    public double InterestRate = 6;

    public double CalculateSimpleInterest(double principal, int years)
    {
        return (principal*InterestRate*years)/100;
    }
}

class HDFC : Bank
{
    public double InterestRate = 7;

    public double CalculateSimpleInterest(double principal, int years)
    {
        return (principal*InterestRate*years)/100;
    }
}

class ICICI : Bank
{
    public double InterestRate = 8;

    public double CalculateSimpleInterest(double principal, int years)
    {
        return (principal*InterestRate*years)/100;
    }
}

class Program
{
    static void Main()
    {
        Console.Write("Enter Principal Amount: ");
        double principal = Convert.ToDouble(Console.ReadLine());
        
        Console.Write("Enter Number of Years: ");
        int years = Convert.ToInt32(Console.ReadLine());

        SBI sbi = new SBI();
        HDFC hdfc = new HDFC();
        ICICI icici = new ICICI();

        Console.WriteLine("\n--- Bank Interest Details ---");

        Console.WriteLine("SBI Interest: " +
            sbi.CalculateSimpleInterest(principal, years));

        Console.WriteLine("HDFC Interest: " +
            hdfc.CalculateSimpleInterest(principal, years));

        Console.WriteLine("ICICI Interest: " +
            icici.CalculateSimpleInterest(principal, years));
        Console.WriteLine("Process completed succesfully");
    }
}
