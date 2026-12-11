using SchoolLibrary.Data.Models;

namespace SchoolLibrary.Data.Repositories;

public interface ILoanRepository
{
    IReadOnlyList<Loan> GetLoans(LoanFilter filter, DateTime today);
    Loan? GetById(int id);
    void Add(Loan loan);
    void Update(Loan loan);
    TResult InTransaction<TResult>(Func<TResult> operation);
}
