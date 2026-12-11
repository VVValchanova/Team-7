using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SchoolLibrary.Data.Repositories;

namespace SchoolLibrary.Services;

internal static class TransactionalWrite
{
    public static OperationResult Execute(ILoanRepository loans, Func<OperationResult> operation)
    {
        try
        {
            return loans.InTransaction(operation);
        }
        catch (Exception ex) when (ex is DbUpdateConcurrencyException
            or SqlException { Number: 1205 }
            or DbUpdateException { InnerException: SqlException { Number: 1205 } })
        {
            return OperationResult.Fail("Има едновременна промяна на данните. Опитайте отново.");
        }
    }
}
