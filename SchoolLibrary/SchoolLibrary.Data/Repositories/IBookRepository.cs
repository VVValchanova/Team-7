using SchoolLibrary.Data.Models;

namespace SchoolLibrary.Data.Repositories;

public interface IBookRepository
{
    List<BookListItem> GetList(string? search);
    Book? GetById(int id);
}
