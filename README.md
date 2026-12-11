# SchoolLibrary

SchoolLibrary manages a school library's books, genres, readers, and loan history. It stores records in SQL Server and uses Entity Framework Core for database access. The ASP.NET Core MVC web interface uses Bulgarian labels.

## Team

| Contributor | Role |
|---|---|
| IVMetodiev23 | Project coordination and development |
| VVValchanova23 | Backend and business logic |
| LANliliev23 | Frontend and MVC views |

## Run locally

Install the **.NET 9 SDK** and a SQL Server Express or LocalDB instance. From the repository root, install the EF Core CLI if needed.

~~~powershell
dotnet tool install --global dotnet-ef --version "9.*"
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

## Backend status

- The catalog, book and genre forms, reader register, and reader history are implemented.
- The catalog accepts `search`, `genreId`, `onlyAvailable`, and `sort` as GET query parameters. For example, `/Books?genreId=1&onlyAvailable=true&sort=year`.
- Lending rules, loan filters, and dashboard queries are available through services. The loan screens, complete catalog filter form, and dashboard view are frontend work.

## Tests

~~~powershell
dotnet build SchoolLibrary/SchoolLibrary.sln
dotnet test SchoolLibrary/SchoolLibrary.Tests/SchoolLibrary.Tests.csproj
~~~

The loan-rule tests use fake repositories. The relational tests use a temporary in-memory SQLite database. GitHub Actions runs the tests for pushes to `backend`. On this Windows machine, Application Control has blocked loading compiled project assemblies.

## Possible improvements

- Remind readers when a due date is approaching.
- Record individual copies with barcodes so their condition and location can be tracked.
