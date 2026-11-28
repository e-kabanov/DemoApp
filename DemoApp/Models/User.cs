namespace DemoApp.Models;


public class User
{
    public int Id { get; set; }
    public int RoleId { get; set; }
    public Role Role { get; set; } = null!;
    public string FullName { get; set; } = null!;
    public string Login { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;

    public ICollection<Order> Orders { get; set; } = new List<Order>();
}