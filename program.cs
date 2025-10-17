using System;

// Main program to demonstrate abstraction
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Bag Abstraction Demo ===\n");

        // Create objects from derived classes
        schoolBag mySchoolBag = new schoolBag("Nike", "Blue", 45.99, 3);
        travelBag myTravelBag = new travelBag("Samsonite", "Black", 120.50, 65);

        // Demonstrate polymorphism - same method, different behavior
        Console.WriteLine("1. Displaying bag details:\n");
        mySchoolBag.displayDetails();
        Console.WriteLine();
        myTravelBag.displayDetails();

        Console.WriteLine("\n2. Calculating discounts (15% off):\n");
        
        // Calculate discounts - each class implements differently
        double schoolDiscount = mySchoolBag.calculateDiscount(15);
        double travelDiscount = myTravelBag.calculateDiscount(15);
        
        Console.WriteLine($"School bag price after discount: ₱{schoolDiscount:F2}");
        Console.WriteLine($"Travel bag price after discount: ₱{travelDiscount:F2}");

        Console.WriteLine("\n3. Using shared method:\n");
        
        // Use concrete method from base class
        mySchoolBag.carry();
        myTravelBag.carry();

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}
