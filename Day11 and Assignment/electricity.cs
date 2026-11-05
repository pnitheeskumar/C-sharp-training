
using System;

class Program
{
    static void Main()
    {
        double totalRevenue = 0;
        int customerCount = 0;
        string choice = "yes";

        while (choice.ToLower() == "yes")
        {
            Console.Write("\nEnter Customer ID: ");
            string customerId = Console.ReadLine() ?? "";

            Console.Write("Enter Customer Name: ");
            string name = Console.ReadLine() ?? "";

            Console.Write("Enter Units Consumed: ");
            int units = Convert.ToInt32(Console.ReadLine());

            double energyCharge = 0;

            if (units <= 100)
            {
                energyCharge = units * 1.50;
            }
            else if (units <= 200)
            {
                energyCharge = (100 * 1.50)
                             + (units - 100) * 2.50;
            }
            else
            {
                energyCharge = (100 * 1.50)
                             + (100 * 2.50)
                             + (units - 200) * 4.00;
            }

            double fixedCharge = 50;
            double surcharge = 0;

            if (energyCharge > 500)
            {
                surcharge = energyCharge * 0.05;
            }

            double totalBill = energyCharge
                             + fixedCharge
                             + surcharge;

            string category;

            if (totalBill < 200)
            {
                category = "Low";
            }
            else if (totalBill <= 500)
            {
                category = "Medium";
            }
            else
            {
                category = "High";
            }

            Console.WriteLine("\n----- ELECTRICITY BILL -----");
            Console.WriteLine("Customer ID: " + customerId);
            Console.WriteLine("Customer Name: " + name);
            Console.WriteLine("Units Consumed: " + units);
            Console.WriteLine("Energy Charge: Rs. " + energyCharge);
            Console.WriteLine("Fixed Charge: Rs. " + fixedCharge);
            Console.WriteLine("Surcharge: Rs. " + surcharge);
            Console.WriteLine("Total Bill: Rs. " + totalBill);
            Console.WriteLine("Payment Category: " + category);

            totalRevenue += totalBill;
            customerCount++;

            Console.Write("\nAdd another customer? (yes/no): ");
            choice = Console.ReadLine() ?? "no";
        }

        Console.WriteLine("\n===== SUMMARY =====");
        Console.WriteLine("Customers Processed: " + customerCount);
        Console.WriteLine("Total Revenue: Rs. " + totalRevenue);
    }
}
