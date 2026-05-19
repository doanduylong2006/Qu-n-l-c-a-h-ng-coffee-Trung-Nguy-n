using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Quản_lý_cửa_hàng_coffee_Trung_Nguyên.DAL; 
using Quản_lý_cửa_hàng_coffee_Trung_Nguyên.BLL; 
using Quản_lý_cửa_hàng_coffee_Trung_Nguyên.DTO;  

namespace Quản_lý_cửa_hàng_coffee_Trung_Nguyên.GUI
{
    public partial class FormQuanLyBan : Form
    {
        public FormQuanLyBan()
        {
            InitializeComponent();
        }

        BanBLL banBLL = new BanBLL();

        void LoadData()
        {
            dataGridView1.DataSource = banBLL.LayDanhSach();
        }

        void ClearFields()
        {
            txtmaban.Clear();
            txtten.Clear();
            cbott.Text = "";
            txtmaban.Focus();
        }

        private void FormQuanLyBan_Load(object sender, EventArgs e)
        {
            LoadData();
        }



        //Thêm

        private void btnthem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtmaban.Text) || string.IsNullOrWhiteSpace(txtten.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Mã bàn và Tên bàn!");
                return;
            }

            // Bẫy 2: Kiểm tra trùng mã
            if (banBLL.KiemTraTrung(txtmaban.Text.Trim()))
            {
                MessageBox.Show("Mã bàn này đã tồn tại!");
                return;
            }

            // kiểm tra trùng tên

            if (banBLL.KiemTraTrungTen(txtten.Text.Trim()))
            {
                MessageBox.Show("Tên bàn này đã có người dùng, vui lòng chọn tên khác!");
                return;
            }

            BanDTO ban = new BanDTO
            {
                MaBan = txtmaban.Text.Trim(),
                TenBan = txtten.Text.Trim(),
                TrangThai = "Trống" // Mặc định bàn mới thêm là trống
            };

            if (banBLL.Them(ban))
            {
                MessageBox.Show("Thêm bàn thành công!");
                LoadData();
                ClearFields();
                QuanLyCoffee frmChinh = (QuanLyCoffee)Application.OpenForms["QuanLyCoffee"];
                if (frmChinh != null)
                {
                    frmChinh.LoadBan(); // Gọi hàm này để các ô bàn mới hiện ra ngay lập tức
                }
            }

        }




        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }




        //cập nhật
        private void btncapnhat_Click(object sender, EventArgs e)
        {
            LoadData();
            ClearFields();
        }

        
        //xóa
        private void btnxoa_Click(object sender, EventArgs e)
        {
            string ma = txtmaban.Text.Trim();
            if (string.IsNullOrWhiteSpace(ma)) return;

            // Bẫy 3: Không cho xóa khi bàn đang có khách
            if (cbott.Text == "Có khách")
            {
                MessageBox.Show("Bàn đang có khách, không thể xóa để tránh lỗi hóa đơn!", "Cảnh báo");
                return;
            }

            if (MessageBox.Show($"Bạn có chắc chắn muốn xóa {txtten.Text}?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                
                    if (banBLL.Xoa(ma))
                    {
                        MessageBox.Show("Đã xóa bàn thành công!");
                        LoadData();
                        ClearFields();
                    }
                
            }
        }

        
        
        
        //tìm kiếm
        private void btntimkiem_Click(object sender, EventArgs e)
        {
            string keyword = txttimkiem.Text.Trim();
            if (string.IsNullOrEmpty(keyword))
            {
                LoadData();
                return;
            }

            DataTable dt = banBLL.TimKiem(keyword);
            if (dt != null && dt.Rows.Count > 0)
            {
                dataGridView1.DataSource = dt;
            }
            else
            {
                MessageBox.Show("Không tìm thấy bàn nào có tên như vậy!");
                LoadData();
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                txtmaban.Text = row.Cells["MaBan"].Value.ToString();
                txtten.Text = row.Cells["TenBan"].Value.ToString();
                cbott.Text = row.Cells["TrangThai"].Value.ToString();
            }
        }

        private void btnthoat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn thoát chương trình không?",
                                          "Xác nhận thoát",
                                          MessageBoxButtons.YesNo,
                                          MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                this.Close();
            }
            Form frmChinh = Application.OpenForms["QuanLyCoffee"];
            if (frmChinh != null)
            {
                frmChinh.Show();
            }
        }
    }
}
