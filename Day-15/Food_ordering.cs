
using System;

// Abstract Class
abstract class FoodOrder
{
    public int OrderId { get; set; }
    public string CustomerName { get; set; }
    public int Quantity { get; set; }

    // Constructor
    public FoodOrder(int id, string name, int quantity)
    {
        OrderId = id;
        CustomerName = name;
        Quantity = quantity;
    }

    // Abstract Method
    public abstract double CalculatePrice();

    // Concrete Method
    public void DisplayOrderDetails()
    {
        double unitPrice = CalculatePrice();
        double subtotal = unitPrice * Quantity;
        double discount = 0;
        double deliveryCharge = 30;

        if (Quantity >= 5)
        {
            discount = subtotal * 0.10;
        }

        double finalBill = subtotal - discount + deliveryCharge;

        Console.WriteLine("Order ID: " + OrderId);
        Console.WriteLine("Customer: " + CustomerName);
        Console.WriteLine("Quantity: " + Quantity);
        Console.WriteLine("Unit Price: " + unitPrice);
        Console.WriteLine("Subtotal: " + subtotal);
        Console.WriteLine("Discount: " + discount);
        Console.WriteLine("Delivery Charge: " + deliveryCharge);
        Console.WriteLine("Final Bill: " + finalBill);
    }
}

// Derived Class 1
class PizzaOrder : FoodOrder
{
    public PizzaOrder(int id, string name, int quantity)
        : base(id, name, quantity)
    {
    }

    public override double CalculatePrice()
    {
        return 250;
    }
}

// Derived Class 2
class BurgerOrder : FoodOrder
{
    public BurgerOrder(int id, string name, int quantity)
        : base(id, name, quantity)
    {
    }

    public override double CalculatePrice()
    {
        return 120;
    }
}

// Derived Class 3
class BiryaniOrder : FoodOrder
{
    public BiryaniOrder(int id, string name, int quantity)
        : base(id, name, quantity)
    {
    }

    public override double CalculatePrice()
    {
        return 180;
    }
}

class Program
{
    static void Main()
    {
        Console.Write("Enter Quantity: ");
        int quantity = Convert.ToInt32(Console.ReadLine());

        if (quantity <= 0)
        {
            Console.WriteLine("Invalid Quantity");
        }
        else
        {
            FoodOrder order = new PizzaOrder(101, "Arun", quantity);

            Console.WriteLine("\nFood: Pizza");
            order.DisplayOrderDetails();
        }
    }
}
