using Microsoft.EntityFrameworkCore;
using SchoolLibrary.Data.Models;

namespace SchoolLibrary.Data.Repositories;

public class EfReaderRepository(LibraryDbContext db) : IReaderRepository
{
    public IReadOnlyList<Reader> GetAll()
    {
        return db.Readers.AsNoTracking()
            .Include(reader => reader.Loans)
            .OrderBy(reader => reader.Grade)
            .ThenBy(reader => reader.LastName)
            .ThenBy(reader => reader.FirstName)
            .ThenBy(reader => reader.Id)
            .ToList();
    }

    public Reader? GetById(int id)
    {
        return db.Readers.AsNoTracking()
            .Include(reader => reader.Loans)
            .ThenInclude(loan => loan.Book)
            .SingleOrDefault(reader => reader.Id == id);
    }

    public Reader? GetByIdWithActiveLoans(int id)
    {
        return db.Readers.AsNoTracking()
            .Include(reader => reader.Loans.Where(loan => loan.ReturnDate == null))
            .SingleOrDefault(reader => reader.Id == id);
    }

    public void Add(Reader reader)
    {
        db.Readers.Add(reader);
        db.SaveChanges();
    }

    public void Update(Reader reader)
    {
        db.Entry(reader).State = EntityState.Modified;
        db.SaveChanges();
    }

    public void Delete(Reader reader)
    {
        db.Entry(reader).State = EntityState.Deleted;
        db.SaveChanges();
    }
}
