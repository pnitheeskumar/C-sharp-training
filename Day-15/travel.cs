using System;
class Delivery
{
    public double OrderAmount;

    public virtual double CalculateDeliveryCharge(double distance)
    {
        return 0;
    }
}
    
class NormalDelivery : Delivery
{
    public override double CalculateDeliveryCharge(double distance)
    {
        if (distance < 0)
        {
            return -1;
        }

        if (OrderAmount > 1000)
        {
            return 0;
        }
        else
        {
            return distance * 10;
        }
    }
}
class ExpressDelivery : Delivery
{
    public override double CalculateDeliveryCharge(double distance)
    {
        if (distance < 0)
        {
            return -1;
        }

        
        else
        {
            return distance * 20 + 50;
        }
    }
}
class SameDayDelivery : Delivery
{
    public override double CalculateDeliveryCharge(double distance)
    {
        if (distance < 0)
        {
            return -1;
        }

        
        else
        {
            return distance * 30 + 100;
        }
    }
}
class Program
{
    static void Main()
    {
        Console.Write("Enter Order Amount: ");
        double orderAmount = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter Delivery Distance (in km): ");
        double distance = Convert.ToDouble(Console.ReadLine());

        NormalDelivery normalDelivery = new NormalDelivery();
        normalDelivery.OrderAmount = orderAmount;
        double normalCharge = normalDelivery.CalculateDeliveryCharge(distance);
        Console.WriteLine("Normal Delivery Charge: " + normalCharge);

        ExpressDelivery expressDelivery = new ExpressDelivery();
        expressDelivery.OrderAmount = orderAmount;
        double expressCharge = expressDelivery.CalculateDeliveryCharge(distance);
        Console.WriteLine("Express Delivery Charge: " + expressCharge);

        SameDayDelivery sameDayDelivery = new SameDayDelivery();
        sameDayDelivery.OrderAmount = orderAmount;
        double sameDayCharge = sameDayDelivery.CalculateDeliveryCharge(distance);
        Console.WriteLine("Same Day Delivery Charge: " + sameDayCharge);
    }
}