using Quản_lý_cửa_hàng_coffee_Trung_Nguyên.BLL;
using Quản_lý_cửa_hàng_coffee_Trung_Nguyên.DAL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Quản_lý_cửa_hàng_coffee_Trung_Nguyên.GUI
{
    public partial class FormBaoCao : Form
    {
        public FormBaoCao()
        {
            InitializeComponent();
        }
        BaoCaoBLL bll = new BaoCaoBLL();

        private void btnthongke_Click(object sender, EventArgs e)
        {
            DateTime tu = dateTimePickertungay.Value.Date;
            DateTime den = dateTimePickerdenngay.Value.Date.AddDays(1).AddTicks(-1);

            // 2. Gọi BLL lấy dữ liệu
            DataTable dt = bll.LayBaoCao(tu, den);

            // 3. Đổ dữ liệu vào bảng TRƯỚC khi định dạng
            dgvhoadon.DataSource = dt;

            // 4. Định dạng hiển thị cho bảng (Làm sau khi đã có DataSource)
            if (dt != null && dt.Rows.Count > 0)
            {
                // Vừa khít các cột và tắt dòng trống cuối
                dgvhoadon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvhoadon.AllowUserToAddRows = false;

                // Định dạng ngày giờ kiểu VN
                if (dgvhoadon.Columns["Thời gian"] != null)
                {
                    dgvhoadon.Columns["Thời gian"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                }

                // Định dạng tiền tệ (Bỏ .00 và thêm dấu phẩy)
                if (dgvhoadon.Columns["Tổng tiền"] != null)
                {
                    dgvhoadon.Columns["Tổng tiền"].DefaultCellStyle.Format = "N0";
                    dgvhoadon.Columns["Tổng tiền"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }

                // 5. Tính tổng tiền cộng dồn
                decimal tong = 0;
                foreach (DataRow r in dt.Rows)
                {
                    if (r["Tổng tiền"] != DBNull.Value)
                        tong += Convert.ToDecimal(r["Tổng tiền"]);
                }
                txttien.Text = tong.ToString("N0") + " VNĐ";

                // 6. VẼ BIỂU ĐỒ NGAY BÊN CẠNH
                VeBieuDoTaiCho(dt);
            }
            else
            {
                MessageBox.Show("Không có dữ liệu trong khoảng thời gian này!");
                chart1.Series.Clear(); // Xóa biểu đồ cũ nếu không có dữ liệu mới
                txttien.Text = "0 VNĐ";
            }
        }


        // Hàm vẽ biểu đồ ngay trên Form hiện tại
        private void VeBieuDoTaiCho(DataTable dt)
        {
            if (chart1 == null || dt == null) return;

            chart1.Series.Clear();
            chart1.ChartAreas[0].AxisX.LabelStyle.Format = "dd/MM HH:mm"; // Định dạng nhãn trục X

            // Tạo series kiểu Đường (Line) để không bị tràn cột
            Series series = new Series("Doanh thu");
            series.ChartType = SeriesChartType.Line;
            series.BorderWidth = 3; // Làm đường kẻ dày lên cho dễ nhìn
            series.MarkerStyle = MarkerStyle.Circle; // Thêm chấm tròn tại mỗi điểm hóa đơn
            series.MarkerSize = 8;

            foreach (DataRow r in dt.Rows)
            {
                DateTime thoiGian = Convert.ToDateTime(r["Thời gian"]);
                double tien = Convert.ToDouble(r["Tổng tiền"]);
                series.Points.AddXY(thoiGian, tien);
            }

            chart1.Series.Add(series);

            // Tự động giãn cách nhãn trục X để không bị đè chữ
            chart1.ChartAreas[0].AxisX.IntervalType = DateTimeIntervalType.Auto;
            chart1.ChartAreas[0].AxisX.LabelStyle.Angle = -45; // Cho chữ nghiêng đi để hiện được nhiều hơn
        }

        private void btnxembd_Click(object sender, EventArgs e)
        {
            if (dgvhoadon.DataSource != null)
            {
                VeBieuDoTaiCho((DataTable)dgvhoadon.DataSource);
            }
        }
    }
}
