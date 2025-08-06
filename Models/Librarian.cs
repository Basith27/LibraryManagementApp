public class Librarian : Person  // Inherits from Person class
{
    public Librarian(string name) : base(name) { } // Constructor that initializes the name property from the base class - calling base constructor

    public override void DisplayRole() // Dynamic polymorphism - overriding abstract method
    {
        Console.WriteLine($"{Name} is a Librarian.");
    }
}