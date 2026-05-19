using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quản_lý_cửa_hàng_coffee_Trung_Nguyên.DAL
{
    internal class BaoCaoDAL
    {
        DataHelper helper = new DataHelper();

        public DataTable LayBaoCao(DateTime tuNgay, DateTime denNgay)
        {
            DataHelper helper = new DataHelper();

            SqlParameter[] pr = {
                new SqlParameter("@TuNgay", tuNgay),
                new SqlParameter("@DenNgay", denNgay)
    };

            // Gọi hàm mới b vừa thêm vào DataHelper
            return helper.ExecuteQuery("sp_LayBaoCaoDoanhThu1", pr);
        }
    }
}
