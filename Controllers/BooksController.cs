using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Controllers;

[Authorize]
public class BooksController : Controller
{
    private readonly LibraryDbContext _db;

    public BooksController(LibraryDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var books = await _db.Books
            .OrderBy(b => b.Title)
            .Select(b => new BookListItem
            {
                Id = b.Id,
                Title = b.Title,
                Author = b.Author,
                Genre = b.Genre,
                Year = b.Year,
                IsAvailable = !b.Borrowings.Any(x => x.ReturnedOn == null),
            })
            .ToListAsync();
        return View(books);
    }

    public async Task<IActionResult> Details(int id)
    {
        var book = await _db.Books.FindAsync(id);
        if (book == null) return NotFound();

        var history = await _db.Borrowings
            .Where(b => b.BookId == id)
            .OrderByDescending(b => b.BorrowedOn)
            .ToRows()
            .ToListAsync();

        return View(new BookDetailsViewModel
        {
            Book = book,
            CurrentLoan = history.FirstOrDefault(h => !h.IsReturned),
            History = history,
        });
    }

    [Authorize(Roles = Roles.Staff)]
    public IActionResult Create()
    {
        return View(new Book { Year = DateTime.Today.Year });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roles.Staff)]
    public async Task<IActionResult> Create([Bind("Title,Author,Genre,Year,Isbn")] Book book)
    {
        if (!ModelState.IsValid) return View(book);

        _db.Books.Add(book);
        await _db.SaveChangesAsync();
        TempData["Message"] = $"Added \"{book.Title}\".";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = Roles.Staff)]
    public async Task<IActionResult> Edit(int id)
    {
        var book = await _db.Books.FindAsync(id);
        if (book == null) return NotFound();
        return View(book);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roles.Staff)]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Author,Genre,Year,Isbn")] Book book)
    {
        if (id != book.Id) return BadRequest();
        if (!ModelState.IsValid) return View(book);

        var existing = await _db.Books.FindAsync(id);
        if (existing == null) return NotFound();

        existing.Title = book.Title;
        existing.Author = book.Author;
        existing.Genre = book.Genre;
        existing.Year = book.Year;
        existing.Isbn = book.Isbn;
        await _db.SaveChangesAsync();

        TempData["Message"] = $"Updated \"{existing.Title}\".";
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Delete(int id)
    {
        var book = await _db.Books.Include(b => b.Borrowings).FirstOrDefaultAsync(b => b.Id == id);
        if (book == null) return NotFound();

        if (book.Borrowings.Any(b => !b.IsReturned))
        {
            TempData["Error"] = $"\"{book.Title}\" is on loan and cannot be deleted until it is returned.";
            return RedirectToAction(nameof(Index));
        }

        _db.Borrowings.RemoveRange(book.Borrowings);
        _db.Books.Remove(book);
        await _db.SaveChangesAsync();
        TempData["Message"] = $"Deleted \"{book.Title}\".";
        return RedirectToAction(nameof(Index));
    }
}
