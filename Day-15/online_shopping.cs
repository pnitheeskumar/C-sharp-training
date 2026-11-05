
using System;

class ShoppingCart
{
    // Private Fields
    private string customerName;
    private double totalAmount;
    private int itemCount;

    // Constructor
    public ShoppingCart(string name)
    {
        customerName = name;
        totalAmount = 0;
        itemCount = 0;
    }

    // Properties
    public string CustomerName
    {
        get { return customerName; }
    }

    public double TotalAmount
    {
        get { return totalAmount; }
    }

    public int ItemCount
    {
        get { return itemCount; }
    }

    // Add Item
    public void AddItem(double price)
    {
        if (price > 0)
        {
            totalAmount = totalAmount + price;
            itemCount++;
        }
        else
        {
            Console.WriteLine("Invalid Product Price");
        }
    }

    // Remove Item
    public void RemoveItem(double price)
    {
        if (price > 0 && price <= totalAmount && itemCount > 0)
        {
            totalAmount = totalAmount - price;
            itemCount--;
        }
        else
        {
            Console.WriteLine("Cannot Remove Item");
        }
    }

    // Calculate Discount
    public double CalculateDiscount()
    {
        if (totalAmount > 5000)
        {
            return totalAmount * 0.10;
        }
        else
        {
            return 0;
        }
    }

    // Generate Bill
    public void GenerateBill()
    {
        double discount = CalculateDiscount();
        double finalAmount = totalAmount - discount;

        Console.WriteLine("\nCustomer: " + CustomerName);
        Console.WriteLine("Added Items: " + ItemCount);
        Console.WriteLine("Cart Amount: " + TotalAmount);
        Console.WriteLine("Discount: " + discount);
        Console.WriteLine("Final Amount: " + finalAmount);
    }
}

class Program
{
    static void Main()
    {
        ShoppingCart cart = new ShoppingCart("Arun");

        cart.AddItem(2000);
        cart.AddItem(2000);
        cart.AddItem(2000);

        cart.GenerateBill();
    }
}
