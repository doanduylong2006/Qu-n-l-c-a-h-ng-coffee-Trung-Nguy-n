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
    public partial class FormQuanLyHoaDon : Form
    {
        HoaDonBLL hdBLL = new HoaDonBLL();
        string _maHD; // Biến cục bộ để lưu mã HD được truyền sang
        public FormQuanLyHoaDon(string maHD)
        {
            InitializeComponent();
            this._maHD = maHD;
        }
        public FormQuanLyHoaDon()
        {
            InitializeComponent();
            this._maHD = ""; // Mới mở lên chưa chọn mã nào cụ thể
        }

        void DinhDangCacCotGiaoDien()
        {
            // Ép bảng tự động co giãn vừa khít không gian Form
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Cho phép chữ trên tiêu đề tự động xuống hàng nếu quá dài
            dataGridView1.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;

            // Đổi tên hiển thị các cột cho đẹp và ngắn gọn không lo bị mất chữ
            if (dataGridView1.Columns.Contains("MaHD"))
                dataGridView1.Columns["MaHD"].HeaderText = "Mã HD";

            if (dataGridView1.Columns.Contains("NgayLap"))
            {
                dataGridView1.Columns["NgayLap"].HeaderText = "Giờ lập";
                dataGridView1.Columns["NgayLap"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm:ss";
            }

            if (dataGridView1.Columns.Contains("TongTien"))
            {
                dataGridView1.Columns["TongTien"].HeaderText = "Tổng tiền";
                dataGridView1.Columns["TongTien"].DefaultCellStyle.Format = "N0";
            }

            if (dataGridView1.Columns.Contains("MaNV"))
                dataGridView1.Columns["MaNV"].HeaderText = "Mã NV";

            if (dataGridView1.Columns.Contains("TenNV"))
                dataGridView1.Columns["TenNV"].HeaderText = "Tên NV";

            if (dataGridView1.Columns.Contains("MaBan"))
                dataGridView1.Columns["MaBan"].HeaderText = "Mã bàn";

            if (dataGridView1.Columns.Contains("TrangThai"))
                dataGridView1.Columns["TrangThai"].HeaderText = "Trạng thái";

            // ĐỔI TÊN TIÊU ĐỀ CỘT CUỐI ĐỂ KHÔNG BỊ KHUẤT CHỮ "TOÁN"
            if (dataGridView1.Columns.Contains("HinhThucThanhToan"))
                dataGridView1.Columns["HinhThucThanhToan"].HeaderText = "Hình thức TT";

            // Không cho người dùng nhấn tiêu đề để sắp xếp (Sort) lung tung gây lỗi giao diện
            foreach (DataGridViewColumn column in dataGridView1.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
        }

        void LoadData(string maHD)
        {
            DataTable dtHD = hdBLL.LayThongTinHoaDon(maHD);
            if (dtHD.Rows.Count > 0)
            {
                DataRow r = dtHD.Rows[0];
                txtma.Text = r["MaHD"].ToString();

                // Định dạng ngày Việt Nam
                if (r["NgayLap"] != DBNull.Value)
                    txttime.Text = Convert.ToDateTime(r["NgayLap"]).ToString("dd/MM/yyyy");

                txtmaban.Text = r["MaBan"].ToString();

                // SỬA TÊN CỘT Ở ĐÂY: r["TenNV"] chứ không phải TenNhanVien
                txttennv.Text = r["TenNV"].ToString();

                // Định dạng tiền N0 (Mất sạch .00)
                txttien.Text = Convert.ToDecimal(r["TongTien"]).ToString("N0");
                cbott.Text = r["TrangThai"].ToString();
                cbopttt.Text = r["HinhThucThanhToan"].ToString();
            }

            // Load chi tiết món vào DataGridView bên phải
            dataGridView1.DataSource = hdBLL.LayChiTietTheoMaHD(maHD);

            // Định dạng lại các cột trong DataGridView cho đẹp
            if (dataGridView1.Columns.Contains("DonGiaLuuTru"))
                dataGridView1.Columns["DonGiaLuuTru"].DefaultCellStyle.Format = "N0";
            if (dataGridView1.Columns.Contains("ThanhTien"))
                dataGridView1.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";
        }

        void LoadDanhSachTheoNgay(DateTime ngay)
        {
            // Nhớ viết hàm LocHoaDonTheoNgay trong BLL/DAL như tớ chỉ nhé
            DataTable dt = hdBLL.LocHoaDonTheoNgay(ngay);
            dataGridView1.DataSource = dt;
            DinhDangCacCotGiaoDien();

            // Đổi tên cột cho đẹp
            if (dataGridView1.Columns.Count > 0)
            {
                dataGridView1.Columns["MaHD"].HeaderText = "Mã HD";
                dataGridView1.Columns["NgayLap"].HeaderText = "Giờ lập";
                dataGridView1.Columns["TongTien"].HeaderText = "Tổng tiền";
            }
        }

        void LoadDanhSachHoaDon(DateTime ngay)
        {
            DataTable dt = hdBLL.LocHoaDonTheoNgay(ngay);
            dataGridView1.DataSource = dt;
            DinhDangCacCotGiaoDien();
            foreach (DataGridViewColumn column in dataGridView1.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            }

            if (dataGridView1.Columns.Contains("NgayLap"))
            {
                // Định dạng cột ngày lập theo chuẩn VN
                dataGridView1.Columns["NgayLap"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm:ss";

                
            }

            
            if (dataGridView1.Columns.Contains("TongTien"))
            {
                dataGridView1.Columns["TongTien"].DefaultCellStyle.Format = "N0";
            }
        }
        private void FormQuanLyHoaDon_Load(object sender, EventArgs e)
        {
            // 1. Kiểm tra nếu b có truyền mã từ Form chính sang (xem chi tiết 1 bàn)
            if (!string.IsNullOrEmpty(this._maHD))
            {
                LoadData(this._maHD);
            }

            // 2. Luôn luôn load danh sách hóa đơn theo ngày hiện tại lên bảng bên trái
            // Giả sử b đã kéo 1 cái bảng mới tên là dgvDanhSachHD
            LoadDanhSachHoaDon(dateTimePicker1.Value);

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            LoadDanhSachTheoNgay(dateTimePicker1.Value);
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                txtma.Text = row.Cells["MaHD"].Value?.ToString();

                // Ngày tháng chuẩn đét
                if (row.Cells["NgayLap"].Value != DBNull.Value)
                    txttime.Text = Convert.ToDateTime(row.Cells["NgayLap"].Value).ToString("dd/MM/yyyy");

                // Tiền mất đuôi .00
                if (row.Cells["TongTien"].Value != DBNull.Value)
                    txttien.Text = Convert.ToDecimal(row.Cells["TongTien"].Value).ToString("N0");

                // SỬA TÊN CỘT: TenNV
                txttennv.Text = row.Cells["TenNV"].Value?.ToString();
                txtmaban.Text = row.Cells["MaBan"].Value?.ToString();
                cbott.Text = row.Cells["TrangThai"].Value?.ToString();
                cbopttt.Text = row.Cells["HinhThucThanhToan"].Value?.ToString();
            }
        }

        private void btnxem_Click(object sender, EventArgs e)
        {
            string maHD = txtma.Text;
            if (!string.IsNullOrEmpty(txtma.Text))
            {
                // Truyền cái mã đang hiện ở txtma sang Form Chi Tiết
                FormChiTietHoaDon fChiTiet = new FormChiTietHoaDon(maHD);
                fChiTiet.ShowDialog();
            }
            else
            {
                MessageBox.Show("Bạn vui lòng chọn 1 hóa đơn ở bảng bên cạnh trước!");
            }
        }

        private void btncapnhat_Click(object sender, EventArgs e)
        {
            LoadDanhSachHoaDon(dateTimePicker1.Value);

            // 2. Xóa trắng các thông tin đang hiện trên các TextBox và ComboBox
            txtma.Clear();
            txttime.Clear();
            txtmaban.Clear();
            txttennv.Clear();
            txttien.Clear();

            cbott.SelectedIndex = -1;
            cbott.Text = "";

            cbopttt.SelectedIndex = -1;
            cbopttt.Text = "";
        }

        private void btnxoa_Click(object sender, EventArgs e)
        {
            string maHD = txtma.Text;
            string maBan = txtmaban.Text;

            // BẪY LỖI: Nếu chưa chọn ô nào (Mã HD trống) thì bắt chọn rồi thoát hàm
            if (string.IsNullOrEmpty(maHD))
            {
                MessageBox.Show("Vui lòng chọn một hóa đơn từ danh sách trước khi xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Nếu đã chọn rồi thì mới hiện xác nhận xóa
            if (MessageBox.Show($"Xóa vĩnh viễn hóa đơn {maHD}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                // Gọi hàm qua BLL
                if (hdBLL.HuyHoaDonBaoToan(maHD, maBan))
                {
                    MessageBox.Show("Đã xóa hóa đơn thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Xóa sạch chữ trên các ô nhập sau khi xóa thành công
                    txtma.Clear();
                    txttime.Clear();
                    txtmaban.Clear();
                    txttennv.Clear();
                    txttien.Clear();
                    cbott.SelectedIndex = -1;
                    cbott.Text = "";
                    cbopttt.SelectedIndex = -1;
                    cbopttt.Text = "";

                    // Load lại bảng dữ liệu mới
                    DataTable dt = hdBLL.LocHoaDonTheoNgay(dateTimePicker1.Value);
                    dataGridView1.DataSource = dt;
                    DinhDangCacCotGiaoDien(); // Giữ form đẹp như cũ
                }
                else
                {
                    MessageBox.Show("Không xóa được! Kiểm tra lại mã HD trong cơ sở dữ liệu.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
        }
    }
}
