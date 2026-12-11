using SchoolLibrary.Services;
using SchoolLibrary.Tests.Fakes;

namespace SchoolLibrary.Tests;

public class LoanServiceTests
{
    private static readonly DateTime Today = new(2026, 12, 1);
    private readonly FakeDatabase db = new();
    private readonly LoanService service;

    public LoanServiceTests()
    {
        service = new LoanService(new FakeLoanRepository(db), new FakeBookRepository(db), new FakeReaderRepository(db));
    }

    [Fact]
    public void Borrow_AvailableBook_CreatesLoanFor14Days()
    {
        var result = service.Borrow(1, 1, Today);

        Assert.True(result.Success);
        var loan = Assert.Single(db.Loans);
        Assert.Equal(1, loan.BookId);
        Assert.Equal(1, loan.ReaderId);
        Assert.Equal(Today, loan.LoanDate);
        Assert.Equal(Today.AddDays(14), loan.DueDate);
        Assert.Null(loan.ReturnDate);
        Assert.Contains("„Тютюн“", result.Message);
        Assert.Contains("Мария Иванова", result.Message);
        Assert.Contains("15.12.2026", result.Message);
    }

    [Fact]
    public void Borrow_NoFreeCopies_Fails()
    {
        Assert.True(service.Borrow(1, 1, Today).Success);

        var result = service.Borrow(1, 2, Today);

        Assert.False(result.Success);
        Assert.Contains("Няма свободно копие", result.Message);
        Assert.Equal(1, Assert.Single(db.Loans).ReaderId);
    }

    [Fact]
    public void Borrow_ReaderHasThreeBooks_Fails()
    {
        Assert.True(service.Borrow(1, 1, Today).Success);
        Assert.True(service.Borrow(2, 1, Today).Success);
        Assert.True(service.Borrow(3, 1, Today).Success);

        var result = service.Borrow(4, 1, Today);

        Assert.False(result.Success);
        Assert.Contains("държи 3 книги", result.Message);
        Assert.Equal(3, db.Loans.Count);
    }

    [Fact]
    public void Borrow_ReaderHasOverdueBook_Fails()
    {
        Assert.True(service.Borrow(1, 1, Today.AddDays(-15)).Success);

        var result = service.Borrow(2, 1, Today);

        Assert.False(result.Success);
        Assert.Contains("просрочена книга", result.Message);
        Assert.Equal(1, Assert.Single(db.Loans).BookId);
    }

    [Fact]
    public void Borrow_SameBookTwice_Fails()
    {
        Assert.True(service.Borrow(2, 1, Today).Success);

        var result = service.Borrow(2, 1, Today);

        Assert.False(result.Success);
        Assert.Contains("вече е заел тази книга", result.Message);
        Assert.Single(db.Loans);
    }

    [Fact]
    public void Return_ActiveLoan_SetsReturnDate()
    {
        Assert.True(service.Borrow(1, 1, Today).Success);
        int loanId = Assert.Single(db.Loans).Id;
        var returnDate = Today.AddDays(2);

        var result = service.Return(loanId, returnDate);

        Assert.True(result.Success);
        Assert.Equal(returnDate, Assert.Single(db.Loans).ReturnDate);
    }

    [Fact]
    public void Return_AlreadyReturned_Fails()
    {
        Assert.True(service.Borrow(1, 1, Today).Success);
        int loanId = Assert.Single(db.Loans).Id;
        var firstReturn = Today.AddDays(1);
        Assert.True(service.Return(loanId, firstReturn).Success);

        var result = service.Return(loanId, Today.AddDays(2));

        Assert.False(result.Success);
        Assert.Contains("вече е върната", result.Message);
        Assert.Equal(firstReturn, Assert.Single(db.Loans).ReturnDate);
    }
}
