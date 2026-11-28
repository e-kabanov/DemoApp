namespace DemoApp.Controllers;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using DemoApp.Models;
using DemoApp.Data;
using DemoApp.Services;          // User, RegisterViewModel, LoginViewModel



[Authorize]
public class OrdersController : Controller
{
    private readonly AppDbContext _db;
    public OrdersController(AppDbContext db) => _db = db;

    // Мои заказы (текущего пользователя)
    public async Task<IActionResult> My()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var orders = await _db.Orders
            .Where(o => o.UserId == userId)
            .Include(o => o.Status)
            .Include(o => o.PickupPoint)
            .Include(o => o.Items).ThenInclude(i => i.Product)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();
        return View("Index", orders);
    }

    // Заказы конкретного пользователя (только для admin)
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> ByUser(int id)
    {
        var user = await _db.Users.FindAsync(id);
        if (user == null) return NotFound();

        ViewData["UserName"] = user.FullName;
        var orders = await _db.Orders
            .Where(o => o.UserId == id)
            .Include(o => o.Status)
            .Include(o => o.PickupPoint)
            .Include(o => o.Items).ThenInclude(i => i.Product)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();
        return View("Index", orders);
    }

    // Детали заказа (владелец или admin)
    public async Task<IActionResult> Details(int id)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var isAdmin = User.IsInRole("admin");

        var order = await _db.Orders
            .Include(o => o.Status)
            .Include(o => o.PickupPoint)
            .Include(o => o.User)
            .Include(o => o.Items).ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order == null) return NotFound();
        if (!isAdmin && order.UserId != userId) return Forbid();

        return View(order);
    }
}