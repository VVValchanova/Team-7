using SchoolLibrary.Data.Models;
using SchoolLibrary.Data.Repositories;

namespace SchoolLibrary.Tests.Fakes;

internal sealed class FakeBookRepository(FakeDatabase db) : IBookRepository
{
    public Book? GetById(int id) => db.Books.SingleOrDefault(book => book.Id == id);

    public int CountActiveLoans(int bookId) =>
        db.Loans.Count(loan => loan.BookId == bookId && loan.ReturnDate is null);

    public List<BookListItem> GetList(BookFilter filter) => throw new NotImplementedException();

    public void Add(Book book) => throw new NotImplementedException();

    public void Update(Book book) => throw new NotImplementedException();

    public void Delete(Book book) => throw new NotImplementedException();
}
