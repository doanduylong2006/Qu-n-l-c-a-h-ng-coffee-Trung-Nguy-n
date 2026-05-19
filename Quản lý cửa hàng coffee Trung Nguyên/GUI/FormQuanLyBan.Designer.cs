namespace Quản_lý_cửa_hàng_coffee_Trung_Nguyên.GUI
{
    partial class FormQuanLyBan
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
            this.lbmaban = new System.Windows.Forms.Label();
            this.lbten = new System.Windows.Forms.Label();
            this.lbtt = new System.Windows.Forms.Label();
            this.txtmaban = new System.Windows.Forms.TextBox();
            this.txtten = new System.Windows.Forms.TextBox();
            this.groupBoxban = new System.Windows.Forms.GroupBox();
            this.cbott = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.groupBoxban.SuspendLayout();
            this.SuspendLayout();
            // 
            // btntimkiem
            // 
            this.btntimkiem.BackColor = System.Drawing.Color.DeepSkyBlue;
            this.btntimkiem.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btntimkiem.Location = new System.Drawing.Point(839, 33);
            this.btntimkiem.Name = "btntimkiem";
            this.btntimkiem.Size = new System.Drawing.Size(166, 37);
            this.btntimkiem.TabIndex = 20;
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
            this.txttimkiem.TabIndex = 19;
            // 
            // btnthoat
            // 
            this.btnthoat.BackColor = System.Drawing.Color.Magenta;
            this.btnthoat.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnthoat.Location = new System.Drawing.Point(897, 655);
            this.btnthoat.Name = "btnthoat";
            this.btnthoat.Size = new System.Drawing.Size(166, 37);
            this.btnthoat.TabIndex = 25;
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
            this.btnxoa.TabIndex = 24;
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
            this.btncapnhat.TabIndex = 23;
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
            this.btnthem.TabIndex = 22;
            this.btnthem.Text = "Thêm";
            this.btnthem.UseVisualStyleBackColor = false;
            this.btnthem.Click += new System.EventHandler(this.btnthem_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(476, 87);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(601, 519);
            this.dataGridView1.TabIndex = 21;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // lbmaban
            // 
            this.lbmaban.AutoSize = true;
            this.lbmaban.Location = new System.Drawing.Point(26, 60);
            this.lbmaban.Name = "lbmaban";
            this.lbmaban.Size = new System.Drawing.Size(73, 23);
            this.lbmaban.TabIndex = 0;
            this.lbmaban.Text = "Mã bàn";
            // 
            // lbten
            // 
            this.lbten.AutoSize = true;
            this.lbten.Location = new System.Drawing.Point(26, 129);
            this.lbten.Name = "lbten";
            this.lbten.Size = new System.Drawing.Size(77, 23);
            this.lbten.TabIndex = 1;
            this.lbten.Text = "Tên bàn";
            // 
            // lbtt
            // 
            this.lbtt.AutoSize = true;
            this.lbtt.Location = new System.Drawing.Point(26, 198);
            this.lbtt.Name = "lbtt";
            this.lbtt.Size = new System.Drawing.Size(97, 23);
            this.lbtt.TabIndex = 4;
            this.lbtt.Text = "Trạng thái";
            // 
            // txtmaban
            // 
            this.txtmaban.Location = new System.Drawing.Point(180, 53);
            this.txtmaban.Name = "txtmaban";
            this.txtmaban.Size = new System.Drawing.Size(260, 30);
            this.txtmaban.TabIndex = 9;
            // 
            // txtten
            // 
            this.txtten.Location = new System.Drawing.Point(180, 122);
            this.txtten.Name = "txtten";
            this.txtten.Size = new System.Drawing.Size(260, 30);
            this.txtten.TabIndex = 10;
            // 
            // groupBoxban
            // 
            this.groupBoxban.Controls.Add(this.cbott);
            this.groupBoxban.Controls.Add(this.txtten);
            this.groupBoxban.Controls.Add(this.txtmaban);
            this.groupBoxban.Controls.Add(this.lbtt);
            this.groupBoxban.Controls.Add(this.lbten);
            this.groupBoxban.Controls.Add(this.lbmaban);
            this.groupBoxban.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxban.Location = new System.Drawing.Point(12, 27);
            this.groupBoxban.Name = "groupBoxban";
            this.groupBoxban.Size = new System.Drawing.Size(458, 342);
            this.groupBoxban.TabIndex = 18;
            this.groupBoxban.TabStop = false;
            this.groupBoxban.Text = "Thông tin bàn";
            // 
            // cbott
            // 
            this.cbott.Enabled = false;
            this.cbott.FormattingEnabled = true;
            this.cbott.Items.AddRange(new object[] {
            "Trống",
            "Có khách"});
            this.cbott.Location = new System.Drawing.Point(180, 190);
            this.cbott.Name = "cbott";
            this.cbott.Size = new System.Drawing.Size(260, 31);
            this.cbott.TabIndex = 11;
            // 
            // FormQuanLyBan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(1089, 719);
            this.Controls.Add(this.btntimkiem);
            this.Controls.Add(this.txttimkiem);
            this.Controls.Add(this.btnthoat);
            this.Controls.Add(this.groupBoxban);
            this.Controls.Add(this.btnxoa);
            this.Controls.Add(this.btncapnhat);
            this.Controls.Add(this.btnthem);
            this.Controls.Add(this.dataGridView1);
            this.Name = "FormQuanLyBan";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormQuanLyBan";
            this.Load += new System.EventHandler(this.FormQuanLyBan_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.groupBoxban.ResumeLayout(false);
            this.groupBoxban.PerformLayout();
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
        private System.Windows.Forms.Label lbmaban;
        private System.Windows.Forms.Label lbten;
        private System.Windows.Forms.Label lbtt;
        private System.Windows.Forms.TextBox txtmaban;
        private System.Windows.Forms.TextBox txtten;
        private System.Windows.Forms.GroupBox groupBoxban;
        private System.Windows.Forms.ComboBox cbott;
    }
}