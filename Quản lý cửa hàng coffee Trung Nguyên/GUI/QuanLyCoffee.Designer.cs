namespace Quản_lý_cửa_hàng_coffee_Trung_Nguyên.GUI
{
    partial class QuanLyCoffee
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle17 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle18 = new System.Windows.Forms.DataGridViewCellStyle();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.groupBoxcthd = new System.Windows.Forms.GroupBox();
            this.numericUpDown1 = new System.Windows.Forms.NumericUpDown();
            this.btnthem = new System.Windows.Forms.Button();
            this.cbomon = new System.Windows.Forms.ComboBox();
            this.cboloai = new System.Windows.Forms.ComboBox();
            this.btnin = new System.Windows.Forms.Button();
            this.btnhuy = new System.Windows.Forms.Button();
            this.btnthanhtoan = new System.Windows.Forms.Button();
            this.txttien = new System.Windows.Forms.TextBox();
            this.lbtien = new System.Windows.Forms.Label();
            this.dgvhoadon = new System.Windows.Forms.DataGridView();
            this.STT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clthucdon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clgia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clsoluong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cltien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtnv = new System.Windows.Forms.TextBox();
            this.lbnv = new System.Windows.Forms.Label();
            this.txttime = new System.Windows.Forms.TextBox();
            this.lbdate = new System.Windows.Forms.Label();
            this.lbtenban = new System.Windows.Forms.Label();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.hệThốngToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.đăngXuấtToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.quảnLýToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.nhânViênToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sảnPhẩmToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.hóaĐơnToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.bànToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.báoCáoThốngKêToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lbloai = new System.Windows.Forms.Label();
            this.lbten = new System.Windows.Forms.Label();
            this.btnxoa = new System.Windows.Forms.Button();
            this.danhMụcToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.groupBoxcthd.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvhoadon)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 1000F));
            this.tableLayoutPanel1.Controls.Add(this.flowLayoutPanel1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.panel1, 1, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 33);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1069, 746);
            this.tableLayoutPanel1.TabIndex = 0;
            this.tableLayoutPanel1.Paint += new System.Windows.Forms.PaintEventHandler(this.tableLayoutPanel1_Paint);
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.AutoScroll = true;
            this.flowLayoutPanel1.BackColor = System.Drawing.Color.SeaShell;
            this.flowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(3, 3);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(63, 740);
            this.flowLayoutPanel1.TabIndex = 0;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.groupBoxcthd);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(72, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(994, 740);
            this.panel1.TabIndex = 1;
            // 
            // groupBoxcthd
            // 
            this.groupBoxcthd.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.groupBoxcthd.Controls.Add(this.btnxoa);
            this.groupBoxcthd.Controls.Add(this.lbten);
            this.groupBoxcthd.Controls.Add(this.lbloai);
            this.groupBoxcthd.Controls.Add(this.numericUpDown1);
            this.groupBoxcthd.Controls.Add(this.btnthem);
            this.groupBoxcthd.Controls.Add(this.cbomon);
            this.groupBoxcthd.Controls.Add(this.cboloai);
            this.groupBoxcthd.Controls.Add(this.btnin);
            this.groupBoxcthd.Controls.Add(this.btnhuy);
            this.groupBoxcthd.Controls.Add(this.btnthanhtoan);
            this.groupBoxcthd.Controls.Add(this.txttien);
            this.groupBoxcthd.Controls.Add(this.lbtien);
            this.groupBoxcthd.Controls.Add(this.dgvhoadon);
            this.groupBoxcthd.Controls.Add(this.txtnv);
            this.groupBoxcthd.Controls.Add(this.lbnv);
            this.groupBoxcthd.Controls.Add(this.txttime);
            this.groupBoxcthd.Controls.Add(this.lbdate);
            this.groupBoxcthd.Controls.Add(this.lbtenban);
            this.groupBoxcthd.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBoxcthd.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxcthd.Location = new System.Drawing.Point(0, 0);
            this.groupBoxcthd.Name = "groupBoxcthd";
            this.groupBoxcthd.Size = new System.Drawing.Size(994, 740);
            this.groupBoxcthd.TabIndex = 0;
            this.groupBoxcthd.TabStop = false;
            this.groupBoxcthd.Text = "Chi tiết hóa đơn";
            // 
            // numericUpDown1
            // 
            this.numericUpDown1.Location = new System.Drawing.Point(656, 319);
            this.numericUpDown1.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDown1.Name = "numericUpDown1";
            this.numericUpDown1.Size = new System.Drawing.Size(120, 34);
            this.numericUpDown1.TabIndex = 19;
            this.numericUpDown1.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDown1.ValueChanged += new System.EventHandler(this.numericUpDown1_ValueChanged);
            // 
            // btnthem
            // 
            this.btnthem.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnthem.BackColor = System.Drawing.Color.DeepSkyBlue;
            this.btnthem.Location = new System.Drawing.Point(822, 247);
            this.btnthem.Name = "btnthem";
            this.btnthem.Size = new System.Drawing.Size(139, 39);
            this.btnthem.TabIndex = 18;
            this.btnthem.Text = "Thêm món";
            this.btnthem.UseVisualStyleBackColor = false;
            this.btnthem.Click += new System.EventHandler(this.btnthem_Click);
            // 
            // cbomon
            // 
            this.cbomon.FormattingEnabled = true;
            this.cbomon.Location = new System.Drawing.Point(327, 320);
            this.cbomon.Name = "cbomon";
            this.cbomon.Size = new System.Drawing.Size(285, 33);
            this.cbomon.TabIndex = 17;
            // 
            // cboloai
            // 
            this.cboloai.FormattingEnabled = true;
            this.cboloai.Location = new System.Drawing.Point(50, 320);
            this.cboloai.Name = "cboloai";
            this.cboloai.Size = new System.Drawing.Size(201, 33);
            this.cboloai.TabIndex = 16;
            this.cboloai.SelectedIndexChanged += new System.EventHandler(this.cboloai_SelectedIndexChanged);
            // 
            // btnin
            // 
            this.btnin.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnin.BackColor = System.Drawing.Color.DeepPink;
            this.btnin.Location = new System.Drawing.Point(720, 671);
            this.btnin.Name = "btnin";
            this.btnin.Size = new System.Drawing.Size(200, 39);
            this.btnin.TabIndex = 15;
            this.btnin.Text = "In hóa đơn";
            this.btnin.UseVisualStyleBackColor = false;
            this.btnin.Click += new System.EventHandler(this.btnin_Click);
            // 
            // btnhuy
            // 
            this.btnhuy.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnhuy.BackColor = System.Drawing.Color.Red;
            this.btnhuy.Location = new System.Drawing.Point(428, 671);
            this.btnhuy.Name = "btnhuy";
            this.btnhuy.Size = new System.Drawing.Size(200, 39);
            this.btnhuy.TabIndex = 14;
            this.btnhuy.Text = "Hủy hóa đơn";
            this.btnhuy.UseVisualStyleBackColor = false;
            this.btnhuy.Click += new System.EventHandler(this.btnhuy_Click);
            // 
            // btnthanhtoan
            // 
            this.btnthanhtoan.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnthanhtoan.BackColor = System.Drawing.Color.DeepSkyBlue;
            this.btnthanhtoan.Location = new System.Drawing.Point(124, 671);
            this.btnthanhtoan.Name = "btnthanhtoan";
            this.btnthanhtoan.Size = new System.Drawing.Size(200, 39);
            this.btnthanhtoan.TabIndex = 13;
            this.btnthanhtoan.Text = "Thanh toán";
            this.btnthanhtoan.UseVisualStyleBackColor = false;
            this.btnthanhtoan.Click += new System.EventHandler(this.btnthanhtoan_Click);
            // 
            // txttien
            // 
            this.txttien.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.txttien.Location = new System.Drawing.Point(361, 599);
            this.txttien.Name = "txttien";
            this.txttien.ReadOnly = true;
            this.txttien.Size = new System.Drawing.Size(406, 34);
            this.txttien.TabIndex = 12;
            // 
            // lbtien
            // 
            this.lbtien.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lbtien.AutoSize = true;
            this.lbtien.Location = new System.Drawing.Point(198, 608);
            this.lbtien.Name = "lbtien";
            this.lbtien.Size = new System.Drawing.Size(107, 25);
            this.lbtien.TabIndex = 11;
            this.lbtien.Text = "Tổng tiền";
            // 
            // dgvhoadon
            // 
            this.dgvhoadon.AllowUserToAddRows = false;
            this.dgvhoadon.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvhoadon.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvhoadon.BackgroundColor = System.Drawing.SystemColors.Control;
            this.dgvhoadon.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvhoadon.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.STT,
            this.clthucdon,
            this.clgia,
            this.clsoluong,
            this.cltien});
            this.dgvhoadon.Location = new System.Drawing.Point(36, 392);
            this.dgvhoadon.Name = "dgvhoadon";
            this.dgvhoadon.ReadOnly = true;
            this.dgvhoadon.RowHeadersVisible = false;
            this.dgvhoadon.RowHeadersWidth = 51;
            this.dgvhoadon.RowTemplate.Height = 24;
            this.dgvhoadon.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvhoadon.Size = new System.Drawing.Size(925, 178);
            this.dgvhoadon.TabIndex = 10;
            this.dgvhoadon.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvhoadon_CellClick);
            this.dgvhoadon.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvhoadon_CellContentClick);
            this.dgvhoadon.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.dgvhoadon_RowPostPaint);
            // 
            // STT
            // 
            this.STT.FillWeight = 106.9519F;
            this.STT.HeaderText = "STT";
            this.STT.MinimumWidth = 6;
            this.STT.Name = "STT";
            this.STT.ReadOnly = true;
            this.STT.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // clthucdon
            // 
            this.clthucdon.DataPropertyName = "TenSP";
            this.clthucdon.FillWeight = 98.26203F;
            this.clthucdon.HeaderText = "Thực đơn";
            this.clthucdon.MinimumWidth = 6;
            this.clthucdon.Name = "clthucdon";
            this.clthucdon.ReadOnly = true;
            this.clthucdon.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // clgia
            // 
            this.clgia.DataPropertyName = "DonGiaLuuTru";
            dataGridViewCellStyle17.Format = "N0";
            this.clgia.DefaultCellStyle = dataGridViewCellStyle17;
            this.clgia.FillWeight = 98.26203F;
            this.clgia.HeaderText = "Đơn giá";
            this.clgia.MinimumWidth = 6;
            this.clgia.Name = "clgia";
            this.clgia.ReadOnly = true;
            this.clgia.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // clsoluong
            // 
            this.clsoluong.DataPropertyName = "SoLuong";
            this.clsoluong.FillWeight = 98.26203F;
            this.clsoluong.HeaderText = "Số lượng";
            this.clsoluong.MinimumWidth = 6;
            this.clsoluong.Name = "clsoluong";
            this.clsoluong.ReadOnly = true;
            this.clsoluong.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // cltien
            // 
            this.cltien.DataPropertyName = "ThanhTien";
            dataGridViewCellStyle18.Format = "N0";
            this.cltien.DefaultCellStyle = dataGridViewCellStyle18;
            this.cltien.FillWeight = 98.26203F;
            this.cltien.HeaderText = "Thành tiền";
            this.cltien.MinimumWidth = 6;
            this.cltien.Name = "cltien";
            this.cltien.ReadOnly = true;
            this.cltien.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // txtnv
            // 
            this.txtnv.Location = new System.Drawing.Point(177, 200);
            this.txtnv.Name = "txtnv";
            this.txtnv.ReadOnly = true;
            this.txtnv.Size = new System.Drawing.Size(406, 34);
            this.txtnv.TabIndex = 6;
            // 
            // lbnv
            // 
            this.lbnv.AutoSize = true;
            this.lbnv.Location = new System.Drawing.Point(45, 209);
            this.lbnv.Name = "lbnv";
            this.lbnv.Size = new System.Drawing.Size(112, 25);
            this.lbnv.TabIndex = 5;
            this.lbnv.Text = "Nhân viên";
            // 
            // txttime
            // 
            this.txttime.Location = new System.Drawing.Point(177, 118);
            this.txttime.Name = "txttime";
            this.txttime.ReadOnly = true;
            this.txttime.Size = new System.Drawing.Size(406, 34);
            this.txttime.TabIndex = 4;
            // 
            // lbdate
            // 
            this.lbdate.AutoSize = true;
            this.lbdate.Location = new System.Drawing.Point(45, 127);
            this.lbdate.Name = "lbdate";
            this.lbdate.Size = new System.Drawing.Size(105, 25);
            this.lbdate.TabIndex = 1;
            this.lbdate.Text = "Ngày vào";
            // 
            // lbtenban
            // 
            this.lbtenban.AutoSize = true;
            this.lbtenban.Location = new System.Drawing.Point(45, 61);
            this.lbtenban.Name = "lbtenban";
            this.lbtenban.Size = new System.Drawing.Size(0, 25);
            this.lbtenban.TabIndex = 0;
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.LawnGreen;
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.hệThốngToolStripMenuItem,
            this.quảnLýToolStripMenuItem,
            this.báoCáoThốngKêToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1069, 33);
            this.menuStrip1.TabIndex = 1;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // hệThốngToolStripMenuItem
            // 
            this.hệThốngToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.đăngXuấtToolStripMenuItem});
            this.hệThốngToolStripMenuItem.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.hệThốngToolStripMenuItem.Name = "hệThốngToolStripMenuItem";
            this.hệThốngToolStripMenuItem.Size = new System.Drawing.Size(119, 29);
            this.hệThốngToolStripMenuItem.Text = "Hệ thống";
            // 
            // đăngXuấtToolStripMenuItem
            // 
            this.đăngXuấtToolStripMenuItem.Name = "đăngXuấtToolStripMenuItem";
            this.đăngXuấtToolStripMenuItem.Size = new System.Drawing.Size(224, 30);
            this.đăngXuấtToolStripMenuItem.Text = "Đăng Xuất";
            this.đăngXuấtToolStripMenuItem.Click += new System.EventHandler(this.đăngXuấtToolStripMenuItem_Click);
            // 
            // quảnLýToolStripMenuItem
            // 
            this.quảnLýToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.nhânViênToolStripMenuItem,
            this.sảnPhẩmToolStripMenuItem,
            this.hóaĐơnToolStripMenuItem,
            this.bànToolStripMenuItem,
            this.danhMụcToolStripMenuItem});
            this.quảnLýToolStripMenuItem.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.quảnLýToolStripMenuItem.Name = "quảnLýToolStripMenuItem";
            this.quảnLýToolStripMenuItem.Size = new System.Drawing.Size(105, 29);
            this.quảnLýToolStripMenuItem.Text = "Quản lý";
            // 
            // nhânViênToolStripMenuItem
            // 
            this.nhânViênToolStripMenuItem.Name = "nhânViênToolStripMenuItem";
            this.nhânViênToolStripMenuItem.Size = new System.Drawing.Size(224, 30);
            this.nhânViênToolStripMenuItem.Text = "Nhân viên";
            this.nhânViênToolStripMenuItem.Click += new System.EventHandler(this.nhânViênToolStripMenuItem_Click);
            // 
            // sảnPhẩmToolStripMenuItem
            // 
            this.sảnPhẩmToolStripMenuItem.Name = "sảnPhẩmToolStripMenuItem";
            this.sảnPhẩmToolStripMenuItem.Size = new System.Drawing.Size(224, 30);
            this.sảnPhẩmToolStripMenuItem.Text = "Thực đơn";
            this.sảnPhẩmToolStripMenuItem.Click += new System.EventHandler(this.sảnPhẩmToolStripMenuItem_Click);
            // 
            // hóaĐơnToolStripMenuItem
            // 
            this.hóaĐơnToolStripMenuItem.Name = "hóaĐơnToolStripMenuItem";
            this.hóaĐơnToolStripMenuItem.Size = new System.Drawing.Size(224, 30);
            this.hóaĐơnToolStripMenuItem.Text = "Hóa đơn";
            this.hóaĐơnToolStripMenuItem.Click += new System.EventHandler(this.hóaĐơnToolStripMenuItem_Click);
            // 
            // bànToolStripMenuItem
            // 
            this.bànToolStripMenuItem.Name = "bànToolStripMenuItem";
            this.bànToolStripMenuItem.Size = new System.Drawing.Size(224, 30);
            this.bànToolStripMenuItem.Text = "Bàn";
            this.bànToolStripMenuItem.Click += new System.EventHandler(this.bànToolStripMenuItem_Click);
            // 
            // báoCáoThốngKêToolStripMenuItem
            // 
            this.báoCáoThốngKêToolStripMenuItem.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.báoCáoThốngKêToolStripMenuItem.Name = "báoCáoThốngKêToolStripMenuItem";
            this.báoCáoThốngKêToolStripMenuItem.Size = new System.Drawing.Size(199, 29);
            this.báoCáoThốngKêToolStripMenuItem.Text = "Báo cáo thống kê";
            this.báoCáoThốngKêToolStripMenuItem.Click += new System.EventHandler(this.báoCáoThốngKêToolStripMenuItem_Click);
            // 
            // lbloai
            // 
            this.lbloai.AutoSize = true;
            this.lbloai.Location = new System.Drawing.Point(105, 275);
            this.lbloai.Name = "lbloai";
            this.lbloai.Size = new System.Drawing.Size(106, 25);
            this.lbloai.TabIndex = 20;
            this.lbloai.Text = "Loại món";
            // 
            // lbten
            // 
            this.lbten.AutoSize = true;
            this.lbten.Location = new System.Drawing.Point(423, 275);
            this.lbten.Name = "lbten";
            this.lbten.Size = new System.Drawing.Size(100, 25);
            this.lbten.TabIndex = 21;
            this.lbten.Text = "Tên món";
            // 
            // btnxoa
            // 
            this.btnxoa.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnxoa.BackColor = System.Drawing.Color.Orange;
            this.btnxoa.Location = new System.Drawing.Point(822, 314);
            this.btnxoa.Name = "btnxoa";
            this.btnxoa.Size = new System.Drawing.Size(139, 39);
            this.btnxoa.TabIndex = 22;
            this.btnxoa.Text = "Xóa món";
            this.btnxoa.UseVisualStyleBackColor = false;
            this.btnxoa.Click += new System.EventHandler(this.btnxoa_Click);
            // 
            // danhMụcToolStripMenuItem
            // 
            this.danhMụcToolStripMenuItem.Name = "danhMụcToolStripMenuItem";
            this.danhMụcToolStripMenuItem.Size = new System.Drawing.Size(224, 30);
            this.danhMụcToolStripMenuItem.Text = "Danh Mục";
            this.danhMụcToolStripMenuItem.Click += new System.EventHandler(this.danhMụcToolStripMenuItem_Click);
            // 
            // QuanLyCoffee
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1069, 779);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this.menuStrip1);
            this.Name = "QuanLyCoffee";
            this.Text = "Quản_Lý_Của_Hàng_Coffee";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.QuanLyCoffee_Load);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.groupBoxcthd.ResumeLayout(false);
            this.groupBoxcthd.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvhoadon)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem hệThốngToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem đăngXuấtToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem quảnLýToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem nhânViênToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sảnPhẩmToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem báoCáoThốngKêToolStripMenuItem;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.GroupBox groupBoxcthd;
        private System.Windows.Forms.Label lbdate;
        private System.Windows.Forms.Label lbtenban;
        private System.Windows.Forms.TextBox txttime;
        private System.Windows.Forms.TextBox txtnv;
        private System.Windows.Forms.Label lbnv;
        private System.Windows.Forms.DataGridView dgvhoadon;
        private System.Windows.Forms.TextBox txttien;
        private System.Windows.Forms.Label lbtien;
        private System.Windows.Forms.Button btnthanhtoan;
        private System.Windows.Forms.Button btnhuy;
        private System.Windows.Forms.ToolStripMenuItem hóaĐơnToolStripMenuItem;
        private System.Windows.Forms.Button btnin;
        private System.Windows.Forms.NumericUpDown numericUpDown1;
        private System.Windows.Forms.Button btnthem;
        private System.Windows.Forms.ComboBox cbomon;
        private System.Windows.Forms.ComboBox cboloai;
        private System.Windows.Forms.ToolStripMenuItem bànToolStripMenuItem;
        private System.Windows.Forms.DataGridViewTextBoxColumn STT;
        private System.Windows.Forms.DataGridViewTextBoxColumn clthucdon;
        private System.Windows.Forms.DataGridViewTextBoxColumn clgia;
        private System.Windows.Forms.DataGridViewTextBoxColumn clsoluong;
        private System.Windows.Forms.DataGridViewTextBoxColumn cltien;
        private System.Windows.Forms.Label lbten;
        private System.Windows.Forms.Label lbloai;
        private System.Windows.Forms.Button btnxoa;
        private System.Windows.Forms.ToolStripMenuItem danhMụcToolStripMenuItem;
    }
}