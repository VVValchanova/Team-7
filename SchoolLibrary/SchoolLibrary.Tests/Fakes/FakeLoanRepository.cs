using SchoolLibrary.Data.Models;
using SchoolLibrary.Data.Repositories;

namespace SchoolLibrary.Tests.Fakes;

internal sealed class FakeLoanRepository(FakeDatabase db) : ILoanRepository
{
    public Loan? GetById(int id)
    {
        var loan = db.Loans.SingleOrDefault(item => item.Id == id);
        if (loan is null)
        {
            return null;
        }

        return new Loan
        {
            Id = loan.Id,
            BookId = loan.BookId,
            Book = db.Books.Single(book => book.Id == loan.BookId),
            ReaderId = loan.ReaderId,
            Reader = db.Readers.Single(reader => reader.Id == loan.ReaderId),
            LoanDate = loan.LoanDate,
            DueDate = loan.DueDate,
            ReturnDate = loan.ReturnDate
        };
    }

    public void Add(Loan loan)
    {
        loan.Id = db.Loans.Select(item => item.Id).DefaultIfEmpty().Max() + 1;
        db.Loans.Add(loan);
    }

    public void Update(Loan loan)
    {
        db.Loans.Single(item => item.Id == loan.Id).ReturnDate = loan.ReturnDate;
    }

    public TResult InTransaction<TResult>(Func<TResult> operation) => operation();

    public IReadOnlyList<Loan> GetLoans(LoanFilter filter, DateTime today) => throw new NotImplementedException();
}
