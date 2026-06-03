# Quản lý quán ăn

## Mô tả

Hệ thống quản lý quán ăn được xây dựng bằng Windows Forms và SQL Server, hỗ trợ quản lý món ăn, đơn hàng, nguyên liệu, nhân viên và hóa đơn.

## Công nghệ sử dụng

* C#
* .NET Framework
* Windows Forms
* Microsoft SQL Server
* Entity Framework Core

## Chức năng chính

### Chức năng chung

* Đăng nhập
* Đổi mật khẩu
* Quản lý thông tin cá nhân
* Phân quyền người dùng (Admin và Nhân viên)

### Đối với nhân viên

* Order món ăn
* Thêm / xóa món trong đơn hàng
* Tìm kiếm món ăn, thức uống
* Sắp xếp danh sách món ăn
* Chuyển món sang nhà bếp để chế biến
* Tự động trừ nguyên liệu theo công thức món ăn
* Quản lý trạng thái bàn ăn
* Chuyển bàn
* Thanh toán hóa đơn
* In hóa đơn ra file
* Thông báo khi nguyên liệu sắp hết

### Đối với Admin

Bao gồm toàn bộ chức năng của nhân viên và thêm:

* Quản lý món ăn (thêm, sửa, xóa, tìm kiếm)
* Quản lý nguyên liệu
* Xây dựng công thức món ăn
* Nhập thêm nguyên liệu
* Kiểm tra nguyên liệu sắp hết
* Quản lý nhân viên
* Chấm công nhân viên
* Xem lịch sử hóa đơn
* Tìm kiếm hóa đơn
* Thống kê doanh thu theo tháng bằng biểu đồ
* Xuất danh sách hóa đơn
* Xuất danh sách nguyên liệu cần nhập
* Xuất bảng chấm công ra Excel

## Hướng dẫn chạy dự án trên máy cục bộ

### Cách 1: Tạo Database bằng Entity Framework (Code First)

1. Mở file cấu hình và cập nhật tên database mong muốn.

2. Mở Visual Studio:

   Tools → NuGet Package Manager → Package Manager Console

3. Chọn project:

   Infrastructure

4. Chạy lệnh:
Update-Database

### Lỗi thường gặp
Nếu gặp lỗi liên quan đến package `Newtonsoft.Json`:
1. Vào:
   Tools → NuGet Package Manager → Manage NuGet Packages for Solution
2. Chọn tab:
   Updates
3. Cập nhật toàn bộ package.

---
### Cách 2: Tạo Database bằng file SQL
1. Mở SQL Server Management Studio (SSMS).
2. Mở file:
Database/script.sql
3. Thực thi toàn bộ script bằng nút Execute hoặc phím F5.
4. Kiểm tra database:
QuanLyQuanAn2
đã được tạo thành công.
5. Cập nhật chuỗi kết nối trong file cấu hình: ở UI/appsettings.json

"ConnectionStrings": {
  "DefaultConnection": "Server=.;Database=QuanLyQuanAn2;Trusted_Connection=True;"
}

### Chạy ứng dụng
1. Click chuột phải vào project `UI`.
2. Chọn:
Set as Startup Project
3. Nhấn:
F5
để biên dịch và chạy chương trình.
