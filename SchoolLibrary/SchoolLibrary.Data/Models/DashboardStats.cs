namespace SchoolLibrary.Data.Models;

public record DashboardStats(
    int BookCount,
    long TotalCopies,
    int ReaderCount,
    int ActiveLoanCount,
    int OverdueLoanCount,
    IReadOnlyList<NameCount> TopBooks,
    IReadOnlyList<NameCount> TopReaders,
    IReadOnlyList<Loan> DueSoonLoans);
