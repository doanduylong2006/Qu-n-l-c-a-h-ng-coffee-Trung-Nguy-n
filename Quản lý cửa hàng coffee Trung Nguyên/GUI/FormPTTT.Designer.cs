namespace Quản_lý_cửa_hàng_coffee_Trung_Nguyên.GUI
{
    partial class FormPTTT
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
            this.btntienmat = new System.Windows.Forms.Button();
            this.btnck = new System.Windows.Forms.Button();
            this.btnhuy = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btntienmat
            // 
            this.btntienmat.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btntienmat.BackColor = System.Drawing.Color.DeepSkyBlue;
            this.btntienmat.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btntienmat.Location = new System.Drawing.Point(114, 52);
            this.btntienmat.Name = "btntienmat";
            this.btntienmat.Size = new System.Drawing.Size(173, 39);
            this.btntienmat.TabIndex = 14;
            this.btntienmat.Text = "Tiền mặt";
            this.btntienmat.UseVisualStyleBackColor = false;
            this.btntienmat.Click += new System.EventHandler(this.btntienmat_Click);
            // 
            // btnck
            // 
            this.btnck.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnck.BackColor = System.Drawing.Color.DeepSkyBlue;
            this.btnck.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnck.Location = new System.Drawing.Point(348, 52);
            this.btnck.Name = "btnck";
            this.btnck.Size = new System.Drawing.Size(173, 39);
            this.btnck.TabIndex = 17;
            this.btnck.Text = "Chuyển khoản";
            this.btnck.UseVisualStyleBackColor = false;
            this.btnck.Click += new System.EventHandler(this.btnck_Click);
            // 
            // btnhuy
            // 
            this.btnhuy.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnhuy.BackColor = System.Drawing.Color.DeepSkyBlue;
            this.btnhuy.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnhuy.Location = new System.Drawing.Point(231, 128);
            this.btnhuy.Name = "btnhuy";
            this.btnhuy.Size = new System.Drawing.Size(173, 39);
            this.btnhuy.TabIndex = 18;
            this.btnhuy.Text = "Hủy";
            this.btnhuy.UseVisualStyleBackColor = false;
            this.btnhuy.Click += new System.EventHandler(this.btnhuy_Click);
            // 
            // FormPTTT
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(635, 210);
            this.Controls.Add(this.btnhuy);
            this.Controls.Add(this.btnck);
            this.Controls.Add(this.btntienmat);
            this.Name = "FormPTTT";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "FormPTTT";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btntienmat;
        private System.Windows.Forms.Button btnck;
        private System.Windows.Forms.Button btnhuy;
    }
}