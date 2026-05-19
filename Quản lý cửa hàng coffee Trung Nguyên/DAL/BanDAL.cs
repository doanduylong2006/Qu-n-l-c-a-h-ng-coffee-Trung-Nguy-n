using Quản_lý_cửa_hàng_coffee_Trung_Nguyên.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Quản_lý_cửa_hàng_coffee_Trung_Nguyên.DAL
{
    public class BanDAL
    {
        DataHelper db = new DataHelper();

        
        public DataTable LayTatCaBan()
        {
            string sql = "SELECT * FROM Ban ORDER BY LEN(MaBan), MaBan";
            return db.GetDataTable(sql);
        }

        
        public bool ThemBan(BanDTO ban)
        {
            // Khi thêm mới, mặc định trạng thái sẽ là N'Trống'
            string sql = $"INSERT INTO Ban VALUES ('{ban.MaBan}', N'{ban.TenBan}', N'Trống')";
            return db.ExecuteNonQuery(sql);
        }

        
        public bool XoaBan(string maBan)
        {
            string sql = $"DELETE FROM Ban WHERE MaBan = '{maBan}'";
            return db.ExecuteNonQuery(sql);
        }

        public DataTable TimKiem(string keyword)
        {
            string sql = $"SELECT * FROM Ban WHERE TenBan LIKE N'%{keyword}%'";
            return db.GetDataTable(sql);
        }

        public bool CapNhatTrangThai(string maBan, string trangThaiMoi)
        {
            string sql = $"UPDATE Ban SET TrangThai = N'{trangThaiMoi}' WHERE MaBan = '{maBan}'";
            return db.ExecuteNonQuery(sql);
        }

        
        public bool KiemTraTrungMa(string maBan)
        {
            string sql = $"SELECT * FROM Ban WHERE MaBan = '{maBan}'";
            DataTable dt = db.GetDataTable(sql);
            return dt.Rows.Count > 0;
        }


        public bool KiemTraTrungTen(string tenBan)
        {
            // Sử dụng tham số N để hỗ trợ tiếng Việt có dấu khi so sánh
            string sql = $"SELECT * FROM Ban WHERE TenBan = N'{tenBan}'";
            DataTable dt = db.GetDataTable(sql);
            return dt.Rows.Count > 0;
        }
    }
}
