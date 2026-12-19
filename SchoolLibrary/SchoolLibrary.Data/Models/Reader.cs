namespace SchoolLibrary.Data.Models;

public class Reader
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Grade { get; set; } = string.Empty;
    public string? Email { get; set; }
    public List<Loan> Loans { get; set; } = [];
    public string FullName => $"{FirstName} {LastName}";
}
