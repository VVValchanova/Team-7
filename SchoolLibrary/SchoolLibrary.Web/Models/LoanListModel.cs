using SchoolLibrary.Data.Models;

namespace SchoolLibrary.Web.Models;

public record LoanListModel(LoanFilter Filter, DateTime Today, IReadOnlyList<Loan> Loans);
