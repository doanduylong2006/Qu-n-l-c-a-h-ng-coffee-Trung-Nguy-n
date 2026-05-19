namespace Quản_lý_cửa_hàng_coffee_Trung_Nguyên.GUI
{
    partial class FormNguyenLieu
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
            this.btntimkiem = new System.Windows.Forms.Button();
            this.txttimkiem = new System.Windows.Forms.TextBox();
            this.btnthoat = new System.Windows.Forms.Button();
            this.btnxoa = new System.Windows.Forms.Button();
            this.btncapnhat = new System.Windows.Forms.Button();
            this.btnthem = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.txtten = new System.Windows.Forms.TextBox();
            this.txtma = new System.Windows.Forms.TextBox();
            this.lbtt = new System.Windows.Forms.Label();
            this.lbten = new System.Windows.Forms.Label();
            this.lbmanl = new System.Windows.Forms.Label();
            this.groupBoxnl = new System.Windows.Forms.GroupBox();
            this.cbodvi = new System.Windows.Forms.ComboBox();
            this.lbslg = new System.Windows.Forms.Label();
            this.txtsl = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.groupBoxnl.SuspendLayout();
            this.SuspendLayout();
            // 
            // btntimkiem
            // 
            this.btntimkiem.BackColor = System.Drawing.Color.DeepSkyBlue;
            this.btntimkiem.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btntimkiem.Location = new System.Drawing.Point(839, 33);
            this.btntimkiem.Name = "btntimkiem";
            this.btntimkiem.Size = new System.Drawing.Size(166, 37);
            this.btntimkiem.TabIndex = 28;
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
            this.txttimkiem.TabIndex = 27;
            // 
            // btnthoat
            // 
            this.btnthoat.BackColor = System.Drawing.Color.Magenta;
            this.btnthoat.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnthoat.Location = new System.Drawing.Point(897, 655);
            this.btnthoat.Name = "btnthoat";
            this.btnthoat.Size = new System.Drawing.Size(166, 37);
            this.btnthoat.TabIndex = 33;
            this.btnthoat.Text = "Thoát";
            this.btnthoat.UseVisualStyleBackColor = false;
            this.btnthoat.Click += new System.EventHandler(this.btnthoat_Click);
            // 
            // btnxoa
            // 
            this.btnxoa.BackColor = System.Drawing.Color.Red;
            this.btnxoa.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnxoa.Location = new System.Drawing.Point(612, 655);
            this.btnxoa.Name = "btnxoa";
            this.btnxoa.Size = new System.Drawing.Size(166, 37);
            this.btnxoa.TabIndex = 32;
            this.btnxoa.Text = "Xóa";
            this.btnxoa.UseVisualStyleBackColor = false;
            this.btnxoa.Click += new System.EventHandler(this.btnxoa_Click);
            // 
            // btncapnhat
            // 
            this.btncapnhat.BackColor = System.Drawing.Color.Lime;
            this.btncapnhat.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btncapnhat.Location = new System.Drawing.Point(327, 655);
            this.btncapnhat.Name = "btncapnhat";
            this.btncapnhat.Size = new System.Drawing.Size(166, 37);
            this.btncapnhat.TabIndex = 31;
            this.btncapnhat.Text = "Cập nhật";
            this.btncapnhat.UseVisualStyleBackColor = false;
            this.btncapnhat.Click += new System.EventHandler(this.btncapnhat_Click);
            // 
            // btnthem
            // 
            this.btnthem.BackColor = System.Drawing.Color.DeepSkyBlue;
            this.btnthem.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnthem.Location = new System.Drawing.Point(42, 655);
            this.btnthem.Name = "btnthem";
            this.btnthem.Size = new System.Drawing.Size(166, 37);
            this.btnthem.TabIndex = 30;
            this.btnthem.Text = "Thêm";
            this.btnthem.UseVisualStyleBackColor = false;
            this.btnthem.Click += new System.EventHandler(this.btnthem_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(476, 87);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(601, 519);
            this.dataGridView1.TabIndex = 29;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            this.dataGridView1.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dataGridView1_CellFormatting);
            // 
            // txtten
            // 
            this.txtten.Location = new System.Drawing.Point(180, 118);
            this.txtten.Name = "txtten";
            this.txtten.Size = new System.Drawing.Size(260, 30);
            this.txtten.TabIndex = 10;
            // 
            // txtma
            // 
            this.txtma.Location = new System.Drawing.Point(180, 53);
            this.txtma.Name = "txtma";
            this.txtma.Size = new System.Drawing.Size(260, 30);
            this.txtma.TabIndex = 9;
            // 
            // lbtt
            // 
            this.lbtt.AutoSize = true;
            this.lbtt.Location = new System.Drawing.Point(26, 190);
            this.lbtt.Name = "lbtt";
            this.lbtt.Size = new System.Drawing.Size(103, 23);
            this.lbtt.TabIndex = 4;
            this.lbtt.Text = "Đơn vị tính";
            // 
            // lbten
            // 
            this.lbten.AutoSize = true;
            this.lbten.Location = new System.Drawing.Point(26, 125);
            this.lbten.Name = "lbten";
            this.lbten.Size = new System.Drawing.Size(141, 23);
            this.lbten.TabIndex = 1;
            this.lbten.Text = "Tên nguyên liệu";
            // 
            // lbmanl
            // 
            this.lbmanl.AutoSize = true;
            this.lbmanl.Location = new System.Drawing.Point(26, 60);
            this.lbmanl.Name = "lbmanl";
            this.lbmanl.Size = new System.Drawing.Size(137, 23);
            this.lbmanl.TabIndex = 0;
            this.lbmanl.Text = "Mã nguyên liệu";
            // 
            // groupBoxnl
            // 
            this.groupBoxnl.Controls.Add(this.txtsl);
            this.groupBoxnl.Controls.Add(this.lbslg);
            this.groupBoxnl.Controls.Add(this.cbodvi);
            this.groupBoxnl.Controls.Add(this.txtten);
            this.groupBoxnl.Controls.Add(this.txtma);
            this.groupBoxnl.Controls.Add(this.lbtt);
            this.groupBoxnl.Controls.Add(this.lbten);
            this.groupBoxnl.Controls.Add(this.lbmanl);
            this.groupBoxnl.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxnl.Location = new System.Drawing.Point(12, 27);
            this.groupBoxnl.Name = "groupBoxnl";
            this.groupBoxnl.Size = new System.Drawing.Size(458, 342);
            this.groupBoxnl.TabIndex = 26;
            this.groupBoxnl.TabStop = false;
            this.groupBoxnl.Text = "Thông tin nguyên liệu";
            // 
            // cbodvi
            // 
            this.cbodvi.FormattingEnabled = true;
            this.cbodvi.Items.AddRange(new object[] {
            "Thùng"});
            this.cbodvi.Location = new System.Drawing.Point(180, 183);
            this.cbodvi.Name = "cbodvi";
            this.cbodvi.Size = new System.Drawing.Size(260, 31);
            this.cbodvi.TabIndex = 11;
            // 
            // lbslg
            // 
            this.lbslg.AutoSize = true;
            this.lbslg.Location = new System.Drawing.Point(26, 255);
            this.lbslg.Name = "lbslg";
            this.lbslg.Size = new System.Drawing.Size(116, 23);
            this.lbslg.TabIndex = 12;
            this.lbslg.Text = "Số lượng tồn";
            // 
            // txtsl
            // 
            this.txtsl.Location = new System.Drawing.Point(180, 249);
            this.txtsl.Name = "txtsl";
            this.txtsl.Size = new System.Drawing.Size(260, 30);
            this.txtsl.TabIndex = 13;
            // 
            // FormNguyenLieu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1089, 719);
            this.Controls.Add(this.btntimkiem);
            this.Controls.Add(this.txttimkiem);
            this.Controls.Add(this.btnthoat);
            this.Controls.Add(this.btnxoa);
            this.Controls.Add(this.btncapnhat);
            this.Controls.Add(this.btnthem);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.groupBoxnl);
            this.Name = "FormNguyenLieu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormNguyenLieu";
            this.Load += new System.EventHandler(this.FormNguyenLieu_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.groupBoxnl.ResumeLayout(false);
            this.groupBoxnl.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btntimkiem;
        private System.Windows.Forms.TextBox txttimkiem;
        private System.Windows.Forms.Button btnthoat;
        private System.Windows.Forms.Button btnxoa;
        private System.Windows.Forms.Button btncapnhat;
        private System.Windows.Forms.Button btnthem;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.TextBox txtten;
        private System.Windows.Forms.TextBox txtma;
        private System.Windows.Forms.Label lbtt;
        private System.Windows.Forms.Label lbten;
        private System.Windows.Forms.Label lbmanl;
        private System.Windows.Forms.GroupBox groupBoxnl;
        private System.Windows.Forms.ComboBox cbodvi;
        private System.Windows.Forms.TextBox txtsl;
        private System.Windows.Forms.Label lbslg;
    }
}