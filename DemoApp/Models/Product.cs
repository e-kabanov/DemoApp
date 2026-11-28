namespace DemoApp.Models;


public class Product
{
    public string Article { get; set; } = null!; // PK, VARCHAR
    public string Name { get; set; } = null!;
    public int UnitId { get; set; }
    public Unit Unit { get; set; } = null!;
    public decimal Price { get; set; }
    public int SupplierId { get; set; }
    public Supplier Supplier { get; set; } = null!;
    public int ManufacturerId { get; set; }
    public Manufacturer Manufacturer { get; set; } = null!;
    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;
    public byte Discount { get; set; }
    public int StockQuantity { get; set; }
    public string? Description { get; set; }
    public string? Photo { get; set; }

    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}