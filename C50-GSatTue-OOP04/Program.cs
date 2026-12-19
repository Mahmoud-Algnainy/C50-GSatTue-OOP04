namespace C50_GSatTue_OOP04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 01 — Theoretical Questions__Q1-Abstraction
            // a) What is Abstraction in Object-Oriented Programming?
            // Abstraction means exposing only essential behavior and contracts while hiding internal implementation details.
            // It lets callers focus on *what* an object does rather than *how* it does it, reducing coupling so
            // implementations can evolve without breaking consumers.

            // b) Why is abstraction considered one of the four pillars of OOP?
            // Alongside encapsulation, inheritance, and polymorphism, abstraction manages system complexity,
            // enforces clear boundaries, and improves maintainability and reusability.

            #endregion

            #region Part 01 — Theoretical Questions: Q2- Abstract Classes vs. Interfaces
            // a) What is the difference between an Abstract Class and an Interface?
            // Abstract classes can contain both abstract and concrete members plus state/constructors,
            // while interfaces mainly define contracts and can also have default implementations, though no instance fields.

            // b) When would you choose an Interface instead of an Abstract Class?
            // Because interfaces support multiple implementation and fit contracts across unrelated classes,
            // while abstract classes are better for shared base state and hierarchy.

            // c) Can a class inherit from multiple abstract classes? Can it implement multiple interfaces?
            // A class can inherit from only one abstract class, but it can implement multiple interfaces.

            #endregion

            #region Part 02 — Practical

            // a, b, c. Create the shipments
            StandardShipment standard = new StandardShipment("SH001", "Laptop", 3, 80,
                new DeliveryAddress("Cairo", "Tahrir Street", 15));

            ExpressShipment express = new ExpressShipment("SH002", "Mobile Phone", 2, 60, 30,
                new DeliveryAddress("Giza", "Pyramids Street", 7));

            InternationalShipment international = new InternationalShipment("SH003", "Television", 8, 120, 100, "Germany",
                new DeliveryAddress("Berlin", "Main Street", 20));

            // d. Add all shipments to the DeliveryCenter
            DeliveryCenter center = new DeliveryCenter();
            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            // e. Print all shipment details (each type prints itself: abstract PrintShipment)
            center.PrintAllShipments();
            Console.WriteLine("==========================================\n");

            // f, h. Tracking status through an ITrackable[] array
            // (center.PrintTrackingStatuses() prints the same lines by looping over the center's shipments)
            Console.WriteLine("Tracking Status\n");
            ITrackable[] trackables = { standard, express, international };
            foreach (ITrackable item in trackables)
            {
                DeliveryReport.PrintShipment(item);
            }
            Console.WriteLine("==========================================\n");

            // g, i. Insurance through an IInsurable[] array
            Console.WriteLine("Insurance\n");
            IInsurable[] insurables = { standard, express, international };
            foreach (IInsurable item in insurables)
            {
                DeliveryReport.PrintInsurance(item);
            }
            Console.WriteLine("==========================================\n");

            Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");

            #endregion
        }
    }
}

