using SchoolLibrary.Data.Models;

namespace SchoolLibrary.Data.Repositories;

public interface IReaderRepository
{
    IReadOnlyList<Reader> GetAll();
    Reader? GetById(int id);
    Reader? GetByIdWithActiveLoans(int id);
    void Add(Reader reader);
    void Update(Reader reader);
    void Delete(Reader reader);
}
