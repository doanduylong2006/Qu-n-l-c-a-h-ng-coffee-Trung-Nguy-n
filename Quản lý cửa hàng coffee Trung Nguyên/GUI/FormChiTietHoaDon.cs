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

namespace Quản_lý_cửa_hàng_coffee_Trung_Nguyên.GUI
{
    public partial class FormChiTietHoaDon : Form
    {


        HoaDonBLL hdBLL = new HoaDonBLL();
        string maHDNhanDuoc;

        public FormChiTietHoaDon(string maHD)
        {
            InitializeComponent();
            this.maHDNhanDuoc = maHD;
        }

        private void FormChiTietHoaDon_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = hdBLL.LayDSChiTietHD(this.maHDNhanDuoc);
            foreach (DataGridViewColumn column in dataGridView1.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            }

            if (dataGridView1.Columns.Contains("DonGiaLuuTru"))
                dataGridView1.Columns["DonGiaLuuTru"].DefaultCellStyle.Format = "N0";
            if (dataGridView1.Columns.Contains("ThanhTien"))
                dataGridView1.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";
        }
    }
}
