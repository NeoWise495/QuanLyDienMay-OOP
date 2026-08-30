namespace Presentation
{
    partial class FormCapNhatBH
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblInfoPhieu = new Label();
            lblTrangThaiMoi = new Label();
            cboTrangThaiMoi = new ComboBox();
            btnCapNhat = new Button();
            lblThongBao = new Label();
            btnThoat = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(17, 24, 39);
            lblTitle.Location = new Point(146, 19);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(102, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "CHI TIẾT";
            // 
            // lblInfoPhieu
            // 
            lblInfoPhieu.BackColor = Color.FromArgb(243, 244, 246);
            lblInfoPhieu.Font = new Font("Segoe UI", 10F);
            lblInfoPhieu.ForeColor = Color.FromArgb(55, 65, 81);
            lblInfoPhieu.Location = new Point(26, 75);
            lblInfoPhieu.Name = "lblInfoPhieu";
            lblInfoPhieu.Padding = new Padding(13, 14, 13, 14);
            lblInfoPhieu.Size = new Size(341, 141);
            lblInfoPhieu.TabIndex = 1;
            lblInfoPhieu.Text = "Đang tải thông tin phiếu...";
            // 
            // lblTrangThaiMoi
            // 
            lblTrangThaiMoi.AutoSize = true;
            lblTrangThaiMoi.Font = new Font("Segoe UI", 9F);
            lblTrangThaiMoi.ForeColor = Color.DimGray;
            lblTrangThaiMoi.Location = new Point(23, 239);
            lblTrangThaiMoi.Name = "lblTrangThaiMoi";
            lblTrangThaiMoi.Size = new Size(130, 15);
            lblTrangThaiMoi.TabIndex = 2;
            lblTrangThaiMoi.Text = "Chuyển sang trạng thái";
            // 
            // cboTrangThaiMoi
            // 
            cboTrangThaiMoi.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThaiMoi.Location = new Point(26, 262);
            cboTrangThaiMoi.Name = "cboTrangThaiMoi";
            cboTrangThaiMoi.Size = new Size(342, 23);
            cboTrangThaiMoi.TabIndex = 3;
            // 
            // btnCapNhat
            // 
            btnCapNhat.Location = new Point(26, 328);
            btnCapNhat.Name = "btnCapNhat";
            btnCapNhat.Size = new Size(162, 39);
            btnCapNhat.TabIndex = 4;
            btnCapNhat.Text = "XÁC NHẬN ĐỔI";
            btnCapNhat.UseVisualStyleBackColor = true;
            // 
            // lblThongBao
            // 
            lblThongBao.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblThongBao.ForeColor = Color.Red;
            lblThongBao.Location = new Point(26, 380);
            lblThongBao.Name = "lblThongBao";
            lblThongBao.Size = new Size(341, 23);
            lblThongBao.TabIndex = 5;
            lblThongBao.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnThoat
            // 
            btnThoat.Location = new Point(206, 328);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(162, 39);
            btnThoat.TabIndex = 6;
            btnThoat.Text = "HỦY / ĐÓNG";
            btnThoat.UseVisualStyleBackColor = true;
            // 
            // FormCapNhatBH
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(394, 412);
            Controls.Add(btnThoat);
            Controls.Add(lblThongBao);
            Controls.Add(btnCapNhat);
            Controls.Add(cboTrangThaiMoi);
            Controls.Add(lblTrangThaiMoi);
            Controls.Add(lblInfoPhieu);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormCapNhatBH";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Chi tiết phiếu bảo hành";
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblInfoPhieu;
        private System.Windows.Forms.Label lblTrangThaiMoi;
        private System.Windows.Forms.ComboBox cboTrangThaiMoi;
        private System.Windows.Forms.Button btnCapNhat;
        private System.Windows.Forms.Button btnThoat;
        private System.Windows.Forms.Label lblThongBao;
    }
}