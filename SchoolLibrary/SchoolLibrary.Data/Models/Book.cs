namespace SchoolLibrary.Data.Models;

public class Book
{
    public bool IsBorrowed { get; set; }
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
}
