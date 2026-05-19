using Quản_lý_cửa_hàng_coffee_Trung_Nguyên.BLL;
using Quản_lý_cửa_hàng_coffee_Trung_Nguyên.DAL;
using Quản_lý_cửa_hàng_coffee_Trung_Nguyên.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Quản_lý_cửa_hàng_coffee_Trung_Nguyên.GUI
{
    public partial class FormQuanlyDanhMuc : Form
    {
        public FormQuanlyDanhMuc()
        {
            InitializeComponent();
        }
        DanhMucBLL dmBLL = new DanhMucBLL();

        void HienThiDanhSach()
        {
            dataGridView1.DataSource = dmBLL.LayDanhSach();
        }

        void XoaTrang()
        {
            txtmaloai.Text = "";
            txtten.Text = "";
            txttrangthai.Text = "";
            txtmaloai.Focus();
        }

        private void DongBoDuLieuSangCacForm()
        {
            // 1. Đồng bộ sang Form gọi món chính (Nếu có)
            if (Application.OpenForms["QuanLyCoffee"] != null)
            {
                Form formChinh = Application.OpenForms["QuanLyCoffee"];
                var mi = formChinh.GetType().GetMethod("LoadLoaiSP");
                mi?.Invoke(formChinh, null);
            }

            // 2. Đồng bộ thẳng sang Form Quản lý thực đơn (Nạp lại ComboBox mã loại ngay lập tức)
            if (Application.OpenForms["FormQuanlythucdon"] != null)
            {
                // Ép kiểu về đúng Form của b để gọi hàm LoadComboBoxLoai từ xa
                FormQuanlythucdon frmThucDon = (FormQuanlythucdon)Application.OpenForms["FormQuanlythucdon"];
                frmThucDon.LoadComboBoxLoai(); // Gọi hàm public bên form thực đơn
            }
        }

        private void FormQuanlyDanhMuc_Load(object sender, EventArgs e)
        {
            HienThiDanhSach();
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.AllowUserToAddRows = false;
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                txtmaloai.Text = row.Cells["MaLoai"].Value.ToString();
                txtten.Text = row.Cells["TenLoai"].Value.ToString();
                txttrangthai.Text = row.Cells["TrangThai"].Value.ToString();
            }
        }

        private void btnthem_Click(object sender, EventArgs e)
        {
            string ma = txtmaloai.Text.Trim();
            string ten = txtten.Text.Trim();
            txttrangthai.Enabled = false; // Vô hiệu hóa TextBox trạng thái khi thêm mới, mặc định là "Đang bán"

            if (string.IsNullOrEmpty(ma) || string.IsNullOrEmpty(ten))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Mã loại và Tên loại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!Regex.IsMatch(ma, @"^L\d+$"))
            {
                MessageBox.Show("Mã loại phải đúng định dạng L.. (Ví dụ: L01, L02) b nhé!", "Lỗi định dạng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dmBLL.KiemTraTrungMa(ma))
            {
                MessageBox.Show("Mã danh mục này đã tồn tại!", "Trùng mã", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DanhMucDTO dm = new DanhMucDTO { MaLoai = ma, TenLoai = ten };

            if (dmBLL.Them(dm))
            {
                MessageBox.Show("Thêm danh mục thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                HienThiDanhSach(); // Load lại bảng
                XoaTrang();       // Xóa trắng các ô nhập
                DongBoDuLieuSangCacForm();
            }
            else
            {
                MessageBox.Show("Thêm danh mục thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnsua_Click(object sender, EventArgs e)
        {
            string ma = txtmaloai.Text.Trim();
            string ten = txtten.Text.Trim();
            string trangthai = txttrangthai.Text.Trim();

            if (string.IsNullOrEmpty(ma) || string.IsNullOrEmpty(ten))
            {
                MessageBox.Show("Vui lòng chọn hoặc nhập danh mục cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra xem mã cần sửa có tồn tại trong DB không
            if (!dmBLL.KiemTraTrungMa(ma))
            {
                MessageBox.Show("Không tìm thấy mã danh mục này để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DanhMucDTO dm = new DanhMucDTO { MaLoai = ma, TenLoai = ten, TrangThai = trangthai };

            if (dmBLL.Sua(dm))
            {
                MessageBox.Show("Cập nhật danh mục thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                HienThiDanhSach(); // Load lại bảng
                XoaTrang();       // Xóa trắng các ô nhập
                DongBoDuLieuSangCacForm();
            }
            else
            {
                MessageBox.Show("Cập nhật danh mục thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnxoa_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn danh mục cần xóa từ bảng dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Lấy Mã loại và Tên loại từ dòng đang chọn
            string ma = dataGridView1.CurrentRow.Cells["MaLoai"].Value.ToString();
            string ten = dataGridView1.CurrentRow.Cells["TenLoai"].Value.ToString();

            
            bool daTungBan = dmBLL.KiemTraDaBan(ma);

            DialogResult dr;

            if (daTungBan)
            {
               
                dr = MessageBox.Show($"Danh mục [{ten}] này đã dính trong hóa đơn cũ, bạn có muốn ngừng kinh doanh không?",
                    "Thông báo dính hóa đơn", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            }
            else
            {
               
                dr = MessageBox.Show($"Bạn có chắc chắn muốn xóa hoàn toàn danh mục [{ten}] ra khỏi hệ thống không?",
                    "Xác nhận xóa cứng", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            }

         
            if (dr == DialogResult.Yes)
            {
                if (dmBLL.Xoa(ma))
                {
                    string thongBaoThanhCong = daTungBan ? "Đã cập nhật trạng thái ngừng kinh doanh thành công!" : "Đã xóa hoàn toàn danh mục khỏi hệ thống!";
                    MessageBox.Show(thongBaoThanhCong, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Cập nhật lại giao diện, làm trống ô text
                    HienThiDanhSach();
                    XoaTrang();

                    // Đồng bộ ComboBox bên Form gọi món
                    DongBoDuLieuSangCacForm();
                }
                else
                {
                    MessageBox.Show("Xử lý thất bại, vui lòng kiểm tra lại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btncapnhat_Click(object sender, EventArgs e)
        {
            HienThiDanhSach(); 
            XoaTrang();    
            MessageBox.Show("Đã làm mới danh sách!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btntimkiem_Click(object sender, EventArgs e)
        {
            string keyword = txttimkiem.Text.Trim();

            // 1. Bắt lỗi nếu ô tìm kiếm trống rỗng
            if (string.IsNullOrEmpty(keyword))
            {
                MessageBox.Show("Vui lòng nhập từ khóa (Mã hoặc Tên danh mục) để tìm kiếm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txttimkiem.Focus(); // Đẩy con trỏ chuột vào ô tìm kiếm cho người dùng gõ
                return;
            }

            // 2. Thực hiện tìm kiếm nếu đã nhập dữ liệu
            DataTable dtKetQua = dmBLL.TimKiem(keyword);

            if (dtKetQua != null && dtKetQua.Rows.Count > 0)
            {
                dataGridView1.DataSource = dtKetQua;
            }
            else
            {
                MessageBox.Show("Không tìm thấy danh mục sản phẩm nào khớp với từ khóa!", "Kết quả", MessageBoxButtons.OK, MessageBoxIcon.Information);
        
            }
        }

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                // Kiểm tra dựa trên giá trị cột "TrangThai"
                if (dataGridView1.Rows[e.RowIndex].Cells["TrangThai"].Value != null)
                {
                    string status = dataGridView1.Rows[e.RowIndex].Cells["TrangThai"].Value.ToString();

                    if (status == "Ngừng bán")
                    {
                        dataGridView1.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.Red;
                        dataGridView1.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.LavenderBlush; // Nền hồng nhạt
                    }
                    else if (status == "Đang bán")
                    {
                        dataGridView1.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.Green;
                        dataGridView1.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.White; // Nền trắng
                    }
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
