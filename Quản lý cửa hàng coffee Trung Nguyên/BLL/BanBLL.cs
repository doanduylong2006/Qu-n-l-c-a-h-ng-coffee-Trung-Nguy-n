using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Data;
using Quản_lý_cửa_hàng_coffee_Trung_Nguyên.DAL;
using Quản_lý_cửa_hàng_coffee_Trung_Nguyên.DTO;

namespace Quản_lý_cửa_hàng_coffee_Trung_Nguyên.BLL
{
    public class BanBLL
    {
        BanDAL dal = new BanDAL();
        public DataTable LayDanhSach() => dal.LayTatCaBan();
        public bool Them(BanDTO ban) => dal.ThemBan(ban);
        public bool Xoa(string ma) => dal.XoaBan(ma);
        public DataTable TimKiem(string keyword) => dal.TimKiem(keyword);
        public bool KiemTraTrung(string ma) => dal.KiemTraTrungMa(ma);

        public bool KiemTraTrungTen(string tenBan)
        {
            DataTable dt = dal.LayTatCaBan();
            foreach (DataRow row in dt.Rows)
            {
                if (row["TenBan"].ToString().Trim().ToLower() == tenBan.Trim().ToLower())
                    return true;
            }
            return false;
        }
    }
}
