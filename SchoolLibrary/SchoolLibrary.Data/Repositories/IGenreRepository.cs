using SchoolLibrary.Data.Models;

namespace SchoolLibrary.Data.Repositories;

public interface IGenreRepository
{
    IReadOnlyList<Genre> GetAll();
    Genre? GetById(int id);
    bool NameExists(string name, int? exceptId = null);
    void Add(Genre genre);
    void Update(Genre genre);
    void Delete(Genre genre);
}
