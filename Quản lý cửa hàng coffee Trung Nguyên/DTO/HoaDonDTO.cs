using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quản_lý_cửa_hàng_coffee_Trung_Nguyên.DTO
{
    public class HoaDonDTO
    {
        public string MaHD { get; set; } 
        public DateTime? NgayLap { get; set; }
        public decimal TongTien { get; set; }
        public string MaNV { get; set; }
        public string MaBan { get; set; } 
        public string TrangThai { get; set; } // 'Chưa thanh toán' hoặc 'Đã thanh toán'
        public string TenNV { get; set; } // Thêm tên nhân viên vào DTO
        public string HinhThucThanhToan { get; set; } // Thêm hình thức thanh toán vào DTO

    }
}
