using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entity;

[Table("PhongBan")]
public class PhongBan
{
    [Key, StringLength(10)]
    public string MaPB { get; set; } = "";
    [Required, StringLength(100)]
    public string TenPB { get; set; } = "";
    public virtual ICollection<NhanVien> NhanViens { get; set; } = new List<NhanVien>();
}

[Table("NhanVien")]
public class NhanVien
{
    [Key, StringLength(20)]
    public string MaNV { get; set; } = "";
    [Required, StringLength(100)]
    public string HoTen { get; set; } = "";
    public bool GioiTinh { get; set; }
    public DateTime NgaySinh { get; set; }
    [StringLength(200)]
    public string? DiaChi { get; set; }
    [Column(TypeName = "decimal(18,2)")]
    public decimal Luong { get; set; }
    [Required, StringLength(10)]
    public string MaPB { get; set; } = "";
    [ForeignKey(nameof(MaPB))]
    public virtual PhongBan PhongBan { get; set; } = null!;
}

public record NhanVienInput(string MaNV, string HoTen, bool GioiTinh, DateTime NgaySinh,
    string DiaChi, string Luong, string? MaPB);

public class NhanVienRow
{
    public string MaNV { get; set; } = "";
    public string HoTen { get; set; } = "";
    public bool GioiTinh { get; set; }
    public string GioiTinhText => GioiTinh ? "Nam" : "Nữ";
    public DateTime NgaySinh { get; set; }
    public string? DiaChi { get; set; }
    public decimal Luong { get; set; }
    public string MaPB { get; set; } = "";
    public string TenPB { get; set; } = "";
}

public interface INhanVienRepository
{
    void Initialize();
    List<PhongBan> GetDepartments();
    List<NhanVienRow> GetEmployees(string? keyword = null);
    bool EmployeeExists(string id);
    bool DepartmentExists(string id);
    void Add(NhanVien employee);
    void Update(NhanVien employee);
    void Delete(string id);
}
