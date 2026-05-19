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
    public partial class FormMaQR : Form
    {
        public FormMaQR(string soTien, string maHD)
        {
            InitializeComponent();

            string nganHang = "MB"; // Ví dụ: MB, ICB (Vietin), VCB (Vietcom)...
            string stk = "03273862022610"; // Số tài khoản ngân hàng của b
            string tenChuTK = "DOAN DUY LONG"; // Tên b (viết liền không dấu)

            // Xử lý số tiền: Loại bỏ dấu phẩy/chấm nếu có (Ví dụ "160,000" thành "160000")
            string soTienClean = soTien.Replace(",", "").Replace(".", "").Replace(" ", "");

            // Tạo link API theo chuẩn VietQR
            // template "compact" là loại gọn gàng nhất
            string url = $"https://img.vietqr.io/image/{nganHang}-{stk}-compact2.jpg?amount={soTienClean}&addInfo=Thanh toan {maHD}&accountName={tenChuTK}";

            // Tải ảnh từ URL về PictureBox
            pictureBox1.LoadAsync(url);
        }
    }
}
