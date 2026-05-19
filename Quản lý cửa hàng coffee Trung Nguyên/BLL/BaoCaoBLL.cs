using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Quản_lý_cửa_hàng_coffee_Trung_Nguyên.DAL;

namespace Quản_lý_cửa_hàng_coffee_Trung_Nguyên.BLL
{
    internal class BaoCaoBLL
    {
        BaoCaoDAL dal = new BaoCaoDAL();

        public DataTable LayBaoCao(DateTime tu, DateTime den)
        {
            // Logic: Nếu ngày bắt đầu > ngày kết thúc thì trả về bảng trống tránh lỗi
            if (tu > den) return new DataTable();

            return dal.LayBaoCao(tu, den);
        }
    }
}
