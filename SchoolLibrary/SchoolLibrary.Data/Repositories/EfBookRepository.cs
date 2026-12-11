using Microsoft.EntityFrameworkCore;
using SchoolLibrary.Data.Models;

namespace SchoolLibrary.Data.Repositories;

public class EfBookRepository(LibraryDbContext db) : IBookRepository
{
    public List<BookListItem> GetList(BookFilter filter)
    {
        var books = db.Books.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var term = filter.Search.Trim();
            books = books.Where(book => book.Title.Contains(term) || book.Author.Contains(term));
        }

        if (filter.GenreId is int genreId)
        {
            books = books.Where(book => book.GenreId == genreId);
        }

        if (filter.OnlyAvailable)
        {
            books = books.Where(book => book.Loans.Count(loan => loan.ReturnDate == null) < book.TotalCopies);
        }

        var sortedBooks = filter.Sort?.Trim().ToLowerInvariant() switch
        {
            "author" => books.OrderBy(book => book.Author).ThenBy(book => book.Title),
            "year" => books.OrderByDescending(book => book.Year).ThenBy(book => book.Title),
            _ => books.OrderBy(book => book.Title)
        };

        return sortedBooks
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

    public int CountActiveLoans(int bookId)
    {
        return db.Loans.Count(loan => loan.BookId == bookId && loan.ReturnDate == null);
    }

    public void Add(Book book)
    {
        db.Books.Add(book);
        db.SaveChanges();
    }

    public void Update(Book book)
    {
        db.Entry(book).State = EntityState.Modified;
        db.SaveChanges();
    }

    public void Delete(Book book)
    {
        db.Entry(book).State = EntityState.Deleted;
        db.SaveChanges();
    }
}
