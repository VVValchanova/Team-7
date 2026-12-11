using Microsoft.EntityFrameworkCore;
using SchoolLibrary.Data.Models;

namespace SchoolLibrary.Data.Repositories;

public class EfGenreRepository(LibraryDbContext db) : IGenreRepository
{
    public IReadOnlyList<Genre> GetAll()
    {
        return db.Genres.AsNoTracking().Include(genre => genre.Books).OrderBy(genre => genre.Name).ToList();
    }

    public Genre? GetById(int id)
    {
        return db.Genres.AsNoTracking().Include(genre => genre.Books).SingleOrDefault(genre => genre.Id == id);
    }

    public bool NameExists(string name, int? exceptId = null)
    {
        return db.Genres.Any(genre => genre.Name == name && genre.Id != exceptId);
    }

    public void Add(Genre genre)
    {
        db.Genres.Add(genre);
        db.SaveChanges();
    }

    public void Update(Genre genre)
    {
        db.Entry(genre).State = EntityState.Modified;
        db.SaveChanges();
    }

    public void Delete(Genre genre)
    {
        db.Entry(genre).State = EntityState.Deleted;
        db.SaveChanges();
    }
}
