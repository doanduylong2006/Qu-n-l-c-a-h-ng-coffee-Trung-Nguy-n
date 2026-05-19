using Quản_lý_cửa_hàng_coffee_Trung_Nguyên.DAL;
using Quản_lý_cửa_hàng_coffee_Trung_Nguyên.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quản_lý_cửa_hàng_coffee_Trung_Nguyên.BLL
{
    public class NguyenLieuBLL
    {
        // BẮT BUỘC PHẢI CÓ DÒNG NÀY THÌ MỚI HẾT GẠCH ĐỎ CHỖ 'dal'
        NguyenLieuDAL dal = new NguyenLieuDAL();

        public DataTable LayDanhSach() => dal.LayTatCa();

        public bool Them(NguyenLieuDTO nl) => dal.Them(nl);

        public bool CapNhat(NguyenLieuDTO nl) => dal.CapNhat(nl);

        public bool Xoa(string ma) => dal.Xoa(ma);

        public bool KiemTraTrung(string ma) => dal.KiemTraTrung(ma);

        public DataTable Tim(string kw) => dal.TimKiem(kw);
    }
}
