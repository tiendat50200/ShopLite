using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ShopLite.Models;
using System.ComponentModel.DataAnnotations;

namespace ShopLite.Controllers;

public class RegisterVM { [Required, EmailAddress] public string Email { get; set; } = default!; [Required, MinLength(6)] public string Password { get; set; } = default!; public string? FullName { get; set; } }
public class LoginVM { [Required, EmailAddress] public string Email { get; set; } = default!; [Required] public string Password { get; set; } = default!; public bool RememberMe { get; set; } }

public class AccountController : Controller
{
    private readonly SignInManager<ApplicationUser> _signIn;
    private readonly UserManager<ApplicationUser> _userMgr;
    public AccountController(SignInManager<ApplicationUser> s, UserManager<ApplicationUser> u) { _signIn = s; _userMgr = u; }

    [HttpGet] public IActionResult Register() => View(new RegisterVM());
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterVM m)
    {
        if (!ModelState.IsValid) return View(m);
        var user = new ApplicationUser { UserName = m.Email, Email = m.Email, FullName = m.FullName, EmailConfirmed = true };
        var r = await _userMgr.CreateAsync(user, m.Password);
        if (r.Succeeded) { await _signIn.SignInAsync(user, true); return RedirectToAction("Index", "Catalog"); }
        foreach (var e in r.Errors) ModelState.AddModelError("", e.Description);
        return View(m);
    }

    [HttpGet] public IActionResult Login(string? returnUrl = null) { ViewBag.ReturnUrl = returnUrl; return View(new LoginVM()); }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginVM m, string? returnUrl = null)
    {
        if (!ModelState.IsValid) return View(m);
        var r = await _signIn.PasswordSignInAsync(m.Email, m.Password, m.RememberMe, false);
        if (r.Succeeded) return Redirect(returnUrl ?? Url.Action("Index", "Catalog")!);
        ModelState.AddModelError("", "Sai email hoặc mật khẩu");
        return View(m);
    }

    public async Task<IActionResult> Logout() { await _signIn.SignOutAsync(); return RedirectToAction("Index", "Catalog"); }
}
