using SchoolLibrary.Data.Models;

namespace SchoolLibrary.Tests.Fakes;

internal sealed class FakeDatabase
{
    public List<Book> Books { get; } =
    [
        new() { Id = 1, Title = "Тютюн", TotalCopies = 1 },
        new() { Id = 2, Title = "Под игото", TotalCopies = 2 },
        new() { Id = 3, Title = "Железният светилник", TotalCopies = 2 },
        new() { Id = 4, Title = "Малкият принц", TotalCopies = 2 }
    ];

    public List<Reader> Readers { get; } =
    [
        new() { Id = 1, FirstName = "Мария", LastName = "Иванова" },
        new() { Id = 2, FirstName = "Петър", LastName = "Петров" }
    ];

    public List<Loan> Loans { get; } = [];
}
