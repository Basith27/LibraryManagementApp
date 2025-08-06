//Base class for Person in the Library Management System - Abstract class
public abstract class Person
{
    public string Name { get; set; }

    public Person(string name)
    {
        Name = name;
    }

    public abstract void DisplayRole(); // Abstract method to be implemented by derived classes
}
