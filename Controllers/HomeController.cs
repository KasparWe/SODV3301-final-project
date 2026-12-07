using System.Diagnostics;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Controllers;

public class HomeController : Controller
{
    private readonly LibraryDbContext _db;
    private readonly ILogger<HomeController> _logger;

    public HomeController(LibraryDbContext db, ILogger<HomeController> logger)
    {
        _db = db;
        _logger = logger;
    }

    [AllowAnonymous]
    public async Task<IActionResult> Index()
    {
        if (User.IsInRole(Roles.Admin) || User.IsInRole(Roles.Librarian))
        {
            return View("Dashboard", await BuildDashboardAsync());
        }
        return View();
    }

    private async Task<DashboardViewModel> BuildDashboardAsync()
    {
        var today = DateTime.Today;
        var openLoans = _db.Borrowings.Where(b => b.ReturnedOn == null);

        var model = new DashboardViewModel
        {
            TotalBooks = await _db.Books.CountAsync(),
            TotalStudents = await _db.Students.CountAsync(),
            ActiveLoans = await openLoans.CountAsync(),
            OverdueLoans = await openLoans.CountAsync(b => b.DueDate < today),
        };
        model.AvailableBooks = model.TotalBooks - await openLoans.Select(b => b.BookId).Distinct().CountAsync();

        model.RecentLoans = await _db.Borrowings
            .OrderByDescending(b => b.BorrowedOn)
            .ThenByDescending(b => b.Id)
            .Take(5)
            .ToRows()
            .ToListAsync();

        model.Overdue = await openLoans
            .Where(b => b.DueDate < today)
            .OrderBy(b => b.DueDate)
            .ToRows()
            .ToListAsync();

        return model;
    }

    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        var feature = HttpContext.Features.Get<IExceptionHandlerPathFeature>();
        if (feature != null)
        {
            _logger.LogError(feature.Error, "Unhandled exception on {Path}", feature.Path);
        }
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier,
        });
    }

    [AllowAnonymous]
    [Route("Home/StatusCode/{code:int}")]
    public new IActionResult StatusCode(int code)
    {
        var model = new ErrorViewModel { StatusCode = code };
        switch (code)
        {
            case 404:
                model.Title = "Page not found";
                model.Message = "The page or record you were looking for does not exist.";
                break;
            case 403:
                model.Title = "Access denied";
                model.Message = "You do not have permission to view this page.";
                break;
            default:
                model.Title = $"Error {code}";
                break;
        }
        Response.StatusCode = code;
        return View("Error", model);
    }
}
