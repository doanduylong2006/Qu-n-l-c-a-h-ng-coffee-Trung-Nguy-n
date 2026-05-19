using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Quản_lý_cửa_hàng_coffee_Trung_Nguyên.DTO;

namespace Quản_lý_cửa_hàng_coffee_Trung_Nguyên.DAL
{
    public class DanhMucDAL
    {
        DataHelper db = new DataHelper(); // Lớp kết nối SQL của b

        // Lấy danh sách hiển thị lên bảng
        public DataTable LayTatCaDanhMuc()
        {
            string sql = "SELECT MaLoai, TenLoai, TrangThai FROM LoaiSP";
            return db.GetDataTable(sql);
        }

        // Kiểm tra trùng mã loại
        public bool KiemTraTrungMa(string maLoai)
        {
            string sql = $"SELECT COUNT(*) FROM LoaiSP WHERE MaLoai = '{maLoai.Trim()}'";
            return Convert.ToInt32(db.GetDataTable(sql).Rows[0][0]) > 0;
        }

        // Kiểm tra xem danh mục này đã dính vào hóa đơn cũ nào chưa
        public bool KiemTraLoaiDaTungBan(string maLoai)
        {
            string sql = $@"SELECT COUNT(*) FROM ChiTietHoaDon ct 
                            JOIN SanPham sp ON ct.MaSP = sp.MaSP 
                            WHERE sp.MaLoai = '{maLoai.Trim()}'";
            return Convert.ToInt32(db.GetDataTable(sql).Rows[0][0]) > 0;
        }

        // Thêm danh mục mới
        public bool ThemLoai(DanhMucDTO dm)
        {
            string sql = $"INSERT INTO LoaiSP (MaLoai, TenLoai, TrangThai) VALUES ('{dm.MaLoai}', N'{dm.TenLoai}', N'Đang bán')";
            return db.ExecuteNonQuery(sql);
        }

        // Xóa mềm nếu dính hóa đơn cũ, xóa cứng nếu chưa dùng
        public bool XoaLoai(string maLoai)
        {
            if (KiemTraLoaiDaTungBan(maLoai))
            {
                // Có hóa đơn cũ -> Đổi trạng thái thành Ngừng bán
                string sql = $"UPDATE LoaiSP SET TrangThai = N'Ngừng bán' WHERE MaLoai = '{maLoai.Trim()}'";
                return db.ExecuteNonQuery(sql);
            }
            else
            {
                // Chưa từng bán -> Xóa sạch sản phẩm thuộc loại đó rồi xóa loại
                string sqlXoaSP = $"DELETE FROM SanPham WHERE MaLoai = '{maLoai.Trim()}'";
                db.ExecuteNonQuery(sqlXoaSP);

                string sqlXoaLoai = $"DELETE FROM LoaiSP WHERE MaLoai = '{maLoai.Trim()}'";
                return db.ExecuteNonQuery(sqlXoaLoai);
            }
        }

        public bool SuaLoai(DanhMucDTO dm)
        {
            string sql = $"UPDATE LoaiSP SET TenLoai = N'{dm.TenLoai}', TrangThai = N'{dm.TrangThai}' WHERE MaLoai = '{dm.MaLoai.Trim()}'";
            return db.ExecuteNonQuery(sql);
        }

        public DataTable TimKiemLoai(string keyword)
        {
            string sql = $"SELECT MaLoai, TenLoai, TrangThai FROM LoaiSP WHERE MaLoai LIKE '%{keyword}%' OR TenLoai LIKE N'%{keyword}%'";
            return db.GetDataTable(sql);
        }
    }
}
