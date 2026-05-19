using Quản_lý_cửa_hàng_coffee_Trung_Nguyên.DAL;
using Quản_lý_cửa_hàng_coffee_Trung_Nguyên.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Quản_lý_cửa_hàng_coffee_Trung_Nguyên.BLL
{
    public class SanPhamBLL
    {
        SanPhamDAL dal = new SanPhamDAL();

        public DataTable LayDanhSach() => dal.LayTatCa();

        public bool Them(SanPhamDTO sp) => dal.Them(sp);

        public bool Sua(SanPhamDTO sp) => dal.Sua(sp);
        public bool DoiTrangThaiNgungBan(string ma) => dal.DoiTrangThaiNgungBan(ma);

        public DataTable TimKiem(string keyword) => dal.TimKiem(keyword);

        public DataTable KiemTraTrung(string ma, string ten) => dal.KiemTraTrung(ma, ten);
    }
}
