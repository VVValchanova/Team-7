using SchoolLibrary.Data.Models;

namespace SchoolLibrary.Data.Repositories;

public interface IBookRepository
{
    List<BookListItem> GetList(string? search);
    Book? GetById(int id);
    int CountActiveLoans(int bookId);
    void Add(Book book);
    void Update(Book book);
    void Delete(Book book);
}
