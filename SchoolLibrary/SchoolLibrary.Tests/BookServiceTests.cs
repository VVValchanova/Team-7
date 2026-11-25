using SchoolLibrary.Data.Repositories;
using SchoolLibrary.Services;
using Xunit;

namespace SchoolLibrary.Tests;

public class BookServiceTests
{
    [Fact]
    public void BorrowBook_WhenBookIsAvailable_MarksItAsBorrowed()
    {
        // Arrange
        var repository = new InMemoryBookRepository();
        var service = new BookService(repository);
        
        // Act
        string result = service.BorrowBook(1);
        // Assert
        Assert.Equal("Книгата е заета успешно.", result);
        Assert.True(repository.GetById(1)!.IsBorrowed);
    }

    [Fact]
    public void BorrowBook_WhenBookIsAlreadyBorrowed_ReturnsMessage()
    {
        // Arrange
        var repository = new InMemoryBookRepository();
        var service = new BookService(repository);
        service.BorrowBook(1);
        // Act
        string result = service.BorrowBook(1);
        // Assert
        Assert.Equal("Книгата вече е заета.", result);
        Assert.True(repository.GetById(1)!.IsBorrowed);
    }

    [Fact]
    public void BorrowBook_WhenBookDoesNotExist_ReturnsMessage()
    {
        // Arrange
        var repository = new InMemoryBookRepository();
        var service = new BookService(repository);
        
        // Act
        string result = service.BorrowBook(999);
        // Assert
        Assert.Equal("Книгата не е намерена.", result);
        
    }

    [Fact]
    public void ReturnBook_WhenBookIsBorrowed_MarksItAsAvailable()
    {
        // Arrange
        var repository = new InMemoryBookRepository();
        var service = new BookService(repository);
        service.BorrowBook(1);
        // Act
        string result = service.ReturnBook(1);
        // Assert
        Assert.Equal("Книгата е върната успешно.", result);
        Assert.False(repository.GetById(1)!.IsBorrowed);
    }
}
