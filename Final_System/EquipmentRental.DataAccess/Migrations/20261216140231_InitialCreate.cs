using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EquipmentRental.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoryName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.CategoryId);
                });

            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    CustomerId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    IdentityCard = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.CustomerId);
                });

            migrationBuilder.CreateTable(
                name: "Equipments",
                columns: table => new
                {
                    EquipmentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    DailyRate = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DepositAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalQty = table.Column<int>(type: "int", nullable: false),
                    AvailableQty = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false, defaultValue: "Sẵn sàng")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Equipments", x => x.EquipmentId);
                    table.CheckConstraint("CK_Equipments_AvailableQty", "[AvailableQty] >= 0 AND [AvailableQty] <= [TotalQty]");
                    table.CheckConstraint("CK_Equipments_TotalQty", "[TotalQty] >= 0");
                    table.ForeignKey(
                        name: "FK_Equipments_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "CategoryId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RentalOrders",
                columns: table => new
                {
                    RentalOrderId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    OrderCode = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    RentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ExpectedReturnDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ActualReturnDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TotalDeposit = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false, defaultValue: "Đang thuê")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RentalOrders", x => x.RentalOrderId);
                    table.ForeignKey(
                        name: "FK_RentalOrders_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "CustomerId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Payments",
                columns: table => new
                {
                    PaymentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RentalOrderId = table.Column<int>(type: "int", nullable: false),
                    PaymentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PaymentType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    PaymentMethod = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Note = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Payments", x => x.PaymentId);
                    table.ForeignKey(
                        name: "FK_Payments_RentalOrders_RentalOrderId",
                        column: x => x.RentalOrderId,
                        principalTable: "RentalOrders",
                        principalColumn: "RentalOrderId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RentalOrderDetails",
                columns: table => new
                {
                    DetailId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RentalOrderId = table.Column<int>(type: "int", nullable: false),
                    EquipmentId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitDailyRate = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    UnitDeposit = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DamageFee = table.Column<decimal>(type: "decimal(18,2)", nullable: false, defaultValue: 0m),
                    Note = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RentalOrderDetails", x => x.DetailId);
                    table.CheckConstraint("CK_RentalOrderDetails_Quantity", "[Quantity] > 0");
                    table.ForeignKey(
                        name: "FK_RentalOrderDetails_Equipments_EquipmentId",
                        column: x => x.EquipmentId,
                        principalTable: "Equipments",
                        principalColumn: "EquipmentId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RentalOrderDetails_RentalOrders_RentalOrderId",
                        column: x => x.RentalOrderId,
                        principalTable: "RentalOrders",
                        principalColumn: "RentalOrderId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "CategoryName", "Description" },
                values: new object[,]
                {
                    { 1, "Máy ảnh & Quay phim", "Máy quay cinema, mirrorless 4K/8K và ống kính chuyên dụng" },
                    { 2, "Ánh sáng & Studio", "Đèn LED công suất cao, softbox, chân đèn và phụ kiện studio" },
                    { 3, "Âm thanh & Micro", "Micro không dây, mixer, loa sự kiện và máy ghi âm" },
                    { 4, "Trình chiếu & Sự kiện", "Máy chiếu độ sáng cao, màn hình LED và gimbal chống rung" }
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Address", "CreatedAt", "FullName", "IdentityCard", "Phone" },
                values: new object[,]
                {
                    { 1, "124 Nguyễn Huệ, Quận 1, TP.HCM", new DateTime(2026, 11, 10, 9, 0, 0, 0, DateTimeKind.Unspecified), "Nguyễn Minh Hoàng", "079095001234", "0901234567" },
                    { 2, "45 Võ Văn Tần, Quận 3, TP.HCM", new DateTime(2026, 11, 15, 14, 30, 0, 0, DateTimeKind.Unspecified), "Trần Thảo Vy", "079198004567", "0912345678" },
                    { 3, "88 Hoàng Văn Thụ, Phú Nhuận, TP.HCM", new DateTime(2026, 11, 22, 10, 15, 0, 0, DateTimeKind.Unspecified), "Lê Quốc Bảo", "001092008910", "0987654321" },
                    { 4, "19 Điện Biên Phủ, Bình Thạnh, TP.HCM", new DateTime(2026, 12, 1, 8, 45, 0, 0, DateTimeKind.Unspecified), "Phạm Ngọc Hân", "048199003211", "0934567890" },
                    { 5, "210 Cách Mạng Tháng 8, Quận 10, TP.HCM", new DateTime(2026, 12, 5, 16, 0, 0, 0, DateTimeKind.Unspecified), "Đặng Gia Huy", "075094007788", "0978112233" }
                });

            migrationBuilder.InsertData(
                table: "Equipments",
                columns: new[] { "EquipmentId", "AvailableQty", "CategoryId", "Code", "DailyRate", "DepositAmount", "Name", "Status", "TotalQty" },
                values: new object[,]
                {
                    { 1, 3, 1, "CAM-FX3", 650000m, 5000000m, "Sony FX3 Cinema Line", "Sẵn sàng", 3 },
                    { 2, 3, 1, "CAM-R5", 550000m, 4000000m, "Canon EOS R5 Mirrorless", "Sẵn sàng", 4 },
                    { 3, 5, 1, "LENS-2470GM", 300000m, 2500000m, "Sony FE 24-70mm f/2.8 GM II", "Sẵn sàng", 5 },
                    { 4, 5, 4, "GIM-RS4P", 250000m, 1500000m, "DJI RS 4 Pro Gimbal", "Sẵn sàng", 6 },
                    { 5, 4, 4, "DRN-MAVIC3", 750000m, 6000000m, "DJI Mavic 3 Pro Cine", "Sẵn sàng", 4 },
                    { 6, 2, 2, "LGT-600D", 400000m, 2500000m, "Aputure LS 600d Pro LED", "Sẵn sàng", 3 },
                    { 7, 5, 2, "LGT-300X", 220000m, 1200000m, "Amaran 300c RGBWW", "Sẵn sàng", 5 },
                    { 8, 6, 3, "MIC-RODEPRO", 180000m, 1000000m, "Rode Wireless PRO Dual", "Sẵn sàng", 8 },
                    { 9, 3, 4, "PRJ-FH52", 450000m, 3000000m, "Epson EB-FH52 FullHD 4000Lm", "Sẵn sàng", 4 },
                    { 10, 2, 3, "MIX-ZOOML8", 280000m, 1800000m, "Zoom LiveTrak L-8 Mixer", "Bảo trì", 2 }
                });

            migrationBuilder.InsertData(
                table: "RentalOrders",
                columns: new[] { "RentalOrderId", "ActualReturnDate", "CustomerId", "ExpectedReturnDate", "OrderCode", "RentDate", "Status", "TotalAmount", "TotalDeposit" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 12, 4, 17, 30, 0, 0, DateTimeKind.Unspecified), 1, new DateTime(2026, 12, 4, 18, 0, 0, 0, DateTimeKind.Unspecified), "PT-20261201-001", new DateTime(2026, 12, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "Đã trả", 1950000m, 5000000m },
                    { 2, null, 2, new DateTime(2026, 12, 20, 18, 0, 0, 0, DateTimeKind.Unspecified), "PT-20261214-001", new DateTime(2026, 12, 14, 8, 30, 0, 0, DateTimeKind.Unspecified), "Đang thuê", 0m, 5500000m },
                    { 3, null, 3, new DateTime(2026, 12, 13, 18, 0, 0, 0, DateTimeKind.Unspecified), "PT-20261210-001", new DateTime(2026, 12, 10, 10, 0, 0, 0, DateTimeKind.Unspecified), "Quá hạn", 0m, 4500000m },
                    { 4, null, 4, new DateTime(2026, 12, 18, 18, 0, 0, 0, DateTimeKind.Unspecified), "PT-20261215-001", new DateTime(2026, 12, 15, 9, 15, 0, 0, DateTimeKind.Unspecified), "Đang thuê", 0m, 3000000m }
                });

            migrationBuilder.InsertData(
                table: "Payments",
                columns: new[] { "PaymentId", "Amount", "Note", "PaymentDate", "PaymentMethod", "PaymentType", "RentalOrderId" },
                values: new object[,]
                {
                    { 1, 5000000m, "Thu cọc đơn PT-20261201-001", new DateTime(2026, 12, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "Chuyển khoản", "Đặt cọc", 1 },
                    { 2, 3050000m, "Hoàn cọc sau khi trừ 3 ngày thuê", new DateTime(2026, 12, 4, 17, 30, 0, 0, DateTimeKind.Unspecified), "Chuyển khoản", "Hoàn cọc", 1 },
                    { 3, 5500000m, "Thu cọc đơn PT-20261214-001", new DateTime(2026, 12, 14, 8, 30, 0, 0, DateTimeKind.Unspecified), "Tiền mặt", "Đặt cọc", 2 },
                    { 4, 4500000m, "Thu cọc đơn PT-20261210-001", new DateTime(2026, 12, 10, 10, 0, 0, 0, DateTimeKind.Unspecified), "Chuyển khoản", "Đặt cọc", 3 },
                    { 5, 3000000m, "Thu cọc đơn PT-20261215-001", new DateTime(2026, 12, 15, 9, 15, 0, 0, DateTimeKind.Unspecified), "Tiền mặt", "Đặt cọc", 4 }
                });

            migrationBuilder.InsertData(
                table: "RentalOrderDetails",
                columns: new[] { "DetailId", "EquipmentId", "Note", "Quantity", "RentalOrderId", "UnitDailyRate", "UnitDeposit" },
                values: new object[,]
                {
                    { 1, 1, "Thuê quay TVC", 1, 1, 650000m, 5000000m },
                    { 2, 2, "Chụp lookbook", 1, 2, 550000m, 4000000m },
                    { 3, 4, "Kèm pin mở rộng", 1, 2, 250000m, 1500000m },
                    { 4, 6, "Đèn key studio", 1, 3, 400000m, 2500000m },
                    { 5, 8, "2 bộ micro phỏng vấn", 2, 3, 180000m, 1000000m },
                    { 6, 9, "Hội thảo cuối năm", 1, 4, 450000m, 3000000m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Categories_CategoryName",
                table: "Categories",
                column: "CategoryName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Customers_IdentityCard",
                table: "Customers",
                column: "IdentityCard",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Customers_Phone",
                table: "Customers",
                column: "Phone",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Equipments_CategoryId",
                table: "Equipments",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Equipments_Code",
                table: "Equipments",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Payments_RentalOrderId",
                table: "Payments",
                column: "RentalOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_RentalOrderDetails_EquipmentId",
                table: "RentalOrderDetails",
                column: "EquipmentId");

            migrationBuilder.CreateIndex(
                name: "IX_RentalOrderDetails_RentalOrderId",
                table: "RentalOrderDetails",
                column: "RentalOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_RentalOrders_CustomerId",
                table: "RentalOrders",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_RentalOrders_OrderCode",
                table: "RentalOrders",
                column: "OrderCode",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Payments");

            migrationBuilder.DropTable(
                name: "RentalOrderDetails");

            migrationBuilder.DropTable(
                name: "Equipments");

            migrationBuilder.DropTable(
                name: "RentalOrders");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropTable(
                name: "Customers");
        }
    }
}
