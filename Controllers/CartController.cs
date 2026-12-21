using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VUCoffee;
using VUCoffee.Data;
using VUCoffee.Models;
using Microsoft.EntityFrameworkCore;

namespace VUCoffee.Controllers;

public class CartController(CartService cart, ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index()=>View(await cart.GetAsync());
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Add(int productId,int quantity=1,string? returnUrl=null){var added=await cart.AddAsync(productId,quantity);TempData[added?"Notice":"Error"]=added?"Đã thêm sản phẩm vào giỏ hàng.":"Sản phẩm hiện không còn hàng.";var destination=Url.IsLocalUrl(returnUrl)?returnUrl!:Url.Action("Index","Cart")!;return LocalRedirect(destination);}
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Update(int productId,int quantity){await cart.UpdateAsync(productId,quantity);return RedirectToAction(nameof(Index));}
    [HttpPost, ValidateAntiForgeryToken] public IActionResult Clear(){cart.Save(new());return RedirectToAction(nameof(Index));}
    [Authorize, HttpGet] public async Task<IActionResult> Checkout()
    {
        if(!User.Identity!.IsAuthenticated)return RedirectToAction("Login","Account",new{returnUrl=Url.Action("Checkout")});
        if(!(await cart.GetAsync()).Any()){TempData["Error"]="Giỏ hàng đang trống.";return RedirectToAction(nameof(Index));}
        var user=await db.Users.FirstAsync(x=>x.UserName==User.Identity.Name);
        return View(new CheckoutViewModel{CustomerName=user.FullName,Phone=user.PhoneNumber??"",ShippingAddress=user.Address??""});
    }
    [Authorize, HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Checkout(CheckoutViewModel model)
    {
        var lines=await cart.GetAsync(); if(!lines.Any()){TempData["Error"]="Giỏ hàng đang trống.";return RedirectToAction(nameof(Index));}
        if (model.PaymentMethod != "COD") ModelState.AddModelError(nameof(model.PaymentMethod), "Phương thức thanh toán không hợp lệ.");
        foreach(var line in lines)if(line.Quantity>line.Stock)ModelState.AddModelError("","Số lượng sản phẩm đã thay đổi. Vui lòng kiểm tra lại giỏ hàng.");
        if(!ModelState.IsValid)return View(model);
        var user=await db.Users.FirstAsync(x=>x.UserName==User.Identity!.Name);
        await using var tx=await db.Database.BeginTransactionAsync();
        foreach(var line in lines)
        {
            var updated=await db.Products.Where(p=>p.Id==line.ProductId&&p.IsActive&&p.Stock>=line.Quantity)
                .ExecuteUpdateAsync(setters=>setters.SetProperty(p=>p.Stock,p=>p.Stock-line.Quantity));
            if(updated==0)
            {
                await tx.RollbackAsync();
                TempData["Error"]="Một sản phẩm vừa hết hàng hoặc không còn đủ số lượng. Vui lòng kiểm tra giỏ hàng.";
                return RedirectToAction(nameof(Index));
            }
        }
        var order=new Order{UserId=user.Id,CustomerName=model.CustomerName,Phone=model.Phone,ShippingAddress=model.ShippingAddress,Note=model.Note,PaymentMethod=model.PaymentMethod,Total=lines.Sum(x=>x.Subtotal),Items=lines.Select(x=>new OrderItem{ProductId=x.ProductId,ProductName=x.Name,UnitPrice=x.Price,Quantity=x.Quantity}).ToList()};
        db.Orders.Add(order);await db.SaveChangesAsync();await tx.CommitAsync();cart.Save(new());
        return RedirectToAction("Confirmation",new{id=order.Id});
    }
    public async Task<IActionResult> Confirmation(int id){var order=await db.Orders.Include(o=>o.Items).FirstOrDefaultAsync(o=>o.Id==id&&o.User!.UserName==User.Identity!.Name);return order is null?NotFound():View(order);}
}
