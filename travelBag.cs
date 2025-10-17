using System;

// Derived class from bag - specific to travel use
public class travelBag : Bag
{
    // Additional property specific to travel bags
    public double capacity { get; set; } // in liters

    // Constructor calls base class constructor
    public travelBag(string brand, string color, double price, double capacity) 
        : base(brand, color, price)
    {
        this.capacity = capacity;
    }

    // Implementation of abstract method for travel bags
    public override void displayDetails()
    {
        Console.WriteLine($"Travel Bag Details:");
        Console.WriteLine($"Brand: {brand}");
        Console.WriteLine($"Color: {color}");
        Console.WriteLine($"Price: ₱{price}");
        Console.WriteLine($"Capacity: {capacity} liters");
    }

    // Implementation of discount calculation for travel bags
    public override double calculateDiscount(double percent)
    {
        // Travel bags get extra discount for bulk purchases
        double discountAmount = price * (percent / 100);
        double extraDiscount = capacity > 50 ? 10 : 0; // Extra ₱10 off for large bags
        return price - discountAmount - extraDiscount;
    }
}
