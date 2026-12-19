namespace SchoolLibrary.Data.Models;

public record BookListItem(
    int Id,
    string Title,
    string Author,
    int Year,
    string GenreName,
    int TotalCopies,
    int AvailableCopies);
