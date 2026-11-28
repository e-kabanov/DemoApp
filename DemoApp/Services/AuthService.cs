namespace DemoApp.Services;

using Microsoft.EntityFrameworkCore;
using DemoApp.Data;       // ← AppDbContext
using DemoApp.Models;

public class AuthService
{
    private readonly AppDbContext _db;
    public AuthService(AppDbContext db) => _db = db;

    public User? Validate(string login, string password)
    {
        var user = _db.Users.Include(u => u.Role).FirstOrDefault(u => u.Login == login);
        if (user == null) return null;
        return PasswordHasher.Verify(password, user.PasswordHash) ? user : null;
    }
}