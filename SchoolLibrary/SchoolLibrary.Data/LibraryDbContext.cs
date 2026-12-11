using Microsoft.EntityFrameworkCore;
using SchoolLibrary.Data.Models;

namespace SchoolLibrary.Data;

public class LibraryDbContext(DbContextOptions<LibraryDbContext> options) : DbContext(options)
{
    public DbSet<Genre> Genres => Set<Genre>();
    public DbSet<Book> Books => Set<Book>();
    public DbSet<Reader> Readers => Set<Reader>();
    public DbSet<Loan> Loans => Set<Loan>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var genres = modelBuilder.Entity<Genre>();
        genres.Property(genre => genre.Name).IsRequired().HasMaxLength(50);
        genres.HasIndex(genre => genre.Name).IsUnique();

        var books = modelBuilder.Entity<Book>();
        books.Property(book => book.Title).IsRequired().HasMaxLength(200);
        books.Property(book => book.Author).IsRequired().HasMaxLength(100);
        books.ToTable(table => table.HasCheckConstraint("CK_Books_TotalCopies", "[TotalCopies] >= 1"));
        books.HasOne(book => book.Genre)
            .WithMany(genre => genre.Books)
            .HasForeignKey(book => book.GenreId)
            .OnDelete(DeleteBehavior.Restrict);

        var readers = modelBuilder.Entity<Reader>();
        readers.Property(reader => reader.FirstName).IsRequired().HasMaxLength(50);
        readers.Property(reader => reader.LastName).IsRequired().HasMaxLength(50);
        readers.Property(reader => reader.Grade).IsRequired().HasMaxLength(5);
        readers.Property(reader => reader.Email).HasMaxLength(256);

        modelBuilder.Entity<Loan>()
            .ToTable(table => table.HasCheckConstraint("CK_Loans_DueDate", "[DueDate] >= [LoanDate]"));

        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Genre>().HasData(
            new Genre { Id = 1, Name = "Класика" },
            new Genre { Id = 2, Name = "Детска литература" },
            new Genre { Id = 3, Name = "Фантастика" },
            new Genre { Id = 4, Name = "Приключенски" });

        modelBuilder.Entity<Book>().HasData(
            new Book { Id = 1, Title = "Под игото", Author = "Иван Вазов", Year = 1894, GenreId = 1, TotalCopies = 3 },
            new Book { Id = 2, Title = "Малкият принц", Author = "Антоан дьо Сент Екзюпери", Year = 1943, GenreId = 2, TotalCopies = 1 },
            new Book { Id = 3, Title = "Пипи Дългото чорапче", Author = "Астрид Линдгрен", Year = 1945, GenreId = 2, TotalCopies = 2 },
            new Book { Id = 4, Title = "Тютюн", Author = "Димитър Димов", Year = 1951, GenreId = 1, TotalCopies = 2 },
            new Book { Id = 5, Title = "Железният светилник", Author = "Димитър Талев", Year = 1952, GenreId = 1, TotalCopies = 3 },
            new Book { Id = 6, Title = "Фаренхайт 451", Author = "Рей Бредбъри", Year = 1953, GenreId = 3, TotalCopies = 2 },
            new Book { Id = 7, Title = "Дюн", Author = "Франк Хърбърт", Year = 1965, GenreId = 3, TotalCopies = 2 },
            new Book { Id = 8, Title = "Островът на съкровищата", Author = "Робърт Луис Стивънсън", Year = 1883, GenreId = 4, TotalCopies = 2 },
            new Book { Id = 9, Title = "Приключенията на Том Сойер", Author = "Марк Твен", Year = 1876, GenreId = 4, TotalCopies = 1 },
            new Book { Id = 10, Title = "Мечо Пух", Author = "Алън Александър Милн", Year = 1926, GenreId = 2, TotalCopies = 3 });

        modelBuilder.Entity<Reader>().HasData(
            new Reader { Id = 1, FirstName = "Мария", LastName = "Иванова", Grade = "11А" },
            new Reader { Id = 2, FirstName = "Петър", LastName = "Георгиев", Grade = "11А" },
            new Reader { Id = 3, FirstName = "Никола", LastName = "Колев", Grade = "10Б" },
            new Reader { Id = 4, FirstName = "Анна", LastName = "Димитрова", Grade = "10Б" },
            new Reader { Id = 5, FirstName = "Елена", LastName = "Стоянова", Grade = "12А" });

        modelBuilder.Entity<Loan>().HasData(
            new Loan { Id = 1, BookId = 1, ReaderId = 1, LoanDate = new DateTime(2026, 12, 10), DueDate = new DateTime(2026, 12, 24) },
            new Loan { Id = 2, BookId = 2, ReaderId = 2, LoanDate = new DateTime(2026, 11, 23), DueDate = new DateTime(2026, 12, 7) },
            new Loan
            {
                Id = 3, BookId = 3, ReaderId = 3,
                LoanDate = new DateTime(2026, 11, 25), DueDate = new DateTime(2026, 12, 9),
                ReturnDate = new DateTime(2026, 12, 3)
            });
    }
}
