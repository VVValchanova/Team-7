using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SchoolLibrary.Data.Models;
using SchoolLibrary.Data.Repositories;

namespace SchoolLibrary.Services;

public class BookService(IBookRepository repository, IGenreRepository genres, ILoanRepository loans)
{
    public List<BookListItem> SearchBooks(BookFilter filter) => repository.GetList(filter);

    public Book? GetBook(int id) => repository.GetById(id);

    public OperationResult Create(string title, string author, int year, int totalCopies, int genreId)
    {
        var book = new Book();
        return SaveBook(book, title, author, year, totalCopies, genreId);
    }

    public OperationResult Update(int id, string title, string author, int year, int totalCopies, int genreId)
    {
        return TransactionalWrite.Execute(loans, () =>
        {
            var book = repository.GetById(id);
            return book is null
                ? BookNotFound()
                : SaveBook(book, title, author, year, totalCopies, genreId);
        });
    }

    public OperationResult Delete(int id)
    {
        return TransactionalWrite.Execute(loans, () => DeleteBook(id));
    }

    private OperationResult DeleteBook(int id)
    {
        var book = repository.GetById(id);
        if (book is null)
        {
            return BookNotFound();
        }

        if (repository.CountActiveLoans(id) > 0)
        {
            return OperationResult.Fail("Книгата има невърнати копия и не може да бъде изтрита.");
        }

        repository.Delete(book);
        return OperationResult.Ok("Книгата е изтрита успешно.");
    }

    private OperationResult SaveBook(Book book, string title, string author, int year, int totalCopies, int genreId)
    {
        title = title.Trim();
        author = author.Trim();
        var error = ValidateBook(title, author, year, totalCopies, genreId);
        if (error is not null)
        {
            return error;
        }

        if (book.Id != 0 && totalCopies < repository.CountActiveLoans(book.Id))
        {
            return OperationResult.Fail("Броят копия не може да е по-малък от броя на заетите копия.");
        }

        book.Title = title;
        book.Author = author;
        book.Year = year;
        book.TotalCopies = totalCopies;
        book.GenreId = genreId;

        try
        {
            if (book.Id == 0)
            {
                repository.Add(book);
                return OperationResult.Ok("Книгата е добавена успешно.");
            }

            repository.Update(book);
            return OperationResult.Ok("Книгата е редактирана успешно.");
        }
        catch (DbUpdateConcurrencyException)
        {
            return BookNotFound();
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 547 })
        {
            return GenreNotFound();
        }
    }

    private OperationResult? ValidateBook(string title, string author, int year, int totalCopies, int genreId)
    {
        if (title.Length is 0 or > 200)
        {
            return OperationResult.Fail("Заглавието трябва да съдържа между 1 и 200 символа.");
        }

        if (author.Length is 0 or > 100)
        {
            return OperationResult.Fail("Името на автора трябва да съдържа между 1 и 100 символа.");
        }

        if (year < 1450 || year > DateTime.Today.Year)
        {
            return OperationResult.Fail("Годината трябва да е между 1450 и текущата година.");
        }

        if (totalCopies < 1)
        {
            return OperationResult.Fail("Необходимо е поне едно копие.");
        }

        return genres.GetById(genreId) is null ? GenreNotFound() : null;
    }

    private static OperationResult BookNotFound() => OperationResult.Fail("Книгата не е намерена.");

    private static OperationResult GenreNotFound() => OperationResult.Fail("Избраният жанр не съществува.");
}
