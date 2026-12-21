using System.ComponentModel.DataAnnotations;

namespace VUCoffee.Models;

public class Order
{
    public int Id { get; set; }
    [Required] public string UserId { get; set; } = "";
    public ApplicationUser? User { get; set; }
    [Required, StringLength(120)] public string CustomerName { get; set; } = "";
    [Required, StringLength(30)] public string Phone { get; set; } = "";
    [Required, StringLength(300)] public string ShippingAddress { get; set; } = "";
    [StringLength(1000)] public string? Note { get; set; }
    [StringLength(30)] public string Status { get; set; } = "Chờ xác nhận";
    [StringLength(30)] public string PaymentMethod { get; set; } = "COD";
    public decimal Total { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public List<OrderItem> Items { get; set; } = new();
}

public class OrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public Order? Order { get; set; }
    public int ProductId { get; set; }
    [Required, StringLength(160)] public string ProductName { get; set; } = "";
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
}
