# MVC Assignments - Library System

This project is an ASP.NET Core MVC application for managing a library system.
It follows the 3-tier (3-layer) architecture and uses Entity Framework Core Code First.
The same project is updated with the new topics covered in each MVC session.

## Architecture

```text
Presentation Layer (Library.PL)    ASP.NET Core MVC - Controllers and Views
        │
Business Logic Layer (Library.BLL) Repositories and Unit of Work
        │
Data Access Layer (Library.DAL)    Models, DbContext, Configurations, Migrations
        │  DbContext
Database (SQL Server LocalDB)
```

- `Library.PL` references `Library.BLL`.
- `Library.BLL` references `Library.DAL`.

## Entities

- `Author`
- `Book`
- `Borrower`
- `Loan`
- `ApplicationUser` (ASP.NET Core Identity user)

## Relationships

- One Author has many Books.
- Books and Borrowers have a many-to-many relationship through Loan.

Loan uses `BookId` and `BorrowerId` as a composite key.

## Session One Features

- Solution split into three projects: `Library.PL`, `Library.BLL`, and `Library.DAL`.
- `BaseEntity` with soft delete and audit fields.
- `LibraryDbContext` inherits from `IdentityDbContext<ApplicationUser>`,
  so the Identity tables and the library tables live in one database.
- Entity configurations in separate classes, with global query filters for soft delete.
- Generic Repository for CRUD operations, including composite keys.
- A repository for each entity: Authors, Books, Borrowers, and Loans.
- Unit of Work with lazy-loaded repositories and one `SaveChangesAsync` call.
- Services registered through the `AddServices` extension method.
- Initial Code First migration stored in `Library.DAL/Data/Migrations`.

## Technologies

- ASP.NET Core MVC
- .NET 10
- Entity Framework Core 10
- ASP.NET Core Identity
- SQL Server LocalDB

## Project Structure

```text
MVC_Assignments/
├── Library.DAL/
│   ├── Data/
│   │   ├── Configurations/
│   │   └── Migrations/
│   └── Models/
├── Library.BLL/
│   ├── Implementations/
│   └── Interfaces/
└── Library.PL/
    ├── Controllers/
    ├── Extensions/
    ├── Models/
    ├── Views/
    └── wwwroot/
```

## Run the Project

```powershell
dotnet tool restore
dotnet ef database update --project Library.DAL --startup-project Library.PL
dotnet run --project Library.PL
```

The application uses the `LibraryMvcDb` database on SQL Server LocalDB.
Change `DefaultConnection` in `Library.PL/appsettings.json` to use another server.
