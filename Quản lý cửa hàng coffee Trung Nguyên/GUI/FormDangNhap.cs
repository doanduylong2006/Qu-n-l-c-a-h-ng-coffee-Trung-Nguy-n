using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using Quản_lý_cửa_hàng_coffee_Trung_Nguyên.DAL; 
using Quản_lý_cửa_hàng_coffee_Trung_Nguyên.BLL; 
using Quản_lý_cửa_hàng_coffee_Trung_Nguyên.DTO; 

namespace Quản_lý_cửa_hàng_coffee_Trung_Nguyên.GUI
{
    public partial class FormDangNhap : Form
    {
        public FormDangNhap()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void labeltendn_Click(object sender, EventArgs e)
        {

        }

        private void FormDangNhap_Load(object sender, EventArgs e)
        {
            txtmk.PasswordChar = '*';
        }

        private void btndn_Click(object sender, EventArgs e)
        {
            NhanVienBLL nvBLL = new NhanVienBLL();

            string user = txttendn.Text.Trim();
            string pass = txtmk.Text.Trim();

            DataTable dt = nvBLL.KiemTraDangNhap(user, pass);

            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu!");
                return;
            }

            if (dt != null && dt.Rows.Count > 0)
            {
                // 1. Lấy cả Họ Tên và Mã Nhân Viên ,phân quyền từ Database
                string hoTen = dt.Rows[0]["HoTen"].ToString();
                string maNV = dt.Rows[0]["MaNV"].ToString();
                string quyen = dt.Rows[0]["PhanQuyen"].ToString(); // Lấy thêm cái này (Admin/Nhân viên)

                MessageBox.Show($"Đăng nhập thành công! Chào {quyen}: {hoTen}");

                QuanLyCoffee qlcf = new QuanLyCoffee(hoTen, maNV, quyen);
                qlcf.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Tài khoản hoặc mật khẩu không chính xác!");
            }
        }

        private void checkBoxhienmk_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxhienmk.Checked)
            {
                //  (char rỗng '\0' nghĩa là không dùng ký tự thay thế)
                txtmk.PasswordChar = '\0';
            }
            else
            {
                
                txtmk.PasswordChar = '*';
            }
        }
    }
}
