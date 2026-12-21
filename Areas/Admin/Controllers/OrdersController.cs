using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VUCoffee.Data;

namespace VUCoffee.Areas.Admin.Controllers;

[Area("Admin"),Authorize(Roles="Admin")]
public class OrdersController(ApplicationDbContext db):Controller
{
    public async Task<IActionResult> Index(string? status)=>View(await db.Orders.Include(o=>o.User).OrderByDescending(o=>o.CreatedAt).Where(o=>string.IsNullOrEmpty(status)||o.Status==status).ToListAsync());
    public async Task<IActionResult> Details(int id){var o=await db.Orders.Include(x=>x.Items).Include(x=>x.User).FirstOrDefaultAsync(x=>x.Id==id);return o is null?NotFound():View(o);}
    [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> UpdateStatus(int id,string status)
    {
        var allowed=new[]{"Chờ xác nhận","Đang xử lý","Đang giao","Hoàn thành","Đã hủy"};
        if(!allowed.Contains(status))return BadRequest();
        var order=await db.Orders.Include(o=>o.Items).FirstOrDefaultAsync(o=>o.Id==id);
        if(order is null)return NotFound();
        var wasCancelled=order.Status=="Đã hủy";
        var willBeCancelled=status=="Đã hủy";
        if(wasCancelled!=willBeCancelled)
        {
            await using var transaction=await db.Database.BeginTransactionAsync();
            foreach(var item in order.Items)
            {
                var product=await db.Products.FirstOrDefaultAsync(p=>p.Id==item.ProductId);
                if(product is null)continue;
                if(wasCancelled)
                {
                    if(product.Stock<item.Quantity){TempData["Error"]="Không đủ tồn kho để mở lại đơn này.";return RedirectToAction(nameof(Details),new{id});}
                    product.Stock-=item.Quantity;
                }
                else product.Stock+=item.Quantity;
            }
            order.Status=status;
            await db.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        else {order.Status=status;await db.SaveChangesAsync();}
        TempData["Notice"]="Đã cập nhật trạng thái đơn hàng.";
        return RedirectToAction(nameof(Details),new{id});
    }
}
