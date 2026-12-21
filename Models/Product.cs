using System.ComponentModel.DataAnnotations;

namespace VUCoffee.Models;

public class Product
{
    public int Id { get; set; }
    [Required, StringLength(160)] public string Name { get; set; } = "";
    [Required, StringLength(160)] public string Slug { get; set; } = "";
    [StringLength(2000)] public string Description { get; set; } = "";
    [Range(0, 100000000)] public decimal Price { get; set; }
    [StringLength(500)] public string ImageUrl { get; set; } = "";
    [Range(0, 100000)] public int Stock { get; set; }
    public bool IsFeatured { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public int CategoryId { get; set; }
    public Category? Category { get; set; }
}
