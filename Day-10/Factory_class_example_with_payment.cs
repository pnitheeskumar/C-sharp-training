
using System;

public interface IPayment
{
    void Cash();
    void Card();
    void UPI();
}

public class payment : IPayment
{
    public void Cash()
    {
        Console.WriteLine("Payment done by cash");
    }
    public void Card()
    {
        Console.WriteLine("Payment done by card");
    }
    public void UPI()
    {
        Console.WriteLine("Payment done by UPI");
    }
}

public class Factory
{
    public static IPayment GetPayment(string paymentType)
    {
        if (paymentType == "Cash")
        {
            return new payment();
        }
        else if (paymentType == "Card")
        {
            return new payment();
        }
        else if (paymentType == "UPI")
        {
            return new payment();
        }
        else
        {
            return null;
        }
    }
}

class program
{
    public static void Main(String[] args)
    {
        IPayment payment = Factory.GetPayment("Cash");
        payment.Cash();

        IPayment payment1 = Factory.GetPayment("Card");
        payment1.Card();

        IPayment payment3 = Factory.GetPayment("UPI");
        payment3.UPI();
    }
}
