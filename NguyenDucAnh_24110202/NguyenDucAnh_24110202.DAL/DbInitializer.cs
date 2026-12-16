using System;
using Microsoft.EntityFrameworkCore;

namespace NguyenDucAnh_24110202.DAL
{
    public static class DbInitializer
    {
        public static void Initialize()
        {
            using var context = new QuanLyNhanVienDbContext();
            // Tự động kiểm tra và áp dụng các Migration vào CSDL
            context.Database.Migrate();
        }
    }
}
