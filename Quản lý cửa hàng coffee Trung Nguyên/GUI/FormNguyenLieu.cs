using Quản_lý_cửa_hàng_coffee_Trung_Nguyên.BLL;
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
using Quản_lý_cửa_hàng_coffee_Trung_Nguyên.DTO;

namespace Quản_lý_cửa_hàng_coffee_Trung_Nguyên.GUI
{
    public partial class FormNguyenLieu : Form
    {
        public FormNguyenLieu()
        {
            InitializeComponent();
        }

        NguyenLieuBLL nguyenLieuBLL = new NguyenLieuBLL();

        void LoadData()
        {
            dataGridView1.DataSource = nguyenLieuBLL.LayDanhSach();
        }


        //Thêm
        private void btnthem_Click(object sender, EventArgs e)
        {
            txtma.ReadOnly = false;
            txtsl.ReadOnly = true;
            if (txtma.Text == "" || txtten.Text == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ mã và tên nguyên liệu!");
                return;
            }

            // 2. Kiểm tra trùng mã (Dùng cái hàm b vừa fix xong nè)
            if (nguyenLieuBLL.KiemTraTrung(txtma.Text))
            {
                MessageBox.Show("Mã nguyên liệu này đã có trong kho rồi bạn ơi!");
                return;
            }

            // 3. Đóng gói dữ liệu vào DTO
            NguyenLieuDTO nl = new NguyenLieuDTO
            {
                MaNL = txtma.Text,
                TenNL = txtten.Text,
                DonViTinh = cbodvi.Text,
                SoLuongTon = 0 // Mặc định khi mới tạo danh mục là 0, sau này nhập kho mới tăng
            };

            // 4. Gọi BLL để thực thi
            if (nguyenLieuBLL.Them(nl))
            {
                MessageBox.Show("Thêm nguyên liệu thành công!");
                LoadData();
            }
        }

        private void FormNguyenLieu_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btncapnhat_Click(object sender, EventArgs e)
        {
            txtsl.ReadOnly = false; 
            txtma.ReadOnly=true;
            if (string.IsNullOrWhiteSpace(txtten.Text) || string.IsNullOrWhiteSpace(cbodvi.Text) || string.IsNullOrWhiteSpace(txtsl.Text))
            {
                MessageBox.Show("Bạn phải điền đầy đủ thông tin thì mới cập nhật được nhé!", "Nhắc nhở");
                return;
            }
            double sl;
            bool isDouble = double.TryParse(txtsl.Text, out sl);

            if (!isDouble || sl < 0)
            {
                MessageBox.Show("Số lượng tồn không được để trống và phải là số dương (>= 0) bạn nhé!", "Lỗi nhập liệu");
                txtsl.Focus();
                return;
            }

            // 3. Nếu mọi thứ ok thì mới đóng gói DTO
            NguyenLieuDTO nl = new NguyenLieuDTO
            {
                MaNL = txtma.Text, // Mã bàn thì không cho sửa nên cứ lấy từ ô nhập
                TenNL = txtten.Text.Trim(),
                DonViTinh = cbodvi.Text,
                SoLuongTon = sl
            };

            // 4. Gọi BLL để thực thi
            if (nguyenLieuBLL.CapNhat(nl))
            {
                MessageBox.Show("Cập nhật nguyên liệu thành công rồi bạn!");
                LoadData(); // Load lại bảng để thấy dòng màu đỏ (nếu sl <= 1)
                LamMoi();
                
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                // 1. Lấy dòng hiện tại đang được chọn
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

               
                txtma.Text = row.Cells["MaNL"].Value.ToString();
                txtten.Text = row.Cells["TenNL"].Value.ToString();
                cbodvi.Text = row.Cells["DonViTinh"].Value.ToString();
                txtsl.Text = row.Cells["SoLuongTon"].Value.ToString();

                txtsl.ReadOnly = false;
                txtma.ReadOnly = true;
            }
        }

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridView1.Columns[e.ColumnIndex].Name == "SoLuongTon" && e.Value != null)
            {
                double val = Convert.ToDouble(e.Value);

                // Trường hợp 1: Hết sạch hàng (bằng 0) -> Đỏ rực
                if (val == 0)
                {
                    dataGridView1.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.Red;
                    dataGridView1.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.White;
                }
                // Trường hợp 2: Sắp hết hàng (bằng 1) -> Vàng cảnh báo
                else if (val == 1)
                {
                    dataGridView1.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.Yellow;
                    dataGridView1.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.Black;
                }
                // Trường hợp 3: Còn hàng (> 1) -> Trở về bình thường
                else
                {
                    dataGridView1.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.White;
                    dataGridView1.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.Black;
                }
            }
        }

        private void LamMoi()
        {
            txtma.Clear();
            txtten.Clear();
            cbodvi.SelectedIndex = -1; 
            txtsl.Text = "0";

            txtma.ReadOnly = false;
            txtma.Focus();         

            
        }

        private void btnxoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtma.Text))
            {
                MessageBox.Show("Bạn phải chọn một món trong bảng để xóa nhé!");
                return;
            }

            // 2. Hiện thông báo xác nhận cho chắc ăn
            DialogResult dr = MessageBox.Show($"B có chắc chắn muốn xóa nguyên liệu: {txtten.Text} không?",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (dr == DialogResult.Yes)
            {
                // 3. Gọi BLL để thực thi lệnh xóa
                if (nguyenLieuBLL.Xoa(txtma.Text))
                {
                    MessageBox.Show("Đã xóa xong!");

                    // 4. Xóa trắng các ô nhập và load lại bảng
                    LoadData();
                    LoadData();
                }
                
            }
        }

        private void btntimkiem_Click(object sender, EventArgs e)
        {
            string tenCanTim = txttimkiem.Text.Trim();

            if (string.IsNullOrEmpty(tenCanTim))
            {
                // Nếu ô tìm kiếm trống, load lại toàn bộ danh sách
                LoadData();
            }
            else
            {
                DataTable dt = nguyenLieuBLL.Tim(tenCanTim);

                if (dt != null && dt.Rows.Count > 0)
                {
                    dataGridView1.DataSource = dt;
                    // Sau khi tìm xong, các dòng 0 vẫn đỏ, dòng 1 vẫn vàng như thường nhé b
                }
                else
                {
                    MessageBox.Show($"Không tìm thấy nguyên liệu nào có tên '{tenCanTim}'!");
                    LoadData(); 
                }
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
