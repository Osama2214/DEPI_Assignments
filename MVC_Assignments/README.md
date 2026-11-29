# MVC Assignments - Library System

This project is an ASP.NET Core MVC application for managing a library system.
It follows the 3-tier (3-layer) architecture and uses Entity Framework Core Code First.
The same project is updated with the new topics covered in each MVC session.

## Architecture

```text
Presentation Layer (Library.PL)    ASP.NET Core MVC - Controllers and Views
        │
Business Logic Layer (Library.BLL) Repositories, Unit of Work, and Services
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

## Session Two Features

- Service layer in `Library.BLL/Services` that depends only on `IUnitOfWork`.
- The Unit of Work keeps `SaveChangesAsync` in one place and stops repositories
  from depending on each other.
- `AuthorService` with get all, get by id, create, update, and delete.
- `Result<T>` returns either the data or an error message, such as
  `Author is not found.`
- `PaginatedList<T>` with `PageIndex`, `TotalPages`, `TotalCount`,
  `HasPreviousPage`, and `HasNextPage`. Invalid page values are changed to `1`.
- `IAuthorService` registered as a scoped service in `AddServices`.

## Session Three Features

- `AuthorsController` that uses `IAuthorService` through dependency injection.
- Authors pages:
  - `Index` lists authors, 10 per page, with Previous and Next buttons.
  - `Create` adds an author. It uses validation attributes and an anti-forgery token.
  - `Details` shows one author. A missing id returns `400`, and an unknown id returns `404`.
- Strongly typed views using `PaginatedList<Author>` and `Author`.
- `_ButtonsPartial` partial view for the Details, Edit, and Delete buttons.
- Validation messages next to each field, with client-side validation scripts.
- Custom error pages:
  - `UseStatusCodePagesWithReExecute` shows the `NotFound` page for 404 errors.
  - `UseExceptionHandler` shows the `InternalServerError` page for unhandled errors
    outside Development.
- Global usings for `Library.BLL.Models` and `Library.DAL.Models`.
- Font Awesome icons and an Authors link in the navigation bar.
- `UseStaticWebAssets` keeps CSS and scripts working when the project runs
  with `dotnet run` outside the Development environment.

## Session Four Features

- `Edit` page for authors:
  - `GET` loads the author into the form.
  - `POST` checks that the route id matches the form id, validates the data,
    and saves only the author's name and birth date.
  - An unknown id returns `404`.
- `Delete` confirmation page for authors:
  - `GET` shows the author's data.
  - `POST` uses `ActionName("Delete")` and deletes the author.
  - An author who still has books is not deleted, and the page shows
    `This author cannot be deleted because they have books.`
- `BookRepository.AnyByAuthorIdAsync` checks whether an author has books.
- Every POST action uses an anti-forgery token.
- Validation messages appear next to each field on the Create and Edit pages.

The Authors pages now cover the full CRUD flow: Index, Create, Details, Edit, and Delete.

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
│   ├── Interfaces/
│   ├── Models/
│   └── Services/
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
