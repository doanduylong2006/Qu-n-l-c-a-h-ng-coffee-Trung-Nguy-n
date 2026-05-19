using Quản_lý_cửa_hàng_coffee_Trung_Nguyên.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quản_lý_cửa_hàng_coffee_Trung_Nguyên.DAL
{
    public class SanPhamDAL
    {
        DataHelper db = new DataHelper();

        // 1. Lấy toàn bộ thực đơn
        public DataTable LayTatCa()
        {
            string sql = @"SELECT sp.MaSP, sp.TenSP, CAST(sp.DonGiaHienTai AS INT) as DonGiaHienTai, sp.MaLoai, sp.TrangThai, loai.TrangThai AS TrangThaiLoai 
                           FROM SanPham sp 
                           LEFT JOIN LoaiSP loai ON sp.MaLoai = loai.MaLoai";
            return db.GetDataTable(sql);
        }

        // 2. Thêm món mới
        public bool Them(SanPhamDTO sp)
        {
            string sql = $"INSERT INTO SanPham (MaSP, TenSP, DonGiaHienTai, MaLoai, TrangThai) " +
                         $"VALUES ('{sp.MaSP}', N'{sp.TenSP}', {sp.DonGiaHienTai}, '{sp.MaLoai}', N'Đang bán')";
            return db.ExecuteNonQuery(sql);
        }

        // 3. Sửa món
        public bool Sua(SanPhamDTO sp)
        {
            string sql = $"UPDATE SanPham SET TenSP = N'{sp.TenSP}', DonGiaHienTai = {sp.DonGiaHienTai}, MaLoai = '{sp.MaLoai}', TrangThai = N'{sp.TrangThai}' WHERE MaSP = '{sp.MaSP}'";
            return db.ExecuteNonQuery(sql);
        }

        // 4. Tìm kiếm món
        public DataTable TimKiem(string keyword)
        {
            string sql = $@"SELECT sp.MaSP, sp.TenSP, CAST(sp.DonGiaHienTai AS INT) AS DonGiaHienTai, sp.MaLoai, sp.TrangThai, loai.TrangThai AS TrangThaiLoai 
                            FROM SanPham sp 
                            LEFT JOIN LoaiSP loai ON sp.MaLoai = loai.MaLoai 
                            WHERE sp.TenSP LIKE N'%{keyword}%'";
            return db.GetDataTable(sql);
        }

        // 5. Kiểm tra trùng mã/tên
        public DataTable KiemTraTrung(string ma, string ten)
        {
            string sql = $"SELECT * FROM SanPham WHERE MaSP = '{ma}' OR TenSP = N'{ten}'";
            return db.GetDataTable(sql);
        }

        // 6. Xóa món ăn
        public bool DoiTrangThaiNgungBan(string maSP)
        {
            // Cập nhật trạng thái chứ không DELETE
            string sql = $"UPDATE SanPham SET TrangThai = N'Ngừng bán' WHERE MaSP = '{maSP}'";
            return db.ExecuteNonQuery(sql);
        }
    }
}
