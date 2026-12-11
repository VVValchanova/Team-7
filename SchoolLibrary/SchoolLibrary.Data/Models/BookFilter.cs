namespace SchoolLibrary.Data.Models;

public class BookFilter
{
    public string? Search { get; set; }
    public int? GenreId { get; set; }
    public bool OnlyAvailable { get; set; }
    public string Sort { get; set; } = "title";
}
