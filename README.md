# E-commerce MVC

ASP.NET Core MVC (.NET 10) with EF Core, built step by step across the course sessions.
Domain: **categories** and the **products** inside them.

## Session 1: MVC fundamentals

- Controllers, Razor views and tag helpers (`asp-for`, `asp-action`, `asp-validation-for`)
- Full CRUD screens for **Categories** and **Products** (list, details, create, edit, delete with confirmation)
- Model binding and validation with data annotations (server side + jQuery unobtrusive validation)
- `TempData` success/error alerts shown in the shared layout, post/redirect/get after every write
- Anti-forgery tokens on every POST
- EF Core + SQLite, async everywhere

### Run

```bash
cd src/EcommerceMvc.PL
dotnet run --urls http://localhost:5206
```

## Session 2: Three-layer architecture, repositories and services

The solution is now split into three projects:

| Project | Responsibility |
|---|---|
| `EcommerceMvc.DAL` | Entities, `AppDbContext`, migrations, seeding, **repositories** (`IGenericRepository<T>`, category/product repositories) and the **Unit of Work** |
| `EcommerceMvc.BLL` | Business rules in **services** (`ICategoryService`, `IProductService`), e.g. unique category names, no deleting a category that still has products |
| `EcommerceMvc.PL` | Presentation: controllers, views, `Program.cs` |

Dependencies point one way: `PL -> BLL -> DAL`. Controllers never touch `DbContext`; each layer registers itself
with `AddDataAccess()` / `AddBusinessLogic()`.

Also new: real EF Core migrations (applied on startup) and first-run demo data.

## Session 3: View models, validation, partial views and file upload

- **View models** (`PL/ViewModels`): the screens bind to `CategoryViewModel` / `ProductViewModel`, never to entities.
  Validation attributes and friendly messages moved there; the entities are plain classes and the database rules
  (lengths, unique index, precision) are configured with the Fluent API in `AppDbContext`.
- **Mapping** (`PL/Mapping/MappingExtensions`): `ToViewModel()` / `ToEntity()` extension methods.
- **Partial view**: `Products/_ProductForm.cshtml` is shared by Create and Edit.
- **Picture upload** for products (`Product.ImagePath`, migration `AddProductImage`):
  - `[AllowedImage]` custom validation attribute: `.jpg/.jpeg/.png/.webp`, max 2 MB
  - `ImageStorage` checks the file's first bytes (so a text file renamed `.png` is refused), saves it under a random
    name in `wwwroot/uploads/products`, replaces the old picture on edit and deletes it with the product
  - forms use `enctype="multipart/form-data"`

## Session 4: Pagination, search/sort, Result pattern, error pages and soft delete

- **Product list**: search (name/description), filter by category, sort (name / price / newest) and **pagination**
  (8 per page). The filter is kept when you change page or sort, and asking for a page past the end redirects to the last
  one. Query is built in `ProductRepository.GetPagedAsync` (stable ordering with `Id` as tie-breaker);
  `PaginatedList<T>` and `_Pagination.cshtml` do the rest.
- **Result pattern** (`BLL/Models/Result`): services return `Result` / `Result<T>` (success or an error with a kind and the
  field it belongs to) instead of bools, so controllers just show the message.
- **Error pages**: `UseExceptionHandler` + `UseStatusCodePagesWithReExecute` show a friendly 500 page (no stack trace in
  production) and a 404 page. `/Home/Crash` exists only when `Diagnostics:CrashEndpoint=true`, to let you see the 500 page.
- **Soft delete + audit** (`BaseEntity`): deleting a category/product sets `IsDeleted`, global query filters hide those rows,
  `CreatedAt` / `ModifiedAt` are stamped in `AppDbContext.SaveChanges`, and the unique category-name index only covers
  rows that are not deleted. Services load the stored row and copy only the editable fields, so audit data is never overwritten.
