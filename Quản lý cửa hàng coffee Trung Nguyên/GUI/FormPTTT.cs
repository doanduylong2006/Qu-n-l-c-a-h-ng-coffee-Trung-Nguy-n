using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Quản_lý_cửa_hàng_coffee_Trung_Nguyên.GUI
{
    public partial class FormPTTT : Form
    {
        public FormPTTT()
        {
            InitializeComponent();
        }
        private string _soTien;
        private string _maHD;

        public string PhuongThuc { get; set; }

        public FormPTTT(string soTien, string maHD)
        {
            InitializeComponent();
            this._soTien = soTien;
            this._maHD = maHD;
        }

        private void btntienmat_Click(object sender, EventArgs e)
        {
            PhuongThuc = "Tiền mặt";
            this.DialogResult = DialogResult.OK; // Đánh dấu là đã chọn xong
            this.Close();
        }

        private void btnck_Click(object sender, EventArgs e)
        {
            // 1. Trước khi đóng Form này, gọi FormQR hiện lên cho khách quét
            FormMaQR frm = new FormMaQR(_soTien, _maHD);
            frm.ShowDialog(); // Khách quét xong, đóng FormQR thì mới chạy tiếp dòng dưới

            // 2. Sau khi quét xong thì mới trả kết quả về Form chính
            PhuongThuc = "Chuyển khoản";
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnhuy_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel; // Hủy không làm gì cả
            this.Close();
        }
    }
}
