using System.Net.Mail;
using Microsoft.EntityFrameworkCore;
using SchoolLibrary.Data.Models;
using SchoolLibrary.Data.Repositories;

namespace SchoolLibrary.Services;

public class ReaderService(IReaderRepository repository, ILoanRepository loans)
{
    public IReadOnlyList<Reader> GetAll() => repository.GetAll();

    public Reader? GetById(int id) => repository.GetById(id);

    public OperationResult Create(string? firstName, string? lastName, string? grade, string? email)
    {
        return Save(new Reader(), firstName, lastName, grade, email);
    }

    public OperationResult Update(int id, string? firstName, string? lastName, string? grade, string? email)
    {
        var reader = repository.GetById(id);
        return reader is null ? ReaderNotFound() : Save(reader, firstName, lastName, grade, email);
    }

    public OperationResult Delete(int id)
    {
        return TransactionalWrite.Execute(loans, () => DeleteReader(id));
    }

    private OperationResult DeleteReader(int id)
    {
        var reader = repository.GetById(id);
        if (reader is null)
        {
            return ReaderNotFound();
        }

        int activeLoans = reader.Loans.Count(loan => loan.ReturnDate is null);
        if (activeLoans > 0)
        {
            return OperationResult.Fail($"Читателят не може да бъде изтрит. Брой невърнати книги: {activeLoans}.");
        }

        repository.Delete(reader);
        return OperationResult.Ok("Читателят е изтрит успешно.");
    }

    private OperationResult Save(Reader reader, string? firstName, string? lastName, string? grade, string? email)
    {
        firstName = firstName?.Trim() ?? string.Empty;
        lastName = lastName?.Trim() ?? string.Empty;
        grade = grade?.Trim().ToUpperInvariant() ?? string.Empty;
        email = string.IsNullOrWhiteSpace(email) ? null : email.Trim();

        var error = Validate(firstName, lastName, grade, email);
        if (error is not null)
        {
            return error;
        }

        reader.FirstName = firstName;
        reader.LastName = lastName;
        reader.Grade = grade;
        reader.Email = email;

        try
        {
            if (reader.Id == 0)
            {
                repository.Add(reader);
                return OperationResult.Ok("Читателят е добавен успешно.");
            }

            repository.Update(reader);
            return OperationResult.Ok("Данните на читателя са запазени успешно.");
        }
        catch (DbUpdateConcurrencyException)
        {
            return ReaderNotFound();
        }
    }

    private static OperationResult? Validate(string firstName, string lastName, string grade, string? email)
    {
        if (firstName.Length is 0 or > 50)
        {
            return OperationResult.Fail("Името трябва да съдържа между 1 и 50 символа.");
        }

        if (lastName.Length is 0 or > 50)
        {
            return OperationResult.Fail("Фамилията трябва да съдържа между 1 и 50 символа.");
        }

        if (grade.Length is 0 or > 5)
        {
            return OperationResult.Fail("Класът трябва да съдържа между 1 и 5 символа.");
        }

        if (email is not null &&
            (email.Length > 256 || !MailAddress.TryCreate(email, out var address) || address.Address != email))
        {
            return OperationResult.Fail("Въведете валиден имейл до 256 символа.");
        }

        return null;
    }

    private static OperationResult ReaderNotFound() => OperationResult.Fail("Читателят не е намерен.");
}
