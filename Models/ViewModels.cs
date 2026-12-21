using System.ComponentModel.DataAnnotations;

namespace VUCoffee.Models;

public class RegisterViewModel
{
    [Required, StringLength(120)] [Display(Name="Họ và tên")] public string FullName { get; set; } = "";
    [Required, EmailAddress] [Display(Name="Email")] public string Email { get; set; } = "";
    [Required, Phone] [Display(Name="Số điện thoại")] public string PhoneNumber { get; set; } = "";
    [Required, MinLength(8), DataType(DataType.Password)] [Display(Name="Mật khẩu")] public string Password { get; set; } = "";
    [DataType(DataType.Password), Compare(nameof(Password))] [Display(Name="Nhập lại mật khẩu")] public string ConfirmPassword { get; set; } = "";
}

public class LoginViewModel
{
    [Required, EmailAddress] [Display(Name="Email")] public string Email { get; set; } = "";
    [Required, DataType(DataType.Password)] [Display(Name="Mật khẩu")] public string Password { get; set; } = "";
    [Display(Name="Ghi nhớ đăng nhập")] public bool RememberMe { get; set; }
    public string? ReturnUrl { get; set; }
}

public class CheckoutViewModel
{
    [Required, StringLength(120)] [Display(Name="Người nhận")] public string CustomerName { get; set; } = "";
    [Required, Phone] [Display(Name="Số điện thoại")] public string Phone { get; set; } = "";
    [Required, StringLength(300)] [Display(Name="Địa chỉ giao hàng")] public string ShippingAddress { get; set; } = "";
    [StringLength(1000)] [Display(Name="Ghi chú")] public string? Note { get; set; }
    [Required] [Display(Name="Phương thức thanh toán")] public string PaymentMethod { get; set; } = "COD";
}

public class ProductFormViewModel
{
    public int Id { get; set; }
    [Required, StringLength(160)] [Display(Name="Tên sản phẩm")] public string Name { get; set; } = "";
    [Required, StringLength(2000)] [Display(Name="Mô tả")] public string Description { get; set; } = "";
    [Range(1000, 100000000)] [Display(Name="Giá bán (₫)")] public decimal Price { get; set; }
    [Display(Name="Chọn ảnh từ máy tính (không bắt buộc)")] public IFormFile? ImageFile { get; set; }
    public string? CurrentImageUrl { get; set; }
    [Range(0, 100000)] [Display(Name="Tồn kho")] public int Stock { get; set; }
    [Range(1, int.MaxValue, ErrorMessage="Vui lòng chọn danh mục.")] [Display(Name="Danh mục")] public int CategoryId { get; set; }
    [Display(Name="Sản phẩm nổi bật")] public bool IsFeatured { get; set; }
    [Display(Name="Đang kinh doanh")] public bool IsActive { get; set; } = true;
}

public class CategoryFormViewModel
{
    public int Id { get; set; }
    [Required, StringLength(100)] [Display(Name="Tên danh mục")] public string Name { get; set; } = "";
    [StringLength(500)] [Display(Name="Mô tả")] public string? Description { get; set; }
}
