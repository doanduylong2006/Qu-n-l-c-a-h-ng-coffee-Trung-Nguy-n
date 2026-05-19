using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using Quản_lý_cửa_hàng_coffee_Trung_Nguyên.DTO;

namespace Quản_lý_cửa_hàng_coffee_Trung_Nguyên.DAL
{
    public class HoaDonDAL
    {
        DataHelper db = new DataHelper(); // Lớp kết nối SQL 

        // Tìm hóa đơn chưa thanh toán của bàn
        public DataTable LayHDChuaThanhToan(string maBan)
        {
            string sql = $"SELECT * FROM HoaDon WHERE MaBan = '{maBan}' AND TrangThai = N'Chưa thanh toán'";
            return db.GetDataTable(sql);
        }

        // Tạo hóa đơn mới khi khách vào bàn trống
        public bool TaoHoaDonMoi(string maHD, string maBan, string maNV, string tenNV)
        {
            // thêm hóa đơn
            string sqlHD = $"INSERT INTO HoaDon (MaHD, NgayLap, TongTien, MaNV, MaBan, TrangThai, TenNV) " +
                   $"VALUES ('{maHD}', GETDATE(), 0, '{maNV}', '{maBan}', N'Chưa thanh toán', N'{tenNV}')";
            db.ExecuteNonQuery(sqlHD);

            // CẬP NHẬT TRẠNG THÁI BÀN (Cực kỳ quan trọng)
            
            string sqlUpdateBan = $"UPDATE Ban SET TrangThai = N'Có khách' WHERE MaBan = '{maBan}'";
            return db.ExecuteNonQuery(sqlUpdateBan);
        }
        public bool HuyHoaDonVinhVien(string maHD, string maBan)
        {
            // Xóa chi tiết trước
            string sql1 = $"DELETE FROM ChiTietHoaDon WHERE MaHD = '{maHD.Trim()}'";
            db.ExecuteNonQuery(sql1);

            // Xóa hóa đơn chính
            string sql2 = $"DELETE FROM HoaDon WHERE MaHD = '{maHD.Trim()}'";
            bool check = db.ExecuteNonQuery(sql2);

            if (check)
            {
                // Giải phóng bàn
                string sql3 = $"UPDATE Ban SET TrangThai = N'Trống' WHERE MaBan = '{maBan.Trim()}'";
                db.ExecuteNonQuery(sql3);
            }
            return check;
        }
        public DataTable LayDanhSachBan()
        {
            // Câu lệnh lấy toàn bộ bàn và sắp xếp theo MaBan (B1, B2...)
            // Lưu ý: SQL sắp xếp chuỗi nên B1, B10 sẽ hiện trước B2, 
            // nhưng giao diện vẫn sẽ đổi màu chuẩn theo trạng thái.
            string sql = "SELECT * FROM Ban ORDER BY LEN(MaBan), MaBan";
            return db.GetDataTable(sql);
        }

            
        public DataTable LayDSLoai()
        {
            return db.GetDataTable("SELECT * FROM LoaiSP");
        }

        public DataTable LayDSMonTheoLoai(string maLoai)
        {
            string sql = $@"SELECT MaSP, TenSP, DonGiaHienTai 
                    FROM SanPham 
                    WHERE MaLoai = '{maLoai}' AND TrangThai = N'Đang bán'";

            return db.GetDataTable(sql);
        }

        public bool ThemChiTietHD(string maHD, string maSP, int soLuong, decimal donGia, string tenSP)
        {
            // Kiểm tra món đã có trong HD chưa
            string checkSql = $"SELECT * FROM ChiTietHoaDon WHERE MaHD = '{maHD}' AND MaSP = '{maSP}'";
            DataTable dt = db.GetDataTable(checkSql);

            if (dt.Rows.Count > 0)
            {
                // Có rồi thì UPDATE số lượng
                string sqlUpdate = $"UPDATE ChiTietHoaDon SET SoLuong = SoLuong + {soLuong} WHERE MaHD = '{maHD}' AND MaSP = '{maSP}'";
                return db.ExecuteNonQuery(sqlUpdate);
            }
            else
            {
                // Chưa có thì INSERT mới
                string sqlInsert = $"INSERT INTO ChiTietHoaDon (MaHD, MaSP, SoLuong, DonGiaLuuTru, TenSP) " +
                                   $"VALUES ('{maHD}', '{maSP}', {soLuong}, {donGia}, N'{tenSP}')";
                return db.ExecuteNonQuery(sqlInsert);
            }
        }

         /// <summary>
        /// Lấy danh sách món đã gọi để hiện lên bảng (DataGridView)
        /// </summary>
        /// <param name="maHD"></param>
        /// <returns></returns>
        public DataTable LayDSChiTietHD(string maHD)
        {
            string sql = $@"SELECT ct.MaSP, sp.TenSP, ct.DonGiaLuuTru, ct.SoLuong, 
            (ct.SoLuong * ct.DonGiaLuuTru) AS ThanhTien, sp.MaLoai 
            FROM ChiTietHoaDon ct
            JOIN SanPham sp ON ct.MaSP = sp.MaSP
            WHERE ct.MaHD = '{maHD}'";
            return db.GetDataTable(sql);
        }

        //lấy thông tin hóa đơn
        public DataTable LayThongTinHoaDon(string maHD)
        {
            string sql = $"SELECT * FROM HoaDon WHERE MaHD = '{maHD}'";
            return db.GetDataTable(sql);
        }

        // lấy chi tiết món (để hiện bên DataGridView phải)
        public DataTable LayChiTietTheoMaHD(string maHD)
        {
            string sql = $@"SELECT TenSP, DonGiaLuuTru, SoLuong, (SoLuong * DonGiaLuuTru) AS ThanhTien 
                    FROM ChiTietHoaDon WHERE MaHD = '{maHD}'";
            return db.GetDataTable(sql);
        }

        public DataTable LayTatCaHoaDon()
        {
            // Lấy hết hóa đơn, cái mới nhất (vừa thanh toán) hiện lên đầu
            string sql = "SELECT MaHD, NgayLap, TongTien, MaNV, TenNV, MaBan, TrangThai, HinhThucThanhToan FROM HoaDon ORDER BY NgayLap DESC";
            return db.GetDataTable(sql);
        }


        public DataTable LocHoaDonTheoNgay(DateTime ngay)
        {
            string sNgay = ngay.ToString("yyyy-MM-dd");
            // Thêm cột vào đây nữa nhé
            string sql = $@"SELECT MaHD, NgayLap, TongTien, MaNV, TenNV, MaBan, TrangThai, HinhThucThanhToan 
                    FROM HoaDon 
                    WHERE CONVERT(date, NgayLap) = '{sNgay}' 
                    ORDER BY NgayLap DESC";
            return db.GetDataTable(sql);
        }

        //public bool CapNhatTongTien(string maHD)
        //{
        //    // Dùng ISNULL để nếu chưa có món nào thì tổng tiền là 0
        //    string sqlUpdate = $@"UPDATE HoaDon 
        //                 SET TongTien = (SELECT ISNULL(SUM(SoLuong * DonGiaLuuTru), 0) 
        //                                FROM ChiTietHoaDon 
        //                                WHERE MaHD = '{maHD}') 
        //                 WHERE MaHD = '{maHD}'";

        //    // Vì ExecuteNonQuery trả về bool nên b chỉ cần gọi như này
        //    return db.ExecuteNonQuery(sqlUpdate);
        //}

        public bool CapNhatSoLuong(string maHD, string maSP, int soLuong)
        {
            string sql = $"UPDATE ChiTietHoaDon SET SoLuong = {soLuong} WHERE MaHD = '{maHD}' AND MaSP = '{maSP}'";
            return db.ExecuteNonQuery(sql);
        }


        public bool ThanhToanHoaDon(string maHD, string maBan, string hinhThuc)
        {
            // 1. Tính toán lại tổng tiền cuối cùng trước khi đóng hóa đơn (đảm bảo con số khớp)
            string sqlUpdateTongTien = $@"UPDATE HoaDon 
                                 SET TongTien = (SELECT ISNULL(SUM(SoLuong * DonGiaLuuTru), 0) 
                                                FROM ChiTietHoaDon 
                                                WHERE MaHD = '{maHD}') 
                                 WHERE MaHD = '{maHD}'";
            db.ExecuteNonQuery(sqlUpdateTongTien);

            // 2. Cập nhật trạng thái 'Đã thanh toán' và lưu Phương thức (Tiền mặt/Tài khoản)
            // Lưu ý: Tớ giả sử cột trong SQL của b tên là HinhThucTT
            string sqlHD = $@"UPDATE HoaDon 
                      SET TrangThai = N'Đã thanh toán', 
                          HinhThucThanhToan = N'{hinhThuc}' 
                      WHERE MaHD = '{maHD}'";

            db.ExecuteNonQuery(sqlHD);

            // 3. Giải phóng bàn về trạng thái 'Trống'
            string sqlBan = $"UPDATE Ban SET TrangThai = N'Trống' WHERE MaBan = '{maBan}'";
            return db.ExecuteNonQuery(sqlBan);
        }


        // Hàm Hủy hóa đơn (SỬA LẠI: Không xóa dữ liệu)
        public bool HuyHoaDonMoi(string maHD, string maBan)
        {
            // Chỉ đổi trạng thái thành 'Đã hủy', không xóa DELETE như code cũ của b
            string sqlHD = $"UPDATE HoaDon SET TrangThai = N'Đã hủy' WHERE MaHD = '{maHD}'";
            db.ExecuteNonQuery(sqlHD);

            string sqlBan = $"UPDATE Ban SET TrangThai = N'Trống' WHERE MaBan = '{maBan}'";
            return db.ExecuteNonQuery(sqlBan);
        }

        public bool XoaChiTietHD(string maHD, string maSP)
        {
            string sql = $"DELETE FROM ChiTietHoaDon WHERE MaHD = '{maHD}' AND MaSP = '{maSP}'";
            return db.ExecuteNonQuery(sql);
        }


    }
}
