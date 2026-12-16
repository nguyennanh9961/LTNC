using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using NguyenDucAnh_24110202.Entity;

namespace NguyenDucAnh_24110202.DAL
{
    public class PhongBanDAL
    {
        public List<PhongBan> GetAll()
        {
            using var context = new QuanLyNhanVienDbContext();
            return context.PhongBans
                .OrderBy(pb => pb.MaPB)
                .ToList();
        }

        public PhongBan? GetById(string maPB)
        {
            using var context = new QuanLyNhanVienDbContext();
            return context.PhongBans
                .FirstOrDefault(pb => pb.MaPB == maPB);
        }

        public bool CheckExists(string maPB)
        {
            using var context = new QuanLyNhanVienDbContext();
            return context.PhongBans.Any(pb => pb.MaPB == maPB);
        }
    }
}
