using SchoolLibrary.Data.Models;
using SchoolLibrary.Data.Repositories;

namespace SchoolLibrary.Tests.Fakes;

internal sealed class FakeReaderRepository(FakeDatabase db) : IReaderRepository
{
    public Reader? GetById(int id)
    {
        var reader = db.Readers.SingleOrDefault(item => item.Id == id);
        if (reader is not null)
        {
            reader.Loans = db.Loans.Where(loan => loan.ReaderId == id).ToList();
        }

        return reader;
    }

    public IReadOnlyList<Reader> GetAll() => throw new NotImplementedException();

    public Reader? GetByIdWithActiveLoans(int id)
    {
        var reader = db.Readers.SingleOrDefault(item => item.Id == id);
        return reader is null ? null : new Reader
        {
            Id = reader.Id,
            FirstName = reader.FirstName,
            LastName = reader.LastName,
            Grade = reader.Grade,
            Email = reader.Email,
            Loans = db.Loans.Where(loan => loan.ReaderId == id && loan.ReturnDate == null).ToList()
        };
    }

    public void Add(Reader reader) => throw new NotImplementedException();

    public void Update(Reader reader) => throw new NotImplementedException();

    public void Delete(Reader reader) => throw new NotImplementedException();
}
