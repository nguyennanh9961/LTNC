using System;

namespace NguyenDucAnh_24110202.Entity
{
    public class NhanVienDTO
    {
        public string MaNV { get; set; } = string.Empty;
        public string HoTen { get; set; } = string.Empty;
        public bool GioiTinh { get; set; }
        public string GioiTinhText => GioiTinh ? "Nam" : "Nữ";
        public DateTime NgaySinh { get; set; }
        public string NgaySinhText => NgaySinh.ToString("dd/MM/yyyy");
        public string DiaChi { get; set; } = string.Empty;
        public decimal Luong { get; set; }
        public string LuongText => Luong.ToString("N0", new System.Globalization.CultureInfo("vi-VN"));
        public string MaPB { get; set; } = string.Empty;
        public string TenPB { get; set; } = string.Empty;
    }
}
