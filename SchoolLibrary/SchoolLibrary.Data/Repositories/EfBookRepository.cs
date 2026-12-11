using Microsoft.EntityFrameworkCore;
using SchoolLibrary.Data.Models;

namespace SchoolLibrary.Data.Repositories;

public class EfBookRepository(LibraryDbContext db) : IBookRepository
{
    public List<BookListItem> GetList(string? search)
    {
        var books = db.Books.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            books = books.Where(book => book.Title.Contains(term) || book.Author.Contains(term));
        }

        return books.OrderBy(book => book.Title)
            .ThenBy(book => book.Id)
            .Select(book => new BookListItem(
                book.Id,
                book.Title,
                book.Author,
                book.Year,
                book.Genre.Name,
                book.TotalCopies,
                book.TotalCopies - book.Loans.Count(loan => loan.ReturnDate == null)))
            .ToList();
    }

    public Book? GetById(int id)
    {
        return db.Books.AsNoTracking()
            .Include(book => book.Genre)
            .SingleOrDefault(book => book.Id == id);
    }
}
