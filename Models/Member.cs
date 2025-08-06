public class Member : Person, IBorrowable // Inherits from Person class and implements IBorrowable interface
{
    private List<Book> borrowedBooks = new List<Book>(); // List to hold borrowed books - Data hiding

    public Member(string name) : base(name) { } // Constructor that initializes the name property from the base class - calling base constructor

    public override void DisplayRole() //Dynamic polymorphism - overriding abstract method
    {
        Console.WriteLine($"{Name} is a Library Member.");
    }

    public void BorrowBook(Book book) // Implementation of IBorrowable interface method
    {
        if (book.IsAvailable)
        {
            book.IsAvailable = false; // Mark the book as issued
            borrowedBooks.Add(book); // Add book to the member's borrowed list
            Console.WriteLine($"{Name} borrowed '{book.Title}'.");
        }
        else
        {
            Console.WriteLine($"Sorry, '{book.Title}' is currently not available.");
        }
    }

    public void ReturnBook(Book book) // Implementation of IBorrowable interface method
    {
        if (borrowedBooks.Contains(book))
        {
            book.IsAvailable = true; // Mark the book as available
            borrowedBooks.Remove(book); // Remove book from the member's borrowed list
            Console.WriteLine($"{Name} returned '{book.Title}'.");
        }
    }
}