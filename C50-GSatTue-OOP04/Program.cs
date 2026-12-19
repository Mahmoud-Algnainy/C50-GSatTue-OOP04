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
        }
    }
}

