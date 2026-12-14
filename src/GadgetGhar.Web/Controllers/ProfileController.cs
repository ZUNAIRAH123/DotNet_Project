using GadgetGhar.Web.Data;
using GadgetGhar.Web.Infrastructure;
using GadgetGhar.Web.Models;
using GadgetGhar.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GadgetGhar.Web.Controllers;

[Authorize]
public class ProfileController : Controller
{
    private readonly UserManager<ApplicationUser> _users;
    private readonly SignInManager<ApplicationUser> _signIn;
    private readonly ApplicationDbContext _db;

    public ProfileController(UserManager<ApplicationUser> users, SignInManager<ApplicationUser> signIn, ApplicationDbContext db)
    {
        _users = users;
        _signIn = signIn;
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var user = (await _users.GetUserAsync(User))!;
        var profile = await _db.CustomerProfiles.AsNoTracking().FirstOrDefaultAsync(p => p.UserId == user.Id);
        return View(new ProfileViewModel
        {
            Email = user.Email!,
            FullName = profile?.FullName ?? "",
            PhoneNumber = user.PhoneNumber ?? "",
            AlternatePhone = profile?.AlternatePhone
        });
    }

    [HttpPost]
    public async Task<IActionResult> Index(ProfileViewModel model)
    {
        var user = (await _users.GetUserAsync(User))!;
        model.Email = user.Email!;
        if (!ModelState.IsValid) return View(model);

        user.PhoneNumber = model.PhoneNumber;
        await _users.UpdateAsync(user);

        var profile = await _db.CustomerProfiles.FirstOrDefaultAsync(p => p.UserId == user.Id);
        if (profile is null)
        {
            profile = new CustomerProfile { UserId = user.Id };
            _db.CustomerProfiles.Add(profile);
        }
        profile.FullName = model.FullName;
        profile.AlternatePhone = model.AlternatePhone;
        await _db.SaveChangesAsync();

        this.Success("Profile updated.");
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult ChangePassword() => View(new ChangePasswordViewModel());

    [HttpPost]
    public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var user = (await _users.GetUserAsync(User))!;
        var result = await _users.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors) ModelState.AddModelError("", error.Description);
            return View(model);
        }

        await _signIn.RefreshSignInAsync(user);
        this.Success("Password changed.");
        return RedirectToAction(nameof(Index));
    }
}
