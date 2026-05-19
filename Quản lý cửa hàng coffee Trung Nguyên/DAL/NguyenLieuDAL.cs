using Quản_lý_cửa_hàng_coffee_Trung_Nguyên.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Quản_lý_cửa_hàng_coffee_Trung_Nguyên.DAL
{
    public class NguyenLieuDAL
    {
        DataHelper db = new DataHelper();

        public DataTable LayTatCa() => db.GetDataTable("SELECT * FROM NguyenLieu");

        public bool Them(NguyenLieuDTO nl)
        {
            string sql = $"INSERT INTO NguyenLieu VALUES('{nl.MaNL}', N'{nl.TenNL}', N'{nl.DonViTinh}', {nl.SoLuongTon})";
            return db.ExecuteNonQuery(sql);
        }

        public bool CapNhat(NguyenLieuDTO nl)
        {
            string sql = $"UPDATE NguyenLieu SET TenNL=N'{nl.TenNL}', DonViTinh=N'{nl.DonViTinh}', SoLuongTon={nl.SoLuongTon} WHERE MaNL='{nl.MaNL}'";
            return db.ExecuteNonQuery(sql);
        }

        public bool Xoa(string ma)
        {
            string sql = $"DELETE FROM NguyenLieu WHERE MaNL='{ma}'";
            return db.ExecuteNonQuery(sql);
        }

        public bool KiemTraTrung(string ma)
        {
            string sql = $"SELECT COUNT(*) FROM NguyenLieu WHERE MaNL='{ma}'";
            return (int)db.ExecuteScalar(sql) > 0;
        }

        public DataTable TimKiem(string kw)
        {
            string sql = $"SELECT * FROM NguyenLieu WHERE TenNL LIKE N'%{kw}%' OR MaNL LIKE '%{kw}%'";
            return db.GetDataTable(sql);
        }
        public bool CongKho(string maNL, double slNhap)
        {
            // Lệnh SQL cộng dồn số lượng
            string sql = $"UPDATE NguyenLieu SET SoLuongTon = SoLuongTon + {slNhap} WHERE MaNL = '{maNL}'";
            return db.ExecuteNonQuery(sql);
        }
    }
}
