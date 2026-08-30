namespace Presentation
{
    partial class FormLichSuGiaoDich
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlTop = new Panel();
            lblTitle = new Label();
            lblTimKiem = new Label();
            txtTimKiem = new TextBox();
            lblTuNgay = new Label();
            dtpTuNgay = new DateTimePicker();
            lblDenNgay = new Label();
            dtpDenNgay = new DateTimePicker();
            btnTimKiem = new Button();
            btnLamMoi = new Button();
            pnlMain = new Panel();
            pnlRight = new Panel();
            dgvChiTiet = new DataGridView();
            lblTongTien = new Label();
            lblNgayBan = new Label();
            lblNhanVien = new Label();
            lblSdt = new Label();
            lblKhachHang = new Label();
            lblChiTietTitle = new Label();
            pnlLeft = new Panel();
            dgvHoaDon = new DataGridView();
            lblDanhSachTitle = new Label();
            pnlTop.SuspendLayout();
            pnlMain.SuspendLayout();
            pnlRight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).BeginInit();
            pnlLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHoaDon).BeginInit();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.BackColor = Color.White;
            pnlTop.Controls.Add(lblTitle);
            pnlTop.Controls.Add(lblTimKiem);
            pnlTop.Controls.Add(txtTimKiem);
            pnlTop.Controls.Add(lblTuNgay);
            pnlTop.Controls.Add(dtpTuNgay);
            pnlTop.Controls.Add(lblDenNgay);
            pnlTop.Controls.Add(dtpDenNgay);
            pnlTop.Controls.Add(btnTimKiem);
            pnlTop.Controls.Add(btnLamMoi);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Margin = new Padding(3, 2, 3, 2);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(875, 105);
            pnlTop.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(17, 24, 39);
            lblTitle.Location = new Point(19, 11);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(191, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Thông tin chi tiết";
            // 
            // lblTimKiem
            // 
            lblTimKiem.AutoSize = true;
            lblTimKiem.ForeColor = Color.DimGray;
            lblTimKiem.Location = new Point(21, 49);
            lblTimKiem.Name = "lblTimKiem";
            lblTimKiem.Size = new Size(111, 15);
            lblTimKiem.TabIndex = 1;
            lblTimKiem.Text = "Mã HĐ / SĐT Khách";
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(24, 67);
            txtTimKiem.Margin = new Padding(3, 2, 3, 2);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(176, 23);
            txtTimKiem.TabIndex = 2;
            // 
            // lblTuNgay
            // 
            lblTuNgay.AutoSize = true;
            lblTuNgay.ForeColor = Color.DimGray;
            lblTuNgay.Location = new Point(210, 49);
            lblTuNgay.Name = "lblTuNgay";
            lblTuNgay.Size = new Size(49, 15);
            lblTuNgay.TabIndex = 3;
            lblTuNgay.Text = "Từ ngày";
            // 
            // dtpTuNgay
            // 
            dtpTuNgay.Format = DateTimePickerFormat.Short;
            dtpTuNgay.Location = new Point(214, 67);
            dtpTuNgay.Margin = new Padding(3, 2, 3, 2);
            dtpTuNgay.Name = "dtpTuNgay";
            dtpTuNgay.Size = new Size(114, 23);
            dtpTuNgay.TabIndex = 4;
            // 
            // lblDenNgay
            // 
            lblDenNgay.AutoSize = true;
            lblDenNgay.ForeColor = Color.DimGray;
            lblDenNgay.Location = new Point(341, 49);
            lblDenNgay.Name = "lblDenNgay";
            lblDenNgay.Size = new Size(57, 15);
            lblDenNgay.TabIndex = 5;
            lblDenNgay.Text = "Đến ngày";
            // 
            // dtpDenNgay
            // 
            dtpDenNgay.Format = DateTimePickerFormat.Short;
            dtpDenNgay.Location = new Point(345, 67);
            dtpDenNgay.Margin = new Padding(3, 2, 3, 2);
            dtpDenNgay.Name = "dtpDenNgay";
            dtpDenNgay.Size = new Size(114, 23);
            dtpDenNgay.TabIndex = 6;
            // 
            // btnTimKiem
            // 
            btnTimKiem.Location = new Point(481, 61);
            btnTimKiem.Margin = new Padding(3, 2, 3, 2);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(105, 32);
            btnTimKiem.TabIndex = 7;
            btnTimKiem.Text = "TÌM KIẾM";
            btnTimKiem.UseVisualStyleBackColor = true;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Location = new Point(595, 61);
            btnLamMoi.Margin = new Padding(3, 2, 3, 2);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(105, 32);
            btnLamMoi.TabIndex = 8;
            btnLamMoi.Text = "LÀM MỚI";
            btnLamMoi.UseVisualStyleBackColor = true;
            // 
            // pnlMain
            // 
            pnlMain.Controls.Add(pnlRight);
            pnlMain.Controls.Add(pnlLeft);
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Location = new Point(0, 105);
            pnlMain.Margin = new Padding(3, 2, 3, 2);
            pnlMain.Name = "pnlMain";
            pnlMain.Padding = new Padding(18, 15, 18, 15);
            pnlMain.Size = new Size(875, 420);
            pnlMain.TabIndex = 1;
            // 
            // pnlRight
            // 
            pnlRight.BackColor = Color.White;
            pnlRight.Controls.Add(dgvChiTiet);
            pnlRight.Controls.Add(lblTongTien);
            pnlRight.Controls.Add(lblNgayBan);
            pnlRight.Controls.Add(lblNhanVien);
            pnlRight.Controls.Add(lblSdt);
            pnlRight.Controls.Add(lblKhachHang);
            pnlRight.Controls.Add(lblChiTietTitle);
            pnlRight.Dock = DockStyle.Fill;
            pnlRight.Location = new Point(412, 15);
            pnlRight.Margin = new Padding(3, 2, 3, 2);
            pnlRight.Name = "pnlRight";
            pnlRight.Padding = new Padding(18, 15, 18, 15);
            pnlRight.Size = new Size(445, 390);
            pnlRight.TabIndex = 1;
            // 
            // dgvChiTiet
            // 
            dgvChiTiet.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvChiTiet.Location = new Point(18, 105);
            dgvChiTiet.Margin = new Padding(3, 2, 3, 2);
            dgvChiTiet.Name = "dgvChiTiet";
            dgvChiTiet.Size = new Size(410, 225);
            dgvChiTiet.TabIndex = 5;
            // 
            // lblTongTien
            // 
            lblTongTien.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            lblTongTien.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTongTien.ForeColor = Color.FromArgb(239, 68, 68);
            lblTongTien.Location = new Point(34, 345);
            lblTongTien.Name = "lblTongTien";
            lblTongTien.Size = new Size(394, 30);
            lblTongTien.TabIndex = 6;
            lblTongTien.Text = "Tổng tiền: 0 đ";
            lblTongTien.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblNgayBan
            // 
            lblNgayBan.AutoSize = true;
            lblNgayBan.Font = new Font("Segoe UI", 10F);
            lblNgayBan.ForeColor = Color.DimGray;
            lblNgayBan.Location = new Point(219, 71);
            lblNgayBan.Name = "lblNgayBan";
            lblNgayBan.Size = new Size(54, 19);
            lblNgayBan.TabIndex = 4;
            lblNgayBan.Text = "Ngày: -";
            // 
            // lblNhanVien
            // 
            lblNhanVien.AutoSize = true;
            lblNhanVien.Font = new Font("Segoe UI", 10F);
            lblNhanVien.ForeColor = Color.DimGray;
            lblNhanVien.Location = new Point(219, 49);
            lblNhanVien.Name = "lblNhanVien";
            lblNhanVien.Size = new Size(68, 19);
            lblNhanVien.TabIndex = 3;
            lblNhanVien.Text = "Bán bởi: -";
            // 
            // lblSdt
            // 
            lblSdt.AutoSize = true;
            lblSdt.Font = new Font("Segoe UI", 10F);
            lblSdt.Location = new Point(18, 71);
            lblSdt.Name = "lblSdt";
            lblSdt.Size = new Size(85, 19);
            lblSdt.TabIndex = 2;
            lblSdt.Text = "Điện thoại: -";
            // 
            // lblKhachHang
            // 
            lblKhachHang.AutoSize = true;
            lblKhachHang.Font = new Font("Segoe UI", 10F);
            lblKhachHang.Location = new Point(18, 49);
            lblKhachHang.Name = "lblKhachHang";
            lblKhachHang.Size = new Size(94, 19);
            lblKhachHang.TabIndex = 1;
            lblKhachHang.Text = "Khách hàng: -";
            // 
            // lblChiTietTitle
            // 
            lblChiTietTitle.AutoSize = true;
            lblChiTietTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblChiTietTitle.Location = new Point(18, 15);
            lblChiTietTitle.Name = "lblChiTietTitle";
            lblChiTietTitle.Size = new Size(132, 21);
            lblChiTietTitle.TabIndex = 0;
            lblChiTietTitle.Text = "Chi tiết hóa đơn";
            // 
            // pnlLeft
            // 
            pnlLeft.BackColor = Color.White;
            pnlLeft.Controls.Add(dgvHoaDon);
            pnlLeft.Controls.Add(lblDanhSachTitle);
            pnlLeft.Dock = DockStyle.Left;
            pnlLeft.Location = new Point(18, 15);
            pnlLeft.Margin = new Padding(3, 2, 3, 2);
            pnlLeft.Name = "pnlLeft";
            pnlLeft.Padding = new Padding(13, 11, 13, 11);
            pnlLeft.Size = new Size(394, 390);
            pnlLeft.TabIndex = 0;
            // 
            // dgvHoaDon
            // 
            dgvHoaDon.Dock = DockStyle.Fill;
            dgvHoaDon.Location = new Point(13, 43);
            dgvHoaDon.Margin = new Padding(3, 2, 3, 2);
            dgvHoaDon.Name = "dgvHoaDon";
            dgvHoaDon.Size = new Size(368, 336);
            dgvHoaDon.TabIndex = 1;
            // 
            // lblDanhSachTitle
            // 
            lblDanhSachTitle.AutoSize = true;
            lblDanhSachTitle.Dock = DockStyle.Top;
            lblDanhSachTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblDanhSachTitle.Location = new Point(13, 11);
            lblDanhSachTitle.Name = "lblDanhSachTitle";
            lblDanhSachTitle.Padding = new Padding(0, 0, 0, 11);
            lblDanhSachTitle.Size = new Size(158, 32);
            lblDanhSachTitle.TabIndex = 0;
            lblDanhSachTitle.Text = "Danh sách Hóa đơn";
            // 
            // FormLichSuGiaoDich
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(249, 250, 251);
            ClientSize = new Size(875, 525);
            Controls.Add(pnlMain);
            Controls.Add(pnlTop);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(3, 2, 3, 2);
            Name = "FormLichSuGiaoDich";
            Text = "Lịch sử giao dịch";
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            pnlMain.ResumeLayout(false);
            pnlRight.ResumeLayout(false);
            pnlRight.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).EndInit();
            pnlLeft.ResumeLayout(false);
            pnlLeft.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHoaDon).EndInit();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.Label lblTimKiem;
        private System.Windows.Forms.DateTimePicker dtpTuNgay;
        private System.Windows.Forms.Label lblTuNgay;
        private System.Windows.Forms.DateTimePicker dtpDenNgay;
        private System.Windows.Forms.Label lblDenNgay;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Panel pnlLeft;
        private System.Windows.Forms.Label lblDanhSachTitle;
        private System.Windows.Forms.DataGridView dgvHoaDon;
        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.Label lblChiTietTitle;
        private System.Windows.Forms.Label lblKhachHang;
        private System.Windows.Forms.Label lblSdt;
        private System.Windows.Forms.Label lblNhanVien;
        private System.Windows.Forms.Label lblNgayBan;
        private System.Windows.Forms.DataGridView dgvChiTiet;
        private System.Windows.Forms.Label lblTongTien;
    }
}