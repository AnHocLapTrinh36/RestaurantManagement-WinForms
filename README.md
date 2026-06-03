# Quản lí quán ăn
## Mô tả 
Đây là dự án quản lí quán ăn nhỏ 
## Công nghệ 
- C#
- .NET Framework
- Windows Forms
- Microsoft SQL Server
 ## Chức năng chính 
-Đăng Nhập
-Đổi mật khẩu
-Phân quyền: Admin và nhân viên
-Quản lý profile
-Đổi mật khẩu
****Đối với nhân viên
-Order món(Thêm xóa món)
-Tìm kiếm món ăn thức uống
-Tìm kiếm theo chế độ lọc: tăng dần, sắp xếp
-Nhân viên sau khi order món sẽ chuyển món sang nhà bếp
- Khi chế biến sẽ trừ nguyên liệu theo công thức 
-Nhà bếp hoàn thành món và đưa cho khách hàng
-Tính tiền bàn ăn
-In hóa đơn bán hàng ra file
-Chuyển bàn
-Quản lý tình trạng bàn
-Khi món hết sẽ thông báo nhập thêm nguyên liệu mới
****Đối với admin

-Admin sẽ có đủ các chức năng của nhân viên và có thêm một số chức năng sau đây:
-Thêm xóa sửa tìm kiếm món ăn
-Thêm, tìm kiếm nguyên liệu vào món ăn
-Lịch sử hóa đơn
-Tìm kiếm hóa đơn
-Kiểm tra nguyên liệu khi sắp hết
_Tạo công thức cho món ăn 
-Nhập thêm nguyên liệu
-danh sách nhân viên
-Sửa nhân viên, chấm công giờ làm cho nhân viên (chưa có tính lương)
-Thống kê biểu đò theo tháng
-In hóa đơn, Xuất hóa đơn
-Danh sách hóa đơn
-In ra File danh sách cần nhập thêm khi đã gần hết số lượng
-xuất file excel bảng chấm công

##  Hướng dẫn chạy dự án trên máy cục bộ:

1. **Cài đặt Database:**
   - Mở SQL Server Management Studio.
   - Mở và chạy (Execute) file script tại đường dẫn: `Database/QuanLyQuanAn2.sql`.

2. **Cấu hình Chuỗi kết nối:**
   - Mở dự án bằng Visual Studio.
   - Tìm đến file  `appsettings.json` trong thư mục `UI`.
   - Thay đổi giá trị `Data Source` thành tên SQL Server trên máy của bạn.

3. **Chạy ứng dụng:**
   - Click chuột phải vào project `UI` -> Chọn `Set as Startup Project`.
   - Nhấn `F5` để biên dịch và chạy chương trình.