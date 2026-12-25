# Website bán phim trực tuyến - ASP.NET Core MVC (.NET 10)

Bài thực hành cá nhân môn Phát triển ứng dụng TMĐT - UEH (Chương 6: ASP.NET MVC, Lab Back-End).

- Sinh viên: ĐẶNG BẢO TRÍ - MSSV: 89244020115
- Website triển khai: http://uehptud89244020115.somee.com/

## 1. Mục tiêu website
Xây dựng cửa hàng trực tuyến bán phim: quản lý sản phẩm và thể loại, upload hình ảnh,
giỏ hàng, thanh toán (Checkout) và lưu đơn hàng vào cơ sở dữ liệu.

## 2. Công nghệ sử dụng
- ASP.NET Core MVC trên .NET 10
- Entity Framework Core 10 (Code First, Migrations)
- ASP.NET Core Identity (đăng ký, đăng nhập)
- SQL Server (Somee), Bootstrap 5
- Session lưu giỏ hàng, Newtonsoft.Json

## 3. Chức năng
- Quản lý thể loại và sản phẩm: thêm, xem, sửa, xóa; kiểm tra dữ liệu đầu vào
- Upload và hiển thị hình ảnh sản phẩm (có ảnh mặc định)
- Giỏ hàng bằng Session: thêm, xóa sản phẩm, tính tổng tiền, hiển thị trên menu
- Checkout: nhập thông tin giao hàng, lưu hóa đơn, chi tiết hóa đơn, thông tin giao hàng
- Gửi email xác nhận qua Gmail (tùy chọn, cần App Password)
- Đăng ký, đăng nhập tài khoản

## 4. Cấu trúc thư mục
```
ASP-CORE/
  README.md
  SourceCode/89244020115_DangBaoTri/
    Controllers/    MoviesController, GenresController, HomeController
    Models/         Movie, Genre, HoaDon, ChiTietHoaDon, ShippingDetail
    Data/           ApplicationDbContext
    Validation/     các lớp kiểm tra dữ liệu tự viết
    Extension/      SessionExtensions, EmailServiceNew
    Migrations/     các migration của EF Core
    Views/          giao diện Razor
    wwwroot/        css, js, thư mục images
    appsettings.example.json   file cấu hình mẫu
  Report/
    BaiTap_CaNhan_ASP_CORE_LMS.docx
    images/         ảnh minh chứng
```

## 5. Yêu cầu môi trường
- .NET 10 SDK
- SQL Server (bản Somee, SQL Server Express hoặc LocalDB đều được)
- Công cụ EF Core: `dotnet tool install --global dotnet-ef --version 10.0.*`

## 6. Cấu hình cơ sở dữ liệu
File `appsettings.json` thật **không được đưa lên GitHub** vì chứa mật khẩu. Cách tạo lại:

1. Vào thư mục `SourceCode/89244020115_DangBaoTri`.
2. Sao chép `appsettings.example.json` thành `appsettings.json`.
3. Mở `appsettings.json`, thay các giá trị trong dấu `< >` ở `DefaultConnection` bằng
   thông tin SQL Server của bạn (nhớ giữ `TrustServerCertificate=True`).
4. Nếu muốn gửi email xác nhận, điền `Email:Address` và `Email:AppPassword`
   (Gmail App Password 16 ký tự); để trống thì hệ thống bỏ qua bước gửi email.

## 7. Khôi phục package và chạy
```
cd SourceCode/89244020115_DangBaoTri
dotnet restore
dotnet ef database update
dotnet run --launch-profile https
```
Mở địa chỉ hiện ở dòng `Now listening on` (ví dụ https://localhost:7080).

## 8. Sử dụng
1. Vào `/Genres`, tạo ít nhất một thể loại.
2. Vào `/Movies/Create`, thêm sản phẩm (ngày phát hành phải sau ngày hiện tại,
   ô "Thể loại" nhập ID thể loại, giá từ 5000 trở lên).
3. Ở trang chủ bấm **Mua**, xem giỏ hàng, bấm **Checkout** để đặt hàng.

## 9. Lưu ý bảo mật
Không đưa mật khẩu CSDL, Gmail App Password hay thư mục `bin`, `obj`, `publish`
lên repository.