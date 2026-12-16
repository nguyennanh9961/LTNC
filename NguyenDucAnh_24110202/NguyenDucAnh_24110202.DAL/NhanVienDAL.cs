using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using NguyenDucAnh_24110202.Entity;

namespace NguyenDucAnh_24110202.DAL
{
    public class NhanVienDAL
    {
        public List<NhanVien> GetAll()
        {
            using var context = new QuanLyNhanVienDbContext();
            return context.NhanViens
                .Include(nv => nv.PhongBan)
                .OrderBy(nv => nv.MaNV)
                .ToList();
        }

        public NhanVien? GetById(string maNV)
        {
            using var context = new QuanLyNhanVienDbContext();
            return context.NhanViens
                .Include(nv => nv.PhongBan)
                .FirstOrDefault(nv => nv.MaNV == maNV);
        }

        public bool CheckExists(string maNV)
        {
            using var context = new QuanLyNhanVienDbContext();
            return context.NhanViens.Any(nv => nv.MaNV == maNV);
        }

        public bool Add(NhanVien nhanVien)
        {
            using var context = new QuanLyNhanVienDbContext();
            context.NhanViens.Add(nhanVien);
            return context.SaveChanges() > 0;
        }

        public bool Update(NhanVien nhanVien)
        {
            using var context = new QuanLyNhanVienDbContext();
            var existing = context.NhanViens.FirstOrDefault(nv => nv.MaNV == nhanVien.MaNV);
            if (existing == null)
            {
                return false;
            }

            existing.HoTen = nhanVien.HoTen;
            existing.GioiTinh = nhanVien.GioiTinh;
            existing.NgaySinh = nhanVien.NgaySinh;
            existing.DiaChi = nhanVien.DiaChi;
            existing.Luong = nhanVien.Luong;
            existing.MaPB = nhanVien.MaPB;

            return context.SaveChanges() > 0;
        }

        public bool Delete(string maNV)
        {
            using var context = new QuanLyNhanVienDbContext();
            var existing = context.NhanViens.FirstOrDefault(nv => nv.MaNV == maNV);
            if (existing == null)
            {
                return false;
            }

            context.NhanViens.Remove(existing);
            return context.SaveChanges() > 0;
        }

        public List<NhanVien> Search(string? keyword, string? maPB)
        {
            using var context = new QuanLyNhanVienDbContext();
            IQueryable<NhanVien> query = context.NhanViens.Include(nv => nv.PhongBan);

            if (!string.IsNullOrWhiteSpace(maPB) && maPB != "ALL")
            {
                query = query.Where(nv => nv.MaPB == maPB);
            }

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                string kw = keyword.Trim().ToLower();
                query = query.Where(nv => nv.MaNV.ToLower().Contains(kw) || nv.HoTen.ToLower().Contains(kw));
            }

            return query.OrderBy(nv => nv.MaNV).ToList();
        }
    }
}
