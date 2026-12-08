namespace GrillHouse.Api.Models;

public enum SpiceLevel
{
    None,
    Mild,
    Medium,
    Hot
}

public enum OrderStage
{
    Pending,
    Grilling,
    Packing,
    OutForDelivery,
    Completed,
    Cancelled
}

public class MenuCategory
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int DisplayOrder { get; set; }
    public ICollection<Dish> Dishes { get; set; } = [];
}

public class Dish
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public decimal Price { get; set; }
    public int PrepMinutes { get; set; } = 15;
    public SpiceLevel SpiceLevel { get; set; } = SpiceLevel.None;
    public string? ImageUrl { get; set; }
    public bool IsAvailable { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public int CategoryId { get; set; }
    public MenuCategory Category { get; set; } = null!;
}

public class BasketItem
{
    public int Id { get; set; }
    public string UserId { get; set; } = "";
    public int DishId { get; set; }
    public Dish Dish { get; set; } = null!;
    public int Quantity { get; set; }
    public string? Notes { get; set; }
}

public class CustomerOrder
{
    public int Id { get; set; }
    public string OrderNumber { get; set; } = "";
    public string UserId { get; set; } = "";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
    public OrderStage Stage { get; set; } = OrderStage.Pending;
    public string DeliveryAddress { get; set; } = "";
    public decimal Subtotal { get; set; }
    public decimal DeliveryFee { get; set; }
    public decimal TotalAmount { get; set; }
    public ICollection<OrderItem> Items { get; set; } = [];
}

public class OrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public CustomerOrder Order { get; set; } = null!;
    public int DishId { get; set; }
    public Dish Dish { get; set; } = null!;
    public string DishNameSnapshot { get; set; } = "";
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
}