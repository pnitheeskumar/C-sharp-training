using System;

public class program
{
    public class Delivery
    {
        public int DeliveryCharge(int distance)
        {
            return distance;
        }
        public int DeliveryCharge(int distance,int weight)
        {
            return distance+weight;
        }
        public void DeliveryCharge(int distance,int weight,String deliveryStatus)
        {
            return distance + weight+ deliveryStatus;
        }
        
    }
    public static void Main(String[] args)
    {
        Delivery d =new Delivery();
        Console.WriteLine("Print the distance"+ d.DeliveryCharge(10));
        Console.WriteLine("print distance and weight"+ d.DeliveryCharge(10,5));
        Console.WriteLine("print distance, weight and delivery status"+ d.DeliveryCharge(10,5,"Delivered"));
    
}}