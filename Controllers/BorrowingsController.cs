using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Controllers;

[Authorize(Roles = Roles.Staff)]
public class BorrowingsController : Controller
{
    private readonly LibraryDbContext _db;
    private readonly ILogger<BorrowingsController> _logger;

    public BorrowingsController(LibraryDbContext db, ILogger<BorrowingsController> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<IActionResult> Index(string? filter)
    {
        var today = DateTime.Today;
        var query = _db.Borrowings.AsQueryable();
        query = filter switch
        {
            "active" => query.Where(b => b.ReturnedOn == null),
            "overdue" => query.Where(b => b.ReturnedOn == null && b.DueDate < today),
            _ => query,
        };
        ViewData["Filter"] = filter ?? "all";

        var rows = await query
            .OrderByDescending(b => b.BorrowedOn)
            .ThenByDescending(b => b.Id)
            .ToRows()
            .ToListAsync();
        return View(rows);
    }

    public async Task<IActionResult> Borrow(int? bookId, int? studentId)
    {
        var model = new BorrowViewModel { BookId = bookId, StudentId = studentId };
        return View(await BuildViewModelAsync(model));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Borrow(BorrowViewModel model)
    {
        if (model.BookId.HasValue && await IsOnLoanAsync(model.BookId.Value))
        {
            ModelState.AddModelError(nameof(BorrowViewModel.BookId), "That book is already on loan.");
        }
        if (model.BookId.HasValue && !await _db.Books.AnyAsync(b => b.Id == model.BookId))
        {
            ModelState.AddModelError(nameof(BorrowViewModel.BookId), "That book does not exist.");
        }
        if (model.StudentId.HasValue && !await _db.Students.AnyAsync(s => s.Id == model.StudentId))
        {
            ModelState.AddModelError(nameof(BorrowViewModel.StudentId), "That student does not exist.");
        }

        if (!ModelState.IsValid) return View(await BuildViewModelAsync(model));

        var today = DateTime.Today;
        var borrowing = new Borrowing
        {
            BookId = model.BookId!.Value,
            StudentId = model.StudentId!.Value,
            BorrowedOn = today,
            DueDate = today.AddDays(model.LoanDays),
        };
        _db.Borrowings.Add(borrowing);
        await _db.SaveChangesAsync();
        _logger.LogInformation("Book {BookId} borrowed by student {StudentId}", borrowing.BookId, borrowing.StudentId);

        TempData["Message"] = $"Book borrowed. Due back {borrowing.DueDate:yyyy-MM-dd}.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Return(int id, string? returnUrl)
    {
        var borrowing = await _db.Borrowings.Include(b => b.Book).FirstOrDefaultAsync(b => b.Id == id);
        if (borrowing == null) return NotFound();

        if (!borrowing.IsReturned)
        {
            borrowing.ReturnedOn = DateTime.Today;
            await _db.SaveChangesAsync();
            TempData["Message"] = $"\"{borrowing.Book.Title}\" returned.";
        }

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return LocalRedirect(returnUrl);
        }
        return RedirectToAction(nameof(Index));
    }

    private Task<bool> IsOnLoanAsync(int bookId) =>
        _db.Borrowings.AnyAsync(b => b.BookId == bookId && b.ReturnedOn == null);

    private async Task<BorrowViewModel> BuildViewModelAsync(BorrowViewModel model)
    {
        model.Books = await _db.Books
            .Where(b => !b.Borrowings.Any(x => x.ReturnedOn == null))
            .OrderBy(b => b.Title)
            .Select(b => new SelectListItem(b.Title + " (" + b.Author + ")", b.Id.ToString()))
            .ToListAsync();
        model.Students = await _db.Students
            .OrderBy(s => s.LastName).ThenBy(s => s.FirstName)
            .Select(s => new SelectListItem(s.FirstName + " " + s.LastName + " (" + s.StudentNumber + ")", s.Id.ToString()))
            .ToListAsync();
        return model;
    }
}
