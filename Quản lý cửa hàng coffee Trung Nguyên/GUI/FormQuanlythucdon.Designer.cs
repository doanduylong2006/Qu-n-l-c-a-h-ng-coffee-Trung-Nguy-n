namespace Quản_lý_cửa_hàng_coffee_Trung_Nguyên.GUI
{
    partial class FormQuanlythucdon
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
            this.btnsua = new System.Windows.Forms.Button();
            this.btnxoa = new System.Windows.Forms.Button();
            this.btncapnhat = new System.Windows.Forms.Button();
            this.btnthem = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btntimkiem = new System.Windows.Forms.Button();
            this.txttimkiem = new System.Windows.Forms.TextBox();
            this.txtgia = new System.Windows.Forms.TextBox();
            this.txtten = new System.Windows.Forms.TextBox();
            this.txtmasp = new System.Windows.Forms.TextBox();
            this.lbloai = new System.Windows.Forms.Label();
            this.lbgia = new System.Windows.Forms.Label();
            this.lbten = new System.Windows.Forms.Label();
            this.lbmasp = new System.Windows.Forms.Label();
            this.groupBoxtd = new System.Windows.Forms.GroupBox();
            this.cboloai = new System.Windows.Forms.ComboBox();
            this.lbtrangthai = new System.Windows.Forms.Label();
            this.txttrangthai = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.groupBoxtd.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnsua
            // 
            this.btnsua.BackColor = System.Drawing.Color.OrangeRed;
            this.btnsua.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnsua.Location = new System.Drawing.Point(570, 655);
            this.btnsua.Name = "btnsua";
            this.btnsua.Size = new System.Drawing.Size(166, 37);
            this.btnsua.TabIndex = 17;
            this.btnsua.Text = "Sửa";
            this.btnsua.UseVisualStyleBackColor = false;
            this.btnsua.Click += new System.EventHandler(this.btnsua_Click);
            // 
            // btnxoa
            // 
            this.btnxoa.BackColor = System.Drawing.Color.Red;
            this.btnxoa.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnxoa.Location = new System.Drawing.Point(887, 655);
            this.btnxoa.Name = "btnxoa";
            this.btnxoa.Size = new System.Drawing.Size(166, 37);
            this.btnxoa.TabIndex = 15;
            this.btnxoa.Text = "Xóa";
            this.btnxoa.UseVisualStyleBackColor = false;
            this.btnxoa.Click += new System.EventHandler(this.btnxoa_Click);
            // 
            // btncapnhat
            // 
            this.btncapnhat.BackColor = System.Drawing.Color.Lime;
            this.btncapnhat.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btncapnhat.Location = new System.Drawing.Point(1204, 655);
            this.btncapnhat.Name = "btncapnhat";
            this.btncapnhat.Size = new System.Drawing.Size(166, 37);
            this.btncapnhat.TabIndex = 14;
            this.btncapnhat.Text = "Cập nhật";
            this.btncapnhat.UseVisualStyleBackColor = false;
            this.btncapnhat.Click += new System.EventHandler(this.btncapnhat_Click);
            // 
            // btnthem
            // 
            this.btnthem.BackColor = System.Drawing.Color.DeepSkyBlue;
            this.btnthem.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnthem.Location = new System.Drawing.Point(253, 655);
            this.btnthem.Name = "btnthem";
            this.btnthem.Size = new System.Drawing.Size(166, 37);
            this.btnthem.TabIndex = 13;
            this.btnthem.Text = "Thêm";
            this.btnthem.UseVisualStyleBackColor = false;
            this.btnthem.Click += new System.EventHandler(this.btnthem_Click);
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
            this.dataGridView1.Location = new System.Drawing.Point(476, 87);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(1025, 519);
            this.dataGridView1.TabIndex = 12;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            this.dataGridView1.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dataGridView1_CellFormatting);
            // 
            // btntimkiem
            // 
            this.btntimkiem.BackColor = System.Drawing.Color.DeepSkyBlue;
            this.btntimkiem.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btntimkiem.Location = new System.Drawing.Point(839, 33);
            this.btntimkiem.Name = "btntimkiem";
            this.btntimkiem.Size = new System.Drawing.Size(166, 37);
            this.btntimkiem.TabIndex = 11;
            this.btntimkiem.Text = "Tìm kiếm";
            this.btntimkiem.UseVisualStyleBackColor = false;
            this.btntimkiem.Click += new System.EventHandler(this.btntimkiem_Click);
            // 
            // txttimkiem
            // 
            this.txttimkiem.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txttimkiem.Location = new System.Drawing.Point(513, 38);
            this.txttimkiem.Name = "txttimkiem";
            this.txttimkiem.Size = new System.Drawing.Size(296, 30);
            this.txttimkiem.TabIndex = 10;
            // 
            // txtgia
            // 
            this.txtgia.Location = new System.Drawing.Point(180, 191);
            this.txtgia.Name = "txtgia";
            this.txtgia.Size = new System.Drawing.Size(260, 30);
            this.txtgia.TabIndex = 13;
            // 
            // txtten
            // 
            this.txtten.Location = new System.Drawing.Point(180, 122);
            this.txtten.Name = "txtten";
            this.txtten.Size = new System.Drawing.Size(260, 30);
            this.txtten.TabIndex = 10;
            // 
            // txtmasp
            // 
            this.txtmasp.Location = new System.Drawing.Point(180, 53);
            this.txtmasp.Name = "txtmasp";
            this.txtmasp.Size = new System.Drawing.Size(260, 30);
            this.txtmasp.TabIndex = 9;
            // 
            // lbloai
            // 
            this.lbloai.AutoSize = true;
            this.lbloai.Location = new System.Drawing.Point(26, 267);
            this.lbloai.Name = "lbloai";
            this.lbloai.Size = new System.Drawing.Size(73, 23);
            this.lbloai.TabIndex = 5;
            this.lbloai.Text = "Mã loại";
            // 
            // lbgia
            // 
            this.lbgia.AutoSize = true;
            this.lbgia.Location = new System.Drawing.Point(26, 198);
            this.lbgia.Name = "lbgia";
            this.lbgia.Size = new System.Drawing.Size(41, 23);
            this.lbgia.TabIndex = 4;
            this.lbgia.Text = "Giá";
            // 
            // lbten
            // 
            this.lbten.AutoSize = true;
            this.lbten.Location = new System.Drawing.Point(26, 129);
            this.lbten.Name = "lbten";
            this.lbten.Size = new System.Drawing.Size(125, 23);
            this.lbten.TabIndex = 1;
            this.lbten.Text = "Tên sản phẩm";
            // 
            // lbmasp
            // 
            this.lbmasp.AutoSize = true;
            this.lbmasp.Location = new System.Drawing.Point(26, 60);
            this.lbmasp.Name = "lbmasp";
            this.lbmasp.Size = new System.Drawing.Size(121, 23);
            this.lbmasp.TabIndex = 0;
            this.lbmasp.Text = "Mã sản phẩm";
            // 
            // groupBoxtd
            // 
            this.groupBoxtd.Controls.Add(this.txttrangthai);
            this.groupBoxtd.Controls.Add(this.lbtrangthai);
            this.groupBoxtd.Controls.Add(this.cboloai);
            this.groupBoxtd.Controls.Add(this.txtgia);
            this.groupBoxtd.Controls.Add(this.txtten);
            this.groupBoxtd.Controls.Add(this.txtmasp);
            this.groupBoxtd.Controls.Add(this.lbloai);
            this.groupBoxtd.Controls.Add(this.lbgia);
            this.groupBoxtd.Controls.Add(this.lbten);
            this.groupBoxtd.Controls.Add(this.lbmasp);
            this.groupBoxtd.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxtd.Location = new System.Drawing.Point(12, 27);
            this.groupBoxtd.Name = "groupBoxtd";
            this.groupBoxtd.Size = new System.Drawing.Size(458, 519);
            this.groupBoxtd.TabIndex = 9;
            this.groupBoxtd.TabStop = false;
            this.groupBoxtd.Text = "Thông tin thực đơn";
            this.groupBoxtd.Enter += new System.EventHandler(this.groupBoxtd_Enter);
            // 
            // cboloai
            // 
            this.cboloai.FormattingEnabled = true;
            this.cboloai.Items.AddRange(new object[] {
            "L01-Cà phê",
            "L02-Nước ép",
            "L03-Trà",
            "L04-Hướng dương",
            "L05-Bánh ngọt"});
            this.cboloai.Location = new System.Drawing.Point(180, 260);
            this.cboloai.Name = "cboloai";
            this.cboloai.Size = new System.Drawing.Size(260, 31);
            this.cboloai.TabIndex = 14;
            // 
            // lbtrangthai
            // 
            this.lbtrangthai.AutoSize = true;
            this.lbtrangthai.Location = new System.Drawing.Point(26, 340);
            this.lbtrangthai.Name = "lbtrangthai";
            this.lbtrangthai.Size = new System.Drawing.Size(97, 23);
            this.lbtrangthai.TabIndex = 15;
            this.lbtrangthai.Text = "Trạng thái";
            // 
            // txttrangthai
            // 
            this.txttrangthai.Location = new System.Drawing.Point(180, 333);
            this.txttrangthai.Name = "txttrangthai";
            this.txttrangthai.ReadOnly = true;
            this.txttrangthai.Size = new System.Drawing.Size(260, 30);
            this.txttrangthai.TabIndex = 16;
            this.txttrangthai.DoubleClick += new System.EventHandler(this.txttrangthai_DoubleClick);
            // 
            // FormQuanlythucdon
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(1744, 726);
            this.Controls.Add(this.btnsua);
            this.Controls.Add(this.btnxoa);
            this.Controls.Add(this.btncapnhat);
            this.Controls.Add(this.btnthem);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.btntimkiem);
            this.Controls.Add(this.txttimkiem);
            this.Controls.Add(this.groupBoxtd);
            this.Name = "FormQuanlythucdon";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormQuanlythucdon";
            this.Load += new System.EventHandler(this.FormQuanlythucdon_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.groupBoxtd.ResumeLayout(false);
            this.groupBoxtd.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnsua;
        private System.Windows.Forms.Button btnxoa;
        private System.Windows.Forms.Button btncapnhat;
        private System.Windows.Forms.Button btnthem;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btntimkiem;
        private System.Windows.Forms.TextBox txttimkiem;
        private System.Windows.Forms.TextBox txtgia;
        private System.Windows.Forms.TextBox txtten;
        private System.Windows.Forms.TextBox txtmasp;
        private System.Windows.Forms.Label lbloai;
        private System.Windows.Forms.Label lbgia;
        private System.Windows.Forms.Label lbten;
        private System.Windows.Forms.Label lbmasp;
        private System.Windows.Forms.GroupBox groupBoxtd;
        private System.Windows.Forms.ComboBox cboloai;
        private System.Windows.Forms.TextBox txttrangthai;
        private System.Windows.Forms.Label lbtrangthai;
    }
}