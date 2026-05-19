namespace Quản_lý_cửa_hàng_coffee_Trung_Nguyên.GUI
{
    partial class FormBaoCao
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea4 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend4 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series4 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.dateTimePickertungay = new System.Windows.Forms.DateTimePicker();
            this.dateTimePickerdenngay = new System.Windows.Forms.DateTimePicker();
            this.dgvhoadon = new System.Windows.Forms.DataGridView();
            this.lbtien = new System.Windows.Forms.Label();
            this.txttien = new System.Windows.Forms.TextBox();
            this.btnxembd = new System.Windows.Forms.Button();
            this.lbfr = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.btnthongke = new System.Windows.Forms.Button();
            this.chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            ((System.ComponentModel.ISupportInitialize)(this.dgvhoadon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).BeginInit();
            this.SuspendLayout();
            // 
            // dateTimePickertungay
            // 
            this.dateTimePickertungay.CalendarFont = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateTimePickertungay.CustomFormat = "dd/MM/yyyy";
            this.dateTimePickertungay.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateTimePickertungay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePickertungay.Location = new System.Drawing.Point(136, 52);
            this.dateTimePickertungay.Name = "dateTimePickertungay";
            this.dateTimePickertungay.Size = new System.Drawing.Size(262, 34);
            this.dateTimePickertungay.TabIndex = 27;
            // 
            // dateTimePickerdenngay
            // 
            this.dateTimePickerdenngay.CalendarFont = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateTimePickerdenngay.CustomFormat = "dd/MM/yyyy";
            this.dateTimePickerdenngay.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateTimePickerdenngay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePickerdenngay.Location = new System.Drawing.Point(136, 126);
            this.dateTimePickerdenngay.Name = "dateTimePickerdenngay";
            this.dateTimePickerdenngay.Size = new System.Drawing.Size(262, 34);
            this.dateTimePickerdenngay.TabIndex = 28;
            // 
            // dgvhoadon
            // 
            this.dgvhoadon.AllowUserToAddRows = false;
            this.dgvhoadon.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.dgvhoadon.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvhoadon.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvhoadon.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvhoadon.Location = new System.Drawing.Point(12, 195);
            this.dgvhoadon.Name = "dgvhoadon";
            this.dgvhoadon.RowHeadersWidth = 51;
            this.dgvhoadon.RowTemplate.Height = 24;
            this.dgvhoadon.Size = new System.Drawing.Size(807, 436);
            this.dgvhoadon.TabIndex = 29;
            // 
            // lbtien
            // 
            this.lbtien.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lbtien.AutoSize = true;
            this.lbtien.Font = new System.Drawing.Font("Times New Roman", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbtien.ForeColor = System.Drawing.Color.Red;
            this.lbtien.Location = new System.Drawing.Point(87, 663);
            this.lbtien.Name = "lbtien";
            this.lbtien.Size = new System.Drawing.Size(156, 38);
            this.lbtien.TabIndex = 30;
            this.lbtien.Text = "Tổng tiền";
            // 
            // txttien
            // 
            this.txttien.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.txttien.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txttien.Location = new System.Drawing.Point(288, 663);
            this.txttien.Name = "txttien";
            this.txttien.Size = new System.Drawing.Size(307, 34);
            this.txttien.TabIndex = 31;
            // 
            // btnxembd
            // 
            this.btnxembd.BackColor = System.Drawing.Color.LimeGreen;
            this.btnxembd.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnxembd.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnxembd.Location = new System.Drawing.Point(1274, 34);
            this.btnxembd.Name = "btnxembd";
            this.btnxembd.Size = new System.Drawing.Size(322, 50);
            this.btnxembd.TabIndex = 32;
            this.btnxembd.Text = "Biểu đồ doanh thu";
            this.btnxembd.UseVisualStyleBackColor = false;
            this.btnxembd.Click += new System.EventHandler(this.btnxembd_Click);
            // 
            // lbfr
            // 
            this.lbfr.AutoSize = true;
            this.lbfr.Font = new System.Drawing.Font("Times New Roman", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbfr.Location = new System.Drawing.Point(35, 52);
            this.lbfr.Name = "lbfr";
            this.lbfr.Size = new System.Drawing.Size(79, 32);
            this.lbfr.TabIndex = 33;
            this.lbfr.Text = "From";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(35, 126);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(43, 32);
            this.label1.TabIndex = 34;
            this.label1.Text = "To";
            // 
            // btnthongke
            // 
            this.btnthongke.BackColor = System.Drawing.Color.Orange;
            this.btnthongke.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnthongke.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnthongke.Location = new System.Drawing.Point(570, 118);
            this.btnthongke.Name = "btnthongke";
            this.btnthongke.Size = new System.Drawing.Size(249, 50);
            this.btnthongke.TabIndex = 35;
            this.btnthongke.Text = "Thống kê";
            this.btnthongke.UseVisualStyleBackColor = false;
            this.btnthongke.Click += new System.EventHandler(this.btnthongke_Click);
            // 
            // chart1
            // 
            this.chart1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            chartArea4.Name = "ChartArea1";
            this.chart1.ChartAreas.Add(chartArea4);
            legend4.Name = "Legend1";
            this.chart1.Legends.Add(legend4);
            this.chart1.Location = new System.Drawing.Point(876, 106);
            this.chart1.Name = "chart1";
            series4.ChartArea = "ChartArea1";
            series4.Legend = "Legend1";
            series4.Name = "Series1";
            this.chart1.Series.Add(series4);
            this.chart1.Size = new System.Drawing.Size(917, 595);
            this.chart1.TabIndex = 37;
            this.chart1.Text = "chart1";
            // 
            // FormBaoCao
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(1849, 725);
            this.Controls.Add(this.chart1);
            this.Controls.Add(this.btnthongke);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lbfr);
            this.Controls.Add(this.btnxembd);
            this.Controls.Add(this.txttien);
            this.Controls.Add(this.lbtien);
            this.Controls.Add(this.dgvhoadon);
            this.Controls.Add(this.dateTimePickerdenngay);
            this.Controls.Add(this.dateTimePickertungay);
            this.Name = "FormBaoCao";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "FormBaoCao";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)(this.dgvhoadon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DateTimePicker dateTimePickertungay;
        private System.Windows.Forms.DateTimePicker dateTimePickerdenngay;
        private System.Windows.Forms.DataGridView dgvhoadon;
        private System.Windows.Forms.Label lbtien;
        private System.Windows.Forms.TextBox txttien;
        private System.Windows.Forms.Button btnxembd;
        private System.Windows.Forms.Label lbfr;
        private System.Windows.Forms.Label label1;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.Button btnthongke;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
    }
}