# BA Publications

This is my Publication Management System project for the BA Publications assignment. It's built with ASP.NET Core Razor Pages and Entity Framework Core, and it uses the Generic Repository pattern plus a Service layer like the assignment asked for.

## How it's structured

Razor Pages -> Services -> Generic Repository -> DbContext (EF Core / SQLite)

- The Razor Pages (in `Pages/Publications`) don't talk to the database directly. They just call the services and handle showing the page.
- The Services (`PublicationService.cs` and `CategoryService.cs`) do all the actual work - validation, searching, and saving the uploaded files.
- The Generic Repository (`IRepository<T>` / `Repository<T>`) is just one repository class that works for any entity type, so I didn't have to write a separate repository for Category and one for Publication.
- EF Core talks to a SQLite database through `ApplicationDbContext`.

## Models

- **Category**: Id, Name, Description, and a list of Publications (one-to-many, one category can have many publications)
- **Publication**: Id, Title, Author, Description, PublicationDate, ISBN, Publisher, CategoryId (foreign key), CoverImagePath, FilePath, FileName, CreatedAt, UpdatedAt

## Pages

- **Index** - shows all publications as cards, has a search box (title/author/description/publisher/ISBN) and a category dropdown filter
- **Create** - form to add a new publication, pick a category from a dropdown, and optionally upload a cover image and a file
- **Details** - shows everything about one publication
- **Edit** - lets you change the info and replace or remove the cover/file
- **Delete** - asks for confirmation before deleting, and also deletes the uploaded files from disk

