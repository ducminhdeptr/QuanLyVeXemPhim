# CineTicketSystem (Quản lý đặt vé xem phim)

Ứng dụng web ASP.NET Core MVC (cookie authentication) để quản lý:

- Đăng nhập / đăng xuất (Admin/User)
- Quản lý phim, thể loại, suất chiếu
- Đặt vé & xuất hóa đơn (theo mô hình dữ liệu kèm trong `setup_database.sql`)

> Dự án sử dụng SQL Server (localdb).

---

## Yêu cầu

- .NET SDK (target `net10.0`)
- SQL Server (khuyến nghị dùng **LocalDB**)

---

## Chạy dự án (Run locally)

### 1) Cập nhật chuỗi kết nối (Connection string)

Mở file:

- `appsettings.json`

Trong phần:

- `ConnectionStrings.DefaultConnection`

Hiện tại đang để:

- `Server=(localdb)\\MSSQLLocalDB;Database=QuanLyDatVePhim;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True`

### 2) Tạo database

Chạy script:

- `setup_database.sql`

Script sẽ:

- Drop DB `QuanLyDatVePhim` (nếu có)
- Tạo mới toàn bộ bảng
- Chèn dữ liệu mẫu
- Tạo tài khoản mẫu

### 3) Cài dependencies & chạy

Tại thư mục chứa file `.csproj`:

```bash
cd CineTicketSystem

dotnet restore
dotnet run
```

Trình duyệt sẽ tự mở theo `launchSettings.json`:

- http://localhost:5297
- https://localhost:7193

---

## Tài khoản đăng nhập mẫu

Sau khi chạy `setup_database.sql`, bạn có thể đăng nhập với:

- **Admin**
  - Username: `admin`
  - Password: `admin123`

- **User**
  - Username: `user`
  - Password: `user123`

---

## URL chính (theo route trong code)

- Trang chủ: `/{Home/Index}` (mặc định)
- Đăng nhập: `/Auth/Login`
- Hệ thống Admin (Area = `Admin`): `/Admin/Dashboard/Index` (sau khi login Admin)

---

## Ghi chú

- Dự án dùng authentication cookie (`Microsoft.AspNetCore.Authentication.Cookies`).
- Nếu bạn muốn thay đổi port/URL: chỉnh file `Properties/launchSettings.json`.
