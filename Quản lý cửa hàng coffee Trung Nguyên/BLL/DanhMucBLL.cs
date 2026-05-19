using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Quản_lý_cửa_hàng_coffee_Trung_Nguyên.DAL;
using Quản_lý_cửa_hàng_coffee_Trung_Nguyên.DTO;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Quản_lý_cửa_hàng_coffee_Trung_Nguyên.BLL
{
    public class DanhMucBLL
    {
        DanhMucDAL dal = new DanhMucDAL();

        public DataTable LayDanhSach() => dal.LayTatCaDanhMuc();

        public bool Them(DanhMucDTO dm) => dal.ThemLoai(dm);

        public bool Sua(DanhMucDTO dm) => dal.SuaLoai(dm);

        public bool Xoa(string maLoai) => dal.XoaLoai(maLoai);

        public bool KiemTraTrungMa(string maLoai) => dal.KiemTraTrungMa(maLoai);

        public DataTable TimKiem(string keyword) => dal.TimKiemLoai(keyword);

        public bool KiemTraDaBan(string maLoai) => dal.KiemTraLoaiDaTungBan(maLoai);

    }
}
