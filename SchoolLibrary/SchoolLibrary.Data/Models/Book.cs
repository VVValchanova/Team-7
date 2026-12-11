namespace SchoolLibrary.Data.Models;

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public int Year { get; set; }
    public int TotalCopies { get; set; }
    public int GenreId { get; set; }
    public Genre Genre { get; set; } = null!;
    public List<Loan> Loans { get; set; } = [];
}
