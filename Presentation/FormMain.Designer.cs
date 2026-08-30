namespace Presentation
{
    partial class FormMain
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
            pnlSidebar = new Panel();
            pnlNavIndicator = new Panel();
            btnDoiTac = new Button();
            btnLichSu = new Button();
            btnBaoCao = new Button();
            btnTaiKhoan = new Button();
            btnSanPham = new Button();
            btnBaoHanh = new Button();
            btnNhapKho = new Button();
            btnBanHang = new Button();
            pnlLogo = new Panel();
            lblLogo = new Label();
            btnDangXuat = new Button();
            pnlHeader = new Panel();
            lblUserInfo = new Label();
            lblTitle = new Label();
            pnlMain = new Panel();
            pnlSidebar.SuspendLayout();
            pnlLogo.SuspendLayout();
            pnlHeader.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.FromArgb(41, 53, 65);
            pnlSidebar.Controls.Add(pnlNavIndicator);
            pnlSidebar.Controls.Add(btnDoiTac);
            pnlSidebar.Controls.Add(btnLichSu);
            pnlSidebar.Controls.Add(btnBaoCao);
            pnlSidebar.Controls.Add(btnTaiKhoan);
            pnlSidebar.Controls.Add(btnSanPham);
            pnlSidebar.Controls.Add(btnBaoHanh);
            pnlSidebar.Controls.Add(btnNhapKho);
            pnlSidebar.Controls.Add(btnBanHang);
            pnlSidebar.Controls.Add(pnlLogo);
            pnlSidebar.Controls.Add(btnDangXuat);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(219, 638);
            pnlSidebar.TabIndex = 0;
            // 
            // pnlNavIndicator
            // 
            pnlNavIndicator.BackColor = Color.FromArgb(229, 126, 49);
            pnlNavIndicator.Location = new Point(0, 75);
            pnlNavIndicator.Name = "pnlNavIndicator";
            pnlNavIndicator.Size = new Size(4, 52);
            pnlNavIndicator.TabIndex = 8;
            pnlNavIndicator.Visible = false;
            // 
            // btnDoiTac
            // 
            btnDoiTac.Cursor = Cursors.Hand;
            btnDoiTac.Dock = DockStyle.Top;
            btnDoiTac.FlatAppearance.BorderSize = 0;
            btnDoiTac.FlatAppearance.MouseOverBackColor = Color.FromArgb(50, 64, 78);
            btnDoiTac.FlatStyle = FlatStyle.Flat;
            btnDoiTac.Font = new Font("Segoe UI", 11F);
            btnDoiTac.ForeColor = Color.Gainsboro;
            btnDoiTac.Location = new Point(0, 439);
            btnDoiTac.Name = "btnDoiTac";
            btnDoiTac.Padding = new Padding(22, 0, 0, 0);
            btnDoiTac.Size = new Size(219, 52);
            btnDoiTac.TabIndex = 10;
            btnDoiTac.Text = "Quản lý đối tác";
            btnDoiTac.TextAlign = ContentAlignment.MiddleLeft;
            btnDoiTac.UseVisualStyleBackColor = true;
            btnDoiTac.Click += btnDoiTac_Click;
            // 
            // btnLichSu
            // 
            btnLichSu.Cursor = Cursors.Hand;
            btnLichSu.Dock = DockStyle.Top;
            btnLichSu.FlatAppearance.BorderSize = 0;
            btnLichSu.FlatAppearance.MouseOverBackColor = Color.FromArgb(50, 64, 78);
            btnLichSu.FlatStyle = FlatStyle.Flat;
            btnLichSu.Font = new Font("Segoe UI", 11F);
            btnLichSu.ForeColor = Color.Gainsboro;
            btnLichSu.Location = new Point(0, 387);
            btnLichSu.Name = "btnLichSu";
            btnLichSu.Padding = new Padding(22, 0, 0, 0);
            btnLichSu.Size = new Size(219, 52);
            btnLichSu.TabIndex = 9;
            btnLichSu.Text = "Lịch sử giao dịch";
            btnLichSu.TextAlign = ContentAlignment.MiddleLeft;
            btnLichSu.UseVisualStyleBackColor = true;
            btnLichSu.Click += btnLichSu_Click;
            // 
            // btnBaoCao
            // 
            btnBaoCao.Cursor = Cursors.Hand;
            btnBaoCao.Dock = DockStyle.Top;
            btnBaoCao.FlatAppearance.BorderSize = 0;
            btnBaoCao.FlatAppearance.MouseOverBackColor = Color.FromArgb(50, 64, 78);
            btnBaoCao.FlatStyle = FlatStyle.Flat;
            btnBaoCao.Font = new Font("Segoe UI", 11F);
            btnBaoCao.ForeColor = Color.Gainsboro;
            btnBaoCao.Location = new Point(0, 335);
            btnBaoCao.Name = "btnBaoCao";
            btnBaoCao.Padding = new Padding(22, 0, 0, 0);
            btnBaoCao.Size = new Size(219, 52);
            btnBaoCao.TabIndex = 6;
            btnBaoCao.Text = "Báo cáo";
            btnBaoCao.TextAlign = ContentAlignment.MiddleLeft;
            btnBaoCao.UseVisualStyleBackColor = true;
            // 
            // btnTaiKhoan
            // 
            btnTaiKhoan.Cursor = Cursors.Hand;
            btnTaiKhoan.Dock = DockStyle.Top;
            btnTaiKhoan.FlatAppearance.BorderSize = 0;
            btnTaiKhoan.FlatAppearance.MouseOverBackColor = Color.FromArgb(50, 64, 78);
            btnTaiKhoan.FlatStyle = FlatStyle.Flat;
            btnTaiKhoan.Font = new Font("Segoe UI", 11F);
            btnTaiKhoan.ForeColor = Color.Gainsboro;
            btnTaiKhoan.Location = new Point(0, 283);
            btnTaiKhoan.Name = "btnTaiKhoan";
            btnTaiKhoan.Padding = new Padding(22, 0, 0, 0);
            btnTaiKhoan.Size = new Size(219, 52);
            btnTaiKhoan.TabIndex = 5;
            btnTaiKhoan.Text = "Quản lý tài khoản";
            btnTaiKhoan.TextAlign = ContentAlignment.MiddleLeft;
            btnTaiKhoan.UseVisualStyleBackColor = true;
            // 
            // btnSanPham
            // 
            btnSanPham.Cursor = Cursors.Hand;
            btnSanPham.Dock = DockStyle.Top;
            btnSanPham.FlatAppearance.BorderSize = 0;
            btnSanPham.FlatAppearance.MouseOverBackColor = Color.FromArgb(50, 64, 78);
            btnSanPham.FlatStyle = FlatStyle.Flat;
            btnSanPham.Font = new Font("Segoe UI", 11F);
            btnSanPham.ForeColor = Color.Gainsboro;
            btnSanPham.Location = new Point(0, 231);
            btnSanPham.Name = "btnSanPham";
            btnSanPham.Padding = new Padding(22, 0, 0, 0);
            btnSanPham.Size = new Size(219, 52);
            btnSanPham.TabIndex = 4;
            btnSanPham.Text = "Quản lý sản phẩm";
            btnSanPham.TextAlign = ContentAlignment.MiddleLeft;
            btnSanPham.UseVisualStyleBackColor = true;
            // 
            // btnBaoHanh
            // 
            btnBaoHanh.Cursor = Cursors.Hand;
            btnBaoHanh.Dock = DockStyle.Top;
            btnBaoHanh.FlatAppearance.BorderSize = 0;
            btnBaoHanh.FlatAppearance.MouseOverBackColor = Color.FromArgb(50, 64, 78);
            btnBaoHanh.FlatStyle = FlatStyle.Flat;
            btnBaoHanh.Font = new Font("Segoe UI", 11F);
            btnBaoHanh.ForeColor = Color.Gainsboro;
            btnBaoHanh.Location = new Point(0, 179);
            btnBaoHanh.Name = "btnBaoHanh";
            btnBaoHanh.Padding = new Padding(22, 0, 0, 0);
            btnBaoHanh.Size = new Size(219, 52);
            btnBaoHanh.TabIndex = 3;
            btnBaoHanh.Text = "Bảo hành";
            btnBaoHanh.TextAlign = ContentAlignment.MiddleLeft;
            btnBaoHanh.UseVisualStyleBackColor = true;
            // 
            // btnNhapKho
            // 
            btnNhapKho.Cursor = Cursors.Hand;
            btnNhapKho.Dock = DockStyle.Top;
            btnNhapKho.FlatAppearance.BorderSize = 0;
            btnNhapKho.FlatAppearance.MouseOverBackColor = Color.FromArgb(50, 64, 78);
            btnNhapKho.FlatStyle = FlatStyle.Flat;
            btnNhapKho.Font = new Font("Segoe UI", 11F);
            btnNhapKho.ForeColor = Color.Gainsboro;
            btnNhapKho.Location = new Point(0, 127);
            btnNhapKho.Name = "btnNhapKho";
            btnNhapKho.Padding = new Padding(22, 0, 0, 0);
            btnNhapKho.Size = new Size(219, 52);
            btnNhapKho.TabIndex = 2;
            btnNhapKho.Text = "Nhập kho";
            btnNhapKho.TextAlign = ContentAlignment.MiddleLeft;
            btnNhapKho.UseVisualStyleBackColor = true;
            // 
            // btnBanHang
            // 
            btnBanHang.Cursor = Cursors.Hand;
            btnBanHang.Dock = DockStyle.Top;
            btnBanHang.FlatAppearance.BorderSize = 0;
            btnBanHang.FlatAppearance.MouseOverBackColor = Color.FromArgb(50, 64, 78);
            btnBanHang.FlatStyle = FlatStyle.Flat;
            btnBanHang.Font = new Font("Segoe UI", 11F);
            btnBanHang.ForeColor = Color.Gainsboro;
            btnBanHang.Location = new Point(0, 75);
            btnBanHang.Name = "btnBanHang";
            btnBanHang.Padding = new Padding(22, 0, 0, 0);
            btnBanHang.Size = new Size(219, 52);
            btnBanHang.TabIndex = 1;
            btnBanHang.Text = "Bán hàng";
            btnBanHang.TextAlign = ContentAlignment.MiddleLeft;
            btnBanHang.UseVisualStyleBackColor = true;
            // 
            // pnlLogo
            // 
            pnlLogo.BackColor = Color.FromArgb(229, 126, 49);
            pnlLogo.Controls.Add(lblLogo);
            pnlLogo.Dock = DockStyle.Top;
            pnlLogo.Location = new Point(0, 0);
            pnlLogo.Name = "pnlLogo";
            pnlLogo.Size = new Size(219, 75);
            pnlLogo.TabIndex = 0;
            // 
            // lblLogo
            // 
            lblLogo.Dock = DockStyle.Fill;
            lblLogo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblLogo.ForeColor = Color.White;
            lblLogo.Location = new Point(0, 0);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(219, 75);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "ĐIỆN MÁY POS";
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnDangXuat
            // 
            btnDangXuat.Cursor = Cursors.Hand;
            btnDangXuat.Dock = DockStyle.Bottom;
            btnDangXuat.FlatAppearance.BorderSize = 0;
            btnDangXuat.FlatAppearance.MouseOverBackColor = Color.FromArgb(200, 50, 50);
            btnDangXuat.FlatStyle = FlatStyle.Flat;
            btnDangXuat.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnDangXuat.ForeColor = Color.LightCoral;
            btnDangXuat.Location = new Point(0, 586);
            btnDangXuat.Name = "btnDangXuat";
            btnDangXuat.Size = new Size(219, 52);
            btnDangXuat.TabIndex = 7;
            btnDangXuat.Text = "ĐĂNG XUẤT";
            btnDangXuat.UseVisualStyleBackColor = true;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(lblUserInfo);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(219, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(887, 75);
            pnlHeader.TabIndex = 1;
            // 
            // lblUserInfo
            // 
            lblUserInfo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblUserInfo.Font = new Font("Segoe UI", 11F);
            lblUserInfo.ForeColor = Color.DimGray;
            lblUserInfo.Location = new Point(519, 0);
            lblUserInfo.Name = "lblUserInfo";
            lblUserInfo.Padding = new Padding(0, 0, 18, 0);
            lblUserInfo.Size = new Size(368, 75);
            lblUserInfo.TabIndex = 1;
            lblUserInfo.Text = "Xin chào, Nguyễn Võ Trường Giang (Admin)";
            lblUserInfo.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblTitle
            // 
            lblTitle.Dock = DockStyle.Left;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(41, 53, 65);
            lblTitle.Location = new Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Padding = new Padding(18, 0, 0, 0);
            lblTitle.Size = new Size(350, 75);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "TRANG CHỦ";
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlMain
            // 
            pnlMain.BackColor = Color.FromArgb(240, 242, 245);
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Location = new Point(219, 75);
            pnlMain.Name = "pnlMain";
            pnlMain.Size = new Size(887, 563);
            pnlMain.TabIndex = 2;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1106, 638);
            Controls.Add(pnlMain);
            Controls.Add(pnlHeader);
            Controls.Add(pnlSidebar);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hệ thống Quản lý Cửa hàng Điện máy";
            WindowState = FormWindowState.Maximized;
            Shown += FormMain_Shown;
            pnlSidebar.ResumeLayout(false);
            pnlLogo.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Panel pnlLogo;
        private System.Windows.Forms.Button btnBaoCao;
        private System.Windows.Forms.Button btnTaiKhoan;
        private System.Windows.Forms.Button btnSanPham;
        private System.Windows.Forms.Button btnBaoHanh;
        private System.Windows.Forms.Button btnNhapKho;
        private System.Windows.Forms.Button btnBanHang;
        private System.Windows.Forms.Button btnLichSu; // Nút khai báo mới
        private System.Windows.Forms.Button btnDoiTac; // Nút khai báo mới
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Button btnDangXuat;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblUserInfo;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Panel pnlNavIndicator;
    }
}