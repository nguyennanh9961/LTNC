CREATE TABLE IF NOT EXISTS `__EFMigrationsHistory` (
    `MigrationId` varchar(150) CHARACTER SET utf8mb4 NOT NULL,
    `ProductVersion` varchar(32) CHARACTER SET utf8mb4 NOT NULL,
    CONSTRAINT `PK___EFMigrationsHistory` PRIMARY KEY (`MigrationId`)
) CHARACTER SET=utf8mb4;

START TRANSACTION;

ALTER DATABASE CHARACTER SET utf8mb4;

CREATE TABLE `PhongBan` (
    `MaPB` varchar(10) CHARACTER SET utf8mb4 NOT NULL,
    `TenPB` varchar(100) CHARACTER SET utf8mb4 NOT NULL,
    CONSTRAINT `PK_PhongBan` PRIMARY KEY (`MaPB`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `NhanVien` (
    `MaNV` varchar(20) CHARACTER SET utf8mb4 NOT NULL,
    `HoTen` varchar(100) CHARACTER SET utf8mb4 NOT NULL,
    `GioiTinh` tinyint(1) NOT NULL,
    `NgaySinh` datetime(6) NOT NULL,
    `DiaChi` varchar(200) CHARACTER SET utf8mb4 NULL,
    `Luong` decimal(18,2) NOT NULL,
    `MaPB` varchar(10) CHARACTER SET utf8mb4 NOT NULL,
    CONSTRAINT `PK_NhanVien` PRIMARY KEY (`MaNV`),
    CONSTRAINT `FK_NhanVien_PhongBan_MaPB` FOREIGN KEY (`MaPB`) REFERENCES `PhongBan` (`MaPB`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

INSERT INTO `PhongBan` (`MaPB`, `TenPB`)
VALUES ('HC', 'Phòng Hành Chính'),
('KD', 'Phòng Kinh doanh'),
('KT', 'Phòng Kế Toán'),
('KTH', 'Phòng Kỹ Thuật');

INSERT INTO `NhanVien` (`MaNV`, `DiaChi`, `GioiTinh`, `HoTen`, `Luong`, `MaPB`, `NgaySinh`)
VALUES ('NV001', '123 Lý Thường Kiệt, Hà Nội', TRUE, 'Nguyễn Văn An', 8500000.0, 'KT', TIMESTAMP '1990-05-15 00:00:00'),
('NV002', '45 Nguyễn Trãi, Hà Nội', FALSE, 'Trần Thị Bình', 7200000.0, 'HC', TIMESTAMP '1992-08-22 00:00:00'),
('NV003', '75 Trần Phú, Hà Nội', TRUE, 'Lê Văn Cường', 9000000.0, 'KTH', TIMESTAMP '1988-03-03 00:00:00'),
('NV004', '56 Cầu Giấy, Hà Nội', FALSE, 'Phạm Thị Dung', 7800000.0, 'KD', TIMESTAMP '1995-11-10 00:00:00'),
('NV005', '90 Bạch Mai, Hà Nội', TRUE, 'Hoàng Văn Em', 8200000.0, 'KTH', TIMESTAMP '1991-12-26 00:00:00');

CREATE INDEX `IX_NhanVien_MaPB` ON `NhanVien` (`MaPB`);

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20261107041059_InitialCreate', '8.0.22');

COMMIT;

