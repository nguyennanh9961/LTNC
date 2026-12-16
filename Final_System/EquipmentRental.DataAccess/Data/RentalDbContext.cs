using System.Configuration;
using EquipmentRental.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;

namespace EquipmentRental.DataAccess.Data;

/// <summary>
/// Ngữ cảnh cơ sở dữ liệu EF Core Code-First cho hệ thống Quản lý Cho thuê Thiết bị.
/// </summary>
public class RentalDbContext : DbContext
{
    public DbSet<Category> Categories { get; set; } = null!;
    public DbSet<Equipment> Equipments { get; set; } = null!;
    public DbSet<Customer> Customers { get; set; } = null!;
    public DbSet<RentalOrder> RentalOrders { get; set; } = null!;
    public DbSet<RentalOrderDetail> RentalOrderDetails { get; set; } = null!;
    public DbSet<Payment> Payments { get; set; } = null!;

    public RentalDbContext()
    {
    }

    public RentalDbContext(DbContextOptions<RentalDbContext> options) : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["EquipmentRentalDB"]?.ConnectionString
                ?? "Server=localhost,1433;Database=EquipmentRentalDB;User Id=sa;Password=Password123!;TrustServerCertificate=True;MultipleActiveResultSets=True";

            optionsBuilder.UseSqlServer(connectionString);
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Categories
        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasIndex(c => c.CategoryName).IsUnique();
        });

        // Equipments
        modelBuilder.Entity<Equipment>(entity =>
        {
            entity.HasIndex(e => e.Code).IsUnique();
            entity.Property(e => e.DailyRate).HasColumnType("decimal(18,2)");
            entity.Property(e => e.DepositAmount).HasColumnType("decimal(18,2)");
            entity.Property(e => e.Status).HasDefaultValue("Sẵn sàng");

            entity.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Equipments_TotalQty", "[TotalQty] >= 0");
                t.HasCheckConstraint("CK_Equipments_AvailableQty", "[AvailableQty] >= 0 AND [AvailableQty] <= [TotalQty]");
            });

            entity.HasOne(e => e.Category)
                .WithMany(c => c.Equipments)
                .HasForeignKey(e => e.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Customers
        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasIndex(c => c.Phone).IsUnique();
            entity.HasIndex(c => c.IdentityCard).IsUnique();
        });

        // RentalOrders
        modelBuilder.Entity<RentalOrder>(entity =>
        {
            entity.HasIndex(o => o.OrderCode).IsUnique();
            entity.Property(o => o.TotalDeposit).HasColumnType("decimal(18,2)");
            entity.Property(o => o.TotalAmount).HasColumnType("decimal(18,2)");
            entity.Property(o => o.Status).HasDefaultValue("Đang thuê");

            entity.HasOne(o => o.Customer)
                .WithMany(c => c.RentalOrders)
                .HasForeignKey(o => o.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // RentalOrderDetails
        modelBuilder.Entity<RentalOrderDetail>(entity =>
        {
            entity.Property(d => d.UnitDailyRate).HasColumnType("decimal(18,2)");
            entity.Property(d => d.UnitDeposit).HasColumnType("decimal(18,2)");
            entity.Property(d => d.DamageFee).HasColumnType("decimal(18,2)").HasDefaultValue(0m);

            entity.ToTable(t =>
            {
                t.HasCheckConstraint("CK_RentalOrderDetails_Quantity", "[Quantity] > 0");
            });

            entity.HasOne(d => d.RentalOrder)
                .WithMany(o => o.RentalOrderDetails)
                .HasForeignKey(d => d.RentalOrderId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(d => d.Equipment)
                .WithMany(e => e.RentalOrderDetails)
                .HasForeignKey(d => d.EquipmentId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Payments
        modelBuilder.Entity<Payment>(entity =>
        {
            entity.Property(p => p.Amount).HasColumnType("decimal(18,2)");

            entity.HasOne(p => p.RentalOrder)
                .WithMany(o => o.Payments)
                .HasForeignKey(p => p.RentalOrderId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>().HasData(
            new Category { CategoryId = 1, CategoryName = "Máy ảnh & Quay phim", Description = "Máy quay cinema, mirrorless 4K/8K và ống kính chuyên dụng" },
            new Category { CategoryId = 2, CategoryName = "Ánh sáng & Studio", Description = "Đèn LED công suất cao, softbox, chân đèn và phụ kiện studio" },
            new Category { CategoryId = 3, CategoryName = "Âm thanh & Micro", Description = "Micro không dây, mixer, loa sự kiện và máy ghi âm" },
            new Category { CategoryId = 4, CategoryName = "Trình chiếu & Sự kiện", Description = "Máy chiếu độ sáng cao, màn hình LED và gimbal chống rung" }
        );

        modelBuilder.Entity<Equipment>().HasData(
            new Equipment { EquipmentId = 1, CategoryId = 1, Code = "CAM-FX3", Name = "Sony FX3 Cinema Line", DailyRate = 650000m, DepositAmount = 5000000m, TotalQty = 3, AvailableQty = 3, Status = "Sẵn sàng" },
            new Equipment { EquipmentId = 2, CategoryId = 1, Code = "CAM-R5", Name = "Canon EOS R5 Mirrorless", DailyRate = 550000m, DepositAmount = 4000000m, TotalQty = 4, AvailableQty = 3, Status = "Sẵn sàng" },
            new Equipment { EquipmentId = 3, CategoryId = 1, Code = "LENS-2470GM", Name = "Sony FE 24-70mm f/2.8 GM II", DailyRate = 300000m, DepositAmount = 2500000m, TotalQty = 5, AvailableQty = 5, Status = "Sẵn sàng" },
            new Equipment { EquipmentId = 4, CategoryId = 4, Code = "GIM-RS4P", Name = "DJI RS 4 Pro Gimbal", DailyRate = 250000m, DepositAmount = 1500000m, TotalQty = 6, AvailableQty = 5, Status = "Sẵn sàng" },
            new Equipment { EquipmentId = 5, CategoryId = 4, Code = "DRN-MAVIC3", Name = "DJI Mavic 3 Pro Cine", DailyRate = 750000m, DepositAmount = 6000000m, TotalQty = 4, AvailableQty = 4, Status = "Sẵn sàng" },
            new Equipment { EquipmentId = 6, CategoryId = 2, Code = "LGT-600D", Name = "Aputure LS 600d Pro LED", DailyRate = 400000m, DepositAmount = 2500000m, TotalQty = 3, AvailableQty = 2, Status = "Sẵn sàng" },
            new Equipment { EquipmentId = 7, CategoryId = 2, Code = "LGT-300X", Name = "Amaran 300c RGBWW", DailyRate = 220000m, DepositAmount = 1200000m, TotalQty = 5, AvailableQty = 5, Status = "Sẵn sàng" },
            new Equipment { EquipmentId = 8, CategoryId = 3, Code = "MIC-RODEPRO", Name = "Rode Wireless PRO Dual", DailyRate = 180000m, DepositAmount = 1000000m, TotalQty = 8, AvailableQty = 6, Status = "Sẵn sàng" },
            new Equipment { EquipmentId = 9, CategoryId = 4, Code = "PRJ-FH52", Name = "Epson EB-FH52 FullHD 4000Lm", DailyRate = 450000m, DepositAmount = 3000000m, TotalQty = 4, AvailableQty = 3, Status = "Sẵn sàng" },
            new Equipment { EquipmentId = 10, CategoryId = 3, Code = "MIX-ZOOML8", Name = "Zoom LiveTrak L-8 Mixer", DailyRate = 280000m, DepositAmount = 1800000m, TotalQty = 2, AvailableQty = 2, Status = "Bảo trì" }
        );

        modelBuilder.Entity<Customer>().HasData(
            new Customer { CustomerId = 1, FullName = "Nguyễn Minh Hoàng", Phone = "0901234567", IdentityCard = "079095001234", Address = "124 Nguyễn Huệ, Quận 1, TP.HCM", CreatedAt = new DateTime(2026, 11, 10, 9, 0, 0) },
            new Customer { CustomerId = 2, FullName = "Trần Thảo Vy", Phone = "0912345678", IdentityCard = "079198004567", Address = "45 Võ Văn Tần, Quận 3, TP.HCM", CreatedAt = new DateTime(2026, 11, 15, 14, 30, 0) },
            new Customer { CustomerId = 3, FullName = "Lê Quốc Bảo", Phone = "0987654321", IdentityCard = "001092008910", Address = "88 Hoàng Văn Thụ, Phú Nhuận, TP.HCM", CreatedAt = new DateTime(2026, 11, 22, 10, 15, 0) },
            new Customer { CustomerId = 4, FullName = "Phạm Ngọc Hân", Phone = "0934567890", IdentityCard = "048199003211", Address = "19 Điện Biên Phủ, Bình Thạnh, TP.HCM", CreatedAt = new DateTime(2026, 12, 1, 8, 45, 0) },
            new Customer { CustomerId = 5, FullName = "Đặng Gia Huy", Phone = "0978112233", IdentityCard = "075094007788", Address = "210 Cách Mạng Tháng 8, Quận 10, TP.HCM", CreatedAt = new DateTime(2026, 12, 5, 16, 0, 0) }
        );

        modelBuilder.Entity<RentalOrder>().HasData(
            new RentalOrder
            {
                RentalOrderId = 1,
                CustomerId = 1,
                OrderCode = "PT-20261201-001",
                RentDate = new DateTime(2026, 12, 1, 9, 0, 0),
                ExpectedReturnDate = new DateTime(2026, 12, 4, 18, 0, 0),
                ActualReturnDate = new DateTime(2026, 12, 4, 17, 30, 0),
                TotalDeposit = 5000000m,
                TotalAmount = 1950000m,
                Status = "Đã trả"
            },
            new RentalOrder
            {
                RentalOrderId = 2,
                CustomerId = 2,
                OrderCode = "PT-20261214-001",
                RentDate = new DateTime(2026, 12, 14, 8, 30, 0),
                ExpectedReturnDate = new DateTime(2026, 12, 20, 18, 0, 0),
                ActualReturnDate = null,
                TotalDeposit = 5500000m,
                TotalAmount = 0m,
                Status = "Đang thuê"
            },
            new RentalOrder
            {
                RentalOrderId = 3,
                CustomerId = 3,
                OrderCode = "PT-20261210-001",
                RentDate = new DateTime(2026, 12, 10, 10, 0, 0),
                ExpectedReturnDate = new DateTime(2026, 12, 13, 18, 0, 0),
                ActualReturnDate = null,
                TotalDeposit = 4500000m,
                TotalAmount = 0m,
                Status = "Quá hạn"
            },
            new RentalOrder
            {
                RentalOrderId = 4,
                CustomerId = 4,
                OrderCode = "PT-20261215-001",
                RentDate = new DateTime(2026, 12, 15, 9, 15, 0),
                ExpectedReturnDate = new DateTime(2026, 12, 18, 18, 0, 0),
                ActualReturnDate = null,
                TotalDeposit = 3000000m,
                TotalAmount = 0m,
                Status = "Đang thuê"
            }
        );

        modelBuilder.Entity<RentalOrderDetail>().HasData(
            new RentalOrderDetail { DetailId = 1, RentalOrderId = 1, EquipmentId = 1, Quantity = 1, UnitDailyRate = 650000m, UnitDeposit = 5000000m, DamageFee = 0m, Note = "Thuê quay TVC" },
            new RentalOrderDetail { DetailId = 2, RentalOrderId = 2, EquipmentId = 2, Quantity = 1, UnitDailyRate = 550000m, UnitDeposit = 4000000m, DamageFee = 0m, Note = "Chụp lookbook" },
            new RentalOrderDetail { DetailId = 3, RentalOrderId = 2, EquipmentId = 4, Quantity = 1, UnitDailyRate = 250000m, UnitDeposit = 1500000m, DamageFee = 0m, Note = "Kèm pin mở rộng" },
            new RentalOrderDetail { DetailId = 4, RentalOrderId = 3, EquipmentId = 6, Quantity = 1, UnitDailyRate = 400000m, UnitDeposit = 2500000m, DamageFee = 0m, Note = "Đèn key studio" },
            new RentalOrderDetail { DetailId = 5, RentalOrderId = 3, EquipmentId = 8, Quantity = 2, UnitDailyRate = 180000m, UnitDeposit = 1000000m, DamageFee = 0m, Note = "2 bộ micro phỏng vấn" },
            new RentalOrderDetail { DetailId = 6, RentalOrderId = 4, EquipmentId = 9, Quantity = 1, UnitDailyRate = 450000m, UnitDeposit = 3000000m, DamageFee = 0m, Note = "Hội thảo cuối năm" }
        );

        modelBuilder.Entity<Payment>().HasData(
            new Payment { PaymentId = 1, RentalOrderId = 1, PaymentDate = new DateTime(2026, 12, 1, 9, 0, 0), Amount = 5000000m, PaymentType = "Đặt cọc", PaymentMethod = "Chuyển khoản", Note = "Thu cọc đơn PT-20261201-001" },
            new Payment { PaymentId = 2, RentalOrderId = 1, PaymentDate = new DateTime(2026, 12, 4, 17, 30, 0), Amount = 3050000m, PaymentType = "Hoàn cọc", PaymentMethod = "Chuyển khoản", Note = "Hoàn cọc sau khi trừ 3 ngày thuê" },
            new Payment { PaymentId = 3, RentalOrderId = 2, PaymentDate = new DateTime(2026, 12, 14, 8, 30, 0), Amount = 5500000m, PaymentType = "Đặt cọc", PaymentMethod = "Tiền mặt", Note = "Thu cọc đơn PT-20261214-001" },
            new Payment { PaymentId = 4, RentalOrderId = 3, PaymentDate = new DateTime(2026, 12, 10, 10, 0, 0), Amount = 4500000m, PaymentType = "Đặt cọc", PaymentMethod = "Chuyển khoản", Note = "Thu cọc đơn PT-20261210-001" },
            new Payment { PaymentId = 5, RentalOrderId = 4, PaymentDate = new DateTime(2026, 12, 15, 9, 15, 0), Amount = 3000000m, PaymentType = "Đặt cọc", PaymentMethod = "Tiền mặt", Note = "Thu cọc đơn PT-20261215-001" }
        );
    }
}
