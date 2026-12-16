# HƯỚNG DẪN ỨNG DỤNG QUẢN LÝ NHÂN VIÊN THEO PHÒNG BAN
### Sinh viên thực hiện: Nguyễn Đức Anh - MSSV: 24110202
### Môn học: Lập trình nâng cao (C# / .NET 8 / Windows Forms)

---

## 1. CẤU TRÚC DỰ ÁN THEO MÔ HÌNH 3 LỚP (THREE-LAYER ARCHITECTURE)

Hệ thống được tổ chức chuẩn theo mô hình phân tầng, tách biệt rõ ràng trách nhiệm:

```
NguyenDucAnh_24110202 (Solution)
│
├── NguyenDucAnh_24110202 (GUI - Presentation Layer)
│   ├── frmQuanLyNhanVien.cs             : Giao diện và xử lý sự kiện Form
│   ├── frmQuanLyNhanVien.Designer.cs    : Thiết kế giao diện Windows Forms
│   ├── Program.cs                       : Điểm khởi chạy ứng dụng
│   └── App.config                       : Lưu chuỗi kết nối CSDL (ConnectionStrings)
│
├── NguyenDucAnh_24110202.BUS (Business Logic Layer)
│   ├── NhanVienBUS.cs                   : Nghiệp vụ nhân viên (thẩm định dữ liệu, kiểm tra trùng mã, tìm kiếm)
│   └── PhongBanBUS.cs                   : Nghiệp vụ phòng ban
│
├── NguyenDucAnh_24110202.DAL (Data Access Layer)
│   ├── QuanLyNhanVienDbContext.cs       : DbContext Entity Framework Code First
│   ├── DbInitializer.cs                 : Khởi tạo CSDL và áp dụng Migration tự động
│   ├── NhanVienDAL.cs                   : Thao tác CRUD bảng Nhân viên
│   ├── PhongBanDAL.cs                   : Thao tác CRUD bảng Phòng ban
│   └── Migrations/                      : Thư mục chứa các bản Migration tự động sinh
│
└── NguyenDucAnh_24110202.Entity (Entity & DTO Layer)
    ├── PhongBan.cs                      : Entity Phòng ban
    ├── NhanVien.cs                      : Entity Nhân viên
    └── NhanVienDTO.cs                   : Data Transfer Object phục vụ hiển thị lên DataGridView
```

---

## 2. LUỒNG XỬ LÝ CHUẨN THEO ĐỀ BÀI

$$\text{GUI (Windows Forms)} \longrightarrow \text{BUS (Nghiệp vụ)} \longrightarrow \text{DAL (Truy cập dữ liệu)} \longrightarrow \text{Cơ sở dữ liệu}$$

- **Tầng GUI:** Chỉ gọi tầng BUS, hoàn toàn không gọi `DbContext`, không gọi `DbSet` hay `SaveChanges()`.
- **Tầng BUS:** Độc lập với WinForms, chịu trách nhiệm thẩm định tính hợp lệ của dữ liệu (Rỗng, độ dài chuỗi, số dương, tuổi hợp lệ, kiểm tra trùng mã).
- **Tầng DAL:** Tầng duy nhất giao tiếp với CSDL thông qua Entity Framework Code First. Hoàn toàn không phụ thuộc WinForms Controls.
- **Tầng Entity:** Định nghĩa cấu trúc thực thể với Data Annotations và quan hệ 1-N (Navigation Properties).

---

## 3. MÔ HÌNH DỮ LIỆU & RÀNG BUỘC (DATA ANNOTATIONS)

### 3.1. Entity `PhongBan`
- `MaPB`: `string(10)`, Khóa chính (`[Key]`, `[StringLength(10)]`).
- `TenPB`: `string(100)`, Bắt buộc (`[Required]`, `[StringLength(100)]`).
- Navigation Property: `public virtual ICollection<NhanVien> NhanViens { get; set; }`

### 3.2. Entity `NhanVien`
- `MaNV`: `string(20)`, Khóa chính (`[Key]`, `[StringLength(20)]`).
- `HoTen`: `string(100)`, Bắt buộc (`[Required]`, `[StringLength(100)]`).
- `GioiTinh`: `bool` (True là Nam, False là Nữ).
- `NgaySinh`: `DateTime`, Bắt buộc.
- `DiaChi`: `string(200)`, Có thể null (`[StringLength(200)]`).
- `Luong`: `decimal(18,2)`, Bắt buộc (`[Column(TypeName = "decimal(18,2)")]`).
- `MaPB`: `string(10)`, Khóa ngoại bắt buộc (`[Required]`, `[ForeignKey(nameof(MaPB))]`).
- Navigation Property: `public virtual PhongBan? PhongBan { get; set; }`

---

## 4. CẤU HÌNH KẾT NỐI CƠ SỞ DỮ LIỆU (APP.CONFIG)

Chuỗi kết nối được cấu hình trong file `NguyenDucAnh_24110202\App.config`:

```xml
<?xml version="1.0" encoding="utf-8" ?>
<configuration>
  <connectionStrings>
    <!-- Mặc định kết nối SQL Server máy hiện tại / phòng máy: . hoặc .\SQLEXPRESS hoặc (localdb)\MSSQLLocalDB -->
    <add name="QuanLyNhanVienDB" 
         connectionString="Data Source=.;Initial Catalog=QuanLyNhanVienDB;Integrated Security=True;TrustServerCertificate=True" 
         providerName="Microsoft.Data.SqlClient" />
  </connectionStrings>
</configuration>
```

> **Ghi chú:** Khi chạy ở phòng máy hoặc máy cá nhân, bạn có thể chỉnh sửa `Data Source` thành:
> - `Data Source=.` (SQL Server mặc định)
> - `Data Source=.\SQLEXPRESS` (SQL Server Express)
> - `Data Source=(localdb)\MSSQLLocalDB` (LocalDB)

---

## 5. DỮ LIỆU MẪU ĐƯỢC SEED TỰ ĐỘNG

Dữ liệu mẫu từ đề bài đã được cấu hình trong `QuanLyNhanVienDbContext.cs` và sinh ra trong Migration `20261107033503_InitialCreate.cs`:

1. **NV001** - Nguyễn Văn An - Nam - 15/05/1990 - 123 Lý Thường Kiệt, Hà Nội - 8.500.000 - Phòng Kế Toán
2. **NV002** - Trần Thị Bình - Nữ - 22/08/1992 - 45 Nguyễn Trãi, Hà Nội - 7.200.000 - Phòng Hành Chính
3. **NV003** - Lê Văn Cường - Nam - 03/03/1988 - 75 Trần Phú, Hà Nội - 9.000.000 - Phòng Kỹ Thuật
4. **NV004** - Phạm Thị Dung - Nữ - 10/11/1995 - 56 Cầu Giấy, Hà Nội - 7.800.000 - Phòng Kinh Doanh
5. **NV005** - Hoàng Văn Em - Nam - 26/12/1991 - 90 Bạch Mai, Hà Nội - 8.200.000 - Phòng Kỹ Thuật

Ngoài ra, file kịch bản SQL nguyên bản `QuanLyNhanVienDB.sql` cũng được kết xuất sẵn trong thư mục gốc của Solution để dễ dàng import thủ công vào SSMS nếu cần.

---

## 6. HƯỚNG DẪN THỰC THI & SỬ DỤNG GIAO DIỆN

1. Mở file `NguyenDucAnh_24110202.sln` bằng Visual Studio 2022 (hoặc mở solution từ VS Code).
2. Nhấn `F5` hoặc chạy lệnh `dotnet run --project NguyenDucAnh_24110202` để khởi chạy chương trình.
3. Các chức năng trên Form:
   - **Mới:** Làm mới toàn bộ ô nhập liệu, bỏ chọn dòng trên bảng, mở khóa ô Mã nhân viên để thêm mới.
   - **Thêm:** Nhập đầy đủ thông tin nhân viên, chọn phòng ban và nhấn "Thêm" (hoặc phím Enter). Hệ thống tự động kiểm tra tính hợp lệ và chống trùng lặp mã.
   - **Sửa:** Click chọn một dòng nhân viên trong bảng (Mã NV sẽ tự động khóa để bảo toàn khóa chính), cập nhật thông tin và nhấn "Sửa".
   - **Xóa:** Click chọn nhân viên cần xóa, nhấn "Xóa", xác nhận trong hộp thoại Yes/No.
   - **Tìm kiếm:** Nhập từ khóa (Mã NV hoặc Họ tên) vào ô tìm kiếm hoặc chọn phòng ban cần lọc rồi nhấn "Tìm kiếm".
   - **Thoát:** Đóng chương trình có hộp thoại xác nhận an toàn (hoặc phím Esc).
