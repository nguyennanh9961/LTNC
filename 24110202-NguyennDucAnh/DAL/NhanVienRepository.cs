using Entity;
using Microsoft.EntityFrameworkCore;

namespace DAL;

public class NhanVienRepository : INhanVienRepository
{
    public void Initialize()
    {
        using var db = new NhanVienContext();
        db.Database.Migrate();
    }

    public List<PhongBan> GetDepartments()
    {
        using var db = new NhanVienContext();
        return db.PhongBans.AsNoTracking().OrderBy(p => p.TenPB).ToList();
    }

    public List<NhanVienRow> GetEmployees(string? keyword = null)
    {
        using var db = new NhanVienContext();
        var query = db.NhanViens.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(keyword))
            query = query.Where(n => n.MaNV.Contains(keyword) || n.HoTen.Contains(keyword)
                || n.PhongBan.TenPB.Contains(keyword));
        return query.OrderBy(n => n.MaNV).Select(n => new NhanVienRow
        {
            MaNV = n.MaNV, HoTen = n.HoTen, GioiTinh = n.GioiTinh, NgaySinh = n.NgaySinh,
            DiaChi = n.DiaChi, Luong = n.Luong, MaPB = n.MaPB, TenPB = n.PhongBan.TenPB
        }).ToList();
    }

    public bool EmployeeExists(string id)
    {
        using var db = new NhanVienContext();
        return db.NhanViens.Any(n => n.MaNV == id);
    }

    public bool DepartmentExists(string id)
    {
        using var db = new NhanVienContext();
        return db.PhongBans.Any(n => n.MaPB == id);
    }

    public void Add(NhanVien employee)
    {
        using var db = new NhanVienContext();
        db.NhanViens.Add(employee);
        db.SaveChanges();
    }

    public void Update(NhanVien employee)
    {
        using var db = new NhanVienContext();
        var current = db.NhanViens.Find(employee.MaNV)
            ?? throw new InvalidOperationException("Nhân viên không còn tồn tại. Hãy nạp lại danh sách.");
        current.HoTen = employee.HoTen;
        current.GioiTinh = employee.GioiTinh;
        current.NgaySinh = employee.NgaySinh;
        current.DiaChi = employee.DiaChi;
        current.Luong = employee.Luong;
        current.MaPB = employee.MaPB;
        db.SaveChanges();
    }

    public void Delete(string id)
    {
        using var db = new NhanVienContext();
        var employee = db.NhanViens.Find(id)
            ?? throw new InvalidOperationException("Nhân viên không còn tồn tại. Hãy nạp lại danh sách.");
        db.NhanViens.Remove(employee);
        db.SaveChanges();
    }
}
