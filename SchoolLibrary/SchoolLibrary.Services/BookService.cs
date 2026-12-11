using SchoolLibrary.Data.Models;
using SchoolLibrary.Data.Repositories;

namespace SchoolLibrary.Services;

public class BookService(IBookRepository repository)
{
    public List<BookListItem> SearchBooks(string? search) => repository.GetList(search);

    public Book? GetBook(int id) => repository.GetById(id);
}
