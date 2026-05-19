using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Quản_lý_cửa_hàng_coffee_Trung_Nguyên.DAL
{
    internal class DataHelper
    {
        // 1. Chuỗi kết nối (Hãy thay đổi tên Server nếu máy bạn khác)
        // Nếu bạn dùng SQL Server mặc định thì là .\SQLEXPRESS
        private string strCon = @"Data Source=ADMIN-PC\SQLEXPRESS;Initial Catalog=Quanlycoffee;Integrated Security=True";
        private SqlConnection conn;

        public DataHelper()
        {
            conn = new SqlConnection(strCon);
        }

        // 2. Mở kết nối
        private void OpenConnection()
        {
            if (conn.State != ConnectionState.Open)
                conn.Open();
        }

        // 3. Đóng kết nối
        private void CloseConnection()
        {
            if (conn.State != ConnectionState.Closed)
                conn.Close();
        }

        // 4. Hàm lấy dữ liệu (Dùng cho SELECT - Hiển thị lên DataGridView, ComboBox...)
        public DataTable GetDataTable(string sql)
        {
            try
            {
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lấy dữ liệu: " + ex.Message);
                return null;
            }
        }

        // 5. Hàm thực thi lệnh (Dùng cho INSERT, UPDATE, DELETE)
        public bool ExecuteNonQuery(string sql)
        {
            try
            {
                OpenConnection();
                SqlCommand cmd = new SqlCommand(sql, conn);
                int check = cmd.ExecuteNonQuery();
                CloseConnection();
                return check > 0; // Trả về true nếu thực thi thành công
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thực thi: " + ex.Message);
                CloseConnection();
                return false;
            }
        }

        // 6. Hàm lấy một giá trị duy nhất (Dùng cho COUNT, SUM, MAX...)
        public object ExecuteScalar(string sql)
        {
            try
            {
                OpenConnection();
                SqlCommand cmd = new SqlCommand(sql, conn);
                object data = cmd.ExecuteScalar();
                CloseConnection();
                return data;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lấy giá trị: " + ex.Message);
                CloseConnection();
                return null;
            }
        }

        // Hàm mới để chạy Stored Procedure có tham số
        public DataTable ExecuteQuery(string procedureName, SqlParameter[] parameters)
        {
            try
            {
                DataTable dt = new DataTable();
                SqlCommand cmd = new SqlCommand(procedureName, conn);
                cmd.CommandType = CommandType.StoredProcedure; // Xác định đây là Procedure

                if (parameters != null)
                {
                    cmd.Parameters.AddRange(parameters); // Add mảng tham số vào
                }

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi báo cáo: " + ex.Message);
                return null;
            }
        }
    }
}
