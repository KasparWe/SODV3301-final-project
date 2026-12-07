using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Controllers;

[Authorize(Roles = Roles.Staff)]
public class StudentsController : Controller
{
    private readonly LibraryDbContext _db;

    public StudentsController(LibraryDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var students = await _db.Students
            .Include(s => s.Borrowings)
            .OrderBy(s => s.LastName).ThenBy(s => s.FirstName)
            .ToListAsync();
        return View(students);
    }

    public async Task<IActionResult> Details(int id)
    {
        var student = await _db.Students.FindAsync(id);
        if (student == null) return NotFound();

        var loans = await _db.Borrowings
            .Where(b => b.StudentId == id)
            .OrderByDescending(b => b.BorrowedOn)
            .ToRows()
            .ToListAsync();

        return View(new StudentDetailsViewModel { Student = student, Loans = loans });
    }

    public IActionResult Create()
    {
        return View(new Student());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("FirstName,LastName,Email,StudentNumber")] Student student)
    {
        await ValidateUniqueStudentNumberAsync(student);
        if (!ModelState.IsValid) return View(student);

        _db.Students.Add(student);
        await _db.SaveChangesAsync();
        TempData["Message"] = $"Added {student.FullName}.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var student = await _db.Students.FindAsync(id);
        if (student == null) return NotFound();
        return View(student);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,FirstName,LastName,Email,StudentNumber")] Student student)
    {
        if (id != student.Id) return BadRequest();
        await ValidateUniqueStudentNumberAsync(student);
        if (!ModelState.IsValid) return View(student);

        var existing = await _db.Students.FindAsync(id);
        if (existing == null) return NotFound();

        existing.FirstName = student.FirstName;
        existing.LastName = student.LastName;
        existing.Email = student.Email;
        existing.StudentNumber = student.StudentNumber;
        await _db.SaveChangesAsync();

        TempData["Message"] = $"Updated {existing.FullName}.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Delete(int id)
    {
        var student = await _db.Students.Include(s => s.Borrowings).FirstOrDefaultAsync(s => s.Id == id);
        if (student == null) return NotFound();

        if (student.Borrowings.Any(b => !b.IsReturned))
        {
            TempData["Error"] = $"{student.FullName} still has books on loan and cannot be deleted.";
            return RedirectToAction(nameof(Index));
        }

        _db.Borrowings.RemoveRange(student.Borrowings);
        _db.Students.Remove(student);
        await _db.SaveChangesAsync();
        TempData["Message"] = $"Deleted {student.FullName}.";
        return RedirectToAction(nameof(Index));
    }

    private async Task ValidateUniqueStudentNumberAsync(Student student)
    {
        var clash = await _db.Students.AnyAsync(s =>
            s.Id != student.Id && s.StudentNumber == student.StudentNumber);
        if (clash)
        {
            ModelState.AddModelError(nameof(Student.StudentNumber), "That student number is already in use.");
        }
    }
}
