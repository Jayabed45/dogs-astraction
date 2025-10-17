using System;

// Derived class from bag - specific to school use
public class schoolBag : Bag
{
    // Additional property specific to school bags
    public int numberOfCompartments { get; set; }

    // Constructor calls base class constructor
    public schoolBag(string brand, string color, double price, int compartments) 
        : base(brand, color, price)
    {
        this.numberOfCompartments = compartments;
    }

    // Implementation of abstract method for school bags
    public override void displayDetails()
    {
        Console.WriteLine("School Bag Details:");
        Console.WriteLine($"Brand: {brand}");
        Console.WriteLine($"Color: {color}");
        Console.WriteLine($"Price: ₱{price}");
        Console.WriteLine($"Compartments: {numberOfCompartments}");
    }

    // Implementation of discount calculation for school bags
    public override double calculateDiscount(double percent)
    {
        // School bags get standard discount
        double discountAmount = price * (percent / 100);
        return price - discountAmount;
    }
}
