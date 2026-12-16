using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using SchoolLibrary.Data;
using SchoolLibrary.Data.Models;
using SchoolLibrary.Data.Repositories;
using SchoolLibrary.Services;

namespace SchoolLibrary.Tests;

public class RepositoryTests
{
    [Fact]
    public void CatalogCombinesFiltersAndSortsByNewestYear()
    {
        using var connection = new SqliteConnection("Data Source=:memory:");
        using var db = CreateDatabase(connection);
        var older = CreateBook("Test Atlas", "Writer", 1999, genreId: 1, totalCopies: 2);
        var newer = CreateBook("Test Biology", "Writer", 2005, genreId: 1, totalCopies: 3);
        var unavailable = CreateBook("Test Chemistry", "Writer", 2010, genreId: 1, totalCopies: 1);
        var otherGenre = CreateBook("Test Drawing", "Writer", 2020, genreId: 2, totalCopies: 1);
        db.Books.AddRange(older, newer, unavailable, otherGenre);
        db.SaveChanges();
        db.Loans.Add(CreateLoan(unavailable.Id, readerId: 1, new DateTime(2030, 1, 1)));
        db.SaveChanges();

        var repository = new EfBookRepository(db);
        var books = repository.GetList(new BookFilter
        {
            Search = "  Writer  ",
            GenreId = 1,
            OnlyAvailable = true,
            Sort = "year"
        });

        Assert.Collection(books,
            book =>
            {
                Assert.Equal(newer.Id, book.Id);
                Assert.Equal(3, book.AvailableCopies);
            },
            book => Assert.Equal(older.Id, book.Id));
    }

    [Fact]
    public void DashboardSeparatesSameTitleBooksAndIncludesTheThirdDay()
    {
        using var connection = new SqliteConnection("Data Source=:memory:");
        using var db = CreateDatabase(connection);
        db.Loans.ExecuteDelete();
        var first = CreateBook("Atlas", "First Writer", 2010, genreId: 1, totalCopies: 3);
        var second = CreateBook("Atlas", "Second Writer", 2015, genreId: 1, totalCopies: 2);
        db.Books.AddRange(first, second);
        db.SaveChanges();

        var today = new DateTime(2030, 1, 10);
        var overdue = CreateLoan(first.Id, readerId: 1, today.AddDays(-1));
        var todayLoan = CreateLoan(first.Id, readerId: 2, today);
        var thirdDay = CreateLoan(second.Id, readerId: 1, today.AddDays(3).AddHours(12));
        var fourthDay = CreateLoan(first.Id, readerId: 3, today.AddDays(4));
        var returned = CreateLoan(second.Id, readerId: 3, today.AddDays(2));
        returned.ReturnDate = today;
        db.Loans.AddRange(overdue, todayLoan, thirdDay, fourthDay, returned);
        db.SaveChanges();

        var stats = new DashboardService(new EfStatsRepository(db)).GetStats(today.AddHours(18));

        Assert.Equal(12, stats.BookCount);
        Assert.Equal(26L, stats.TotalCopies);
        Assert.Equal(5, stats.ReaderCount);
        Assert.Equal(4, stats.ActiveLoanCount);
        Assert.Equal(1, stats.OverdueLoanCount);
        Assert.Equal(new[] { new NameCount("Atlas", 3), new NameCount("Atlas", 2) }, stats.TopBooks);
        Assert.Equal(new[] { 2, 2, 1 }, stats.TopReaders.Select(entry => entry.Count));
        Assert.Collection(stats.DueSoonLoans,
            loan => Assert.Equal(todayLoan.Id, loan.Id),
            loan =>
            {
                Assert.Equal(thirdDay.Id, loan.Id);
                Assert.Equal(second.Title, loan.Book.Title);
                Assert.Equal("Мария Иванова", loan.Reader.FullName);
            });
    }

    [Fact]
    public void BorrowAndReturnPersistAvailabilityAndHistory()
    {
        using var connection = new SqliteConnection("Data Source=:memory:");
        using var db = CreateDatabase(connection);
        var bookRepository = new EfBookRepository(db);
        var readerRepository = new EfReaderRepository(db);
        var loanRepository = new EfLoanRepository(db);
        var service = new LoanService(loanRepository, bookRepository, readerRepository);
        var today = new DateTime(2026, 12, 12);

        Assert.True(service.Borrow(10, 4, today).Success);
        var loan = Assert.Single(service.GetLoans(LoanFilter.Active, today), item => item.ReaderId == 4);
        Assert.Equal(1, bookRepository.CountActiveLoans(10));

        Assert.True(service.Return(loan.Id, today.AddDays(1)).Success);

        Assert.Equal(0, bookRepository.CountActiveLoans(10));
        Assert.Equal(today.AddDays(1), Assert.Single(readerRepository.GetById(4)!.Loans).ReturnDate);
        Assert.Empty(readerRepository.GetByIdWithActiveLoans(4)!.Loans);
        Assert.DoesNotContain(service.GetLoans(LoanFilter.Active, today.AddDays(1)), item => item.Id == loan.Id);
        Assert.Contains(service.GetLoans(LoanFilter.All, today.AddDays(1)), item => item.Id == loan.Id);

        var reborrowDate = today.AddDays(LoanService.LoanDays + 1);
        Assert.True(service.Borrow(10, 4, reborrowDate).Success);
        Assert.Equal(reborrowDate, Assert.Single(readerRepository.GetByIdWithActiveLoans(4)!.Loans).LoanDate);
        Assert.Equal(2, readerRepository.GetById(4)!.Loans.Count);
    }

    [Fact]
    public void ActiveLoansBlockDeletingReadersAndReducingBookCopies()
    {
        using var connection = new SqliteConnection("Data Source=:memory:");
        using var db = CreateDatabase(connection);
        var bookRepository = new EfBookRepository(db);
        var readerRepository = new EfReaderRepository(db);
        var loanRepository = new EfLoanRepository(db);
        var loans = new LoanService(loanRepository, bookRepository, readerRepository);
        var books = new BookService(bookRepository, new EfGenreRepository(db), loanRepository);
        var readers = new ReaderService(readerRepository, loanRepository);
        var today = new DateTime(2026, 12, 12);
        Assert.True(loans.Borrow(10, 4, today).Success);
        Assert.True(loans.Borrow(10, 5, today).Success);

        var book = books.GetBook(10)!;
        Assert.False(books.Update(book.Id, book.Title, book.Author, book.Year, 1, book.GenreId).Success);
        Assert.False(books.Delete(book.Id).Success);
        Assert.False(readers.Delete(4).Success);
        Assert.Equal(3, books.GetBook(book.Id)!.TotalCopies);
        Assert.Equal(2, bookRepository.CountActiveLoans(book.Id));
        Assert.NotNull(readers.GetById(4));
    }

    private static LibraryDbContext CreateDatabase(SqliteConnection connection)
    {
        connection.Open();
        var options = new DbContextOptionsBuilder<LibraryDbContext>().UseSqlite(connection).Options;
        var db = new LibraryDbContext(options);
        db.Database.EnsureCreated();
        return db;
    }

    private static Book CreateBook(string title, string author, int year, int genreId, int totalCopies)
    {
        return new Book
        {
            Title = title, Author = author, Year = year, GenreId = genreId, TotalCopies = totalCopies
        };
    }

    private static Loan CreateLoan(int bookId, int readerId, DateTime dueDate)
    {
        return new Loan
        {
            BookId = bookId, ReaderId = readerId, LoanDate = dueDate.AddDays(-14), DueDate = dueDate
        };
    }
}
