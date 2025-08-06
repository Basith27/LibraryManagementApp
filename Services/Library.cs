public class Library
{
    public static string LibraryName { get; set; } = "MyCity Library"; // Static property for library name
    private List<Book> books = new List<Book>(); // List to hold books in the library - Data hiding

    // Method: Add Book
    public void AddBook(Book book)
    {
        books.Add(book);
        Console.WriteLine($"Book '{book.Title}' added to the library.");
    }

    // Method: Show All Books
    public void DisplayBooks()
    {
        Console.WriteLine("\nBooks in Library:");
        foreach (var book in books)
        {
            Console.WriteLine($"[{book.Id}] {book.Title} by {book.Author} - {(book.IsAvailable ? "Available" : "Issued")}");
        }
    }
}
