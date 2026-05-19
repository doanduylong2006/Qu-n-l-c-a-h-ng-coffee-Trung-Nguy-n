using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Printing; // Nhớ thêm thư viện này ở trên cùng
using Quản_lý_cửa_hàng_coffee_Trung_Nguyên.DAL;
using Quản_lý_cửa_hàng_coffee_Trung_Nguyên.BLL;
using Quản_lý_cửa_hàng_coffee_Trung_Nguyên.DTO;

using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;

using PdfFont = iTextSharp.text.Font;
using PdfRectangle = iTextSharp.text.Rectangle;

namespace Quản_lý_cửa_hàng_coffee_Trung_Nguyên.GUI
{
    public partial class QuanLyCoffee : Form
    {
        string tenNVChinh = ""; //biến lưu trữ nv đăng nhập
        string maNVChinh = "";
        string quyenNV = ""; // Biến toàn cục lưu quyền
        public QuanLyCoffee()
        {
            InitializeComponent();
        }
        public QuanLyCoffee(string tenNV, string maNV, string quyen)
        {
            InitializeComponent();
            tenNVChinh = tenNV;
            maNVChinh = maNV;
            quyenNV = quyen;
            PhanQuyen(); // Gọi hàm phân quyền ngay khi form được tạo

        }
        private void PhanQuyen()
        {
            
            if (quyenNV != "Admin" && quyenNV != "Quản lý")
            {
                // Nếu là 'Nhân viên' hoặc các quyền thấp hơn thì ẩn đi
                quảnLýToolStripMenuItem.Visible = false;
                ///khoToolStripMenuItem.Visible = false;
                báoCáoThốngKêToolStripMenuItem.Visible = false;

                
            }
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void báoCaoDaonhThuToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
        HoaDonBLL hdBLL = new HoaDonBLL();
        string maHDDangChon = "";
        string phuongThucThanhToan = "";

        private void QuanLyCoffee_Load(object sender, EventArgs e)
        {
            LoadBan();
            LoadLoaiSP();
            cboloai.SelectedIndex = -1;
            cbomon.DataSource = null;
        }
        public void LoadBan()
        {
            flowLayoutPanel1.Controls.Clear();

            // Gọi hàm lấy danh sách bàn từ BLL (như tớ hướng dẫn lúc nãy)
            DataTable dtBan = hdBLL.LayDanhSachBan();

            foreach (DataRow row in dtBan.Rows)
            {
                Button btn = new Button();
                btn.Width = 90; btn.Height = 90;

                string maBanStr = row["MaBan"].ToString();
                string tenBan = row["TenBan"].ToString();
                string trangThai = row["TrangThai"].ToString();

                btn.Text = tenBan + "\n" + trangThai;
                btn.Tag = maBanStr.Replace("B", ""); // Lưu số bàn (1, 2, 3...)

                // KIỂM TRA ĐỂ ĐỔI MÀU
                if (trangThai == "Có khách")
                {
                    btn.BackColor = Color.SkyBlue; 
                }
                else
                {
                    btn.BackColor = Color.AliceBlue;
                }

                btn.Click += Btn_Click;
                flowLayoutPanel1.Controls.Add(btn);
            }
        }

        void LoadLoaiSP()
        {
            cboloai.SelectedIndexChanged -= cboloai_SelectedIndexChanged;

            DataTable dt = hdBLL.LayDSLoai();
            cboloai.DisplayMember = "TenLoai";
            cboloai.ValueMember = "MaLoai";
            cboloai.DataSource = dt;

            // Reset về trống
            cboloai.SelectedIndex = -1;
            cbomon.DataSource = null;

            // Bật lại event
            cboloai.SelectedIndexChanged += cboloai_SelectedIndexChanged;
        }



        private void Btn_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            string maBan = "B" + btn.Tag.ToString();

            // Gọi BLL xử lý
            DataTable dtHD = hdBLL.XuLyCheckIn(maBan, maNVChinh, tenNVChinh, out maHDDangChon);
            numericUpDown1.Value = 1;
            // Nếu code chạy đến đây mà không báo lỗi Primary Key, thì mới đổi màu
            if (dtHD != null)
            {
                btn.BackColor = Color.SkyBlue;
                btn.Text = "Bàn " + btn.Tag + "\nCó Khách";

                lbtenban.Text = "Bàn " + btn.Tag;
                txtnv.Text = tenNVChinh;

                // Giữ nguyên logic hiện giờ b đang có
                if (dtHD.Rows[0]["NgayLap"] != DBNull.Value)
                    txttime.Text = Convert.ToDateTime(dtHD.Rows[0]["NgayLap"]).ToString("dd/MM/yyyy HH:mm:ss");
                else
                    txttime.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");

                // ĐỔI MÀU Ở ĐÂY
                btn.BackColor = Color.SkyBlue;
                btn.Text = "Bàn " + btn.Tag + "\nCó Khách";
            }
            cboloai.SelectedIndexChanged -= cboloai_SelectedIndexChanged;
            cboloai.SelectedIndex = -1;
            cbomon.DataSource = null;
            cboloai.SelectedIndexChanged += cboloai_SelectedIndexChanged;
            LoadGridViewVaTinhTien(maHDDangChon); // Cập nhật lại bảng và tổng tiền ngay khi chọn bàn
        }

        private void nhânViênToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormQuanlynhanvien fqlnv = new FormQuanlynhanvien();
            fqlnv.ShowDialog();
        }

        private void sảnPhẩmToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormQuanlythucdon fqltd = new FormQuanlythucdon();
            fqltd.ShowDialog();
        }

        private void nguyênLiệuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormNguyenLieu fnl = new FormNguyenLieu();
            fnl.ShowDialog();
        }

        private void hóaĐơnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormQuanLyHoaDon fqlhd = new FormQuanLyHoaDon();
            fqlhd.ShowDialog();
        }

        private void btnhuy_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(maHDDangChon))
            {
                MessageBox.Show("Vui lòng chọn bàn cần hủy!");
                return;
            }

            DialogResult dr = MessageBox.Show($"Bạn có chắc muốn hủy hóa đơn của {lbtenban.Text}?", "Xác nhận", MessageBoxButtons.YesNo);
            if (dr == DialogResult.Yes)
            {
                string maBan = "B" + lbtenban.Text.Replace("Bàn ", ""); // Lấy lại mã bàn từ label
                // Chỉ hủy đúng cái mã HD đang được chọn của bàn đó thôi
                if (hdBLL.HuyHoaDonBaoToan(maHDDangChon, maBan))
                {
                    MessageBox.Show("Đã hủy thành công!");

                    // RESET GIAO DIỆN CỦA RIÊNG BÀN ĐÓ
                    txttime.Clear();
                    lbtenban.Text = "Bàn...";
                    maHDDangChon = "";
                    cboloai.SelectedIndexChanged -= cboloai_SelectedIndexChanged;
                    cboloai.SelectedIndex = -1;
                    cbomon.DataSource = null;
                    numericUpDown1.Value = 1;
                    dgvhoadon.DataSource = null;
                    txttien.Text = "0";
                    cboloai.SelectedIndexChanged += cboloai_SelectedIndexChanged;
                    // Load lại danh sách bàn để cập nhật trạng thái màu sắc trong DB
                    LoadBan();
                }
            }
        }

        // Sự kiện khi b chọn Loại (Cà phê, Trà...) thì Cbo Món tự đổi


        // Hàm load các món vào DataGridView và TÍNH TỔNG TIỀN
        void LoadGridViewVaTinhTien(string maHD)
        {
            DataTable dt = hdBLL.LayDSChiTietHD(maHD);
            dgvhoadon.DataSource = dt;

            // Ẩn cột không cần hiển thị
            if (dgvhoadon.Columns["MaSP"] != null)
                dgvhoadon.Columns["MaSP"].Visible = false;
            if (dgvhoadon.Columns["MaLoai"] != null)
                dgvhoadon.Columns["MaLoai"].Visible = false;

            if (dgvhoadon.Columns["DonGiaLuuTru"] != null)
                dgvhoadon.Columns["DonGiaLuuTru"].DefaultCellStyle.Format = "N0"; // N0 là phân cách nghìn, 0 số lẻ

            if (dgvhoadon.Columns["ThanhTien"] != null)
                dgvhoadon.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";

            // Ép tất cả các cột dừng ngay việc sắp xếp
            for (int i = 0; i < dgvhoadon.Columns.Count; i++)
            {
                dgvhoadon.Columns[i].SortMode = DataGridViewColumnSortMode.NotSortable;
            }

            // Bỏ dòng trống thừa cuối bảng
            dgvhoadon.AllowUserToAddRows = false;

            // Tính tổng tiền
            decimal tongTien = 0;
            foreach (DataRow row in dt.Rows)
            {
                tongTien += Convert.ToDecimal(row["ThanhTien"]);
            }
            txttien.Text = tongTien.ToString("N0");
        }


        //thêm món
        private void btnthem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(maHDDangChon))
            {
                MessageBox.Show("Vui lòng chọn bàn!"); return;
            }

            // KIỂM TRA: Nếu chưa chọn món ở Cbo2 thì dừng lại, không sẽ bị lỗi Null
            if (cbomon.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn món cần thêm!"); return;
            }

            string maSP = cbomon.SelectedValue.ToString();
            string tenSP = cbomon.Text;
            int soLuong = (int)numericUpDown1.Value;

            // Lấy đơn giá: Ép kiểu Item đang chọn về DataRowView để lấy cột DonGia
            DataRowView row = (DataRowView)cbomon.SelectedItem;
            decimal donGia = Convert.ToDecimal(row["DonGiaHienTai"]);

            if (hdBLL.ThemChiTietHD(maHDDangChon, maSP, soLuong, donGia, tenSP))
            {
                LoadGridViewVaTinhTien(maHDDangChon);
                
            }
        }

        private void cboloai_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboloai.SelectedValue != null && cboloai.DataSource != null)
            {
                try
                {
                    // Lấy mã loại (L01, L02...) thay vì lấy chữ "Cà phê"
                    string maLoai = cboloai.SelectedValue.ToString();

                    DataTable dtMon = hdBLL.LayDSMonTheoLoai(maLoai);

                    cbomon.DataSource = dtMon;
                    cbomon.DisplayMember = "TenSP";   // Hiện tên món
                    cbomon.ValueMember = "MaSP";      // Giấu mã sản phẩm (SP01, SP02...)
                }
                catch { }
            }
        }

        private void dgvhoadon_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            var grid = sender as DataGridView;
            var rowIdx = (e.RowIndex + 1).ToString();

            // Thêm System.Drawing. vào trước Font và Rectangle
            System.Drawing.Font fontSTT = new System.Drawing.Font("Segoe UI", 11, FontStyle.Bold);

            var format = new StringFormat()
            {
                Alignment = StringAlignment.Near,
                LineAlignment = StringAlignment.Center
            };

            var headerBounds = new System.Drawing.Rectangle(
                e.RowBounds.Left + 12,
                e.RowBounds.Top,
                grid.Columns["STT"].Width,
                e.RowBounds.Height);

            e.Graphics.DrawString(rowIdx, fontSTT, Brushes.Black, headerBounds, format);
        }

        private void bànToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormQuanLyBan fqlb = new FormQuanLyBan();
            fqlb.ShowDialog();
        }

        private void dgvhoadon_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(maHDDangChon) && cbomon.SelectedValue != null)
            {
                string maSP = cbomon.SelectedValue.ToString();
                int soLuongMoi = (int)numericUpDown1.Value;

                // Nếu số lượng về 0 b có thể hỏi người dùng có muốn xóa món không
                if (soLuongMoi > 0)
                {
                    hdBLL.CapNhatSoLuong(maHDDangChon, maSP, soLuongMoi);
                    LoadGridViewVaTinhTien(maHDDangChon); // Load lại bảng để thấy tiền nhảy
                }
            }
        }

        private void btnthanhtoan_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(maHDDangChon)) return;

            if (dgvhoadon.Rows.Count == 0)
            {
                MessageBox.Show("Hóa đơn chưa có món nào, vui lòng thêm món trước khi thanh toán!");
                return;
            }

            // --- SỬA Ở ĐÂY: Gọi FormPTTT thay vì MessageBox ---
            FormPTTT frm = new FormPTTT(txttien.Text, maHDDangChon);

            // Hiện form lên và kiểm tra xem khách bấm nút nào (Tiền mặt/Chuyển khoản)
            if (frm.ShowDialog() != DialogResult.OK)
            {
                return; // Nếu khách bấm Hủy hoặc đóng Form thì dừng, không làm gì tiếp
            }

            // Lấy giá trị từ biến 'PhuongThuc' b đã tạo trong FormPTTT
            string hinhThuc = frm.PhuongThuc;
            phuongThucThanhToan = hinhThuc;

            // --- TIẾP TỤC LOGIC THANH TOÁN ---
            string maBan = "B" + lbtenban.Text.Replace("Bàn ", "");

            if (hdBLL.ThanhToan(maHDDangChon, maBan, hinhThuc))
            {
                MessageBox.Show($"Thanh toán thành công bằng {hinhThuc}!");

                // --- Reset giao diện (Giữ nguyên đoạn này của b rất tốt) ---
                dgvhoadon.DataSource = null;
                txttien.Text = "0";
                lbtenban.Text = "Bàn...";
                txttime.Clear();
                txtnv.Clear();
                maHDDangChon = "";

                cboloai.SelectedIndexChanged -= cboloai_SelectedIndexChanged;
                cboloai.SelectedIndex = -1;
                cbomon.DataSource = null;
                numericUpDown1.Value = 1;
                cboloai.SelectedIndexChanged += cboloai_SelectedIndexChanged;

                LoadBan();
            }
        }

        private void dgvhoadon_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvhoadon.Rows[e.RowIndex];
            if (row.Cells["MaLoai"].Value == null) return;

            string maSP = row.Cells["MaSP"].Value?.ToString();

            // Tắt event cboloai
            cboloai.SelectedIndexChanged -= cboloai_SelectedIndexChanged;
            cboloai.SelectedValue = row.Cells["MaLoai"].Value.ToString();
            cboloai.SelectedIndexChanged += cboloai_SelectedIndexChanged;

            // Reload cbomon
            string maLoai = cboloai.SelectedValue.ToString();
            DataTable dtMon = hdBLL.LayDSMonTheoLoai(maLoai);
            cbomon.DataSource = dtMon;
            cbomon.DisplayMember = "TenSP";
            cbomon.ValueMember = "MaSP";
            cbomon.SelectedValue = maSP;

            // Tắt event numericUpDown trước khi set ← KEY FIX
            numericUpDown1.ValueChanged -= numericUpDown1_ValueChanged;
            if (row.Cells[4].Value != null)
                numericUpDown1.Value = Convert.ToInt32(row.Cells[4].Value);
            numericUpDown1.ValueChanged += numericUpDown1_ValueChanged;
        }

        private void đăngXuấtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn đăng xuất không?",
                                          "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                FormDangNhap fLogin = new FormDangNhap();
                fLogin.Show();

              
                this.Hide();
                // Dùng .Hide() để ẩn form hiện tại đi, tránh việc đóng toàn bộ ứng dụng nếu nó là Form chính
            }
        }

        private void báoCáoThốngKêToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormBaoCao fbc = new FormBaoCao();
            fbc.ShowDialog();
        }

        private void khoToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void btnin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(maHDDangChon))
            {
                MessageBox.Show("Vui lòng chọn bàn cần in!");
                return;
            }

            if (dgvhoadon.Rows.Count == 0)
            {
                MessageBox.Show("Hóa đơn chưa có món nào!");
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "PDF files (*.pdf)|*.pdf";
            sfd.FileName = "HoaDon_" + maHDDangChon + ".pdf";

            if (sfd.ShowDialog() != DialogResult.OK) return;

            XuatPDF(sfd.FileName, phuongThucThanhToan, maHDDangChon);
        }

        private void VeKe(Document doc)
        {
            PdfPTable line = new PdfPTable(1);
            line.WidthPercentage = 100;
            line.SpacingBefore = 5f;
            line.SpacingAfter = 5f;

            PdfPCell cell = new PdfPCell();
            cell.Border = PdfRectangle.BOTTOM_BORDER;
            cell.BorderWidth = 0.5f;
            cell.Padding = 0;
            cell.MinimumHeight = 1f;
            line.AddCell(cell);

            doc.Add(line);
        }

        private void XuatPDF(string duongDan, string phuongThuc, string maHD)
        {
            try
            {
                string fontPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "arial.ttf");
                BaseFont bf = BaseFont.CreateFont(fontPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);

                PdfFont fontTitle = new PdfFont(bf, 16, PdfFont.BOLD);
                PdfFont fontBold = new PdfFont(bf, 11, PdfFont.BOLD);
                PdfFont fontNormal = new PdfFont(bf, 10);
                PdfFont fontSmall = new PdfFont(bf, 9);

                PdfRectangle pageSize = new PdfRectangle(226, 800);
                Document doc = new Document(pageSize, 10, 10, 10, 10);
                PdfWriter.GetInstance(doc, new FileStream(duongDan, FileMode.Create));
                doc.Open();

                // HEADER
                Paragraph title = new Paragraph("COFFEE TRUNG NGUYÊN\n", fontTitle);
                title.Alignment = Element.ALIGN_CENTER;
                doc.Add(title);

                Paragraph diaChi = new Paragraph("KĐT Lạc Hồng Phúc - Phố Nối - Mỹ Hào - Hưng Yên\n", fontSmall);
                diaChi.Alignment = Element.ALIGN_CENTER;
                doc.Add(diaChi);

                VeKe(doc);

                // THÔNG TIN BÀN
                doc.Add(new Paragraph("Bàn: " + lbtenban.Text, fontBold));
                doc.Add(new Paragraph("NV: " + txtnv.Text, fontNormal));
                doc.Add(new Paragraph("Ngày: " + txttime.Text, fontNormal));
                doc.Add(new Paragraph("Mã HD: " + maHD + "\n", fontSmall));

                VeKe(doc);

                // BẢNG MÓN
                PdfPTable table = new PdfPTable(3);
                table.WidthPercentage = 100;
                table.SetWidths(new float[] { 45f, 15f, 40f });

                // Header bảng
                PdfPCell h1 = new PdfPCell(new Phrase("Tên món", fontBold));
                PdfPCell h2 = new PdfPCell(new Phrase("SL", fontBold));
                PdfPCell h3 = new PdfPCell(new Phrase("Thành Tiền", fontBold));
                h1.Border = PdfRectangle.BOTTOM_BORDER;
                h2.Border = PdfRectangle.BOTTOM_BORDER;
                h3.Border = PdfRectangle.BOTTOM_BORDER;
                h2.HorizontalAlignment = Element.ALIGN_CENTER;
                h3.HorizontalAlignment = Element.ALIGN_RIGHT;
                table.AddCell(h1);
                table.AddCell(h2);
                table.AddCell(h3);

                // Danh sách món
                DataTable dt = hdBLL.LayDSChiTietHD(maHD);
                foreach (DataRow row in dt.Rows)
                {
                    string tenSP = row["TenSP"].ToString();
                    string soLuong = row["SoLuong"].ToString();
                    string thanhTien = Convert.ToDecimal(row["ThanhTien"]).ToString("N0");

                    PdfPCell c1 = new PdfPCell(new Phrase(tenSP, fontNormal));
                    PdfPCell c2 = new PdfPCell(new Phrase(soLuong, fontNormal));
                    PdfPCell c3 = new PdfPCell(new Phrase(thanhTien, fontNormal));

                    // Đổi NO_BORDER thành BOTTOM_BORDER
                    c1.Border = PdfRectangle.BOTTOM_BORDER;
                    c2.Border = PdfRectangle.BOTTOM_BORDER;
                    c3.Border = PdfRectangle.BOTTOM_BORDER;

                    c1.BorderColor = BaseColor.LIGHT_GRAY; // Màu xám nhạt cho đẹp
                    c2.BorderColor = BaseColor.LIGHT_GRAY;
                    c3.BorderColor = BaseColor.LIGHT_GRAY;

                    c2.HorizontalAlignment = Element.ALIGN_CENTER;
                    c3.HorizontalAlignment = Element.ALIGN_RIGHT;
                    table.AddCell(c1);
                    table.AddCell(c2);
                    table.AddCell(c3);
                }

                doc.Add(table);
                VeKe(doc);

                // TỔNG TIỀN
                PdfPTable tableTong = new PdfPTable(2);
                tableTong.WidthPercentage = 100;
                tableTong.SetWidths(new float[] { 50f, 50f });

                PdfPCell lblTong = new PdfPCell(new Phrase("TỔNG TIỀN:", fontBold));
                lblTong.Border = PdfRectangle.NO_BORDER;
                lblTong.HorizontalAlignment = Element.ALIGN_LEFT;

                PdfPCell valTong = new PdfPCell(new Phrase(txttien.Text + " đ", fontBold));
                valTong.Border = PdfRectangle.NO_BORDER;
                valTong.HorizontalAlignment = Element.ALIGN_RIGHT;

                tableTong.AddCell(lblTong);
                tableTong.AddCell(valTong);
                doc.Add(tableTong);

                VeKe(doc);

                // FOOTER
                Paragraph footer = new Paragraph("\nCảm ơn quý khách!\nHẹn gặp lại!", fontNormal);
                footer.Alignment = Element.ALIGN_CENTER;
                doc.Add(footer);

                doc.Close();

                MessageBox.Show("Xuất hóa đơn thành công!");
                System.Diagnostics.Process.Start(duongDan);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xuất PDF: " + ex.Message);
            }
        }

        private void btnxoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(maHDDangChon) || dgvhoadon.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn món cần xóa trong danh sách!");
                return;
            }

            // Dùng tên cột thay vì index
            string maSP = dgvhoadon.CurrentRow.Cells[1].Value?.ToString();
            string tenSP = dgvhoadon.CurrentRow.Cells[2].Value?.ToString();

            if (string.IsNullOrEmpty(maSP)) return;

            DialogResult dr = MessageBox.Show(
                $"Bạn có muốn xóa món [{tenSP}] khỏi hóa đơn không?",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (dr == DialogResult.Yes)
            {
                if (hdBLL.XoaChiTietHD(maHDDangChon, maSP))
                {
                    MessageBox.Show("Đã xóa món thành công!");
                    LoadGridViewVaTinhTien(maHDDangChon);

                    // Reset cbo về trống sau khi xóa
                    cboloai.SelectedIndexChanged -= cboloai_SelectedIndexChanged;
                    cboloai.SelectedIndex = -1;
                    cbomon.DataSource = null;
                    numericUpDown1.Value = 1;
                    cboloai.SelectedIndexChanged += cboloai_SelectedIndexChanged;
                }
                else
                {
                    MessageBox.Show("Xóa thất bại, vui lòng kiểm tra lại!");
                }
            }
        }

        private void danhMụcToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormQuanlyDanhMuc fqlDM = new FormQuanlyDanhMuc();
            fqlDM.ShowDialog();
        }
    }
}
