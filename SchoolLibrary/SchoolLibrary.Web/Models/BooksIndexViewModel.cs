using SchoolLibrary.Data.Models;

namespace SchoolLibrary.Web.Models;

public record BooksIndexViewModel(
    BookFilter Filter,
    IReadOnlyList<BookListItem> Books,
    IReadOnlyList<Genre> Genres);
