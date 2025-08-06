public interface IBorrowable // Interface for borrowable items in the library
{
    void BorrowBook(Book book); //abstract method to borrow a book
    void ReturnBook(Book book); //abstract method to return a book
}
