using Quản_lý_cửa_hàng_coffee_Trung_Nguyên.DAL;
using Quản_lý_cửa_hàng_coffee_Trung_Nguyên.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Quản_lý_cửa_hàng_coffee_Trung_Nguyên.BLL
{
    public class HoaDonBLL
    {
        HoaDonDAL dal = new HoaDonDAL();
        public DataTable XuLyCheckIn(string maBan, string maNV, string tenNV, out string maHDHienTai)
        {
            DataTable dt = dal.LayHDChuaThanhToan(maBan);
            if (dt.Rows.Count > 0)
            {
                maHDHienTai = dt.Rows[0]["MaHD"].ToString();
                return dt;
            }
            else
            {
                // Bây giờ dal.TaoHoaDonMoi đã có đủ 4 tham số, sẽ không bị gạch đỏ nữa
                maHDHienTai = "HD" + DateTime.Now.ToString("yyyyMMddHHmmss");
                dal.TaoHoaDonMoi(maHDHienTai, maBan, maNV, tenNV);
                return dal.LayHDChuaThanhToan(maBan);
            }
        }
        public bool HuyHoaDonBaoToan(string maHD, string maBan)
        {
            // Phải gọi đến hàm HuyHoaDonVinhVien vừa sửa ở DAL
            return dal.HuyHoaDonVinhVien(maHD, maBan);
        }


        public DataTable LayDanhSachBan()
        {
            // Gọi xuống DAL để lấy toàn bộ bảng Ban
            return dal.LayDanhSachBan();
        }

        public DataTable LayDSLoai() => dal.LayDSLoai();
        public DataTable LayDSMonTheoLoai(string maLoai) => dal.LayDSMonTheoLoai(maLoai);
        public DataTable LayDSChiTietHD(string maHD) => dal.LayDSChiTietHD(maHD);
        public bool ThemChiTietHD(string maHD, string maSP, int soLuong, decimal donGia, string tenSP)
            => dal.ThemChiTietHD(maHD, maSP, soLuong, donGia, tenSP);

        public DataTable LayThongTinHoaDon(string maHD)
        {
            return dal.LayThongTinHoaDon(maHD);
        }

        public DataTable LayChiTietTheoMaHD(string maHD)
        {
            return dal.LayChiTietTheoMaHD(maHD);
        }
        //public bool CapNhatTongTien(string maHD)
        //{
        //    return dal.CapNhatTongTien(maHD);
        //}

        public DataTable LayTatCaHoaDon()
        {
            return dal.LayTatCaHoaDon();
        }

        public DataTable LocHoaDonTheoNgay(DateTime ngay)
        {
            return dal.LocHoaDonTheoNgay(ngay);
        }

        public bool CapNhatSoLuong(string maHD, string maSP, int soLuong) => dal.CapNhatSoLuong(maHD, maSP, soLuong);

        public bool ThanhToan(string maHD, string maBan, string hinhThuc)
        {
            return dal.ThanhToanHoaDon(maHD, maBan, hinhThuc);
        }


        public bool XoaChiTietHD(string maHD, string maSP)
        {
            return dal.XoaChiTietHD(maHD, maSP); // ← gọi qua dal thay vì kn
        }
    }
}
