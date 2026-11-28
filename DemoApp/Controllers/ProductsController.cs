namespace DemoApp.Controllers;


using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DemoApp.Data;                  // AppDbContext
using DemoApp.Models;



public class ProductsController : Controller
{
    private readonly AppDbContext _db;
    public ProductsController(AppDbContext db) => _db = db;

    [AllowAnonymous] // товары может видеть любой
    public async Task<IActionResult> Index()
    {
        var products = await _db.Products
            .Include(p => p.Unit)
            .Include(p => p.Category)
            .Include(p => p.Manufacturer)
            .Include(p => p.Supplier)
            .OrderBy(p => p.Name)
            .ToListAsync();
        return View(products);
    }
}