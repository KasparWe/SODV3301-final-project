using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Controllers;

[Authorize]
public class ProfileController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly LibraryDbContext _db;

    public ProfileController(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        LibraryDbContext db)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();
        return View(await BuildProfileAsync(user));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(ProfileViewModel model)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        if (!ModelState.IsValid)
        {
            var full = await BuildProfileAsync(user);
            full.FullName = model.FullName;
            full.PhoneNumber = model.PhoneNumber;
            return View(full);
        }

        user.FullName = model.FullName.Trim();
        user.PhoneNumber = string.IsNullOrWhiteSpace(model.PhoneNumber) ? null : model.PhoneNumber.Trim();
        await _userManager.UpdateAsync(user);
        await _signInManager.RefreshSignInAsync(user);

        TempData["Message"] = "Profile updated.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> ChangePassword()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();
        return View(new ChangePasswordViewModel { HasPassword = await _userManager.HasPasswordAsync(user) });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        model.HasPassword = await _userManager.HasPasswordAsync(user);
        if (model.HasPassword && string.IsNullOrEmpty(model.CurrentPassword))
        {
            ModelState.AddModelError(nameof(model.CurrentPassword), "Current password is required.");
        }
        if (!ModelState.IsValid) return View(model);

        var result = model.HasPassword
            ? await _userManager.ChangePasswordAsync(user, model.CurrentPassword!, model.NewPassword)
            : await _userManager.AddPasswordAsync(user, model.NewPassword);

        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
            return View(model);
        }

        await _signInManager.RefreshSignInAsync(user);
        TempData["Message"] = model.HasPassword ? "Password changed." : "Password set. You can now also log in with email and password.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<ProfileViewModel> BuildProfileAsync(ApplicationUser user)
    {
        var email = user.Email ?? "";
        var student = await _db.Students.FirstOrDefaultAsync(s => s.Email == email);

        return new ProfileViewModel
        {
            Email = email,
            FullName = user.FullName,
            PhoneNumber = user.PhoneNumber,
            Roles = await _userManager.GetRolesAsync(user),
            ExternalLogins = (await _userManager.GetLoginsAsync(user)).Select(l => l.ProviderDisplayName ?? l.LoginProvider).ToList(),
            HasPassword = await _userManager.HasPasswordAsync(user),
            MyLoans = student == null
                ? new List<BorrowingRow>()
                : await _db.Borrowings
                    .Where(b => b.StudentId == student.Id)
                    .OrderByDescending(b => b.BorrowedOn)
                    .ToRows()
                    .ToListAsync(),
        };
    }
}
