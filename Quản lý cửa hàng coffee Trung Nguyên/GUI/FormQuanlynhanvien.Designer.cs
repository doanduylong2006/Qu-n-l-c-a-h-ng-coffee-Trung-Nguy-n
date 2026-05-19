namespace Quản_lý_cửa_hàng_coffee_Trung_Nguyên.GUI
{
    partial class FormQuanlynhanvien
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.groupBoxnv = new System.Windows.Forms.GroupBox();
            this.cbophanquyen = new System.Windows.Forms.ComboBox();
            this.cbogtinh = new System.Windows.Forms.ComboBox();
            this.dateTimePickerngngaysinh = new System.Windows.Forms.DateTimePicker();
            this.txtmk = new System.Windows.Forms.TextBox();
            this.txttedn = new System.Windows.Forms.TextBox();
            this.txtchuvu = new System.Windows.Forms.TextBox();
            this.txtsdt = new System.Windows.Forms.TextBox();
            this.txtten = new System.Windows.Forms.TextBox();
            this.txtmanv = new System.Windows.Forms.TextBox();
            this.lbphanquyen = new System.Windows.Forms.Label();
            this.lbmk = new System.Windows.Forms.Label();
            this.lbtedn = new System.Windows.Forms.Label();
            this.lbchucvu = new System.Windows.Forms.Label();
            this.lbsdt = new System.Windows.Forms.Label();
            this.lbgtinh = new System.Windows.Forms.Label();
            this.lbngaysinh = new System.Windows.Forms.Label();
            this.lbten = new System.Windows.Forms.Label();
            this.lbmanv = new System.Windows.Forms.Label();
            this.txttimkiem = new System.Windows.Forms.TextBox();
            this.btntimkiem = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btnthem = new System.Windows.Forms.Button();
            this.btncapnhat = new System.Windows.Forms.Button();
            this.btnxoa = new System.Windows.Forms.Button();
            this.btnthoat = new System.Windows.Forms.Button();
            this.btnsua = new System.Windows.Forms.Button();
            this.lbtrangthai = new System.Windows.Forms.Label();
            this.txttrangthai = new System.Windows.Forms.TextBox();
            this.groupBoxnv.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBoxnv
            // 
            this.groupBoxnv.Controls.Add(this.txttrangthai);
            this.groupBoxnv.Controls.Add(this.lbtrangthai);
            this.groupBoxnv.Controls.Add(this.cbophanquyen);
            this.groupBoxnv.Controls.Add(this.cbogtinh);
            this.groupBoxnv.Controls.Add(this.dateTimePickerngngaysinh);
            this.groupBoxnv.Controls.Add(this.txtmk);
            this.groupBoxnv.Controls.Add(this.txttedn);
            this.groupBoxnv.Controls.Add(this.txtchuvu);
            this.groupBoxnv.Controls.Add(this.txtsdt);
            this.groupBoxnv.Controls.Add(this.txtten);
            this.groupBoxnv.Controls.Add(this.txtmanv);
            this.groupBoxnv.Controls.Add(this.lbphanquyen);
            this.groupBoxnv.Controls.Add(this.lbmk);
            this.groupBoxnv.Controls.Add(this.lbtedn);
            this.groupBoxnv.Controls.Add(this.lbchucvu);
            this.groupBoxnv.Controls.Add(this.lbsdt);
            this.groupBoxnv.Controls.Add(this.lbgtinh);
            this.groupBoxnv.Controls.Add(this.lbngaysinh);
            this.groupBoxnv.Controls.Add(this.lbten);
            this.groupBoxnv.Controls.Add(this.lbmanv);
            this.groupBoxnv.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxnv.Location = new System.Drawing.Point(12, 12);
            this.groupBoxnv.Name = "groupBoxnv";
            this.groupBoxnv.Size = new System.Drawing.Size(458, 635);
            this.groupBoxnv.TabIndex = 0;
            this.groupBoxnv.TabStop = false;
            this.groupBoxnv.Text = "Thông tin nhân viên";
            this.groupBoxnv.Enter += new System.EventHandler(this.groupBoxnv_Enter);
            // 
            // cbophanquyen
            // 
            this.cbophanquyen.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbophanquyen.FormattingEnabled = true;
            this.cbophanquyen.Items.AddRange(new object[] {
            "Quản lý",
            "Nhân viên"});
            this.cbophanquyen.Location = new System.Drawing.Point(182, 524);
            this.cbophanquyen.Name = "cbophanquyen";
            this.cbophanquyen.Size = new System.Drawing.Size(260, 31);
            this.cbophanquyen.TabIndex = 23;
            // 
            // cbogtinh
            // 
            this.cbogtinh.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbogtinh.FormattingEnabled = true;
            this.cbogtinh.Items.AddRange(new object[] {
            "Nam",
            "Nữ"});
            this.cbogtinh.Location = new System.Drawing.Point(182, 230);
            this.cbogtinh.Name = "cbogtinh";
            this.cbogtinh.Size = new System.Drawing.Size(260, 31);
            this.cbogtinh.TabIndex = 22;
            // 
            // dateTimePickerngngaysinh
            // 
            this.dateTimePickerngngaysinh.CustomFormat = "dd/MM/yyyy";
            this.dateTimePickerngngaysinh.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePickerngngaysinh.Location = new System.Drawing.Point(182, 171);
            this.dateTimePickerngngaysinh.Name = "dateTimePickerngngaysinh";
            this.dateTimePickerngngaysinh.Size = new System.Drawing.Size(260, 30);
            this.dateTimePickerngngaysinh.TabIndex = 21;
            // 
            // txtmk
            // 
            this.txtmk.Location = new System.Drawing.Point(182, 467);
            this.txtmk.Name = "txtmk";
            this.txtmk.Size = new System.Drawing.Size(260, 30);
            this.txtmk.TabIndex = 20;
            // 
            // txttedn
            // 
            this.txttedn.Location = new System.Drawing.Point(182, 408);
            this.txttedn.Name = "txttedn";
            this.txttedn.Size = new System.Drawing.Size(260, 30);
            this.txttedn.TabIndex = 19;
            // 
            // txtchuvu
            // 
            this.txtchuvu.Location = new System.Drawing.Point(182, 349);
            this.txtchuvu.Name = "txtchuvu";
            this.txtchuvu.Size = new System.Drawing.Size(260, 30);
            this.txtchuvu.TabIndex = 18;
            // 
            // txtsdt
            // 
            this.txtsdt.Location = new System.Drawing.Point(182, 290);
            this.txtsdt.Name = "txtsdt";
            this.txtsdt.Size = new System.Drawing.Size(260, 30);
            this.txtsdt.TabIndex = 13;
            // 
            // txtten
            // 
            this.txtten.Location = new System.Drawing.Point(182, 112);
            this.txtten.Name = "txtten";
            this.txtten.Size = new System.Drawing.Size(260, 30);
            this.txtten.TabIndex = 10;
            // 
            // txtmanv
            // 
            this.txtmanv.Location = new System.Drawing.Point(182, 53);
            this.txtmanv.Name = "txtmanv";
            this.txtmanv.Size = new System.Drawing.Size(260, 30);
            this.txtmanv.TabIndex = 9;
            // 
            // lbphanquyen
            // 
            this.lbphanquyen.AutoSize = true;
            this.lbphanquyen.Location = new System.Drawing.Point(26, 532);
            this.lbphanquyen.Name = "lbphanquyen";
            this.lbphanquyen.Size = new System.Drawing.Size(107, 23);
            this.lbphanquyen.TabIndex = 8;
            this.lbphanquyen.Text = "Phân quyền";
            // 
            // lbmk
            // 
            this.lbmk.AutoSize = true;
            this.lbmk.Location = new System.Drawing.Point(26, 473);
            this.lbmk.Name = "lbmk";
            this.lbmk.Size = new System.Drawing.Size(91, 23);
            this.lbmk.TabIndex = 7;
            this.lbmk.Text = "Mật khẩu";
            // 
            // lbtedn
            // 
            this.lbtedn.AutoSize = true;
            this.lbtedn.Location = new System.Drawing.Point(26, 414);
            this.lbtedn.Name = "lbtedn";
            this.lbtedn.Size = new System.Drawing.Size(132, 23);
            this.lbtedn.TabIndex = 6;
            this.lbtedn.Text = "Tên đăng nhập";
            // 
            // lbchucvu
            // 
            this.lbchucvu.AutoSize = true;
            this.lbchucvu.Location = new System.Drawing.Point(26, 355);
            this.lbchucvu.Name = "lbchucvu";
            this.lbchucvu.Size = new System.Drawing.Size(80, 23);
            this.lbchucvu.TabIndex = 5;
            this.lbchucvu.Text = "Chức vụ";
            // 
            // lbsdt
            // 
            this.lbsdt.AutoSize = true;
            this.lbsdt.Location = new System.Drawing.Point(26, 296);
            this.lbsdt.Name = "lbsdt";
            this.lbsdt.Size = new System.Drawing.Size(48, 23);
            this.lbsdt.TabIndex = 4;
            this.lbsdt.Text = "SĐT";
            // 
            // lbgtinh
            // 
            this.lbgtinh.AutoSize = true;
            this.lbgtinh.Location = new System.Drawing.Point(26, 237);
            this.lbgtinh.Name = "lbgtinh";
            this.lbgtinh.Size = new System.Drawing.Size(85, 23);
            this.lbgtinh.TabIndex = 3;
            this.lbgtinh.Text = "Giới tính";
            // 
            // lbngaysinh
            // 
            this.lbngaysinh.AutoSize = true;
            this.lbngaysinh.Location = new System.Drawing.Point(26, 178);
            this.lbngaysinh.Name = "lbngaysinh";
            this.lbngaysinh.Size = new System.Drawing.Size(92, 23);
            this.lbngaysinh.TabIndex = 2;
            this.lbngaysinh.Text = "Ngày sinh";
            // 
            // lbten
            // 
            this.lbten.AutoSize = true;
            this.lbten.Location = new System.Drawing.Point(26, 119);
            this.lbten.Name = "lbten";
            this.lbten.Size = new System.Drawing.Size(66, 23);
            this.lbten.TabIndex = 1;
            this.lbten.Text = "Họ tên";
            // 
            // lbmanv
            // 
            this.lbmanv.AutoSize = true;
            this.lbmanv.Location = new System.Drawing.Point(26, 60);
            this.lbmanv.Name = "lbmanv";
            this.lbmanv.Size = new System.Drawing.Size(122, 23);
            this.lbmanv.TabIndex = 0;
            this.lbmanv.Text = "Mã nhân viên";
            // 
            // txttimkiem
            // 
            this.txttimkiem.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txttimkiem.Location = new System.Drawing.Point(513, 23);
            this.txttimkiem.Name = "txttimkiem";
            this.txttimkiem.Size = new System.Drawing.Size(296, 30);
            this.txttimkiem.TabIndex = 1;
            this.txttimkiem.TextChanged += new System.EventHandler(this.txttimkiem_TextChanged);
            // 
            // btntimkiem
            // 
            this.btntimkiem.BackColor = System.Drawing.Color.DeepSkyBlue;
            this.btntimkiem.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btntimkiem.Location = new System.Drawing.Point(839, 18);
            this.btntimkiem.Name = "btntimkiem";
            this.btntimkiem.Size = new System.Drawing.Size(166, 37);
            this.btntimkiem.TabIndex = 2;
            this.btntimkiem.Text = "Tìm kiếm";
            this.btntimkiem.UseVisualStyleBackColor = false;
            this.btntimkiem.Click += new System.EventHandler(this.btntimkiem_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(476, 72);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(1036, 575);
            this.dataGridView1.TabIndex = 3;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            this.dataGridView1.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dataGridView1_CellFormatting);
            // 
            // btnthem
            // 
            this.btnthem.BackColor = System.Drawing.Color.DeepSkyBlue;
            this.btnthem.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnthem.Location = new System.Drawing.Point(194, 708);
            this.btnthem.Name = "btnthem";
            this.btnthem.Size = new System.Drawing.Size(166, 37);
            this.btnthem.TabIndex = 4;
            this.btnthem.Text = "Thêm";
            this.btnthem.UseVisualStyleBackColor = false;
            this.btnthem.Click += new System.EventHandler(this.btnthem_Click);
            // 
            // btncapnhat
            // 
            this.btncapnhat.BackColor = System.Drawing.Color.Lime;
            this.btncapnhat.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btncapnhat.Location = new System.Drawing.Point(758, 708);
            this.btncapnhat.Name = "btncapnhat";
            this.btncapnhat.Size = new System.Drawing.Size(166, 37);
            this.btncapnhat.TabIndex = 5;
            this.btncapnhat.Text = "Cập nhật";
            this.btncapnhat.UseVisualStyleBackColor = false;
            this.btncapnhat.Click += new System.EventHandler(this.btncapnhat_Click);
            // 
            // btnxoa
            // 
            this.btnxoa.BackColor = System.Drawing.Color.Red;
            this.btnxoa.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnxoa.Location = new System.Drawing.Point(1040, 708);
            this.btnxoa.Name = "btnxoa";
            this.btnxoa.Size = new System.Drawing.Size(166, 37);
            this.btnxoa.TabIndex = 6;
            this.btnxoa.Text = "Xóa";
            this.btnxoa.UseVisualStyleBackColor = false;
            this.btnxoa.Click += new System.EventHandler(this.btnxoa_Click);
            // 
            // btnthoat
            // 
            this.btnthoat.BackColor = System.Drawing.Color.Magenta;
            this.btnthoat.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnthoat.Location = new System.Drawing.Point(1322, 708);
            this.btnthoat.Name = "btnthoat";
            this.btnthoat.Size = new System.Drawing.Size(166, 37);
            this.btnthoat.TabIndex = 7;
            this.btnthoat.Text = "Thoát";
            this.btnthoat.UseVisualStyleBackColor = false;
            this.btnthoat.Click += new System.EventHandler(this.btnthoat_Click);
            // 
            // btnsua
            // 
            this.btnsua.BackColor = System.Drawing.Color.OrangeRed;
            this.btnsua.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnsua.Location = new System.Drawing.Point(476, 708);
            this.btnsua.Name = "btnsua";
            this.btnsua.Size = new System.Drawing.Size(166, 37);
            this.btnsua.TabIndex = 8;
            this.btnsua.Text = "Sửa";
            this.btnsua.UseVisualStyleBackColor = false;
            this.btnsua.Click += new System.EventHandler(this.btnsua_Click);
            // 
            // lbtrangthai
            // 
            this.lbtrangthai.AutoSize = true;
            this.lbtrangthai.Location = new System.Drawing.Point(26, 588);
            this.lbtrangthai.Name = "lbtrangthai";
            this.lbtrangthai.Size = new System.Drawing.Size(97, 23);
            this.lbtrangthai.TabIndex = 24;
            this.lbtrangthai.Text = "Trạng thái";
            // 
            // txttrangthai
            // 
            this.txttrangthai.Location = new System.Drawing.Point(182, 581);
            this.txttrangthai.Name = "txttrangthai";
            this.txttrangthai.Size = new System.Drawing.Size(260, 30);
            this.txttrangthai.TabIndex = 25;
            this.txttrangthai.DoubleClick += new System.EventHandler(this.txttrangthai_DoubleClick);
            // 
            // FormQuanlynhanvien
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(1842, 791);
            this.Controls.Add(this.btnsua);
            this.Controls.Add(this.btnthoat);
            this.Controls.Add(this.btnxoa);
            this.Controls.Add(this.btncapnhat);
            this.Controls.Add(this.btnthem);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.btntimkiem);
            this.Controls.Add(this.txttimkiem);
            this.Controls.Add(this.groupBoxnv);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormQuanlynhanvien";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormQuanlynhanvien";
            this.Load += new System.EventHandler(this.FormQuanlynhanvien_Load);
            this.groupBoxnv.ResumeLayout(false);
            this.groupBoxnv.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxnv;
        private System.Windows.Forms.Label lbten;
        private System.Windows.Forms.Label lbmanv;
        private System.Windows.Forms.Label lbphanquyen;
        private System.Windows.Forms.Label lbmk;
        private System.Windows.Forms.Label lbtedn;
        private System.Windows.Forms.Label lbchucvu;
        private System.Windows.Forms.Label lbsdt;
        private System.Windows.Forms.Label lbgtinh;
        private System.Windows.Forms.Label lbngaysinh;
        private System.Windows.Forms.TextBox txtsdt;
        private System.Windows.Forms.TextBox txtten;
        private System.Windows.Forms.TextBox txtmanv;
        private System.Windows.Forms.TextBox txtmk;
        private System.Windows.Forms.TextBox txttedn;
        private System.Windows.Forms.TextBox txtchuvu;
        private System.Windows.Forms.ComboBox cbogtinh;
        private System.Windows.Forms.DateTimePicker dateTimePickerngngaysinh;
        private System.Windows.Forms.ComboBox cbophanquyen;
        private System.Windows.Forms.TextBox txttimkiem;
        private System.Windows.Forms.Button btntimkiem;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnthem;
        private System.Windows.Forms.Button btncapnhat;
        private System.Windows.Forms.Button btnxoa;
        private System.Windows.Forms.Button btnthoat;
        private System.Windows.Forms.Button btnsua;
        private System.Windows.Forms.TextBox txttrangthai;
        private System.Windows.Forms.Label lbtrangthai;
    }
}