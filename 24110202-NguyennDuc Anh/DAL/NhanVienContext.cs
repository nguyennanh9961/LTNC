using System.Configuration;
using Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace DAL;

public class NhanVienContext : DbContext
{
    public DbSet<PhongBan> PhongBans => Set<PhongBan>();
    public DbSet<NhanVien> NhanViens => Set<NhanVien>();
    //truy vấn/thao tác hai loại dữ liệu.

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        var configPath = Path.Combine(AppContext.BaseDirectory, "App.config");
        //Xác định file App.config cạnh chương trình đang chạy.
        var configuration = ConfigurationManager.OpenMappedExeConfiguration(
            new ExeConfigurationFileMap { ExeConfigFilename = configPath }, ConfigurationUserLevel.None);
        var connection = configuration.ConnectionStrings.ConnectionStrings["NhanVienDb"]?.ConnectionString;
        //Lấy chuỗi kết nối mang tên NhanVienDb.
        if (string.IsNullOrWhiteSpace(connection))
            throw new InvalidOperationException("Thiếu chuỗi kết nối NhanVienDb trong App.config cạnh chương trình.");
        optionsBuilder.UseMySql(connection, new MySqlServerVersion(new Version(8, 0, 36)));
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PhongBan>().HasData(
            new PhongBan { MaPB = "KT", TenPB = "Phòng Kế Toán" },
            new PhongBan { MaPB = "HC", TenPB = "Phòng Hành Chính" },
            new PhongBan { MaPB = "KTH", TenPB = "Phòng Kỹ Thuật" },
            new PhongBan { MaPB = "KD", TenPB = "Phòng Kinh doanh" });
        modelBuilder.Entity<NhanVien>().HasData(
            new NhanVien { MaNV = "NV001", HoTen = "Nguyễn Văn An", GioiTinh = true, NgaySinh = new(1990, 5, 15), DiaChi = "123 Lý Thường Kiệt, Hà Nội", Luong = 8500000m, MaPB = "KT" },
            new NhanVien { MaNV = "NV002", HoTen = "Trần Thị Bình", GioiTinh = false, NgaySinh = new(1992, 8, 22), DiaChi = "45 Nguyễn Trãi, Hà Nội", Luong = 7200000m, MaPB = "HC" },
            new NhanVien { MaNV = "NV003", HoTen = "Lê Văn Cường", GioiTinh = true, NgaySinh = new(1988, 3, 3), DiaChi = "75 Trần Phú, Hà Nội", Luong = 9000000m, MaPB = "KTH" },
            new NhanVien { MaNV = "NV004", HoTen = "Phạm Thị Dung", GioiTinh = false, NgaySinh = new(1995, 11, 10), DiaChi = "56 Cầu Giấy, Hà Nội", Luong = 7800000m, MaPB = "KD" },
            new NhanVien { MaNV = "NV005", HoTen = "Hoàng Văn Em", GioiTinh = true, NgaySinh = new(1991, 12, 26), DiaChi = "90 Bạch Mai, Hà Nội", Luong = 8200000m, MaPB = "KTH" });
    }
}

public class NhanVienContextFactory : IDesignTimeDbContextFactory<NhanVienContext>
{
    public NhanVienContext CreateDbContext(string[] args) => new();
}
