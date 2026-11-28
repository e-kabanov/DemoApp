namespace DemoApp.Models;


public class OrderItem
{
    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;
    public string ProductArticle { get; set; } = null!;
    public Product Product { get; set; } = null!;
    public int Quantity { get; set; }
}