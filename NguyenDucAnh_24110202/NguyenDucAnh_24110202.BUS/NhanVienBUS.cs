using System;
using System.Collections.Generic;
using System.Linq;
using NguyenDucAnh_24110202.DAL;
using NguyenDucAnh_24110202.Entity;

namespace NguyenDucAnh_24110202.BUS
{
    public class NhanVienBUS
    {
        private readonly NhanVienDAL _nhanVienDAL;

        public NhanVienBUS()
        {
            _nhanVienDAL = new NhanVienDAL();
        }

        public void InitializeDatabase()
        {
            DbInitializer.Initialize();
        }

        public List<NhanVienDTO> GetAllDTO()
        {
            var list = _nhanVienDAL.GetAll();
            return list.Select(MapToDTO).ToList();
        }

        public NhanVien? GetByMa(string maNV)
        {
            if (string.IsNullOrWhiteSpace(maNV))
            {
                return null;
            }
            return _nhanVienDAL.GetById(maNV.Trim());
        }

        public void ThemNhanVien(NhanVien nhanVien)
        {
            ValidateNhanVien(nhanVien, isUpdate: false);

            nhanVien.MaNV = nhanVien.MaNV.Trim();
            nhanVien.HoTen = nhanVien.HoTen.Trim();
            nhanVien.MaPB = nhanVien.MaPB.Trim();
            if (nhanVien.DiaChi != null)
            {
                nhanVien.DiaChi = nhanVien.DiaChi.Trim();
            }

            if (_nhanVienDAL.CheckExists(nhanVien.MaNV))
            {
                throw new InvalidOperationException($"Mã nhân viên '{nhanVien.MaNV}' đã tồn tại trong hệ thống. Vui lòng nhập mã khác!");
            }

            bool result = _nhanVienDAL.Add(nhanVien);
            if (!result)
            {
                throw new Exception("Thêm mới nhân viên thất bại do lỗi cơ sở dữ liệu!");
            }
        }

        public void SuaNhanVien(NhanVien nhanVien)
        {
            ValidateNhanVien(nhanVien, isUpdate: true);

            nhanVien.MaNV = nhanVien.MaNV.Trim();
            nhanVien.HoTen = nhanVien.HoTen.Trim();
            nhanVien.MaPB = nhanVien.MaPB.Trim();
            if (nhanVien.DiaChi != null)
            {
                nhanVien.DiaChi = nhanVien.DiaChi.Trim();
            }

            if (!_nhanVienDAL.CheckExists(nhanVien.MaNV))
            {
                throw new InvalidOperationException($"Không tìm thấy nhân viên có mã '{nhanVien.MaNV}' để cập nhật!");
            }

            bool result = _nhanVienDAL.Update(nhanVien);
            if (!result)
            {
                throw new Exception("Cập nhật thông tin nhân viên thất bại do lỗi cơ sở dữ liệu!");
            }
        }

        public void XoaNhanVien(string maNV)
        {
            if (string.IsNullOrWhiteSpace(maNV))
            {
                throw new ArgumentException("Mã nhân viên cần xóa không được để trống!");
            }

            maNV = maNV.Trim();

            if (!_nhanVienDAL.CheckExists(maNV))
            {
                throw new InvalidOperationException($"Không tìm thấy nhân viên có mã '{maNV}' để xóa!");
            }

            bool result = _nhanVienDAL.Delete(maNV);
            if (!result)
            {
                throw new Exception("Xóa nhân viên thất bại do lỗi cơ sở dữ liệu!");
            }
        }

        public List<NhanVienDTO> TimKiem(string? keyword, string? maPB)
        {
            var list = _nhanVienDAL.Search(keyword, maPB);
            return list.Select(MapToDTO).ToList();
        }

        private static NhanVienDTO MapToDTO(NhanVien nv)
        {
            return new NhanVienDTO
            {
                MaNV = nv.MaNV,
                HoTen = nv.HoTen,
                GioiTinh = nv.GioiTinh,
                NgaySinh = nv.NgaySinh,
                DiaChi = nv.DiaChi ?? string.Empty,
                Luong = nv.Luong,
                MaPB = nv.MaPB,
                TenPB = nv.PhongBan?.TenPB ?? string.Empty
            };
        }

        private void ValidateNhanVien(NhanVien nv, bool isUpdate)
        {
            if (nv == null)
            {
                throw new ArgumentNullException(nameof(nv), "Thông tin nhân viên không được để trống!");
            }

            // 1. Mã nhân viên bắt buộc, tối đa 20 ký tự
            if (string.IsNullOrWhiteSpace(nv.MaNV))
            {
                throw new ArgumentException("Mã nhân viên không được để trống!");
            }

            if (nv.MaNV.Trim().Length > 20)
            {
                throw new ArgumentException("Mã nhân viên không được vượt quá 20 ký tự!");
            }

            // 2. Họ và tên bắt buộc, tối đa 100 ký tự
            if (string.IsNullOrWhiteSpace(nv.HoTen))
            {
                throw new ArgumentException("Họ và tên nhân viên không được để trống!");
            }

            if (nv.HoTen.Trim().Length > 100)
            {
                throw new ArgumentException("Họ và tên không được vượt quá 100 ký tự!");
            }

            // 3. Phòng ban bắt buộc
            if (string.IsNullOrWhiteSpace(nv.MaPB) || nv.MaPB == "[ Chọn phòng ban ]")
            {
                throw new ArgumentException("Vui lòng chọn phòng ban cho nhân viên!");
            }

            // 4. Ngày sinh không được lớn hơn ngày hiện tại
            if (nv.NgaySinh.Date > DateTime.Today)
            {
                throw new ArgumentException("Ngày sinh không được lớn hơn ngày hiện tại!");
            }

            // 5. Địa chỉ tối đa 200 ký tự
            if (!string.IsNullOrEmpty(nv.DiaChi) && nv.DiaChi.Trim().Length > 200)
            {
                throw new ArgumentException("Địa chỉ không được vượt quá 200 ký tự!");
            }

            // 6. Lương phải lớn hơn 0
            if (nv.Luong <= 0)
            {
                throw new ArgumentException("Lương nhân viên phải là số lớn hơn 0!");
            }
        }
    }
}
