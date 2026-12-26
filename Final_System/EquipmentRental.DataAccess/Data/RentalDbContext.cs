// [DATAACCESS] [EF-CORE] DbContext Code-First: cấu hình bảng, ràng buộc Unique/Check, DeleteBehavior và SeedData mẫu
using System.Configuration;
using EquipmentRental.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;

namespace EquipmentRental.DataAccess.Data;

public class RentalDbContext : DbContext
{
    // Chuỗi kết nối mặc định dùng chung cho OnConfiguring, Factory và Program.cs (khi App.config thiếu)
    public const string DefaultConnectionString =
        "Server=localhost,1433;Database=EquipmentRentalDB;User Id=sa;Password=Password123!;TrustServerCertificate=True;MultipleActiveResultSets=True";

    // --- Khai báo 6 DbSet tương ứng 6 bảng trong CSDL ---
    public DbSet<Category> Categories { get; set; } = null!; // Bảng danh mục thiết bị
    public DbSet<Equipment> Equipments { get; set; } = null!; // Bảng thiết bị & tồn kho
    public DbSet<Customer> Customers { get; set; } = null!; // Bảng khách hàng
    public DbSet<RentalOrder> RentalOrders { get; set; } = null!; // Bảng phiếu thuê
    public DbSet<RentalOrderDetail> RentalOrderDetails { get; set; } = null!; // Bảng chi tiết phiếu thuê (N-N)
    public DbSet<Payment> Payments { get; set; } = null!; // Bảng giao dịch cọc/thanh toán/hoàn cọc

    public RentalDbContext() { } // Constructor rỗng cho công cụ design-time / kế thừa
    public RentalDbContext(DbContextOptions<RentalDbContext> options) : base(options) { } // Constructor nhận cấu hình từ DI [DI]

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured) // Chỉ tự cấu hình khi chưa được DI truyền options vào
            optionsBuilder.UseSqlServer(ConfigurationManager.ConnectionStrings["EquipmentRentalDB"]?.ConnectionString ?? DefaultConnectionString); // Lấy từ App.config hoặc fallback mặc định
    }

    // --- Cấu hình Fluent API (Index Unique, Check Constraint, kiểu decimal, hành vi xóa khóa ngoại) ---
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Category>().HasIndex(c => c.CategoryName).IsUnique(); // Không cho phép trùng tên danh mục

        modelBuilder.Entity<Equipment>(e =>
        {
            e.HasIndex(x => x.Code).IsUnique(); // Mã thiết bị là duy nhất
            e.Property(x => x.DailyRate).HasColumnType("decimal(18,2)"); // Kiểu tiền tệ chính xác 2 chữ số thập phân
            e.Property(x => x.DepositAmount).HasColumnType("decimal(18,2)"); // Kiểu tiền cọc chính xác
            e.Property(x => x.Status).HasDefaultValue("Sẵn sàng"); // Giá trị mặc định ở DB
            e.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Equipments_TotalQty", "[TotalQty] >= 0"); // Tổng kho không được âm
                t.HasCheckConstraint("CK_Equipments_AvailableQty", "[AvailableQty] >= 0 AND [AvailableQty] <= [TotalQty]"); // Tồn khả dụng nằm trong [0, TotalQty]
            });
            e.HasOne(x => x.Category).WithMany(c => c.Equipments).HasForeignKey(x => x.CategoryId).OnDelete(DeleteBehavior.Restrict); // Chặn xóa danh mục khi còn thiết bị
        });

        modelBuilder.Entity<Customer>(e =>
        {
            e.HasIndex(x => x.Phone).IsUnique(); // Không trùng SĐT khách hàng
            e.HasIndex(x => x.IdentityCard).IsUnique(); // Không trùng số CCCD/CMND
        });

        modelBuilder.Entity<RentalOrder>(e =>
        {
            e.HasIndex(x => x.OrderCode).IsUnique(); // Mã phiếu thuê duy nhất
            e.Property(x => x.TotalDeposit).HasColumnType("decimal(18,2)"); // Kiểu tiền cọc tổng
            e.Property(x => x.TotalAmount).HasColumnType("decimal(18,2)"); // Kiểu tổng tiền thanh toán
            e.Property(x => x.Status).HasDefaultValue("Đang thuê"); // Trạng thái mặc định khi tạo phiếu
            e.HasOne(x => x.Customer).WithMany(c => c.RentalOrders).HasForeignKey(x => x.CustomerId).OnDelete(DeleteBehavior.Restrict); // Chặn xóa khách đã có phiếu thuê
        });

        modelBuilder.Entity<RentalOrderDetail>(e =>
        {
            e.Property(x => x.UnitDailyRate).HasColumnType("decimal(18,2)"); // Đơn giá thuê chốt lúc tạo phiếu
            e.Property(x => x.UnitDeposit).HasColumnType("decimal(18,2)"); // Đơn giá cọc chốt lúc tạo phiếu
            e.Property(x => x.DamageFee).HasColumnType("decimal(18,2)").HasDefaultValue(0m); // Phí hư hỏng mặc định 0
            e.ToTable(t => t.HasCheckConstraint("CK_RentalOrderDetails_Quantity", "[Quantity] > 0")); // Số lượng thuê mỗi dòng phải > 0
            e.HasOne(x => x.RentalOrder).WithMany(o => o.RentalOrderDetails).HasForeignKey(x => x.RentalOrderId).OnDelete(DeleteBehavior.Cascade); // Xóa phiếu thuê sẽ xóa chi tiết theo
            e.HasOne(x => x.Equipment).WithMany(eq => eq.RentalOrderDetails).HasForeignKey(x => x.EquipmentId).OnDelete(DeleteBehavior.Restrict); // Chặn xóa thiết bị đã có lịch sử thuê
        });

        modelBuilder.Entity<Payment>(e =>
        {
            e.Property(x => x.Amount).HasColumnType("decimal(18,2)"); // Kiểu tiền giao dịch
            e.HasOne(x => x.RentalOrder).WithMany(o => o.Payments).HasForeignKey(x => x.RentalOrderId).OnDelete(DeleteBehavior.Cascade); // Xóa phiếu thuê sẽ xóa thanh toán theo
        });

        SeedData(modelBuilder); // Nạp dữ liệu mẫu tĩnh khi tạo Migration
    }

    // --- Dữ liệu mẫu tĩnh (ngày cố định 2026-12-xx để Migration không đổi mỗi lần chạy) ---
    private static void SeedData(ModelBuilder m)
    {
        m.Entity<Category>().HasData( // 4 danh mục mẫu
            new Category { CategoryId = 1, CategoryName = "Máy ảnh & Quay phim", Description = "Máy quay cinema, mirrorless 4K/8K và ống kính chuyên dụng" },
            new Category { CategoryId = 2, CategoryName = "Ánh sáng & Studio", Description = "Đèn LED công suất cao, softbox, chân đèn và phụ kiện studio" },
            new Category { CategoryId = 3, CategoryName = "Âm thanh & Micro", Description = "Micro không dây, mixer, loa sự kiện và máy ghi âm" },
            new Category { CategoryId = 4, CategoryName = "Trình chiếu & Sự kiện", Description = "Máy chiếu độ sáng cao, màn hình LED và gimbal chống rung" });

        m.Entity<Equipment>().HasData( // 10 thiết bị mẫu (9 sẵn sàng, 1 bảo trì)
            new Equipment { EquipmentId = 1, CategoryId = 1, Code = "CAM-FX3", Name = "Sony FX3 Cinema Line", DailyRate = 650000m, DepositAmount = 5000000m, TotalQty = 3, AvailableQty = 3, Status = "Sẵn sàng" },
            new Equipment { EquipmentId = 2, CategoryId = 1, Code = "CAM-R5", Name = "Canon EOS R5 Mirrorless", DailyRate = 550000m, DepositAmount = 4000000m, TotalQty = 4, AvailableQty = 3, Status = "Sẵn sàng" },
            new Equipment { EquipmentId = 3, CategoryId = 1, Code = "LENS-2470GM", Name = "Sony FE 24-70mm f/2.8 GM II", DailyRate = 300000m, DepositAmount = 2500000m, TotalQty = 5, AvailableQty = 5, Status = "Sẵn sàng" },
            new Equipment { EquipmentId = 4, CategoryId = 4, Code = "GIM-RS4P", Name = "DJI RS 4 Pro Gimbal", DailyRate = 250000m, DepositAmount = 1500000m, TotalQty = 6, AvailableQty = 5, Status = "Sẵn sàng" },
            new Equipment { EquipmentId = 5, CategoryId = 4, Code = "DRN-MAVIC3", Name = "DJI Mavic 3 Pro Cine", DailyRate = 750000m, DepositAmount = 6000000m, TotalQty = 4, AvailableQty = 4, Status = "Sẵn sàng" },
            new Equipment { EquipmentId = 6, CategoryId = 2, Code = "LGT-600D", Name = "Aputure LS 600d Pro LED", DailyRate = 400000m, DepositAmount = 2500000m, TotalQty = 3, AvailableQty = 2, Status = "Sẵn sàng" },
            new Equipment { EquipmentId = 7, CategoryId = 2, Code = "LGT-300X", Name = "Amaran 300c RGBWW", DailyRate = 220000m, DepositAmount = 1200000m, TotalQty = 5, AvailableQty = 5, Status = "Sẵn sàng" },
            new Equipment { EquipmentId = 8, CategoryId = 3, Code = "MIC-RODEPRO", Name = "Rode Wireless PRO Dual", DailyRate = 180000m, DepositAmount = 1000000m, TotalQty = 8, AvailableQty = 6, Status = "Sẵn sàng" },
            new Equipment { EquipmentId = 9, CategoryId = 4, Code = "PRJ-FH52", Name = "Epson EB-FH52 FullHD 4000Lm", DailyRate = 450000m, DepositAmount = 3000000m, TotalQty = 4, AvailableQty = 3, Status = "Sẵn sàng" },
            new Equipment { EquipmentId = 10, CategoryId = 3, Code = "MIX-ZOOML8", Name = "Zoom LiveTrak L-8 Mixer", DailyRate = 280000m, DepositAmount = 1800000m, TotalQty = 2, AvailableQty = 2, Status = "Bảo trì" });

        m.Entity<Customer>().HasData( // 5 khách hàng mẫu
            new Customer { CustomerId = 1, FullName = "Nguyễn Minh Hoàng", Phone = "0901234567", IdentityCard = "079095001234", Address = "124 Nguyễn Huệ, Quận 1, TP.HCM", CreatedAt = new DateTime(2026, 11, 10, 9, 0, 0) },
            new Customer { CustomerId = 2, FullName = "Trần Thảo Vy", Phone = "0912345678", IdentityCard = "079198004567", Address = "45 Võ Văn Tần, Quận 3, TP.HCM", CreatedAt = new DateTime(2026, 11, 15, 14, 30, 0) },
            new Customer { CustomerId = 3, FullName = "Lê Quốc Bảo", Phone = "0987654321", IdentityCard = "001092008910", Address = "88 Hoàng Văn Thụ, Phú Nhuận, TP.HCM", CreatedAt = new DateTime(2026, 11, 22, 10, 15, 0) },
            new Customer { CustomerId = 4, FullName = "Phạm Ngọc Hân", Phone = "0934567890", IdentityCard = "048199003211", Address = "19 Điện Biên Phủ, Bình Thạnh, TP.HCM", CreatedAt = new DateTime(2026, 12, 1, 8, 45, 0) },
            new Customer { CustomerId = 5, FullName = "Đặng Gia Huy", Phone = "0978112233", IdentityCard = "075094007788", Address = "210 Cách Mạng Tháng 8, Quận 10, TP.HCM", CreatedAt = new DateTime(2026, 12, 5, 16, 0, 0) });

        m.Entity<RentalOrder>().HasData( // 4 phiếu thuê mẫu (1 đã trả, 2 đang thuê, 1 quá hạn)
            new RentalOrder { RentalOrderId = 1, CustomerId = 1, OrderCode = "PT-20261201-001", RentDate = new DateTime(2026, 12, 1, 9, 0, 0), ExpectedReturnDate = new DateTime(2026, 12, 4, 18, 0, 0), ActualReturnDate = new DateTime(2026, 12, 4, 17, 30, 0), TotalDeposit = 5000000m, TotalAmount = 1950000m, Status = "Đã trả" },
            new RentalOrder { RentalOrderId = 2, CustomerId = 2, OrderCode = "PT-20261214-001", RentDate = new DateTime(2026, 12, 14, 8, 30, 0), ExpectedReturnDate = new DateTime(2026, 12, 20, 18, 0, 0), TotalDeposit = 5500000m, TotalAmount = 0m, Status = "Đang thuê" },
            new RentalOrder { RentalOrderId = 3, CustomerId = 3, OrderCode = "PT-20261210-001", RentDate = new DateTime(2026, 12, 10, 10, 0, 0), ExpectedReturnDate = new DateTime(2026, 12, 13, 18, 0, 0), TotalDeposit = 4500000m, TotalAmount = 0m, Status = "Quá hạn" },
            new RentalOrder { RentalOrderId = 4, CustomerId = 4, OrderCode = "PT-20261215-001", RentDate = new DateTime(2026, 12, 15, 9, 15, 0), ExpectedReturnDate = new DateTime(2026, 12, 18, 18, 0, 0), TotalDeposit = 3000000m, TotalAmount = 0m, Status = "Đang thuê" });

        m.Entity<RentalOrderDetail>().HasData( // 6 dòng chi tiết tương ứng 4 phiếu thuê mẫu
            new RentalOrderDetail { DetailId = 1, RentalOrderId = 1, EquipmentId = 1, Quantity = 1, UnitDailyRate = 650000m, UnitDeposit = 5000000m, DamageFee = 0m, Note = "Thuê quay TVC" },
            new RentalOrderDetail { DetailId = 2, RentalOrderId = 2, EquipmentId = 2, Quantity = 1, UnitDailyRate = 550000m, UnitDeposit = 4000000m, DamageFee = 0m, Note = "Chụp lookbook" },
            new RentalOrderDetail { DetailId = 3, RentalOrderId = 2, EquipmentId = 4, Quantity = 1, UnitDailyRate = 250000m, UnitDeposit = 1500000m, DamageFee = 0m, Note = "Kèm pin mở rộng" },
            new RentalOrderDetail { DetailId = 4, RentalOrderId = 3, EquipmentId = 6, Quantity = 1, UnitDailyRate = 400000m, UnitDeposit = 2500000m, DamageFee = 0m, Note = "Đèn key studio" },
            new RentalOrderDetail { DetailId = 5, RentalOrderId = 3, EquipmentId = 8, Quantity = 2, UnitDailyRate = 180000m, UnitDeposit = 1000000m, DamageFee = 0m, Note = "2 bộ micro phỏng vấn" },
            new RentalOrderDetail { DetailId = 6, RentalOrderId = 4, EquipmentId = 9, Quantity = 1, UnitDailyRate = 450000m, UnitDeposit = 3000000m, DamageFee = 0m, Note = "Hội thảo cuối năm" });

        m.Entity<Payment>().HasData( // 5 giao dịch thanh toán mẫu (4 đặt cọc, 1 hoàn cọc)
            new Payment { PaymentId = 1, RentalOrderId = 1, PaymentDate = new DateTime(2026, 12, 1, 9, 0, 0), Amount = 5000000m, PaymentType = "Đặt cọc", PaymentMethod = "Chuyển khoản", Note = "Thu cọc đơn PT-20261201-001" },
            new Payment { PaymentId = 2, RentalOrderId = 1, PaymentDate = new DateTime(2026, 12, 4, 17, 30, 0), Amount = 3050000m, PaymentType = "Hoàn cọc", PaymentMethod = "Chuyển khoản", Note = "Hoàn cọc sau khi trừ 3 ngày thuê" },
            new Payment { PaymentId = 3, RentalOrderId = 2, PaymentDate = new DateTime(2026, 12, 14, 8, 30, 0), Amount = 5500000m, PaymentType = "Đặt cọc", PaymentMethod = "Tiền mặt", Note = "Thu cọc đơn PT-20261214-001" },
            new Payment { PaymentId = 4, RentalOrderId = 3, PaymentDate = new DateTime(2026, 12, 10, 10, 0, 0), Amount = 4500000m, PaymentType = "Đặt cọc", PaymentMethod = "Chuyển khoản", Note = "Thu cọc đơn PT-20261210-001" },
            new Payment { PaymentId = 5, RentalOrderId = 4, PaymentDate = new DateTime(2026, 12, 15, 9, 15, 0), Amount = 3000000m, PaymentType = "Đặt cọc", PaymentMethod = "Tiền mặt", Note = "Thu cọc đơn PT-20261215-001" });
    }
}
