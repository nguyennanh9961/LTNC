using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace NguyenDucAnh_24110202.DAL.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PhongBans",
                columns: table => new
                {
                    MaPB = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    TenPB = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PhongBans", x => x.MaPB);
                });

            migrationBuilder.CreateTable(
                name: "NhanViens",
                columns: table => new
                {
                    MaNV = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    HoTen = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    GioiTinh = table.Column<bool>(type: "bit", nullable: false),
                    NgaySinh = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DiaChi = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Luong = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MaPB = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NhanViens", x => x.MaNV);
                    table.ForeignKey(
                        name: "FK_NhanViens_PhongBans_MaPB",
                        column: x => x.MaPB,
                        principalTable: "PhongBans",
                        principalColumn: "MaPB",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "PhongBans",
                columns: new[] { "MaPB", "TenPB" },
                values: new object[,]
                {
                    { "PB01", "Phòng Kế Toán" },
                    { "PB02", "Phòng Hành Chính" },
                    { "PB03", "Phòng Kỹ Thuật" },
                    { "PB04", "Phòng Kinh Doanh" }
                });

            migrationBuilder.InsertData(
                table: "NhanViens",
                columns: new[] { "MaNV", "DiaChi", "GioiTinh", "HoTen", "Luong", "MaPB", "NgaySinh" },
                values: new object[,]
                {
                    { "NV001", "123 Lý Thường Kiệt, Hà Nội", true, "Nguyễn Văn An", 8500000m, "PB01", new DateTime(1990, 5, 15, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { "NV002", "45 Nguyễn Trãi, Hà Nội", false, "Trần Thị Bình", 7200000m, "PB02", new DateTime(1992, 8, 22, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { "NV003", "75 Trần Phú, Hà Nội", true, "Lê Văn Cường", 9000000m, "PB03", new DateTime(1988, 3, 3, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { "NV004", "56 Cầu Giấy, Hà Nội", false, "Phạm Thị Dung", 7800000m, "PB04", new DateTime(1995, 11, 10, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { "NV005", "90 Bạch Mai, Hà Nội", true, "Hoàng Văn Em", 8200000m, "PB03", new DateTime(1991, 12, 26, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.CreateIndex(
                name: "IX_NhanViens_MaPB",
                table: "NhanViens",
                column: "MaPB");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "NhanViens");

            migrationBuilder.DropTable(
                name: "PhongBans");
        }
    }
}
