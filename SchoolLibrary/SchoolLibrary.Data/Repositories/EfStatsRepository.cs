using Microsoft.EntityFrameworkCore;
using SchoolLibrary.Data.Models;

namespace SchoolLibrary.Data.Repositories;

public class EfStatsRepository(LibraryDbContext db) : IStatsRepository
{
    public DashboardStats GetStats(DateTime today, int dueSoonDays)
    {
        var date = today.Date;
        var endOfDueSoonWindow = date.AddDays(dueSoonDays + 1);
        var books = db.Books.GroupBy(_ => 1)
            .Select(group => new { Count = group.Count(), Copies = group.Sum(book => (long)book.TotalCopies) })
            .SingleOrDefault();

        var activeLoans = db.Loans.AsNoTracking().Where(loan => loan.ReturnDate == null);
        var activeLoanCounts = activeLoans.GroupBy(_ => 1)
            .Select(group => new { Count = group.Count(), Overdue = group.Count(loan => loan.DueDate < date) })
            .SingleOrDefault();

        var topBooks = db.Loans.GroupBy(loan => new { loan.BookId, loan.Book.Title })
            .Select(group => new { group.Key.BookId, group.Key.Title, Count = group.Count() })
            .OrderByDescending(entry => entry.Count)
            .ThenBy(entry => entry.Title)
            .ThenBy(entry => entry.BookId)
            .Take(5)
            .Select(entry => new NameCount(entry.Title, entry.Count))
            .ToList();

        var topReaders = db.Loans.GroupBy(loan => new { loan.ReaderId, loan.Reader.FirstName, loan.Reader.LastName })
            .Select(group => new { group.Key.ReaderId, group.Key.FirstName, group.Key.LastName, Count = group.Count() })
            .OrderByDescending(entry => entry.Count)
            .ThenBy(entry => entry.LastName)
            .ThenBy(entry => entry.FirstName)
            .ThenBy(entry => entry.ReaderId)
            .Take(3)
            .Select(entry => new NameCount(entry.FirstName + " " + entry.LastName, entry.Count))
            .ToList();

        var dueSoon = activeLoans
            .Where(loan => loan.DueDate >= date && loan.DueDate < endOfDueSoonWindow)
            .Include(loan => loan.Book)
            .Include(loan => loan.Reader)
            .OrderBy(loan => loan.DueDate)
            .ThenBy(loan => loan.Id)
            .ToList();

        return new DashboardStats(
            books?.Count ?? 0,
            books?.Copies ?? 0,
            db.Readers.Count(),
            activeLoanCounts?.Count ?? 0,
            activeLoanCounts?.Overdue ?? 0,
            topBooks,
            topReaders,
            dueSoon);
    }
}
