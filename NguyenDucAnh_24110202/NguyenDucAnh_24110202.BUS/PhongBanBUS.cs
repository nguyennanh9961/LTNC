using System;
using System.Collections.Generic;
using NguyenDucAnh_24110202.DAL;
using NguyenDucAnh_24110202.Entity;

namespace NguyenDucAnh_24110202.BUS
{
    public class PhongBanBUS
    {
        private readonly PhongBanDAL _phongBanDAL;

        public PhongBanBUS()
        {
            _phongBanDAL = new PhongBanDAL();
        }

        public List<PhongBan> GetAll()
        {
            return _phongBanDAL.GetAll();
        }

        public PhongBan? GetById(string maPB)
        {
            if (string.IsNullOrWhiteSpace(maPB))
            {
                return null;
            }
            return _phongBanDAL.GetById(maPB.Trim());
        }
    }
}
