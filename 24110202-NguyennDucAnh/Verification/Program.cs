using BLL;
using DAL;
using Entity;
using Microsoft.EntityFrameworkCore;

int passed = 0;
void Check(bool condition, string name)
{
    if (!condition) throw new Exception("FAIL: " + name);
    Console.WriteLine("PASS: " + name); passed++;
}
var repo = new FakeRepository();
var service = new NhanVienService(repo);
var valid = new NhanVienInput(" NV_TEST ", " Nguyễn Văn Thử ", true, new(2000, 1, 1), "", "8.500.000", "KT");
void Reject(NhanVienInput input, string message)
{
    var before = repo.Writes;
    try { service.Add(input); throw new Exception("Accepted invalid input: " + message); }
    catch (BusinessException ex) { Check(ex.Message.Contains(message) && repo.Writes == before, message); }
}
Reject(valid with { MaNV = "   " }, "Mã nhân viên");
Reject(valid with { HoTen = "   " }, "Họ tên");
Reject(valid with { MaPB = null }, "chọn phòng ban");
Reject(valid with { MaPB = "MISSING" }, "Phòng ban không hợp lệ");
Reject(valid with { NgaySinh = DateTime.Today.AddDays(1) }, "Ngày sinh");
Reject(valid with { Luong = "0" }, "Lương");
Reject(valid with { Luong = "-10" }, "Lương");
Reject(valid with { Luong = "abc" }, "Lương");
Reject(valid with { Luong = "1.23.456" }, "Lương");
Reject(valid with { Luong = "1,123" }, "Lương");
Reject(valid with { Luong = "10000000000000000" }, "Lương");
Reject(valid with { MaNV = new string('a', 21) }, "20 ký tự");
Reject(valid with { HoTen = new string('a', 101) }, "100 ký tự");
Reject(valid with { DiaChi = new string('a', 201) }, "200 ký tự");
service.Add(valid);
Check(repo.Employee!.MaNV == "NV_TEST" && repo.Employee.HoTen == "Nguyễn Văn Thử" && repo.Employee.DiaChi == null && repo.Employee.Luong == 8500000, "Trim inputs, optional address, Vietnamese salary");
Reject(valid, "đã tồn tại");
try { service.Update("NV_TEST", valid with { MaNV = "OTHER" }); throw new Exception("Changed primary key"); }
catch (BusinessException ex) { Check(ex.Message.Contains("thay đổi mã"), "Immutable primary key"); }
service.Update("NV_TEST", valid with { Luong = "8500000,50" });
Check(repo.Employee!.Luong == 8500000.50m, "Update decimal salary");
repo.FailWrite = true;
try { service.Update("NV_TEST", valid); throw new Exception("Write failure ignored"); }
catch (BusinessException ex) { Check(ex.Message.Contains("Không lưu"), "Database write failure propagated"); }

using (var db = new NhanVienContext())
{
    var model = db.Model.FindEntityType(typeof(NhanVien))!;
    Check(model.FindProperty("Luong")!.GetColumnType() == "decimal(18,2)", "Decimal SQL mapping");
    Check(model.GetForeignKeys().Single().IsRequired, "Required department foreign key");
    Check(db.Database.GetMigrations().Any(), "Code First migration discovered");
}

if (args.Contains("--database"))
{
    var dbService = new NhanVienService();
    dbService.Initialize();
    Check(dbService.GetDepartments().Count >= 4, "Migrated departments");
    Check(dbService.GetEmployees().Count >= 5, "Seeded employees");
    var id = "T" + Guid.NewGuid().ToString("N")[..18];
    var employee = valid with { MaNV = id };
    var created = false;
    try
    {
        dbService.Add(employee); created = true;
        var reopened = new NhanVienService();
        Check(reopened.GetEmployees(id).Single().Luong == 8500000m, "Insert persists across contexts");
        try { reopened.Add(employee with { MaNV = " " + id + " " }); throw new Exception("Duplicate accepted"); }
        catch (BusinessException ex) { Check(ex.Message.Contains("đã tồn tại"), "MySQL duplicate rejected after trim"); }
        reopened.Update(id, employee with { HoTen = "Đã cập nhật", MaPB = "HC", Luong = "9000000,50" });
        var updated = new NhanVienService().GetEmployees(id).Single();
        Check(updated.HoTen == "Đã cập nhật" && updated.Luong == 9000000.50m && updated.MaPB == "HC" && updated.TenPB == "Phòng Hành Chính", "Update persisted with department name");
        Check(reopened.GetEmployees("Đã cập nhật").Any(n => n.MaNV == id), "Search by name");
        Check(reopened.GetEmployees("Phòng Hành Chính").Any(n => n.MaNV == id), "Search by department");
        reopened.Delete(id); created = false;
        Check(new NhanVienService().GetEmployees(id).Count == 0, "Delete persisted");
    }
    finally { if (created) dbService.Delete(id); }
    using var context = new NhanVienContext();
    Check(!context.Database.GetPendingMigrations().Any(), "All migrations applied");
}
Console.WriteLine($"Verified {passed} checks.");

sealed class FakeRepository : INhanVienRepository
{
    public NhanVien? Employee;
    public int Writes;
    public bool FailWrite;
    public void Initialize() { }
    public List<PhongBan> GetDepartments() => new();
    public List<NhanVienRow> GetEmployees(string? keyword = null) => new();
    public bool EmployeeExists(string id) => Employee?.MaNV == id;
    public bool DepartmentExists(string id) => id == "KT";
    public void Add(NhanVien employee) { Employee = employee; Writes++; }
    public void Update(NhanVien employee)
    {
        if (FailWrite) throw new DbUpdateException("Simulated failure");
        Employee = employee; Writes++;
    }
    public void Delete(string id) { Employee = null; Writes++; }
}
