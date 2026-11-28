namespace DemoApp.Controllers;

using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using DemoApp.Models;
using DemoApp.Services;
using DemoApp.Data;





public class AccountController : Controller
{
    private readonly AppDbContext _db;
    private readonly AuthService _auth;


    public AccountController(AppDbContext db, AuthService auth)
    {
        _db = db;
        _auth = auth;
    }

    [HttpGet] public IActionResult Register() => View();

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        if (_db.Users.Any(u => u.Login == vm.Login))
        {
            ModelState.AddModelError(nameof(vm.Login), "Логин уже занят");
            return View(vm);
        }

        var user = new User
        {
            FullName = vm.FullName,
            Login = vm.Login,
            PasswordHash = PasswordHasher.Hash(vm.Password),
            RoleId = 1 // client
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        await SignInAsync(user.Id, user.FullName, user.Login, "client");
        return RedirectToAction("Index", "Home");
    }

    [HttpGet] public IActionResult Login() => View();

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var user = _auth.Validate(vm.Login, vm.Password);
        if (user == null)
        {
            ModelState.AddModelError("", "Неверный логин или пароль");
            return View(vm);
        }

        await SignInAsync(user.Id, user.FullName, user.Login, user.Role.Name);
        return RedirectToAction("Index", "Home");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Login");
    }

    private async Task SignInAsync(int id, string fullName, string login, string role)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, id.ToString()),
            new(ClaimTypes.Name, fullName),
            new("Login", login),
            new(ClaimTypes.Role, role)
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity),
            new AuthenticationProperties { IsPersistent = true });
    }
}