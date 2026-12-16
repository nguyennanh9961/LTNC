using System;
using System.Configuration;
using Microsoft.EntityFrameworkCore;
using NguyenDucAnh_24110202.Entity;

namespace NguyenDucAnh_24110202.DAL
{
    public class QuanLyNhanVienDbContext : DbContext
    {
        public DbSet<PhongBan> PhongBans { get; set; } = null!;
        public DbSet<NhanVien> NhanViens { get; set; } = null!;

        public QuanLyNhanVienDbContext()
        {
        }

        public QuanLyNhanVienDbContext(DbContextOptions<QuanLyNhanVienDbContext> options) : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // Đọc chuỗi kết nối từ cấu hình App.config theo yêu cầu kỹ thuật
                string connectionString = ConfigurationManager.ConnectionStrings["QuanLyNhanVienDB"]?.ConnectionString
                    ?? "Data Source=.;Initial Catalog=QuanLyNhanVienDB;Integrated Security=True;TrustServerCertificate=True";

                optionsBuilder.UseSqlServer(connectionString);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Thiết lập quan hệ 1-N: Một phòng ban có nhiều nhân viên, mỗi nhân viên thuộc một phòng ban
            modelBuilder.Entity<NhanVien>()
                .HasOne(nv => nv.PhongBan)
                .WithMany(pb => pb.NhanViens)
                .HasForeignKey(nv => nv.MaPB)
                .OnDelete(DeleteBehavior.Restrict);

            // Cấu hình kiểu dữ liệu decimal(18,2) cho Lương
            modelBuilder.Entity<NhanVien>()
                .Property(nv => nv.Luong)
                .HasColumnType("decimal(18,2)");

            // =========================================================================
            // DATA SEEDING: Khởi tạo dữ liệu mẫu theo đúng yêu cầu đề bài
            // =========================================================================
            modelBuilder.Entity<PhongBan>().HasData(
                new PhongBan { MaPB = "PB01", TenPB = "Phòng Kế Toán" },
                new PhongBan { MaPB = "PB02", TenPB = "Phòng Hành Chính" },
                new PhongBan { MaPB = "PB03", TenPB = "Phòng Kỹ Thuật" },
                new PhongBan { MaPB = "PB04", TenPB = "Phòng Kinh Doanh" }
            );

            modelBuilder.Entity<NhanVien>().HasData(
                new NhanVien
                {
                    MaNV = "NV001",
                    HoTen = "Nguyễn Văn An",
                    GioiTinh = true, // Nam
                    NgaySinh = new DateTime(1990, 5, 15),
                    DiaChi = "123 Lý Thường Kiệt, Hà Nội",
                    Luong = 8500000m,
                    MaPB = "PB01"
                },
                new NhanVien
                {
                    MaNV = "NV002",
                    HoTen = "Trần Thị Bình",
                    GioiTinh = false, // Nữ
                    NgaySinh = new DateTime(1992, 8, 22),
                    DiaChi = "45 Nguyễn Trãi, Hà Nội",
                    Luong = 7200000m,
                    MaPB = "PB02"
                },
                new NhanVien
                {
                    MaNV = "NV003",
                    HoTen = "Lê Văn Cường",
                    GioiTinh = true, // Nam
                    NgaySinh = new DateTime(1988, 3, 3),
                    DiaChi = "75 Trần Phú, Hà Nội",
                    Luong = 9000000m,
                    MaPB = "PB03"
                },
                new NhanVien
                {
                    MaNV = "NV004",
                    HoTen = "Phạm Thị Dung",
                    GioiTinh = false, // Nữ
                    NgaySinh = new DateTime(1995, 11, 10),
                    DiaChi = "56 Cầu Giấy, Hà Nội",
                    Luong = 7800000m,
                    MaPB = "PB04"
                },
                new NhanVien
                {
                    MaNV = "NV005",
                    HoTen = "Hoàng Văn Em",
                    GioiTinh = true, // Nam
                    NgaySinh = new DateTime(1991, 12, 26),
                    DiaChi = "90 Bạch Mai, Hà Nội",
                    Luong = 8200000m,
                    MaPB = "PB03"
                }
            );
        }
    }
}
