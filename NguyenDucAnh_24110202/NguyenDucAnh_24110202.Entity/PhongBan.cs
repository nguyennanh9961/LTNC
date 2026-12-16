using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace NguyenDucAnh_24110202.Entity
{
    public class PhongBan
    {
        [Key]
        [StringLength(10)]
        public string MaPB { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string TenPB { get; set; } = string.Empty;

        // Navigation property: Một phòng ban có nhiều nhân viên
        public virtual ICollection<NhanVien> NhanViens { get; set; } = new List<NhanVien>();
    }
}
