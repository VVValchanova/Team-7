using System.Data;
using Microsoft.EntityFrameworkCore;
using SchoolLibrary.Data.Models;

namespace SchoolLibrary.Data.Repositories;

public class EfLoanRepository(LibraryDbContext db) : ILoanRepository
{
    public IReadOnlyList<Loan> GetLoans(LoanFilter filter, DateTime today)
    {
        var date = today.Date;
        var loans = WithDetails();
        loans = filter switch
        {
            LoanFilter.Active => loans.Where(loan => loan.ReturnDate == null),
            LoanFilter.Overdue => loans.Where(loan => loan.ReturnDate == null && loan.DueDate < date),
            LoanFilter.All => loans,
            _ => throw new ArgumentOutOfRangeException(nameof(filter))
        };

        return loans.OrderBy(loan => loan.DueDate).ThenBy(loan => loan.Id).ToList();
    }

    public Loan? GetById(int id) => WithDetails().SingleOrDefault(loan => loan.Id == id);

    public void Add(Loan loan)
    {
        db.Loans.Add(loan);
        db.SaveChanges();
    }

    public void Update(Loan loan)
    {
        int updated = db.Loans.Where(item => item.Id == loan.Id && item.ReturnDate == null)
            .ExecuteUpdate(setters => setters.SetProperty(item => item.ReturnDate, loan.ReturnDate));
        if (updated != 1)
        {
            throw new DbUpdateConcurrencyException("The active loan changed before it could be returned.");
        }
    }

    public TResult InTransaction<TResult>(Func<TResult> operation)
    {
        using var transaction = db.Database.BeginTransaction(IsolationLevel.Serializable);
        var result = operation();
        transaction.Commit();
        return result;
    }

    private IQueryable<Loan> WithDetails() =>
        db.Loans.AsNoTracking().Include(loan => loan.Book).Include(loan => loan.Reader);
}
