using System.ComponentModel.DataAnnotations;

namespace VUCoffee.Models;

public class CartPresetItem
{
    public int Id { get; set; }
    [Required, StringLength(450)] public string UserId { get; set; } = "";
    public ApplicationUser? User { get; set; }
    public int ProductId { get; set; }
    public Product? Product { get; set; }
    [Range(1, 1000)] public int Quantity { get; set; }
}
