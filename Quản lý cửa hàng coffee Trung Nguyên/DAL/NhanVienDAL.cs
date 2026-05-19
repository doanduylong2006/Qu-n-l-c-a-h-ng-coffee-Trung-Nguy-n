using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Quản_lý_cửa_hàng_coffee_Trung_Nguyên.DTO;

namespace Quản_lý_cửa_hàng_coffee_Trung_Nguyên.DAL
{
    public class NhanVienDAL
    {
        DataHelper db = new DataHelper();

        public DataTable LayTatCa()
        {
            return db.GetDataTable("SELECT * FROM NhanVien");
        }

        public DataTable KiemTraDangNhap(string user, string pass)
        {
            string sql = $"SELECT * FROM NhanVien WHERE TenDangNhap LIKE '{user}' AND MatKhau LIKE '{pass}'";
            return db.GetDataTable(sql);
        }

        public DataTable TimKiem(string keyword)
        {
            string sql = $"SELECT * FROM NhanVien WHERE HoTen LIKE N'%{keyword}%' OR MaNV LIKE '%{keyword}%'";
            return db.GetDataTable(sql);
        }

        public bool Them(NhanVienDTO nv)
        {
            string ngaySinh = nv.NgaySinh.ToString("yyyy-MM-dd");
            // Mặc định truyền thẳng chữ N'Đang làm' vào trường TrangThai khi INSERT
            string sql = "INSERT INTO NhanVien (MaNV, HoTen, NgaySinh, GioiTinh, SDT, ChucVu, TenDangNhap, MatKhau, PhanQuyen, TrangThai) " +
                         $"VALUES ('{nv.MaNV}', N'{nv.HoTen}', '{ngaySinh}', N'{nv.GioiTinh}', '{nv.SDT}', N'{nv.ChucVu}', '{nv.TenDangNhap}', '{nv.MatKhau}', N'{nv.PhanQuyen}', N'Đang làm')";
            return db.ExecuteNonQuery(sql);

        }

        public bool Sua(NhanVienDTO nv)
        {
            string ngaySinh = nv.NgaySinh.ToString("yyyy-MM-dd");
            string sql = $"UPDATE NhanVien SET HoTen = N'{nv.HoTen}', NgaySinh = '{ngaySinh}', GioiTinh = N'{nv.GioiTinh}', SDT = '{nv.SDT}', " +
                         $"ChucVu = N'{nv.ChucVu}', TenDangNhap = '{nv.TenDangNhap}', MatKhau = '{nv.MatKhau}', PhanQuyen = N'{nv.PhanQuyen}', TrangThai = N'{nv.TrangThai}' WHERE MaNV = '{nv.MaNV}'";
            return db.ExecuteNonQuery(sql);
        }

        public bool Xoa(string maNV)
        {
            string sql = $"UPDATE NhanVien SET TrangThai = N'Đã nghỉ' WHERE MaNV = '{maNV}'";
            return db.ExecuteNonQuery(sql);
        }

        public DataTable KiemTraTrung(string ma, string sdt, string user)
        {
            string sql = $"SELECT * FROM NhanVien WHERE MaNV = '{ma}' OR SDT = '{sdt}' OR TenDangNhap = '{user}'";
            return db.GetDataTable(sql);
        }
    }
}

