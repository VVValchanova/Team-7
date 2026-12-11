using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SchoolLibrary.Data.Models;
using SchoolLibrary.Data.Repositories;

namespace SchoolLibrary.Services;

public class GenreService(IGenreRepository repository)
{
    public IReadOnlyList<Genre> GetAll() => repository.GetAll();

    public Genre? GetById(int id) => repository.GetById(id);

    public OperationResult Create(string? name)
    {
        var trimmedName = name?.Trim() ?? string.Empty;
        var error = ValidateName(trimmedName);
        if (error is not null)
        {
            return error;
        }

        return SaveName(() => repository.Add(new Genre { Name = trimmedName }), "Жанрът е добавен успешно.");
    }

    public OperationResult Rename(int id, string? name)
    {
        var genre = repository.GetById(id);
        if (genre is null)
        {
            return OperationResult.Fail("Жанрът не е намерен.");
        }

        var trimmedName = name?.Trim() ?? string.Empty;
        var error = ValidateName(trimmedName, id);
        if (error is not null)
        {
            return error;
        }

        genre.Name = trimmedName;
        return SaveName(() => repository.Update(genre), "Жанрът е преименуван успешно.");
    }

    public OperationResult Delete(int id)
    {
        var genre = repository.GetById(id);
        if (genre is null)
        {
            return OperationResult.Fail("Жанрът не е намерен.");
        }

        if (genre.Books.Count > 0)
        {
            return GenreInUse(genre.Books.Count);
        }

        try
        {
            repository.Delete(genre);
            return OperationResult.Ok("Жанрът е изтрит успешно.");
        }
        catch (DbUpdateConcurrencyException)
        {
            return OperationResult.Fail("Жанрът вече не съществува.");
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 547 })
        {
            var bookCount = repository.GetById(id)?.Books.Count ?? 0;
            return bookCount > 0
                ? GenreInUse(bookCount)
                : OperationResult.Fail("Жанрът беше променен. Опитайте отново.");
        }
    }

    private OperationResult? ValidateName(string name, int? exceptId = null)
    {
        if (name.Length == 0)
        {
            return OperationResult.Fail("Въведете име на жанра.");
        }

        if (name.Length > 50)
        {
            return OperationResult.Fail("Името на жанра може да съдържа до 50 символа.");
        }

        return repository.NameExists(name, exceptId) ? DuplicateName() : null;
    }

    private static OperationResult SaveName(Action save, string successMessage)
    {
        try
        {
            save();
            return OperationResult.Ok(successMessage);
        }
        catch (DbUpdateConcurrencyException)
        {
            return OperationResult.Fail("Жанрът вече не съществува.");
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
        {
            return DuplicateName();
        }
    }

    private static OperationResult DuplicateName() => OperationResult.Fail("Вече има жанр с това име.");

    private static OperationResult GenreInUse(int bookCount) =>
        OperationResult.Fail($"Жанрът не може да бъде изтрит. Брой книги в жанра: {bookCount}.");
}
