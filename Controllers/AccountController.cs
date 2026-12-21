using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using VUCoffee.Models;

namespace VUCoffee.Controllers;

public class AccountController(UserManager<ApplicationUser> users, SignInManager<ApplicationUser> signIn) : Controller
{
    [HttpGet] public IActionResult Register()=>View();
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if(!ModelState.IsValid)return View(model);
        var user=new ApplicationUser{UserName=model.Email,Email=model.Email,PhoneNumber=model.PhoneNumber,FullName=model.FullName};
        var result=await users.CreateAsync(user,model.Password);
        if(result.Succeeded){await users.AddToRoleAsync(user,"Customer");await signIn.SignInAsync(user,false);return RedirectToAction("Index","Home");}
        foreach(var error in result.Errors)ModelState.AddModelError(string.Empty,error.Description); return View(model);
    }
    [HttpGet] public IActionResult Login(string? returnUrl=null)=>View(new LoginViewModel{ReturnUrl=returnUrl});
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Login(LoginViewModel model)
    {
        if(!ModelState.IsValid)return View(model);
        var result=await signIn.PasswordSignInAsync(model.Email,model.Password,model.RememberMe,false);
        if(result.Succeeded)return LocalRedirect(Url.IsLocalUrl(model.ReturnUrl)?model.ReturnUrl!:Url.Action("Index","Home")!);
        ModelState.AddModelError(string.Empty,"Email hoặc mật khẩu chưa chính xác.");return View(model);
    }
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Logout(){await signIn.SignOutAsync();return RedirectToAction("Index","Home");}
    public IActionResult Denied()=>View();
}
