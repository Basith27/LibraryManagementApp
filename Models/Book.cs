public class Book
{
    public int Id { get; set; }  // Property
    public string Title { get; set; } 
    public string Author { get; set; }
    public bool IsAvailable { get; set; }

    // Constructor
    public Book(int id, string title, string author)
    {
        Id = id;
        Title = title;
        Author = author;
        IsAvailable = true; // Default availability is true
    }
}
