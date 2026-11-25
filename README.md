<div align="center">

![SchoolLibrary — from console to web](assets/schoollibrary-banner.gif)

# SchoolLibrary

**A school library management application built with C# and ASP.NET Core MVC.**

From a console-based catalogue to an interactive web application — with the same business logic, a clean layered architecture, and a simple browser interface.

![C#](https://img.shields.io/badge/C%23-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-6D45CE?style=for-the-badge&logo=dotnet&logoColor=white)
![MVC](https://img.shields.io/badge/Architecture-MVC-2563EB?style=for-the-badge)
![Razor](https://img.shields.io/badge/Views-Razor-0891B2?style=for-the-badge)
![In Memory](https://img.shields.io/badge/Storage-In%20Memory-059669?style=for-the-badge)

[Overview](#overview) · [Features](#features) · [Architecture](#architecture) · [Getting started](#getting-started) · [Demo](#demo) · [Testing](#testing) · [Team](#team-members)

</div>

---

## Overview

SchoolLibrary provides a simple way to manage a school's book catalogue. The project demonstrates how an existing console application can be migrated to **ASP.NET Core MVC** without rewriting its model, repository or business logic.

The original console menu is replaced by a web controller and Razor views. Users can view the catalogue, borrow available books and return borrowed books directly in their browser.

## Features

| Feature | Description |
| :--- | :--- |
| 📚 Book catalogue | Display book ID, title, author and availability. |
| 📖 Borrow a book | Borrow an available book through the web interface. |
| ↩️ Return a book | Return a book that is currently borrowed. |
| 🛡️ Business rules | Prevent invalid borrowing and returning operations. |
| 💬 Feedback | Display operation messages using `TempData`. |
| 🎨 Dynamic interface | Show the appropriate action and status for each book. |
| 🔒 Request validation | Validate anti-forgery tokens on state-changing POST requests. |

The web interface uses Bulgarian labels: **Налична**, **Заета**, **Заеми**, and **Върни**.

## Architecture

The application separates presentation, business logic and data access. The MVC presentation layer communicates with the existing service rather than accessing the repository directly.

```text
                   BROWSER
                      │
                 HTTP GET / POST
                      │
                      ▼
          ┌────────────────────────┐
          │   PRESENTATION LAYER   │
          │  BooksController       │
          │  Razor Views (.cshtml) │
          └───────────┬────────────┘
                      │
                      ▼
          ┌────────────────────────┐
          │     BUSINESS LAYER     │
          │      BookService       │
          └───────────┬────────────┘
                      │
                      ▼
          ┌────────────────────────┐
          │       DATA LAYER       │
          │    IBookRepository     │
          │ InMemoryBookRepository │
          │         Book           │
          └────────────────────────┘
```

| Component | Responsibility |
| :--- | :--- |
| `Book` | Represents a book and its borrowing status. |
| `IBookRepository` | Defines the contract for data access. |
| `InMemoryBookRepository` | Stores books in memory. |
| `BookService` | Applies borrowing and returning rules. |
| `BooksController` | Handles HTTP requests and calls the service. |
| Razor views | Render the catalogue and actions as HTML. |

### Project structure

Illustrative structure based on the assignment. The exact UI project name and folder layout may differ in the repository.

```text
SchoolLibrary/
├── ClassLibrary/                    # Existing class library
│   ├── Data/
│   │   ├── Model/
│   │   │   └── Book.cs
│   │   └── Repositories/
│   │       ├── IBookRepository.cs
│   │       └── InMemoryBookRepository.cs
│   └── Services/
│       └── BookService.cs
├── SchoolLibrary.UI/               # Web presentation layer
│   ├── Controllers/
│   │   └── BooksController.cs
│   ├── Views/
│   │   ├── Books/
│   │   │   └── Index.cshtml
│   │   ├── Shared/
│   │   │   └── _Layout.cshtml
│   │   ├── _ViewImports.cshtml
│   │   └── _ViewStart.cshtml
│   └── Program.cs
├── assets/
│   └── schoollibrary-banner.gif
└── README.md
```

## From console to web

| Console application | ASP.NET Core MVC application |
| :--- | :--- |
| `Microsoft.NET.Sdk` | `Microsoft.NET.Sdk.Web` |
| Console menu | Controller actions |
| `Console.WriteLine()` | Razor views and HTML |
| Manual dependency creation | Dependency Injection |
| Keyboard input | HTTP requests and forms |
| Console messages | `TempData` feedback |

The application registers the repository and service as singletons so the in-memory catalogue is preserved between requests while the server is running.

```csharp
builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<IBookRepository, InMemoryBookRepository>();
builder.Services.AddSingleton(sp =>
    new BookService(sp.GetRequiredService<IBookRepository>()));
```

## Getting started

### Requirements

- .NET SDK matching the target framework in the project's `.csproj` file
- JetBrains Rider, Visual Studio, or a terminal with the .NET CLI
- A web browser

### Run locally

Open the solution in your IDE or open a terminal in the folder containing the **web UI project's `.csproj`** file.

```bash
dotnet restore
dotnet build
dotnet run
```

When the server starts, the terminal displays an address similar to:

```text
Now listening on: http://localhost:5000
```

Open the actual address printed in your terminal. Stop the server with `Ctrl+C`.

<details>
<summary><strong>Run using JetBrains Rider</strong></summary>

1. Open the solution in Rider.
2. Select the web UI project as the run configuration.
3. Press the green Run button.
4. Open the localhost address shown in the Run window.

</details>

## Demo

| HTTP method | Route | Action |
| :--- | :--- | :--- |
| `GET` | `/` or `/Books/Index` | Display the catalogue. |
| `POST` | `/Books/Borrow/{id}` | Borrow the selected book. |
| `POST` | `/Books/Return/{id}` | Return the selected book. |

Try the following workflow in the browser:

1. Open the catalogue and find an available book.
2. Click **Заеми** to borrow it.
3. Confirm the status changes from **Налична** to **Заета**.
4. Click **Върни** and confirm the book becomes available again.

Each POST action redirects back to the catalogue and displays the service's feedback message.

## Testing

The business rules can be tested independently of the web interface. If the existing xUnit test project is included in the solution, run the tests from the solution directory:

```bash
dotnet test
```

Suggested test scenarios:

| Scenario | Expected result |
| :--- | :--- |
| Borrow an available book | Operation succeeds. |
| Borrow an already borrowed book | Operation is rejected. |
| Return a borrowed book | Operation succeeds. |
| Return a book that is not borrowed | Operation is rejected. |
| Use an unknown book ID | Appropriate error message is returned. |

## Team members

<div align="center">

![Team](https://img.shields.io/badge/SchoolLibrary-Development%20Team-6D45CE?style=for-the-badge&logo=dotnet&logoColor=white)

</div>

<!-- Replace the sample names and profile URLs with your actual team details. Add or remove rows as needed. Assign the roles according to the actual contributions. -->

| Team member | Role | Profile |
| :--- | :--- | :--- |
| **Member 1** | Project coordination & development | [IVMetodiev23](IVMetodiev23) |
| **Member 2** | Backend & business logic | [VVValchanova23](VVValchanova) |
| **Member 3** | Frontend & MVC views | [LANliliev23](LANiliev23@codingburgas.bg) |


<div align="center">

*Built together. Designed to learn. Developed with C#.*

</div>

## Storage and limitations

The application uses an **in-memory repository**, not a database. Borrowing status is retained between requests while the server is running, but changes are lost when the application restarts. This project demonstrates MVC and separation of concerns; it is not intended as a production-ready library system.

---

<div align="center">

**SchoolLibrary** · C# · ASP.NET Core MVC

*One business logic layer. A new way to interact with it.*

</div>
