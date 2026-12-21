using System.Text.Json;
using VUCoffee.Data;
using VUCoffee.Models;
using Microsoft.EntityFrameworkCore;

namespace VUCoffee;

public class CartService(IHttpContextAccessor accessor, ApplicationDbContext db)
{
    private const string Key = "vucoffee.cart";
    private ISession Session => accessor.HttpContext!.Session;
    public async Task<List<CartLine>> GetAsync()
    {
        var ids = Read().Select(x => x.ProductId).ToArray();
        var products = await db.Products.AsNoTracking().Where(p => ids.Contains(p.Id) && p.IsActive).ToDictionaryAsync(p => p.Id);
        var lines = new List<CartLine>();
        foreach (var item in Read()) if (products.TryGetValue(item.ProductId, out var p))
            lines.Add(new CartLine { ProductId=p.Id, Name=p.Name, ImageUrl=p.ImageUrl, Price=p.Price, Stock=p.Stock, Quantity=Math.Clamp(item.Quantity, 1, Math.Max(1,p.Stock)) });
        return lines;
    }
    public List<CartLine> Read()
    {
        var raw = Session.GetString(Key);
        return string.IsNullOrWhiteSpace(raw) ? new() : JsonSerializer.Deserialize<List<CartLine>>(raw) ?? new();
    }
    public void Save(List<CartLine> items) => Session.SetString(Key, JsonSerializer.Serialize(items));
    public async Task<bool> AddAsync(int id, int quantity)
    {
        var product = await db.Products.FirstOrDefaultAsync(p => p.Id == id && p.IsActive);
        if (product is null || product.Stock < 1) return false;
        var cart = Read(); var line = cart.FirstOrDefault(x => x.ProductId == id);
        if (line is null) cart.Add(new CartLine { ProductId=id, Quantity=Math.Clamp(quantity,1,product.Stock) });
        else line.Quantity = Math.Min(product.Stock, line.Quantity + Math.Max(1,quantity));
        Save(cart);
        return true;
    }
    public async Task UpdateAsync(int id, int quantity)
    {
        var cart=Read(); var line=cart.FirstOrDefault(x=>x.ProductId==id); if (line is null) return;
        if (quantity<=0) cart.Remove(line); else { var stock=await db.Products.Where(p=>p.Id==id).Select(p=>p.Stock).FirstOrDefaultAsync(); line.Quantity=Math.Clamp(quantity,1,Math.Max(1,stock)); }
        Save(cart);
    }
}
