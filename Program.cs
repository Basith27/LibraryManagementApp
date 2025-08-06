class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine($"Welcome to {Library.LibraryName}!"); // Displaying the static library name

        Library library = new Library(); // Creating an instance of Library

        Book book1 = new Book(1, "The Alchemist", "Paulo Coelho"); // Creating a new book instance
        Book book2 = new Book(2, "Clean Code", "Robert C. Martin"); // Creating another book instance
        library.AddBook(book1); // Adding the first book to the library
        library.AddBook(book2); // Adding the second book to the library

        library.DisplayBooks(); // Displaying all books in the library

        Member member = new Member("Abdul"); // Creating a new member instance
        member.DisplayRole(); // Displaying the member's role

        member.BorrowBook(book1); // Member borrowing the first book
        member.BorrowBook(book2); // Member trying to borrow the second book

        library.DisplayBooks();

        member.ReturnBook(book1); // Member returning the first book
        library.DisplayBooks(); // Displaying books after returning one

        Librarian librarian = new Librarian("Alice");
        librarian.DisplayRole(); // Displaying the librarian's role
    }
}