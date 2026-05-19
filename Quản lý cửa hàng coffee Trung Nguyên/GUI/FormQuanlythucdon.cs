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
using iTextSharp.text.xml;



namespace Quản_lý_cửa_hàng_coffee_Trung_Nguyên.GUI
{
    public partial class FormQuanlythucdon : Form
    {
        public FormQuanlythucdon()
        {
            InitializeComponent();
        }

        private void groupBoxtd_Enter(object sender, EventArgs e)
        {

        }

        SanPhamBLL spBLL = new SanPhamBLL();
        void LoadData()
        {
            dataGridView1.DataSource = spBLL.LayDanhSach();
        }

        // Hàm xóa trắng các ô nhập liệu
        void ClearFields()
        {
            txtmasp.Clear();
            txtten.Clear();
            txtgia.Clear();
            cboloai.SelectedIndex = -1;
            txtmasp.Enabled = true; // Mở lại khóa để thêm mới
            txtmasp.Focus();
        }

        private void btnthem_Click(object sender, EventArgs e)
        {
            
            if (string.IsNullOrWhiteSpace(txtmasp.Text) || string.IsNullOrWhiteSpace(txtten.Text) ||
                string.IsNullOrWhiteSpace(txtgia.Text) || cboloai.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin thực đơn!");
                return;
            }

            
            string ma = txtmasp.Text.Trim();
            if (!System.Text.RegularExpressions.Regex.IsMatch(ma, @"^SP\d+$"))
            {
                MessageBox.Show("Mã sản phẩm phải có dạng SP + số (Ví dụ: SP01)!");
                return;
            }

           
            if (!decimal.TryParse(txtgia.Text, out decimal gia) || gia < 0)
            {
                MessageBox.Show("Giá sản phẩm phải là số dương!");
                return;
            }

            
            string ten = txtten.Text.Trim();
            DataTable dtCheck = spBLL.KiemTraTrung(ma, ten);
            if (dtCheck != null && dtCheck.Rows.Count > 0)
            {
                MessageBox.Show("Mã hoặc Tên sản phẩm đã tồn tại!");
                return;
            }

            
            string loaiFull = cboloai.Text;
            string maLoai = loaiFull.Length >= 3 ? loaiFull.Substring(0, 3) : loaiFull;

            // ĐÓNG GÓI VÀO DTO
            SanPhamDTO sp = new SanPhamDTO
            {
                MaSP = ma,
                TenSP = ten,
                DonGiaHienTai = gia,
                MaLoai = maLoai
            };

            // THỰC THI
            if (spBLL.Them(sp))
            {
                MessageBox.Show("Thêm món mới thành công!");

                txttrangthai.Text = "Đang bán";
                txttrangthai.ForeColor = Color.Green;

                LoadData();
                ClearFields();
            }
        }

        public void LoadComboBoxLoai()
        {
            DanhMucBLL dmBLL = new DanhMucBLL();
            DataTable dt = dmBLL.LayDanhSach();

            cboloai.Items.Clear();

            foreach (DataRow row in dt.Rows)
            {
                string maLoai = row["MaLoai"].ToString();
                string tenLoai = row["TenLoai"].ToString();

                // Nạp tất cả vào ComboBox không phân biệt trạng thái
                cboloai.Items.Add($"{maLoai}-{tenLoai}");
            }
        }

        private void FormQuanlythucdon_Load(object sender, EventArgs e)
        {
            LoadData();
            LoadComboBoxLoai();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                
                txtmasp.Text = row.Cells[0].Value.ToString();
                txtten.Text = row.Cells[1].Value.ToString();

                // 2. Xử lý giá tiền để bỏ phần .00 (Ép kiểu về số nguyên)
                if (row.Cells[2].Value != null)
                {
                    decimal giaHienTai = Convert.ToDecimal(row.Cells[2].Value);
                    txtgia.Text = giaHienTai.ToString("0"); // Chỉ hiện số nguyên, ví dụ: 40000
                }

                string maLoaiTrongSQL = row.Cells[3].Value.ToString(); // Lấy "L01" từ SQL

                // Cách 1: Nếu Long nạp item thủ công vào ComboBox (L01-Cà phê, L02-Nước ép...)
                // Mình sẽ duyệt qua các Item trong ComboBox, cái nào bắt đầu bằng "L01" thì chọn cái đó
                foreach (var item in cboloai.Items)
                {
                    if (item.ToString().StartsWith(maLoaiTrongSQL))
                    {
                        cboloai.SelectedItem = item;
                        break;
                    }
                }
                if (row.Cells[4].Value != null)
                {
                    txttrangthai.Text = row.Cells[4].Value.ToString();

                    // Mẹo: Đổi màu chữ txttrangthai để dễ phân biệt
                    if (txttrangthai.Text == "Ngừng bán")
                        txttrangthai.ForeColor = Color.Red;
                    else
                        txttrangthai.ForeColor = Color.Green;
                }
            }
        }

        private void btntimkiem_Click(object sender, EventArgs e)
        {
            string noidung = txttimkiem.Text.Trim();

            
            if (string.IsNullOrEmpty(noidung))
            {
                
                LoadData();
                return;
            }

            // Gọi tầng BLL để tìm kiếm theo tên
            // Kết quả trả về là một cái bảng (DataTable) chứa những món có tên giống từ khóa
            DataTable dt = spBLL.TimKiem(noidung);

            
            if (dt != null && dt.Rows.Count > 0)
            {
                // Có thì đổ vào bảng hiện lên cho b chọn
                dataGridView1.DataSource = dt;
            }
            else
            {
                MessageBox.Show($"Không tìm thấy món nào tên là '{noidung}'!", "Thông báo");

                txttimkiem.Clear(); 
                LoadData();         
            }
        }

        private void btnsua_Click(object sender, EventArgs e)
        {
            
            if (string.IsNullOrWhiteSpace(txtmasp.Text))
            {
                MessageBox.Show("Vui lòng chọn món cần sửa từ bảng danh sách!");
                return;
            }

            
            if (!decimal.TryParse(txtgia.Text, out decimal gia) || gia < 0)
            {
                MessageBox.Show("Giá sản phẩm phải là số và không được âm!");
                return;
            }

            
            string ma = txtmasp.Text.Trim();
            string ten = txtten.Text.Trim();
            string trangThai = txttrangthai.Text.Trim();

            DataTable dtCheck = spBLL.KiemTraTrung("", ten); 
            if (dtCheck != null && dtCheck.Rows.Count > 0)
            {
                
                if (dtCheck.Rows[0]["MaSP"].ToString() != ma)
                {
                    MessageBox.Show("Tên món ăn này đã tồn tại trong thực đơn rồi!");
                    return;
                }
            }

            // Xử lý lấy mã loại
            string loaiFull = cboloai.Text;
            string maLoai = loaiFull.Length >= 3 ? loaiFull.Substring(0, 3) : loaiFull;

            // Đóng gói vào DTO
            SanPhamDTO sp = new SanPhamDTO
            {
                MaSP = ma,
                TenSP = ten,
                DonGiaHienTai = gia,
                MaLoai = maLoai,
                TrangThai = trangThai
            };

            // Gọi BLL thực thi
            if (spBLL.Sua(sp))
            {
                MessageBox.Show($"Cập nhật món [{ten}] thành công!");
                LoadData();
                ClearFields();
            }
        }

        private void btncapnhat_Click(object sender, EventArgs e)
        {
            LoadData();
            ClearFields() ;
        }

        private void btnxoa_Click(object sender, EventArgs e)
        {
            string ma = txtmasp.Text.Trim();
            if (string.IsNullOrWhiteSpace(ma))
            {
                MessageBox.Show("Vui lòng chọn món cần xóa!");
                return;
            }

            DialogResult result = MessageBox.Show($"Bạn có chắc chắn muốn xóa món [{txtten.Text}] không?",
                                                  "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                if (spBLL.DoiTrangThaiNgungBan(ma))
                {
                    MessageBox.Show("Món này đã được chuyển vào danh sách Ngừng kinh doanh!");
                    LoadData(); // Load lại bảng thực đơn để cập nhật màu đỏ
                    ClearFields(); // Xóa trắng các ô nhập để nhân viên không bấm nhầm lần nữa
                }
                else
                {
                    MessageBox.Show("Xử lý thất bại, vui lòng kiểm tra lại kết nối database!");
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

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                // 1. Lấy trạng thái của bản thân MÓN ĂN (Cột TrangThai - index số 4)
                string trangThaiMon = dataGridView1.Rows[e.RowIndex].Cells["TrangThai"].Value != null ?
                    dataGridView1.Rows[e.RowIndex].Cells["TrangThai"].Value.ToString() : "";

                // 2. Lấy trạng thái của LOẠI sản phẩm chứa món đó (Cột TrangThaiLoai vừa lấy từ SQL ở bước 1)
                string trangThaiLoai = dataGridView1.Rows[e.RowIndex].Cells["TrangThaiLoai"].Value != null ?
                    dataGridView1.Rows[e.RowIndex].Cells["TrangThaiLoai"].Value.ToString() : "";

                // 3. Xử lý logic nhuộm màu:
                // Nếu BẢN THÂN MÓN BỊ NGỪNG BÁN HOẶC CÁI LOẠI CỦA NÓ BỊ NGỪNG BÁN -> Đổi hết sang màu đỏ
                if (trangThaiMon == "Ngừng bán" || trangThaiLoai == "Ngừng bán")
                {
                    // Tô màu đỏ cho chữ cả dòng
                    dataGridView1.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.Red;
                    // Đổi màu nền sang hồng nhạt cho giống mẫu ảnh b gửi nhìn cực đẹp luôn
                    dataGridView1.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.LavenderBlush;
                }
                else // Ngược lại, nếu cả món và loại đều đang hoạt động tốt -> Hiện màu xanh
                {
                    dataGridView1.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.Green;
                    dataGridView1.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.White;
                }
            }

        }

        private void txttrangthai_DoubleClick(object sender, EventArgs e)
        {
            if (txttrangthai.Text == "Ngừng bán")
            {
                txttrangthai.Text = "Đang bán";
                txttrangthai.ForeColor = Color.Green;
            }
            else if (txttrangthai.Text == "Đang bán")
            {
                txttrangthai.Text = "Ngừng bán";
                txttrangthai.ForeColor = Color.Red;
            }
        }
    }
}
