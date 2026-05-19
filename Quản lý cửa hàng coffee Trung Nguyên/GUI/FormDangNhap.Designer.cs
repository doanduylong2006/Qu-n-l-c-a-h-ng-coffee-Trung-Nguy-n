namespace Quản_lý_cửa_hàng_coffee_Trung_Nguyên.GUI
{
    partial class FormDangNhap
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormDangNhap));
            this.label1 = new System.Windows.Forms.Label();
            this.labeltendn = new System.Windows.Forms.Label();
            this.labelmatkhau = new System.Windows.Forms.Label();
            this.txttendn = new System.Windows.Forms.TextBox();
            this.txtmk = new System.Windows.Forms.TextBox();
            this.btndn = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.checkBoxhienmk = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(663, 65);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(282, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "ĐĂNG NHẬP HỆ THỐNG";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // labeltendn
            // 
            this.labeltendn.AutoSize = true;
            this.labeltendn.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labeltendn.Location = new System.Drawing.Point(645, 140);
            this.labeltendn.Name = "labeltendn";
            this.labeltendn.Size = new System.Drawing.Size(132, 23);
            this.labeltendn.TabIndex = 0;
            this.labeltendn.Text = "Tên đăng nhập";
            this.labeltendn.Click += new System.EventHandler(this.labeltendn_Click);
            // 
            // labelmatkhau
            // 
            this.labelmatkhau.AutoSize = true;
            this.labelmatkhau.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelmatkhau.Location = new System.Drawing.Point(645, 245);
            this.labelmatkhau.Name = "labelmatkhau";
            this.labelmatkhau.Size = new System.Drawing.Size(91, 23);
            this.labelmatkhau.TabIndex = 0;
            this.labelmatkhau.Text = "Mật khẩu";
            // 
            // txttendn
            // 
            this.txttendn.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txttendn.Location = new System.Drawing.Point(649, 184);
            this.txttendn.Name = "txttendn";
            this.txttendn.Size = new System.Drawing.Size(255, 30);
            this.txttendn.TabIndex = 1;
            // 
            // txtmk
            // 
            this.txtmk.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtmk.Location = new System.Drawing.Point(649, 302);
            this.txtmk.Name = "txtmk";
            this.txtmk.Size = new System.Drawing.Size(255, 30);
            this.txtmk.TabIndex = 2;
            // 
            // btndn
            // 
            this.btndn.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btndn.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btndn.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btndn.Location = new System.Drawing.Point(743, 411);
            this.btndn.Name = "btndn";
            this.btndn.Size = new System.Drawing.Size(161, 63);
            this.btndn.TabIndex = 3;
            this.btndn.Text = "Đăng nhập";
            this.btndn.UseVisualStyleBackColor = false;
            this.btndn.Click += new System.EventHandler(this.btndn_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(581, 511);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 4;
            this.pictureBox1.TabStop = false;
            // 
            // checkBoxhienmk
            // 
            this.checkBoxhienmk.AutoSize = true;
            this.checkBoxhienmk.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkBoxhienmk.Location = new System.Drawing.Point(654, 366);
            this.checkBoxhienmk.Name = "checkBoxhienmk";
            this.checkBoxhienmk.Size = new System.Drawing.Size(157, 23);
            this.checkBoxhienmk.TabIndex = 5;
            this.checkBoxhienmk.Text = "Hiển thị mật khẩu";
            this.checkBoxhienmk.UseVisualStyleBackColor = true;
            this.checkBoxhienmk.CheckedChanged += new System.EventHandler(this.checkBoxhienmk_CheckedChanged);
            // 
            // FormDangNhap
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(1023, 508);
            this.Controls.Add(this.checkBoxhienmk);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.btndn);
            this.Controls.Add(this.txtmk);
            this.Controls.Add(this.txttendn);
            this.Controls.Add(this.labelmatkhau);
            this.Controls.Add(this.labeltendn);
            this.Controls.Add(this.label1);
            this.Name = "FormDangNhap";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormDangNhap";
            this.Load += new System.EventHandler(this.FormDangNhap_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label labeltendn;
        private System.Windows.Forms.Label labelmatkhau;
        private System.Windows.Forms.TextBox txttendn;
        private System.Windows.Forms.TextBox txtmk;
        private System.Windows.Forms.Button btndn;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.CheckBox checkBoxhienmk;
    }
}