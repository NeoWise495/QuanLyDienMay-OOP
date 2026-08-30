namespace Presentation
{
    partial class FormNhapKho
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
            pnlCenter = new Panel();
            dgvDanhSachMa = new DataGridView();
            pnlSummary = new Panel();
            btnHoanTat = new Button();
            btnLuuNhap = new Button();
            lblDaQuet = new Label();
            pnlRight = new Panel();
            pnlRightTop = new Panel();
            lblLichSuTitle = new Label();
            btnTimLichSu = new Button();
            dgvLichSu = new DataGridView();
            pnlLeft = new Panel();
            txtSoLuong = new TextBox();
            txtGiaNhap = new TextBox();
            lblThongBao = new Label();
            btnQuetAnh = new Button();
            picMaVach = new PictureBox();
            btnChonAnh = new Button();
            btnThemManual = new Button();
            txtIMEI = new TextBox();
            lblQuetMa = new Label();
            btnKhoiTao = new Button();
            lblGiaNhap = new Label();
            lblSoLuong = new Label();
            txtMaSP = new TextBox();
            lblMaSP = new Label();
            txtMaNCC = new TextBox();
            lblMaNCC = new Label();
            lblTitleInfo = new Label();
            pnlMainWrapper = new Panel();
            pnlCenter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDanhSachMa).BeginInit();
            pnlSummary.SuspendLayout();
            pnlRight.SuspendLayout();
            pnlRightTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLichSu).BeginInit();
            pnlLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picMaVach).BeginInit();
            pnlMainWrapper.SuspendLayout();
            SuspendLayout();
            // 
            // pnlCenter
            // 
            pnlCenter.Controls.Add(dgvDanhSachMa);
            pnlCenter.Controls.Add(pnlSummary);
            pnlCenter.Dock = DockStyle.Left;
            pnlCenter.Location = new Point(10, 10);
            pnlCenter.Name = "pnlCenter";
            pnlCenter.Size = new Size(300, 491);
            pnlCenter.TabIndex = 0;
            // 
            // dgvDanhSachMa
            // 
            dgvDanhSachMa.Dock = DockStyle.Fill;
            dgvDanhSachMa.Location = new Point(0, 112);
            dgvDanhSachMa.Name = "dgvDanhSachMa";
            dgvDanhSachMa.Size = new Size(300, 379);
            dgvDanhSachMa.TabIndex = 0;
            // 
            // pnlSummary
            // 
            pnlSummary.BackColor = Color.White;
            pnlSummary.Controls.Add(btnHoanTat);
            pnlSummary.Controls.Add(btnLuuNhap);
            pnlSummary.Controls.Add(lblDaQuet);
            pnlSummary.Dock = DockStyle.Top;
            pnlSummary.Location = new Point(0, 0);
            pnlSummary.Name = "pnlSummary";
            pnlSummary.Size = new Size(300, 112);
            pnlSummary.TabIndex = 0;
            // 
            // btnHoanTat
            // 
            btnHoanTat.Location = new Point(155, 70);
            btnHoanTat.Name = "btnHoanTat";
            btnHoanTat.Size = new Size(130, 32);
            btnHoanTat.TabIndex = 0;
            btnHoanTat.Text = "HOÀN TẤT";
            // 
            // btnLuuNhap
            // 
            btnLuuNhap.Location = new Point(15, 70);
            btnLuuNhap.Name = "btnLuuNhap";
            btnLuuNhap.Size = new Size(130, 32);
            btnLuuNhap.TabIndex = 1;
            btnLuuNhap.Text = "LƯU NHÁP";
            // 
            // lblDaQuet
            // 
            lblDaQuet.AutoSize = true;
            lblDaQuet.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblDaQuet.Location = new Point(68, 8);
            lblDaQuet.Name = "lblDaQuet";
            lblDaQuet.Size = new Size(151, 45);
            lblDaQuet.TabIndex = 2;
            lblDaQuet.Text = "0 / 0 MÃ";
            // 
            // pnlRight
            // 
            pnlRight.BackColor = Color.White;
            pnlRight.Controls.Add(pnlRightTop);
            pnlRight.Controls.Add(dgvLichSu);
            pnlRight.Dock = DockStyle.Fill;
            pnlRight.Location = new Point(310, 10);
            pnlRight.Name = "pnlRight";
            pnlRight.Size = new Size(436, 491);
            pnlRight.TabIndex = 1;
            // 
            // pnlRightTop
            // 
            pnlRightTop.Controls.Add(lblLichSuTitle);
            pnlRightTop.Controls.Add(btnTimLichSu);
            pnlRightTop.Dock = DockStyle.Top;
            pnlRightTop.Location = new Point(0, 0);
            pnlRightTop.Name = "pnlRightTop";
            pnlRightTop.Size = new Size(436, 60);
            pnlRightTop.TabIndex = 1;
            // 
            // lblLichSuTitle
            // 
            lblLichSuTitle.AutoSize = true;
            lblLichSuTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblLichSuTitle.Location = new Point(10, 15);
            lblLichSuTitle.Name = "lblLichSuTitle";
            lblLichSuTitle.Size = new Size(157, 21);
            lblLichSuTitle.TabIndex = 0;
            lblLichSuTitle.Text = "Lịch sử Phiếu Nhập";
            // 
            // btnTimLichSu
            // 
            btnTimLichSu.Anchor = AnchorStyles.Right;
            btnTimLichSu.Location = new Point(576, 15);
            btnTimLichSu.Name = "btnTimLichSu";
            btnTimLichSu.Size = new Size(70, 30);
            btnTimLichSu.TabIndex = 1;
            btnTimLichSu.Text = "TẢI LẠI";
            // 
            // dgvLichSu
            // 
            dgvLichSu.Dock = DockStyle.Fill;
            dgvLichSu.Location = new Point(0, 0);
            dgvLichSu.Name = "dgvLichSu";
            dgvLichSu.Size = new Size(436, 491);
            dgvLichSu.TabIndex = 0;
            // 
            // pnlLeft
            // 
            pnlLeft.BackColor = Color.White;
            pnlLeft.Controls.Add(txtSoLuong);
            pnlLeft.Controls.Add(txtGiaNhap);
            pnlLeft.Controls.Add(lblThongBao);
            pnlLeft.Controls.Add(btnQuetAnh);
            pnlLeft.Controls.Add(picMaVach);
            pnlLeft.Controls.Add(btnChonAnh);
            pnlLeft.Controls.Add(btnThemManual);
            pnlLeft.Controls.Add(txtIMEI);
            pnlLeft.Controls.Add(lblQuetMa);
            pnlLeft.Controls.Add(btnKhoiTao);
            pnlLeft.Controls.Add(lblGiaNhap);
            pnlLeft.Controls.Add(lblSoLuong);
            pnlLeft.Controls.Add(txtMaSP);
            pnlLeft.Controls.Add(lblMaSP);
            pnlLeft.Controls.Add(txtMaNCC);
            pnlLeft.Controls.Add(lblMaNCC);
            pnlLeft.Controls.Add(lblTitleInfo);
            pnlLeft.Dock = DockStyle.Left;
            pnlLeft.Location = new Point(0, 0);
            pnlLeft.Name = "pnlLeft";
            pnlLeft.Size = new Size(350, 511);
            pnlLeft.TabIndex = 0;
            // 
            // txtSoLuong
            // 
            txtSoLuong.Font = new Font("Segoe UI", 11F);
            txtSoLuong.Location = new Point(26, 124);
            txtSoLuong.Name = "txtSoLuong";
            txtSoLuong.Size = new Size(140, 27);
            txtSoLuong.TabIndex = 21;
            txtSoLuong.Text = "0";
            // 
            // txtGiaNhap
            // 
            txtGiaNhap.Font = new Font("Segoe UI", 11F);
            txtGiaNhap.Location = new Point(184, 124);
            txtGiaNhap.Name = "txtGiaNhap";
            txtGiaNhap.Size = new Size(140, 27);
            txtGiaNhap.TabIndex = 20;
            txtGiaNhap.Text = "0";
            // 
            // lblThongBao
            // 
            lblThongBao.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblThongBao.ForeColor = Color.Red;
            lblThongBao.Location = new Point(26, 462);
            lblThongBao.Name = "lblThongBao";
            lblThongBao.Size = new Size(298, 38);
            lblThongBao.TabIndex = 19;
            lblThongBao.TextAlign = ContentAlignment.TopCenter;
            // 
            // btnQuetAnh
            // 
            btnQuetAnh.Location = new Point(26, 421);
            btnQuetAnh.Name = "btnQuetAnh";
            btnQuetAnh.Size = new Size(298, 32);
            btnQuetAnh.TabIndex = 15;
            btnQuetAnh.Text = "BẮT ĐẦU ĐỌC ẢNH MÃ VẠCH";
            btnQuetAnh.UseVisualStyleBackColor = true;
            // 
            // picMaVach
            // 
            picMaVach.BorderStyle = BorderStyle.FixedSingle;
            picMaVach.Location = new Point(26, 342);
            picMaVach.Name = "picMaVach";
            picMaVach.Size = new Size(298, 68);
            picMaVach.SizeMode = PictureBoxSizeMode.Zoom;
            picMaVach.TabIndex = 14;
            picMaVach.TabStop = false;
            // 
            // btnChonAnh
            // 
            btnChonAnh.Location = new Point(26, 294);
            btnChonAnh.Name = "btnChonAnh";
            btnChonAnh.Size = new Size(298, 26);
            btnChonAnh.TabIndex = 13;
            btnChonAnh.Text = "Chọn file ảnh barcode từ máy tính...";
            btnChonAnh.UseVisualStyleBackColor = true;
            // 
            // btnThemManual
            // 
            btnThemManual.Location = new Point(245, 255);
            btnThemManual.Name = "btnThemManual";
            btnThemManual.Size = new Size(79, 23);
            btnThemManual.TabIndex = 12;
            btnThemManual.Text = "QUÉT";
            btnThemManual.UseVisualStyleBackColor = true;
            // 
            // txtIMEI
            // 
            txtIMEI.Location = new Point(26, 255);
            txtIMEI.Name = "txtIMEI";
            txtIMEI.Size = new Size(210, 23);
            txtIMEI.TabIndex = 11;
            // 
            // lblQuetMa
            // 
            lblQuetMa.AutoSize = true;
            lblQuetMa.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblQuetMa.ForeColor = Color.FromArgb(17, 24, 39);
            lblQuetMa.Location = new Point(22, 218);
            lblQuetMa.Name = "lblQuetMa";
            lblQuetMa.Size = new Size(186, 25);
            lblQuetMa.TabIndex = 10;
            lblQuetMa.Text = "Bảng quét mã hàng";
            // 
            // btnKhoiTao
            // 
            btnKhoiTao.Location = new Point(26, 161);
            btnKhoiTao.Name = "btnKhoiTao";
            btnKhoiTao.Size = new Size(298, 32);
            btnKhoiTao.TabIndex = 9;
            btnKhoiTao.Text = "KHỞI TẠO LÔ HÀNG";
            btnKhoiTao.UseVisualStyleBackColor = true;
            // 
            // lblGiaNhap
            // 
            lblGiaNhap.AutoSize = true;
            lblGiaNhap.Font = new Font("Segoe UI", 9F);
            lblGiaNhap.ForeColor = Color.DimGray;
            lblGiaNhap.Location = new Point(180, 105);
            lblGiaNhap.Name = "lblGiaNhap";
            lblGiaNhap.Size = new Size(54, 15);
            lblGiaNhap.TabIndex = 7;
            lblGiaNhap.Text = "Giá nhập";
            // 
            // lblSoLuong
            // 
            lblSoLuong.AutoSize = true;
            lblSoLuong.Font = new Font("Segoe UI", 9F);
            lblSoLuong.ForeColor = Color.DimGray;
            lblSoLuong.Location = new Point(23, 105);
            lblSoLuong.Name = "lblSoLuong";
            lblSoLuong.Size = new Size(54, 15);
            lblSoLuong.TabIndex = 5;
            lblSoLuong.Text = "Số lượng";
            // 
            // txtMaSP
            // 
            txtMaSP.Location = new Point(184, 75);
            txtMaSP.Name = "txtMaSP";
            txtMaSP.Size = new Size(140, 23);
            txtMaSP.TabIndex = 4;
            // 
            // lblMaSP
            // 
            lblMaSP.AutoSize = true;
            lblMaSP.Font = new Font("Segoe UI", 9F);
            lblMaSP.ForeColor = Color.DimGray;
            lblMaSP.Location = new Point(180, 56);
            lblMaSP.Name = "lblMaSP";
            lblMaSP.Size = new Size(79, 15);
            lblMaSP.TabIndex = 3;
            lblMaSP.Text = "Mã sản phẩm";
            // 
            // txtMaNCC
            // 
            txtMaNCC.Location = new Point(26, 75);
            txtMaNCC.Name = "txtMaNCC";
            txtMaNCC.Size = new Size(140, 23);
            txtMaNCC.TabIndex = 2;
            // 
            // lblMaNCC
            // 
            lblMaNCC.AutoSize = true;
            lblMaNCC.Font = new Font("Segoe UI", 9F);
            lblMaNCC.ForeColor = Color.DimGray;
            lblMaNCC.Location = new Point(23, 56);
            lblMaNCC.Name = "lblMaNCC";
            lblMaNCC.Size = new Size(99, 15);
            lblMaNCC.TabIndex = 1;
            lblMaNCC.Text = "Mã nhà cung cấp";
            // 
            // lblTitleInfo
            // 
            lblTitleInfo.AutoSize = true;
            lblTitleInfo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitleInfo.ForeColor = Color.FromArgb(17, 24, 39);
            lblTitleInfo.Location = new Point(22, 15);
            lblTitleInfo.Name = "lblTitleInfo";
            lblTitleInfo.Size = new Size(162, 25);
            lblTitleInfo.TabIndex = 0;
            lblTitleInfo.Text = "Cấu hình lô hàng";
            // 
            // pnlMainWrapper
            // 
            pnlMainWrapper.BackColor = Color.FromArgb(249, 250, 251);
            pnlMainWrapper.Controls.Add(pnlRight);
            pnlMainWrapper.Controls.Add(pnlCenter);
            pnlMainWrapper.Dock = DockStyle.Fill;
            pnlMainWrapper.Location = new Point(350, 0);
            pnlMainWrapper.Name = "pnlMainWrapper";
            pnlMainWrapper.Padding = new Padding(10);
            pnlMainWrapper.Size = new Size(756, 511);
            pnlMainWrapper.TabIndex = 1;
            // 
            // FormNhapKho
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(249, 250, 251);
            ClientSize = new Size(1106, 511);
            Controls.Add(pnlMainWrapper);
            Controls.Add(pnlLeft);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FormNhapKho";
            Text = "Nhập kho hàng hóa";
            pnlCenter.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDanhSachMa).EndInit();
            pnlSummary.ResumeLayout(false);
            pnlSummary.PerformLayout();
            pnlRight.ResumeLayout(false);
            pnlRightTop.ResumeLayout(false);
            pnlRightTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLichSu).EndInit();
            pnlLeft.ResumeLayout(false);
            pnlLeft.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picMaVach).EndInit();
            pnlMainWrapper.ResumeLayout(false);
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlLeft;
        private System.Windows.Forms.Label lblTitleInfo;
        private System.Windows.Forms.TextBox txtMaNCC;
        private System.Windows.Forms.Label lblMaNCC;
        private System.Windows.Forms.TextBox txtMaSP;
        private System.Windows.Forms.Label lblMaSP;
        private System.Windows.Forms.Label lblGiaNhap;
        private System.Windows.Forms.Label lblSoLuong;
        private System.Windows.Forms.Button btnKhoiTao;
        private System.Windows.Forms.Label lblQuetMa;
        private System.Windows.Forms.Button btnThemManual;
        private System.Windows.Forms.TextBox txtIMEI;
        private System.Windows.Forms.PictureBox picMaVach;
        private System.Windows.Forms.Button btnChonAnh;
        private System.Windows.Forms.Button btnQuetAnh;
        private System.Windows.Forms.Label lblThongBao;
        private System.Windows.Forms.Panel pnlMainWrapper;
        private System.Windows.Forms.Panel pnlSummary;
        private System.Windows.Forms.Label lblDaQuet;
        private System.Windows.Forms.Button btnHoanTat;
        private System.Windows.Forms.Button btnLuuNhap;
        private System.Windows.Forms.DataGridView dgvDanhSachMa;
        private System.Windows.Forms.Panel pnlCenter;
        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.Panel pnlRightTop;
        private System.Windows.Forms.Label lblLichSuTitle;
        private System.Windows.Forms.Button btnTimLichSu;
        private System.Windows.Forms.DataGridView dgvLichSu;
        private TextBox txtSoLuong;
        private TextBox txtGiaNhap;
    }
}