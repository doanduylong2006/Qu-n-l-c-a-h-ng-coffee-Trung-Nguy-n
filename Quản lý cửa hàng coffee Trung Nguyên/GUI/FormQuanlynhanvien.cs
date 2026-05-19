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
    public partial class FormQuanlynhanvien : Form
    {
        public FormQuanlynhanvien()
        {
            InitializeComponent();
        }

        private void groupBoxnv_Enter(object sender, EventArgs e)
        {

        }
        NhanVienBLL bll = new NhanVienBLL();
        void LoadData()
        {
            dataGridView1.DataSource = bll.LayDanhSach();

            // Ép định dạng cho cột có tên là "NgaySinh" từ SQL đổ sang
            if (dataGridView1.Columns["NgaySinh"] != null)
            {
                dataGridView1.Columns["NgaySinh"].DefaultCellStyle.Format = "dd/MM/yyyy";
            }

            //tắt chức năng sắp xếp
            foreach (DataGridViewColumn col in dataGridView1.Columns)
            {
                col.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
        }

        private void FormQuanlynhanvien_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                // Lấy dòng hiện tại đang được click
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

               
                txtmanv.Text = row.Cells["MaNV"].Value.ToString();
                txtten.Text = row.Cells["HoTen"].Value.ToString();

                // Riêng Ngày sinh phải ép kiểu về DateTime để DateTimePicker hiểu
                if (row.Cells["NgaySinh"].Value != DBNull.Value)
                {
                    dateTimePickerngngaysinh.Value = Convert.ToDateTime(row.Cells["NgaySinh"].Value);
                }

                if (row.Cells["TrangThai"].Value != null)
                {
                    txttrangthai.Text = row.Cells["TrangThai"].Value.ToString();

                    // Mẹo nhỏ: Tự đổi màu chữ cho dễ nhìn luôn b nhé
                    if (txttrangthai.Text == "Đã nghỉ")
                        txttrangthai.ForeColor = Color.Red;
                    else
                        txttrangthai.ForeColor = Color.Green;
                }
                else
                {
                    txttrangthai.Text = "Đang làm";
                    txttrangthai.ForeColor = Color.Green;
                }

                cbogtinh.Text = row.Cells["GioiTinh"].Value.ToString();
                txtsdt.Text = row.Cells["SDT"].Value.ToString();
                txtchuvu.Text = row.Cells["ChucVu"].Value.ToString();
                txttedn.Text = row.Cells["TenDangNhap"].Value.ToString();
                txtmk.Text = row.Cells["MatKhau"].Value.ToString();
                cbophanquyen.Text = row.Cells["PhanQuyen"].Value.ToString();

               
                txtmanv.ReadOnly = true;
            }
        }

        //Tìm kiếm

        

        private void btntimkiem_Click(object sender, EventArgs e)
        {
            string noidung = txttimkiem.Text.Trim();

            if (string.IsNullOrEmpty(noidung))
            {
                LoadData();
                return;
            }

            // Gọi BLL thay vì dùng dataHelper trực tiếp
            DataTable dt = bll.TimKiem(noidung);

            if (dt != null && dt.Rows.Count > 0)
            {
                dataGridView1.DataSource = dt;

                // Bẫy định dạng ngày tháng sau khi tìm thấy
                if (dataGridView1.Columns["NgaySinh"] != null)
                {
                    dataGridView1.Columns["NgaySinh"].DefaultCellStyle.Format = "dd/MM/yyyy";
                }
            }
            else
            {
                MessageBox.Show("Không tìm thấy nhân viên nào khớp với từ khóa!", "Thông báo");
                txttimkiem.Clear();
                LoadData();
            }
        }

        private void txttimkiem_TextChanged(object sender, EventArgs e)
        {
            
        }

        void ClearFields()
        {
            txtmanv.Clear();
            txtten.Clear();
            txtsdt.Clear();
            txtchuvu.Clear();
            txttedn.Clear();
            txtmk.Clear();
            cbogtinh.SelectedIndex = -1;
            cbophanquyen.SelectedIndex = -1;
            txttrangthai.Clear();
            dateTimePickerngngaysinh.Value = DateTime.Now;
            txtmanv.Focus(); 
        }


        //Thêm
        private void btnthem_Click(object sender, EventArgs e)
        {
            txtmanv.ReadOnly = false;
            //kiểm tra dữ liệu rỗng

            if (string.IsNullOrWhiteSpace(txtmanv.Text) || string.IsNullOrWhiteSpace(txtten.Text) ||
                string.IsNullOrWhiteSpace(txtsdt.Text) || string.IsNullOrWhiteSpace(txttedn.Text) ||
                string.IsNullOrWhiteSpace(txtmk.Text) || cbogtinh.SelectedIndex == -1 ||
                cbophanquyen.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tất cả các trường thông tin!", "Thông báo");
                return;
            }

            // Kiểm tra định dạng Mã NV (Phải bắt đầu bằng "NV" + số)

            string ma = txtmanv.Text.Trim();
            // Sử dụng Regex để kiểm tra: ^NV là bắt đầu bằng NV, \d+ là theo sau bởi các chữ số
            if (!System.Text.RegularExpressions.Regex.IsMatch(ma, @"^NV\d+$"))
            {
                MessageBox.Show("Mã nhân viên phải có định dạng NV + số (Ví dụ: NV09)!", "Thông báo");
                return;
            }


            string sdt = txtsdt.Text.Trim();
            //kiểm tra sđt
            if (!System.Text.RegularExpressions.Regex.IsMatch(sdt, @"^[0-9]{10,11}$"))
            {
                MessageBox.Show("Số điện thoại không hợp lệ! (Phải là số và có từ 10-11 ký tự)", "Thông báo");
                return;
            }

            // Kiểm tra trùng lặp (Mã NV, SĐT, Tên đăng nhập)

            string user = txttedn.Text.Trim();

            DataTable dtCheck = bll.KiemTraTrung(ma, sdt, user);
            if (dtCheck != null && dtCheck.Rows.Count > 0)
            {
                MessageBox.Show("Mã nhân viên, Số điện thoại hoặc Tên đăng nhập đã tồn tại!");
                return;
            }

            //  Đóng gói dữ liệu vào DTO
            NhanVienDTO nv = new NhanVienDTO
            {
                MaNV = ma,
                HoTen = txtten.Text.Trim(),
                NgaySinh = dateTimePickerngngaysinh.Value,
                GioiTinh = cbogtinh.Text,
                SDT = sdt,
                ChucVu = txtchuvu.Text.Trim(),
                TenDangNhap = user,
                MatKhau = txtmk.Text.Trim(),
                PhanQuyen = cbophanquyen.Text
            };

            // 4. Gọi BLL thực hiện thêm
            if (bll.Them(nv))
            {
                MessageBox.Show("Thêm mới nhân viên thành công!");
                LoadData();
                ClearFields();
            }
            else
            {
                MessageBox.Show("Thêm mới nhân viên thất bại. Vui lòng kiểm tra lại thông tin và thử lại!", "Thông báo");
            }
        }


        //Sửa

        private void btnsua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtmanv.Text))
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần sửa!");
                return;
            }

            
            if (string.IsNullOrWhiteSpace(txtten.Text) || string.IsNullOrWhiteSpace(txtsdt.Text))
            {
                MessageBox.Show("Không được để trống Tên và Số điện thoại!");
                return;
            }

           
            if (!System.Text.RegularExpressions.Regex.IsMatch(txtsdt.Text.Trim(), @"^[0-9]{10,11}$"))
            {
                MessageBox.Show("Số điện thoại phải là số và có 10-11 ký tự!");
                return;
            }


            // Đóng gói dữ liệu vào DTO
            NhanVienDTO nv = new NhanVienDTO
            {
                MaNV = txtmanv.Text.Trim(),
                HoTen = txtten.Text.Trim(),
                NgaySinh = dateTimePickerngngaysinh.Value,
                GioiTinh = cbogtinh.Text,
                SDT = txtsdt.Text.Trim(),
                ChucVu = txtchuvu.Text.Trim(),
                TenDangNhap = txttedn.Text.Trim(),
                MatKhau = txtmk.Text.Trim(),
                PhanQuyen = cbophanquyen.Text,
                TrangThai = string.IsNullOrWhiteSpace(txttrangthai.Text) ? "Đang làm" : txttrangthai.Text.Trim() // Hứng trạng thái
            };

            // Gửi đi
            if (bll.Sua(nv))
            {
                MessageBox.Show("Cập nhật thành công!");
                LoadData();
                ClearFields();
                txtmanv.ReadOnly = false;
            }
            else
            {
                MessageBox.Show("Sửa thất bại. Có lỗi xảy ra tại hệ thống!");
            }

        }



        //cập nhật
        private void btncapnhat_Click(object sender, EventArgs e)
        {
            LoadData();
            ClearFields() ;
        }




        //Xóa
        private void btnxoa_Click(object sender, EventArgs e)
        {
            string ma = txtmanv.Text.Trim();
            if (string.IsNullOrWhiteSpace(ma))
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần xóa từ danh sách!", "Thông báo");
                return;
            }

            string hoten = txtten.Text.Trim();
            DialogResult result = MessageBox.Show($"Bạn có chắc chắn muốn xóa nhân viên [{hoten}] không?",
                                                  "Xác nhận xóa",
                                                  MessageBoxButtons.YesNo,
                                                  MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                // Gọi hàm bll.Xoa (DAL xử lý câu UPDATE TrangThai = N'Đã nghỉ')
                if (bll.Xoa(ma))
                {
                    MessageBox.Show($"Đã chuyển trạng thái nhân viên [{hoten}] sang 'Đã nghỉ' thành công!", "Thông báo");
                    LoadData();
                    ClearFields();
                    txtmanv.ReadOnly = false;
                }
                else
                {
                    MessageBox.Show("Xử lý thất bại, vui lòng kiểm tra lại hệ thống!");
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

        private void txttrangthai_DoubleClick(object sender, EventArgs e)
        {
            if (txttrangthai.Text == "Đã nghỉ")
            {
                txttrangthai.Text = "Đang làm";
                txttrangthai.ForeColor = Color.Green;
            }
            else if (txttrangthai.Text == "Đang làm")
            {
                txttrangthai.Text = "Đã nghỉ";
                txttrangthai.ForeColor = Color.Red;
            }
        }

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                // Kiểm tra xem bảng dữ liệu có cột "TrangThai" không
                if (dataGridView1.Columns["TrangThai"] != null && dataGridView1.Rows[e.RowIndex].Cells["TrangThai"].Value != null)
                {
                    string trangThai = dataGridView1.Rows[e.RowIndex].Cells["TrangThai"].Value.ToString();

                    if (trangThai == "Đã nghỉ")
                    {
                        dataGridView1.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.Red;
                        dataGridView1.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.LavenderBlush; // Nền hồng nhạt dễ nhìn
                    }
                    else
                    {
                        dataGridView1.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.Green; // Đang làm màu xanh lá
                        dataGridView1.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.White;
                    }
                }
            }
        }
    }
}
