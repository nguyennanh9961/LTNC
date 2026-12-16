using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NguyenDucAnh_24110202.Entity
{
    public class NhanVien
    {
        [Key]
        [StringLength(20)]
        public string MaNV { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string HoTen { get; set; } = string.Empty;

        // true là Nam, false là Nữ
        [Required]
        public bool GioiTinh { get; set; }

        [Required]
        public DateTime NgaySinh { get; set; }

        [StringLength(200)]
        public string? DiaChi { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Luong { get; set; }

        [Required]
        [StringLength(10)]
        public string MaPB { get; set; } = string.Empty;

        // Navigation property: Mỗi nhân viên thuộc một phòng ban
        [ForeignKey(nameof(MaPB))]
        public virtual PhongBan? PhongBan { get; set; }
    }
}
