namespace Quản_lý_cửa_hàng_coffee_Trung_Nguyên.GUI
{
    partial class FormQuanLyHoaDon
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
            this.btnxoa = new System.Windows.Forms.Button();
            this.btncapnhat = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btnxem = new System.Windows.Forms.Button();
            this.lbtien = new System.Windows.Forms.Label();
            this.lbtiem = new System.Windows.Forms.Label();
            this.txttien = new System.Windows.Forms.TextBox();
            this.txtmaban = new System.Windows.Forms.TextBox();
            this.txtma = new System.Windows.Forms.TextBox();
            this.lbma = new System.Windows.Forms.Label();
            this.groupBoxhoadon = new System.Windows.Forms.GroupBox();
            this.cbopttt = new System.Windows.Forms.ComboBox();
            this.lbhttt = new System.Windows.Forms.Label();
            this.txttime = new System.Windows.Forms.TextBox();
            this.cbott = new System.Windows.Forms.ComboBox();
            this.txttennv = new System.Windows.Forms.TextBox();
            this.lbtt = new System.Windows.Forms.Label();
            this.lbmaban = new System.Windows.Forms.Label();
            this.lbten = new System.Windows.Forms.Label();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.groupBoxhoadon.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnxoa
            // 
            this.btnxoa.BackColor = System.Drawing.Color.Red;
            this.btnxoa.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnxoa.Location = new System.Drawing.Point(1087, 649);
            this.btnxoa.Name = "btnxoa";
            this.btnxoa.Size = new System.Drawing.Size(166, 37);
            this.btnxoa.TabIndex = 24;
            this.btnxoa.Text = "Xóa";
            this.btnxoa.UseVisualStyleBackColor = false;
            this.btnxoa.Click += new System.EventHandler(this.btnxoa_Click);
            // 
            // btncapnhat
            // 
            this.btncapnhat.BackColor = System.Drawing.Color.Lime;
            this.btncapnhat.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btncapnhat.Location = new System.Drawing.Point(690, 649);
            this.btncapnhat.Name = "btncapnhat";
            this.btncapnhat.Size = new System.Drawing.Size(166, 37);
            this.btncapnhat.TabIndex = 23;
            this.btncapnhat.Text = "Cập nhật";
            this.btncapnhat.UseVisualStyleBackColor = false;
            this.btncapnhat.Click += new System.EventHandler(this.btncapnhat_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(476, 87);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(1021, 519);
            this.dataGridView1.TabIndex = 21;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            // 
            // btnxem
            // 
            this.btnxem.BackColor = System.Drawing.Color.DeepSkyBlue;
            this.btnxem.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnxem.Location = new System.Drawing.Point(245, 649);
            this.btnxem.Name = "btnxem";
            this.btnxem.Size = new System.Drawing.Size(291, 37);
            this.btnxem.TabIndex = 20;
            this.btnxem.Text = "Xem chi tiết hóa đơn";
            this.btnxem.UseVisualStyleBackColor = false;
            this.btnxem.Click += new System.EventHandler(this.btnxem_Click);
            // 
            // lbtien
            // 
            this.lbtien.AutoSize = true;
            this.lbtien.Location = new System.Drawing.Point(26, 198);
            this.lbtien.Name = "lbtien";
            this.lbtien.Size = new System.Drawing.Size(90, 23);
            this.lbtien.TabIndex = 4;
            this.lbtien.Text = "Tổng tiền";
            // 
            // lbtiem
            // 
            this.lbtiem.AutoSize = true;
            this.lbtiem.Location = new System.Drawing.Point(26, 129);
            this.lbtiem.Name = "lbtiem";
            this.lbtiem.Size = new System.Drawing.Size(84, 23);
            this.lbtiem.TabIndex = 1;
            this.lbtiem.Text = "Ngày lập";
            // 
            // txttien
            // 
            this.txttien.Location = new System.Drawing.Point(180, 189);
            this.txttien.Name = "txttien";
            this.txttien.ReadOnly = true;
            this.txttien.Size = new System.Drawing.Size(260, 30);
            this.txttien.TabIndex = 13;
            // 
            // txtmaban
            // 
            this.txtmaban.Location = new System.Drawing.Point(180, 325);
            this.txtmaban.Name = "txtmaban";
            this.txtmaban.ReadOnly = true;
            this.txtmaban.Size = new System.Drawing.Size(260, 30);
            this.txtmaban.TabIndex = 10;
            // 
            // txtma
            // 
            this.txtma.Location = new System.Drawing.Point(180, 53);
            this.txtma.Name = "txtma";
            this.txtma.ReadOnly = true;
            this.txtma.Size = new System.Drawing.Size(260, 30);
            this.txtma.TabIndex = 9;
            // 
            // lbma
            // 
            this.lbma.AutoSize = true;
            this.lbma.Location = new System.Drawing.Point(26, 60);
            this.lbma.Name = "lbma";
            this.lbma.Size = new System.Drawing.Size(109, 23);
            this.lbma.TabIndex = 0;
            this.lbma.Text = "Mã hóa đơn";
            // 
            // groupBoxhoadon
            // 
            this.groupBoxhoadon.Controls.Add(this.cbopttt);
            this.groupBoxhoadon.Controls.Add(this.lbhttt);
            this.groupBoxhoadon.Controls.Add(this.txttime);
            this.groupBoxhoadon.Controls.Add(this.cbott);
            this.groupBoxhoadon.Controls.Add(this.txttennv);
            this.groupBoxhoadon.Controls.Add(this.lbtt);
            this.groupBoxhoadon.Controls.Add(this.lbmaban);
            this.groupBoxhoadon.Controls.Add(this.lbten);
            this.groupBoxhoadon.Controls.Add(this.txttien);
            this.groupBoxhoadon.Controls.Add(this.txtmaban);
            this.groupBoxhoadon.Controls.Add(this.txtma);
            this.groupBoxhoadon.Controls.Add(this.lbtien);
            this.groupBoxhoadon.Controls.Add(this.lbtiem);
            this.groupBoxhoadon.Controls.Add(this.lbma);
            this.groupBoxhoadon.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxhoadon.Location = new System.Drawing.Point(12, 27);
            this.groupBoxhoadon.Name = "groupBoxhoadon";
            this.groupBoxhoadon.Size = new System.Drawing.Size(458, 515);
            this.groupBoxhoadon.TabIndex = 18;
            this.groupBoxhoadon.TabStop = false;
            this.groupBoxhoadon.Text = "Thong tin hóa đơn";
            // 
            // cbopttt
            // 
            this.cbopttt.Enabled = false;
            this.cbopttt.FormattingEnabled = true;
            this.cbopttt.Items.AddRange(new object[] {
            "Tiền mặt",
            "Chuyển khoản"});
            this.cbopttt.Location = new System.Drawing.Point(180, 465);
            this.cbopttt.Name = "cbopttt";
            this.cbopttt.Size = new System.Drawing.Size(260, 31);
            this.cbopttt.TabIndex = 27;
            // 
            // lbhttt
            // 
            this.lbhttt.AutoSize = true;
            this.lbhttt.Location = new System.Drawing.Point(26, 468);
            this.lbhttt.Name = "lbhttt";
            this.lbhttt.Size = new System.Drawing.Size(125, 23);
            this.lbhttt.TabIndex = 22;
            this.lbhttt.Text = "Hình thức TT";
            // 
            // txttime
            // 
            this.txttime.Location = new System.Drawing.Point(180, 122);
            this.txttime.Name = "txttime";
            this.txttime.ReadOnly = true;
            this.txttime.Size = new System.Drawing.Size(260, 30);
            this.txttime.TabIndex = 21;
            // 
            // cbott
            // 
            this.cbott.Enabled = false;
            this.cbott.FormattingEnabled = true;
            this.cbott.Items.AddRange(new object[] {
            "Đã thanh toán",
            "Chưa thanh toán"});
            this.cbott.Location = new System.Drawing.Point(180, 393);
            this.cbott.Name = "cbott";
            this.cbott.Size = new System.Drawing.Size(260, 31);
            this.cbott.TabIndex = 20;
            // 
            // txttennv
            // 
            this.txttennv.AcceptsReturn = true;
            this.txttennv.Location = new System.Drawing.Point(180, 257);
            this.txttennv.Name = "txttennv";
            this.txttennv.ReadOnly = true;
            this.txttennv.Size = new System.Drawing.Size(260, 30);
            this.txttennv.TabIndex = 19;
            // 
            // lbtt
            // 
            this.lbtt.AutoSize = true;
            this.lbtt.Location = new System.Drawing.Point(26, 405);
            this.lbtt.Name = "lbtt";
            this.lbtt.Size = new System.Drawing.Size(97, 23);
            this.lbtt.TabIndex = 18;
            this.lbtt.Text = "Trạng thái";
            // 
            // lbmaban
            // 
            this.lbmaban.AutoSize = true;
            this.lbmaban.Location = new System.Drawing.Point(26, 336);
            this.lbmaban.Name = "lbmaban";
            this.lbmaban.Size = new System.Drawing.Size(73, 23);
            this.lbmaban.TabIndex = 17;
            this.lbmaban.Text = "Mã bàn";
            // 
            // lbten
            // 
            this.lbten.AutoSize = true;
            this.lbten.Location = new System.Drawing.Point(26, 267);
            this.lbten.Name = "lbten";
            this.lbten.Size = new System.Drawing.Size(126, 23);
            this.lbten.TabIndex = 16;
            this.lbten.Text = "Tên nhân viên";
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.CalendarFont = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateTimePicker1.CustomFormat = "dd/MM/yyyy";
            this.dateTimePicker1.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePicker1.Location = new System.Drawing.Point(542, 38);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(398, 34);
            this.dateTimePicker1.TabIndex = 26;
            this.dateTimePicker1.ValueChanged += new System.EventHandler(this.dateTimePicker1_ValueChanged);
            // 
            // FormQuanLyHoaDon
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(1597, 709);
            this.Controls.Add(this.dateTimePicker1);
            this.Controls.Add(this.btnxoa);
            this.Controls.Add(this.btncapnhat);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.btnxem);
            this.Controls.Add(this.groupBoxhoadon);
            this.Name = "FormQuanLyHoaDon";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormQuanLyHoaDon";
            this.Load += new System.EventHandler(this.FormQuanLyHoaDon_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.groupBoxhoadon.ResumeLayout(false);
            this.groupBoxhoadon.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btnxoa;
        private System.Windows.Forms.Button btncapnhat;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnxem;
        private System.Windows.Forms.Label lbtien;
        private System.Windows.Forms.Label lbtiem;
        private System.Windows.Forms.TextBox txttien;
        private System.Windows.Forms.TextBox txtmaban;
        private System.Windows.Forms.TextBox txtma;
        private System.Windows.Forms.Label lbma;
        private System.Windows.Forms.GroupBox groupBoxhoadon;
        private System.Windows.Forms.TextBox txttennv;
        private System.Windows.Forms.Label lbtt;
        private System.Windows.Forms.Label lbmaban;
        private System.Windows.Forms.Label lbten;
        private System.Windows.Forms.ComboBox cbott;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.TextBox txttime;
        private System.Windows.Forms.Label lbhttt;
        private System.Windows.Forms.ComboBox cbopttt;
    }
}