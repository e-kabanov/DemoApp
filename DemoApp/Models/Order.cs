using DemoApp.Models;

public class Order
{
    public int Id { get; set; }
    
    // Дата заказа
    public DateTime OrderDate { get; set; }
    
    // Дата доставки (может быть не указана, поэтому DateTime?)
    public DateTime? DeliveryDate { get; set; }

    // Внешний ключ на пункт выдачи
    public int PickupPointId { get; set; }
    public PickupPoint PickupPoint { get; set; } = null!;

    // Внешний ключ на пользователя
    public int UserId { get; set; }
    public User User { get; set; } = null!;

    // Код для получения заказа
    public int PickupCode { get; set; }

    // Внешний ключ на статус заказа
    public int StatusId { get; set; }
    public OrderStatus Status { get; set; } = null!;

    // Навигационное свойство: список позиций (товаров) в заказе
    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
}