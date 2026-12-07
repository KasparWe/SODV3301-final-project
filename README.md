# Library Management System (SODV3201 Final Project)

ASP.NET Core MVC (.NET 10) app for library staff: manage books and students, lend and return books, track due dates and overdue loans, and manage users and roles. It continues the A1/A2 Library Management System.

## Run locally

```bash
dotnet tool restore
dotnet run
```

Open the URL printed in the terminal (http://localhost:5180). On startup the app applies the EF Core migrations to `library.db` (SQLite) and seeds roles, accounts and sample data. Delete `library.db` to start over.

### Test accounts (Development only, from `appsettings.Development.json`)

| Role | Email | Password |
|---|---|---|
| Admin | admin@library.test | Admin#2026 |
| Librarian | librarian@library.test | Librarian#2026 |
| Member | ava.chen@example.com | Member#2026 |

These are fictional test values. Production does not load this file (see Deploy).

## How the course requirements are met

| Requirement | Where |
|---|---|
| MVC actions and routes | `Controllers/*`; default route `{controller=Home}/{action=Index}/{id?}`; query-string filter `/Borrowings?filter=overdue`; attribute route `Home/StatusCode/{code:int}` |
| View models | `ViewModels/`: `DashboardViewModel`, `BookDetailsViewModel`, `StudentDetailsViewModel`, `BorrowViewModel`, `BookListItem`, `BorrowingRow` (+ `ToRows()` query helper), account/profile view models |
| OOP database with EF Core | `Models/EntityBase` (abstract base class with `Id`) → `Book`, `Student`, `Borrowing`; navigation properties; `ApplicationUser : IdentityUser`; `Data/LibraryDbContext : IdentityDbContext`; unique index on student number; `Restrict` deletes; `Migrations/`; `Data/DbSeeder` |
| Razor views to add and edit | Books, Students (shared `_Form` partials), Lend a book, Profile, Users |
| Data Annotations and server-side validation | `[Required]`, `[StringLength]`, `[Range]`, `[EmailAddress]`, `[RegularExpression]`, `[Compare]`, `[Phone]`; every POST checks `ModelState.IsValid` |
| Server vs client validation | Client: the annotations become `data-val-*` attributes checked by jQuery Validation (`_ValidationScriptsPartial`), so the form is not sent. Server only: `Validation/NotInFutureAttribute` (try Year = 2099: it passes in the browser, then the server rejects it), duplicate student number, "book already on loan" |
| CSRF | Form tag helpers add the anti-forgery token, and every `[HttpPost]` has `[ValidateAntiForgeryToken]`. A POST without the token gets 400 |
| jQuery DataTables | Books, Students, Borrowings and Users lists (`data-table` class, set up in `wwwroot/js/site.js`) |
| Debugging and error handling | `UseExceptionHandler("/Home/Error")` + `UseStatusCodePagesWithReExecute` (friendly 404/403/500 pages), `ILogger` logging (the exception is logged in `Home/Error`), developer exception page in Development. See "Bugs found and fixed" below |
| Login and authentication | ASP.NET Core Identity with a custom `AccountController` (login, register, logout, lockout after 5 failures) |
| Authorization and roles | Admin / Librarian / Member. `[Authorize]`, `[Authorize(Roles = ...)]` (`Models/Roles.cs`); menus and buttons hidden by role |
| Third-party authentication | Google (`AccountController.ExternalLogin` / `ExternalLoginCallback`). Only turned on when the keys are configured |
| User data and profiles | `ApplicationUser.FullName`; Profile page (edit name/phone, change or set password, "My Loans"); Admin Users page (change role, delete user) |
| Navigation, layout, responsiveness | Bootstrap 5 layout, collapsing navbar, links shown by role, dashboard, success/error alerts |
| BootBox | Delete book/student/user and Return book forms have the `confirm-form` class; `site.js` shows `bootbox.confirm` before the (CSRF-protected) form is posted |
| Deployment | `Dockerfile` + Render, see below |

## Deploy to Render (follows Lesson 3.4)

1. Create a **private** GitHub repository (no README/.gitignore) and push this folder (the one containing the `.csproj`):
   ```bash
   git init
   git add .
   git status
   git commit -m "Library Management System final project"
   git branch -M main
   git remote add origin https://github.com/YOUR-USERNAME/library-management-system.git
   git push -u origin main
   ```
   Check on GitHub that `Controllers`, `Models`, `Views`, `wwwroot`, `Migrations`, `Dockerfile` and the `.csproj` are there, and that no `.db` file is.
2. Render → **New → Web Service** → connect the repo. Language **Docker**, branch `main`, Dockerfile path `./Dockerfile`, instance type **Free**, Auto-Deploy **On Commit**.
3. **Environment** variables:
   | Key | Value |
   |---|---|
   | `Seed__Users__0__Password` | a password for `admin@library.test` (8+ chars, upper, lower, digit). Without it no admin account is created |
   | `Seed__Users__1__Email` / `__FullName` / `__Role` / `__Password` | optional: a Librarian demo account (`Role` = `Librarian`) |
   | `Authentication__Google__ClientId` | optional, for Google login |
   | `Authentication__Google__ClientSecret` | optional, for Google login |
4. Deploy, wait for "live", and open `https://<name>.onrender.com`.

Notes:
- **SQLite data is temporary on Render's free tier**: it is lost on restart, sleep (after 15 min idle) or redeploy. The app recreates the tables and sample data at startup, and users have to log in again.
- The first visit after sleeping takes about a minute. Open the site before recording the video and before submitting.
- HTTPS redirection is on only in Development; Render handles HTTPS at its proxy. `X-Forwarded-*` headers are trusted only when `RENDER=true` (Render sets this), so Google receives an `https://` callback URL.

## Google login setup

1. Google Cloud Console → APIs & Services → Credentials → **Create OAuth client ID** (Web application).
2. Authorized redirect URIs: `http://localhost:5180/signin-google` and `https://<name>.onrender.com/signin-google`.
3. Locally, keep the keys out of Git with user-secrets:
   ```bash
   dotnet user-secrets init
   dotnet user-secrets set "Authentication:Google:ClientId" "<client id>"
   dotnet user-secrets set "Authentication:Google:ClientSecret" "<client secret>"
   ```
4. On Render, set the two `Authentication__Google__...` environment variables.

The "Continue with Google" button appears once the keys are set. A first Google login creates a Member account, or links to an existing account with the same email.

## Bugs found and fixed (for the debugging part of the video)

1. **Dashboard 500 error.** `InvalidOperationException: The LINQ expression ... could not be translated`. An earlier "books by genre" query sorted by a property of the result after `Select`, and EF Core cannot turn that into SQL. Fix: sort before projecting (`OrderByDescending(g => g.Count())`, then `Select`). Found with the developer exception page and the console log. The genre section was later removed to keep the dashboard simple.
2. **`dotnet ef migrations add` timed out** ("Unable to resolve service for type DbContextOptions"). The tool could not start the app host. Fix: `Data/DesignTimeDbContextFactory.cs` gives the EF tools their own way to create the DbContext.
3. **Container crashed on start** (`UnauthorizedAccessException: Access to the path '/app/appsettings.json' is denied`). The first Dockerfile ran as a non-root user that could not read the copied files. Fix: use the Lesson 3.4 Dockerfile layout.
4. Carried over from A2: deleting a book or student with loan history would break the foreign keys. Now a record that is on loan cannot be deleted, and deleting one with returned loans also removes that history (FKs use `DeleteBehavior.Restrict`).

## Video outline (about 8 minutes)

1. Home page while logged out → Register (shows Member role) → Log out → Log in as Admin (and with Google if set up).
2. Dashboard: counts, overdue books, recent loans.
3. Books: DataTables search/sort/paging → Add a book: empty form (client-side errors, no request sent), Year 2099 (server-side error) → save → edit → details and loan history.
4. Students: duplicate student number (server-side) → student details → Lend a book → Return with the BootBox dialog → overdue filter.
5. Delete with the BootBox dialog; deleting a book that is on loan is blocked.
6. Roles: Librarian (no delete, no Users page; a direct URL gives Access denied); Member (catalogue + My loans only); Admin changes a user's role.
7. Profile: edit name/phone, change password.
8. Mobile width in Chrome DevTools (collapsed menu).
9. The deployed Render URL.
10. Code tour: `Program.cs` → `LibraryDbContext` + models → `BorrowingsController` → a view model + a view → `site.js` (DataTables + BootBox) → `NotInFutureAttribute` → the bugs above.
