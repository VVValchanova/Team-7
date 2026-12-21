# SchoolLibrary

SchoolLibrary manages a school library's books, genres, readers, and loan history. It stores records in SQL Server and uses Entity Framework Core for database access. The ASP.NET Core MVC web interface uses Bulgarian labels.

## Team

| Contributor | Role |
|---|---|
| IVMetodiev23 | Project coordination and development |
| VVValchanova23 | Backend and business logic |
| LANliliev23 | Frontend and MVC views |

## Run locally

Install the **.NET 9 SDK** and a SQL Server Express or LocalDB instance. The app uses C#, ASP.NET Core MVC 9, EF Core 9, and xUnit 2.9.3. Restore the repository's EF Core CLI from the repository root.

~~~powershell
dotnet tool restore
dotnet ef --version
~~~

The default connection in `SchoolLibrary/SchoolLibrary.Web/appsettings.json` uses the SQL Server Express instance named `SQLEXPRESS`. For LocalDB, the equivalent connection string is shown below. In JSON, write the backslash as two backslashes.

~~~text
Server=(localdb)\MSSQLLocalDB;Database=SchoolLibrary;Trusted_Connection=True;TrustServerCertificate=True
~~~

Apply the existing migration and start the web project from the repository root.

~~~powershell
dotnet ef database update --project SchoolLibrary/SchoolLibrary.Data --startup-project SchoolLibrary/SchoolLibrary.Web
dotnet run --project SchoolLibrary/SchoolLibrary.Web
~~~

Open the address printed by ASP.NET Core. The initial migration creates the schema and sample books, genres, readers, and loans.

## Projects and data

| Project | Responsibility |
|---|---|
| `SchoolLibrary.Data` | EF Core models, repositories, SQL Server configuration, and migrations |
| `SchoolLibrary.Services` | Library rules and operations for books, genres, readers, loans, and dashboard statistics |
| `SchoolLibrary.Web` | ASP.NET Core MVC controllers, form models, and Razor views |
| `SchoolLibrary.Tests` | xUnit tests for loan rules and relational repository behavior |

Each book belongs to one genre. Each loan links one book with one reader. A loan records the checkout date, due date, and optional return date. The number of available copies is the total number of copies minus active loans for that book.

## Lending rules

| Rule | Behavior |
|---|---|
| P1 | The book must have a free copy. |
| P2 | A reader can hold up to three books at a time. |
| P3 | A reader with an overdue loan cannot borrow another book. |
| P4 | A reader cannot hold two copies of the same book concurrently. |
| P5 | A loan is due 14 days after checkout. |
| P6 | Only active loans can be returned. Returning a loan records the return date. |

## Completed stages

- Stages 1–2 set up the MVC solution, SQL Server schema, migration, seed data, and catalog.
- Stages 3–4 add book and genre management, reader registration, and reader loan history.
- Stage 5 applies the lending rules, provides borrowing and returns, and lists active, overdue, and historical loans.
- Stage 6 adds the home dashboard and shareable catalog filters. For example, `/Books?genreId=1&onlyAvailable=true&sort=year`.

## Known issues

- The seed loans use fixed dates. Overdue and due-soon totals change as those dates pass.
- The default connection assumes a local instance named `SQLEXPRESS`. Configure the connection before applying migrations if your SQL Server instance has a different name.

## Tests

~~~powershell
dotnet build SchoolLibrary/SchoolLibrary.sln
dotnet test SchoolLibrary/SchoolLibrary.Tests/SchoolLibrary.Tests.csproj
~~~

The loan-rule tests use fake repositories. The relational tests use a temporary in-memory SQLite database. GitHub Actions runs both and checks the migration, seed data, dashboard, catalog filters, and borrow/return flow against a fresh SQL Server database.

## Project defense

Use a fresh demonstration database. Keep the running app, its database connection in SSMS, and the solution in Rider open.

| Time | Demo |
|---|---|
| 0–2 min | Open the dashboard. Borrow book 10 for reader 4 and return it. Show the availability and active-loan counts changing. |
| 2–5 min | Show P1 with the only copy of book 2 already on loan. Show P3 with reader 2 and a book with free copies, once reader 2's seeded loan is overdue. For P4, try borrowing book 10 twice for reader 4 while copies remain. For P2, add books 4 and 5 for reader 4, then try book 6. Show the 14-day due date for P5 and the return date and disappearing Return action for P6. |
| 5–10 min | Walk through controller-to-service-to-repository calls, scoped dependency injection, the overdue predicate, and the `LoanService.LoanDays` constant. Explain how a reader field reaches the form model, controller, service, entity, and database migration. |

Use this query in SSMS to show the demonstration reader’s loans.

```sql
SELECT b.Title, l.LoanDate, l.DueDate, l.ReturnDate
FROM Loans AS l
JOIN Books AS b ON b.Id = l.BookId
WHERE l.ReaderId = 4
ORDER BY l.DueDate;
```

## Possible improvements

- Remind readers when a due date is approaching.
- Record individual copies with barcodes so their condition and location can be tracked.
