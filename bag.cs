using System;

// Abstract base class - cannot be instantiated directly
public abstract class Bag
{
    // Common properties for all bags
    public string brand { get; set; }
    public string color { get; set; }
    public double price { get; set; }

    // Constructor to initialize common properties
    public Bag(string brand, string color, double price)
    {
        this.brand = brand;
        this.color = color;
        this.price = price;
    }

    // Abstract methods - must be implemented by derived classes
    public abstract void displayDetails();
    public abstract double calculateDiscount(double percent);

    // Concrete method - shared by all bag types
    public void carry()
    {
        Console.WriteLine($"Carrying the {color} {brand} bag");
    }
}
