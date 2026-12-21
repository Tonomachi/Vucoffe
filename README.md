# VU Coffee

Website bán cà phê theo mô hình ASP.NET Core MVC, C#, Entity Framework Core và SQL Server.

## Mở và chạy

1. Cài Visual Studio Community 2022 với workload **ASP.NET and web development** và **.NET 8 SDK**.
2. Tạo một database SQL Server trống và cấu hình biến môi trường `ConnectionStrings__DefaultConnection` bằng connection string của database đó. Không lưu mật khẩu trong `appsettings.json` hoặc Git.
3. Mở thư mục `VUCoffee` trong Visual Studio hoặc mở tệp `VUCoffee.csproj`.
4. Chọn cấu hình chạy `https`/`http` rồi nhấn **F5** hoặc **Ctrl+F5**. Lần chạy đầu cần kết nối Internet để khôi phục các gói NuGet.
5. Ứng dụng tạo schema theo các model Entity Framework và thêm danh mục cùng sáu sản phẩm tham khảo khi database chưa có danh mục. Ảnh để trống; tồn kho khởi tạo là 20 sản phẩm/mặt hàng để demo và cần sửa theo thực tế.
6. Để tạo tài khoản quản trị trên database mới, đặt `BootstrapAdmin__Email` và `BootstrapAdmin__Password` trong biến môi trường trước khi chạy app. Mật khẩu phải có ít nhất 8 ký tự, chữ hoa, chữ thường, số và ký tự đặc biệt. Đóng rồi mở lại Visual Studio sau khi đặt biến môi trường.

Tài khoản khách hàng được đăng ký trực tiếp trên website. Không đặt mật khẩu quản trị hoặc chuỗi kết nối trong source control.

## Chức năng hiện có

- Trang chủ, danh sách sản phẩm, tìm kiếm, lọc danh mục, sắp xếp và trang chi tiết.
- Đăng ký/đăng nhập và phân quyền khách hàng/quản trị viên.
- Giỏ hàng lưu theo phiên, đặt hàng COD, kiểm tra tồn kho và lịch sử đơn hàng.
- Trang quản trị sản phẩm, danh mục, đơn hàng, trạng thái xử lý và tổng quan.
- Giao diện responsive cho màn hình máy tính và điện thoại.

Ảnh minh họa hiện tham chiếu tới Unsplash nên cần Internet để tải ảnh. Có thể thay `ImageUrl` trong dữ liệu mẫu hoặc trang quản trị bằng đường dẫn ảnh riêng.

## Cấu trúc

- `Controllers/`, `Areas/Admin/Controllers/`: luồng xử lý MVC và quản trị.
- `Models/`: dữ liệu và view model.
- `Data/`: EF Core context và dữ liệu khởi tạo.
- `Views/`, `Areas/Admin/Views/`: giao diện Razor.
- `wwwroot/css/site.css`: giao diện và responsive.
- Cơ sở dữ liệu: `vuc coffee.db` cạnh tệp dự án khi chạy.

Mã nguồn thiết lập `EnsureCreated` để tiện chạy đồ án mẫu. Nếu thay đổi cấu trúc database trong quá trình phát triển, cần xóa file database cục bộ để khởi tạo lại hoặc chuyển sang EF Core migrations.

`MSSQL.txt` tạo database trống và có câu lệnh SQL nhập danh mục, sản phẩm tham khảo, hai khách demo và giỏ hàng nạp sẵn. Ứng dụng tự tạo schema tương thích khi kết nối đến database trống. `EnsureCreated` không cập nhật schema của database đã có bảng; khi đổi schema cần dùng database mới hoặc chuyển dự án sang EF Core migrations. `MySQL.txt` không còn được dùng vì ứng dụng hiện chỉ hỗ trợ SQL Server.
