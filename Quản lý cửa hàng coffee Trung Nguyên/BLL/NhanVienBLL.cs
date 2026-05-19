using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Quản_lý_cửa_hàng_coffee_Trung_Nguyên.DAL;
using Quản_lý_cửa_hàng_coffee_Trung_Nguyên.DTO;

namespace Quản_lý_cửa_hàng_coffee_Trung_Nguyên.BLL
{
    public class NhanVienBLL
    {
        NhanVienDAL dal = new NhanVienDAL();

        public DataTable LayDanhSach() => dal.LayTatCa();

        public DataTable TimKiem(string keyword) => dal.TimKiem(keyword);

        public DataTable KiemTraDangNhap(string user, string pass)
        {
            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass)) return null;
            return dal.KiemTraDangNhap(user, pass);
        }

        public bool Them(NhanVienDTO nv) => dal.Them(nv);

        public bool Sua(NhanVienDTO nv) => dal.Sua(nv);

        public bool Xoa(string ma) => dal.Xoa(ma);

        public DataTable KiemTraTrung(string ma, string sdt, string user) => dal.KiemTraTrung(ma, sdt, user);
    }
}
