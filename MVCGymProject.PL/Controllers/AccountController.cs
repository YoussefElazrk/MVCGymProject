using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVCGymProject.BLL.ViewModels;
using MVCGymProject.DAL.Models.Identity;
using MVCGymProject.PL.Data;

namespace MVCGymProject.PL.Controllers;

public class AccountController : Controller
{
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly UserManager<ApplicationUser> _userManager;

    public AccountController(SignInManager<ApplicationUser> signInManager, UserManager<ApplicationUser> userManager)
    {
        _signInManager = signInManager;
        _userManager = userManager;
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _signInManager.PasswordSignInAsync(
            model.UserName, model.Password, model.RememberMe, lockoutOnFailure: true);

        if (result.Succeeded)
        {
            if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
            {
                return Redirect(model.ReturnUrl);
            }

            // An administrator lands on the dashboard, a member on the home page:
            // the management pages are closed to members.
            return User.IsInRole(AppRoles.Admin)
                ? RedirectToAction("Index", "Dashboard")
                : RedirectToAction("Index", "Home");
        }

        ModelState.AddModelError(string.Empty, result.IsLockedOut
            ? "This account is locked for a few minutes after too many failed attempts."
            : "Wrong user name or password.");

        return View(model);
    }

    public IActionResult AccessDenied()
    {
        return View();
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Profile()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return RedirectToAction(nameof(Login));
        }

        var roles = await _userManager.GetRolesAsync(user);

        return View(new ProfileViewModel
        {
            Email = user.Email ?? user.UserName ?? string.Empty,
            FullName = user.FullName,
            Roles = roles.ToList()
        });
    }

    [Authorize]
    [HttpGet]
    public IActionResult ChangePassword()
    {
        return View(new ChangePasswordViewModel());
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return RedirectToAction(nameof(Login));
        }

        var result = await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }

        // Keeps the sign-in cookie valid after the password changed.
        await _signInManager.RefreshSignInAsync(user);

        TempData["Success"] = "Your password was changed.";
        return RedirectToAction(nameof(Profile));
    }

    [Authorize(Policy = AppRoles.AdminOnly)]
    [HttpGet]
    public async Task<IActionResult> Users()
    {
        var users = await _userManager.Users.OrderBy(u => u.Email).ToListAsync();
        var rows = new List<UserRowViewModel>();

        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);
            rows.Add(new UserRowViewModel
            {
                Id = user.Id.ToString(),
                Email = user.Email ?? user.UserName ?? string.Empty,
                FullName = user.FullName,
                Roles = roles.ToList()
            });
        }

        return View(rows);
    }

    [Authorize(Policy = AppRoles.AdminOnly)]
    [HttpGet]
    public IActionResult CreateUser()
    {
        return View(new CreateUserViewModel());
    }

    [Authorize(Policy = AppRoles.AdminOnly)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateUser(CreateUserViewModel model)
    {
        if (!AppRoles.All.Contains(model.Role))
        {
            ModelState.AddModelError(nameof(model.Role), "Choose Admin or Member.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = new ApplicationUser
        {
            UserName = model.Email,
            Email = model.Email,
            FirstName = model.FirstName,
            LastName = model.LastName,
            EmailConfirmed = true
        };

        var created = await _userManager.CreateAsync(user, model.Password);
        if (!created.Succeeded)
        {
            foreach (var error in created.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }

        await _userManager.AddToRoleAsync(user, model.Role);

        TempData["Success"] = $"{model.Email} was created as {model.Role}.";
        return RedirectToAction(nameof(Users));
    }

    [Authorize(Policy = AppRoles.AdminOnly)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteUser(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user is null)
        {
            TempData["Error"] = "That account no longer exists.";
            return RedirectToAction(nameof(Users));
        }

        if (user.Id.ToString() == _userManager.GetUserId(User))
        {
            TempData["Error"] = "You cannot delete the account you are signed in with.";
            return RedirectToAction(nameof(Users));
        }

        var admins = await _userManager.GetUsersInRoleAsync(AppRoles.Admin);
        if (admins.Count == 1 && await _userManager.IsInRoleAsync(user, AppRoles.Admin))
        {
            TempData["Error"] = "The last administrator cannot be deleted, or nobody would be left to manage the gym.";
            return RedirectToAction(nameof(Users));
        }

        await _userManager.DeleteAsync(user);

        TempData["Success"] = $"{user.Email} was deleted.";
        return RedirectToAction(nameof(Users));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }
}
