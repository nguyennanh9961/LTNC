# Quản lý nhân viên theo phòng ban

**24110202 – Nguyễn Đức Anh** · C# Windows Forms · .NET 8 · EF Core Code First · MySQL.

## Cách chạy nhanh trên máy này

1. Mở thư mục `C:\LTNC\24110202-NguyennDuc Anh` trong File Explorer.
2. Nhấp đúp **ChayUngDung.cmd**.
3. Chờ cửa sổ quản lý nhân viên mở. Bảng hiển thị đủ **NV001–NV005**, tên, giới tính, ngày sinh, địa chỉ, lương và phòng ban.

Không cần nhập mật khẩu hoặc mở Workbench. File chạy tự khởi động **MySQL riêng của bài tập ở 127.0.0.1:3307**, sau đó mở `dist/QuanLyNhanVien.exe`. Lần đầu, chương trình áp dụng migration, tạo database `qlnv_24110202`, 4 phòng ban và 5 nhân viên mẫu. Những lần sau, dữ liệu đã thêm/sửa/xóa được giữ nguyên.

Máy hiện tại đã có .NET 8 Desktop Runtime và MySQL Server 8.0. Nếu chép bài sang máy khác, cần cài hai thành phần này; để build mã nguồn cần thêm .NET SDK 8 trở lên hoặc Visual Studio có workload **.NET desktop development**.

**Nguyên nhân lỗi kết nối cũ:** dịch vụ MySQL ở cổng 3306 yêu cầu mật khẩu cho root. Bản sửa dùng một instance riêng từ bộ MySQL đã cài; không đổi mật khẩu hoặc dữ liệu của dịch vụ đó. Dữ liệu bài tập nằm tại `.local-mysql/data`; giữ thư mục này để giữ dữ liệu. Instance bài tập chỉ lắng nghe 127.0.0.1, dùng root mật khẩu trống theo lựa chọn của người dùng.

Đóng Form không dừng MySQL. Sau khi dùng xong, có thể dừng riêng instance bài tập bằng:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\scripts\Stop-Database.ps1
```

Lần chạy ChayUngDung.cmd tiếp theo sẽ khởi động lại nó, vẫn giữ dữ liệu.

## Chạy và sửa trong Visual Studio

1. Mở `QuanLyNhanVien.sln`.
2. Nhấp phải project **GUI** → **Set as Startup Project**.
3. Khởi động MySQL của bài bằng lệnh dưới trong PowerShell tại thư mục solution:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\scripts\Start-Database.ps1
```

4. Nhấn **F5**. Có thể chạy bằng dòng lệnh tương đương:

```powershell
dotnet run --project GUI
```

Sau khi sửa mã nguồn, đóng bản chạy cũ và cập nhật bản dist bằng:

```powershell
dotnet publish GUI/GUI.csproj -c Release -o dist --self-contained false
```

Nếu muốn sử dụng MySQL của riêng bạn, sửa NhanVienDb trong **GUI/App.config**, rồi build lại. Khi chạy trực tiếp bản phát hành, sửa **dist/App.config**. Chuỗi kết nối mặc định của bài:

```text
Server=127.0.0.1;Port=3307;Database=qlnv_24110202;User ID=root;Password=;CharSet=utf8mb4;Connection Timeout=5;
```

## Cách thao tác

- **Mới**: xóa dữ liệu nhập, bỏ chọn dòng/phòng ban, focus mã nhân viên, bật Thêm và tắt Sửa/Xóa.
- **Thêm**: nhập mã, họ tên, chọn phòng ban, giới tính, ngày sinh và lương; địa chỉ có thể trống. Enter thực hiện Thêm khi nút được bật.
- **Sửa**: chọn dòng trong bảng, thay đổi thông tin rồi nhấn Sửa. Không sửa mã nhân viên.
- **Xóa**: chọn dòng, nhấn Xóa và xác nhận. Chọn Không để giữ nguyên dữ liệu.
- **Tìm kiếm**: nhập mã, họ tên hoặc tên phòng ban. Để trống và tìm để hiện toàn bộ danh sách.
- **Thoát**, **Esc**, **X**: chỉ hỏi xác nhận một lần; chọn Không để tiếp tục làm việc.

Lương nhập `8500000`, `8.500.000` hoặc `8500000,50`. Lương phải lớn hơn 0; ngày sinh không vượt ngày hiện tại. Mã và họ tên bắt buộc; mã được loại bỏ khoảng trắng đầu/cuối trước khi kiểm tra trùng. Không thông báo thành công nếu lưu thất bại.

## Tổ chức ba tầng

| Project | Trách nhiệm |
|---|---|
| GUI | Giao diện WinForms; chỉ gọi BLL, không gọi DbContext/DbSet/SaveChanges |
| BLL | Kiểm tra nghiệp vụ, chuẩn hóa dữ liệu, mã trùng và lỗi |
| DAL | EF, DbContext, truy vấn, lưu, migration và dữ liệu mẫu; không tham chiếu WinForms |
| Entity | Data Annotations, khóa chính/ngoại, navigation hai chiều, DTO và hợp đồng repository |
| Verification | Kiểm tra nghiệp vụ, schema, migration và CRUD MySQL thật |
| GUI.Verification | Kiểm tra hành vi Form bằng repository kiểm thử, không ghi database thật |

Luồng: **GUI → BLL → DAL → MySQL**. GUI/MainForm.Designer.cs tạo điều khiển; GUI/MainForm.cs xử lý sự kiện. DAL/Migrations chứa migration Code First và snapshot. database.sql xuất từ migration để xem schema/seed, không dùng Database First hoặc EnsureCreated.

Đề có các từ “thể loại”, “sách”, “số lượng” không thuộc mô hình nhân viên. Bài làm áp dụng cho phòng ban, nhân viên và lương > 0. Hai cách viết Phòng Kỹ Thuật/Phòng Kỹ thuật được chuẩn hóa thành một phòng ban.

## Kiểm tra bản sửa

```powershell
dotnet build QuanLyNhanVien.sln -c Release
dotnet run --project Verification -- --database
dotnet run --project GUI.Verification
dotnet tool restore
dotnet ef migrations has-pending-model-changes --project DAL --startup-project DAL
```

Kiểm tra database tạo một mã nhân viên thử duy nhất, kiểm tra thêm/sửa/xóa/tìm kiếm và tồn tại qua nhiều DbContext, sau đó xóa chính bản ghi thử trong finally. Bản sửa đã chạy thành công với MySQL thật và đối chiếu đủ 5 nhân viên theo đề.

Đã sửa lỗi chọn dòng dựa vào CurrentRow cũ, phòng ban tự chọn lại khi nhấn Mới, định dạng lương phụ thuộc ngôn ngữ máy, nhãn/cột bị cắt và co giãn theo DPI. Bổ sung kiểm tra hồi quy cho chọn dòng, Mới, Enter, Esc, xác nhận, lỗi lưu và bố cục ở kích thước cửa sổ nhỏ nhất.
