using System.Globalization;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SchoolLibrary.Data.Models;
using SchoolLibrary.Data.Repositories;

namespace SchoolLibrary.Services;

public class LoanService(ILoanRepository loans, IBookRepository books, IReaderRepository readers)
{
    public const int MaxActiveLoans = 3;
    public const int LoanDays = 14;

    public IReadOnlyList<Loan> GetLoans(LoanFilter filter, DateTime today) => loans.GetLoans(filter, today);

    public OperationResult Borrow(int bookId, int readerId, DateTime today)
    {
        return RunInTransaction(() => BorrowCore(bookId, readerId, today.Date));
    }

    public OperationResult Return(int loanId, DateTime today)
    {
        return RunInTransaction(() =>
        {
            var loan = loans.GetById(loanId);
            if (loan is null)
            {
                return OperationResult.Fail("Заемането не е намерено.");
            }

            if (loan.ReturnDate is not null)
            {
                return OperationResult.Fail("Книгата вече е върната.");
            }

            loan.ReturnDate = today.Date;
            loans.Update(loan);
            return OperationResult.Ok($"„{loan.Book.Title}“ е върната успешно.");
        });
    }

    private OperationResult BorrowCore(int bookId, int readerId, DateTime today)
    {
        var book = books.GetById(bookId);
        if (book is null)
        {
            return OperationResult.Fail("Книгата не е намерена.");
        }

        var reader = readers.GetById(readerId);
        if (reader is null)
        {
            return OperationResult.Fail("Читателят не е намерен.");
        }

        if (books.CountActiveLoans(bookId) >= book.TotalCopies)
        {
            return OperationResult.Fail("Няма свободно копие от тази книга.");
        }

        var activeLoans = reader.Loans.Where(loan => loan.ReturnDate is null).ToList();
        if (activeLoans.Count >= MaxActiveLoans)
        {
            return OperationResult.Fail($"Читателят вече държи {MaxActiveLoans} книги.");
        }

        if (activeLoans.Any(loan => loan.DueDate.Date < today))
        {
            return OperationResult.Fail("Читателят има просрочена книга.");
        }

        if (activeLoans.Any(loan => loan.BookId == bookId))
        {
            return OperationResult.Fail("Читателят вече е заел тази книга.");
        }

        var dueDate = today.AddDays(LoanDays);
        loans.Add(new Loan
        {
            BookId = bookId,
            ReaderId = readerId,
            LoanDate = today,
            DueDate = dueDate
        });

        var dateText = dueDate.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture);
        return OperationResult.Ok($"„{book.Title}“ е заета от {reader.FullName} до {dateText}.");
    }

    private OperationResult RunInTransaction(Func<OperationResult> operation)
    {
        try
        {
            return loans.InTransaction(operation);
        }
        catch (DbUpdateConcurrencyException)
        {
            return OperationResult.Fail("Заемането е променено. Опитайте отново.");
        }
        catch (SqlException ex) when (ex.Number == 1205)
        {
            return OperationResult.Fail("Има едновременна промяна на заеманията. Опитайте отново.");
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 1205 })
        {
            return OperationResult.Fail("Има едновременна промяна на заеманията. Опитайте отново.");
        }
    }
}
