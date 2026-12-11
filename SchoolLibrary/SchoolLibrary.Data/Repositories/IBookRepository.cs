using SchoolLibrary.Data.Models;

namespace SchoolLibrary.Data.Repositories;

public interface IBookRepository
{
    List<BookListItem> GetList(BookFilter filter);
    Book? GetById(int id);
    int CountActiveLoans(int bookId);
    void Add(Book book);
    void Update(Book book);
    void Delete(Book book);
}
