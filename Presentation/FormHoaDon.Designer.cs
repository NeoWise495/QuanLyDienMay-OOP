namespace Presentation
{
    partial class FormHoaDon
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
            pnlLeft = new Panel();
            btnHuyHoaDon = new Button();
            btnThanhToan = new Button();
            txtDiaChiKH = new TextBox();
            lblDiaChiKH = new Label();
            txtHoTenKH = new TextBox();
            lblHoTenKH = new Label();
            txtSDTKH = new TextBox();
            lblSDTKH = new Label();
            lblThongTinKH = new Label();
            lblThongBao = new Label();
            btnQuetAnh = new Button();
            picMaVach = new PictureBox();
            btnChonAnh = new Button();
            btnThemManual = new Button();
            txtIMEI = new TextBox();
            lblQuetMa = new Label();
            lblTitleInfo = new Label();
            pnlMainWrapper = new Panel();
            dgvGioHang = new DataGridView();
            pnlSummary = new Panel();
            lblTongTien = new Label();
            lblLabelTong = new Label();
            pnlLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picMaVach).BeginInit();
            pnlMainWrapper.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGioHang).BeginInit();
            pnlSummary.SuspendLayout();
            SuspendLayout();
            // 
            // pnlLeft
            // 
            pnlLeft.BackColor = Color.White;
            pnlLeft.Controls.Add(btnHuyHoaDon);
            pnlLeft.Controls.Add(btnThanhToan);
            pnlLeft.Controls.Add(txtDiaChiKH);
            pnlLeft.Controls.Add(lblDiaChiKH);
            pnlLeft.Controls.Add(txtHoTenKH);
            pnlLeft.Controls.Add(lblHoTenKH);
            pnlLeft.Controls.Add(txtSDTKH);
            pnlLeft.Controls.Add(lblSDTKH);
            pnlLeft.Controls.Add(lblThongTinKH);
            pnlLeft.Controls.Add(lblThongBao);
            pnlLeft.Controls.Add(btnQuetAnh);
            pnlLeft.Controls.Add(picMaVach);
            pnlLeft.Controls.Add(btnChonAnh);
            pnlLeft.Controls.Add(btnThemManual);
            pnlLeft.Controls.Add(txtIMEI);
            pnlLeft.Controls.Add(lblQuetMa);
            pnlLeft.Controls.Add(lblTitleInfo);
            pnlLeft.Dock = DockStyle.Left;
            pnlLeft.Location = new Point(0, 0);
            pnlLeft.Name = "pnlLeft";
            pnlLeft.Padding = new Padding(22, 23, 22, 23);
            pnlLeft.Size = new Size(350, 638);
            pnlLeft.TabIndex = 0;
            // 
            // btnHuyHoaDon
            // 
            btnHuyHoaDon.Location = new Point(177, 514);
            btnHuyHoaDon.Name = "btnHuyHoaDon";
            btnHuyHoaDon.Size = new Size(145, 47);
            btnHuyHoaDon.TabIndex = 29;
            btnHuyHoaDon.Text = "HỦY";
            btnHuyHoaDon.UseVisualStyleBackColor = true;
            btnHuyHoaDon.Click += btnHuyHoaDon_Click;
            // 
            // btnThanhToan
            // 
            btnThanhToan.Location = new Point(26, 514);
            btnThanhToan.Name = "btnThanhToan";
            btnThanhToan.Size = new Size(145, 47);
            btnThanhToan.TabIndex = 25;
            btnThanhToan.Text = "THANH TOÁN";
            btnThanhToan.UseVisualStyleBackColor = true;
            // 
            // txtDiaChiKH
            // 
            txtDiaChiKH.Location = new Point(26, 469);
            txtDiaChiKH.Name = "txtDiaChiKH";
            txtDiaChiKH.Size = new Size(298, 23);
            txtDiaChiKH.TabIndex = 28;
            // 
            // lblDiaChiKH
            // 
            lblDiaChiKH.AutoSize = true;
            lblDiaChiKH.ForeColor = Color.DimGray;
            lblDiaChiKH.Location = new Point(24, 446);
            lblDiaChiKH.Name = "lblDiaChiKH";
            lblDiaChiKH.Size = new Size(43, 15);
            lblDiaChiKH.TabIndex = 27;
            lblDiaChiKH.Text = "Địa chỉ";
            // 
            // txtHoTenKH
            // 
            txtHoTenKH.Location = new Point(26, 408);
            txtHoTenKH.Name = "txtHoTenKH";
            txtHoTenKH.Size = new Size(298, 23);
            txtHoTenKH.TabIndex = 24;
            // 
            // lblHoTenKH
            // 
            lblHoTenKH.AutoSize = true;
            lblHoTenKH.ForeColor = Color.DimGray;
            lblHoTenKH.Location = new Point(24, 385);
            lblHoTenKH.Name = "lblHoTenKH";
            lblHoTenKH.Size = new Size(108, 15);
            lblHoTenKH.TabIndex = 23;
            lblHoTenKH.Text = "Họ tên khách hàng";
            // 
            // txtSDTKH
            // 
            txtSDTKH.Location = new Point(26, 347);
            txtSDTKH.Name = "txtSDTKH";
            txtSDTKH.Size = new Size(298, 23);
            txtSDTKH.TabIndex = 22;
            // 
            // lblSDTKH
            // 
            lblSDTKH.AutoSize = true;
            lblSDTKH.ForeColor = Color.DimGray;
            lblSDTKH.Location = new Point(24, 324);
            lblSDTKH.Name = "lblSDTKH";
            lblSDTKH.Size = new Size(76, 15);
            lblSDTKH.TabIndex = 21;
            lblSDTKH.Text = "Số điện thoại";
            // 
            // lblThongTinKH
            // 
            lblThongTinKH.AutoSize = true;
            lblThongTinKH.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblThongTinKH.Location = new Point(22, 286);
            lblThongTinKH.Name = "lblThongTinKH";
            lblThongTinKH.Size = new Size(199, 25);
            lblThongTinKH.TabIndex = 20;
            lblThongTinKH.Text = "Thông tin khách hàng";
            // 
            // lblThongBao
            // 
            lblThongBao.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblThongBao.ForeColor = Color.Red;
            lblThongBao.Location = new Point(24, 581);
            lblThongBao.Name = "lblThongBao";
            lblThongBao.Size = new Size(298, 42);
            lblThongBao.TabIndex = 19;
            lblThongBao.TextAlign = ContentAlignment.MiddleCenter;
            lblThongBao.Click += lblThongBao_Click;
            // 
            // btnQuetAnh
            // 
            btnQuetAnh.Location = new Point(26, 242);
            btnQuetAnh.Name = "btnQuetAnh";
            btnQuetAnh.Size = new Size(298, 33);
            btnQuetAnh.TabIndex = 15;
            btnQuetAnh.Text = "BẮT ĐẦU QUÉT ẢNH";
            btnQuetAnh.UseVisualStyleBackColor = true;
            // 
            // picMaVach
            // 
            picMaVach.BorderStyle = BorderStyle.FixedSingle;
            picMaVach.Location = new Point(26, 165);
            picMaVach.Name = "picMaVach";
            picMaVach.Size = new Size(298, 70);
            picMaVach.SizeMode = PictureBoxSizeMode.Zoom;
            picMaVach.TabIndex = 14;
            picMaVach.TabStop = false;
            // 
            // btnChonAnh
            // 
            btnChonAnh.Location = new Point(26, 112);
            btnChonAnh.Name = "btnChonAnh";
            btnChonAnh.Size = new Size(298, 28);
            btnChonAnh.TabIndex = 13;
            btnChonAnh.Text = "Chọn ảnh mã vạch...";
            btnChonAnh.UseVisualStyleBackColor = true;
            // 
            // btnThemManual
            // 
            btnThemManual.Location = new Point(252, 70);
            btnThemManual.Name = "btnThemManual";
            btnThemManual.Size = new Size(70, 28);
            btnThemManual.TabIndex = 12;
            btnThemManual.Text = "THÊM";
            btnThemManual.UseVisualStyleBackColor = true;
            // 
            // txtIMEI
            // 
            txtIMEI.Location = new Point(26, 70);
            txtIMEI.Name = "txtIMEI";
            txtIMEI.Size = new Size(218, 23);
            txtIMEI.TabIndex = 11;
            // 
            // lblQuetMa
            // 
            lblQuetMa.AutoSize = true;
            lblQuetMa.ForeColor = Color.DimGray;
            lblQuetMa.Location = new Point(24, 47);
            lblQuetMa.Name = "lblQuetMa";
            lblQuetMa.Size = new Size(112, 15);
            lblQuetMa.TabIndex = 10;
            lblQuetMa.Text = "Nhập hoặc quét mã";
            // 
            // lblTitleInfo
            // 
            lblTitleInfo.AutoSize = true;
            lblTitleInfo.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTitleInfo.Location = new Point(22, 9);
            lblTitleInfo.Name = "lblTitleInfo";
            lblTitleInfo.Size = new Size(133, 25);
            lblTitleInfo.TabIndex = 0;
            lblTitleInfo.Text = "Quét mã hàng";
            // 
            // pnlMainWrapper
            // 
            pnlMainWrapper.BackColor = Color.FromArgb(249, 250, 251);
            pnlMainWrapper.Controls.Add(dgvGioHang);
            pnlMainWrapper.Controls.Add(pnlSummary);
            pnlMainWrapper.Dock = DockStyle.Fill;
            pnlMainWrapper.Location = new Point(350, 0);
            pnlMainWrapper.Name = "pnlMainWrapper";
            pnlMainWrapper.Padding = new Padding(18, 19, 18, 19);
            pnlMainWrapper.Size = new Size(564, 638);
            pnlMainWrapper.TabIndex = 1;
            // 
            // dgvGioHang
            // 
            dgvGioHang.Dock = DockStyle.Fill;
            dgvGioHang.Location = new Point(18, 131);
            dgvGioHang.Name = "dgvGioHang";
            dgvGioHang.Size = new Size(528, 488);
            dgvGioHang.TabIndex = 1;
            // 
            // pnlSummary
            // 
            pnlSummary.BackColor = Color.White;
            pnlSummary.Controls.Add(lblTongTien);
            pnlSummary.Controls.Add(lblLabelTong);
            pnlSummary.Dock = DockStyle.Top;
            pnlSummary.Location = new Point(18, 19);
            pnlSummary.Name = "pnlSummary";
            pnlSummary.Size = new Size(528, 112);
            pnlSummary.TabIndex = 0;
            // 
            // lblTongTien
            // 
            lblTongTien.AutoSize = true;
            lblTongTien.Font = new Font("Segoe UI", 32F, FontStyle.Bold);
            lblTongTien.ForeColor = Color.FromArgb(17, 24, 39);
            lblTongTien.Location = new Point(13, 33);
            lblTongTien.Name = "lblTongTien";
            lblTongTien.Size = new Size(157, 59);
            lblTongTien.TabIndex = 1;
            lblTongTien.Text = "0 VNĐ";
            // 
            // lblLabelTong
            // 
            lblLabelTong.AutoSize = true;
            lblLabelTong.ForeColor = Color.DimGray;
            lblLabelTong.Location = new Point(20, 17);
            lblLabelTong.Name = "lblLabelTong";
            lblLabelTong.Size = new Size(117, 15);
            lblLabelTong.TabIndex = 0;
            lblLabelTong.Text = "TỔNG THANH TOÁN";
            // 
            // FormHoaDon
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(249, 250, 251);
            ClientSize = new Size(914, 638);
            Controls.Add(pnlMainWrapper);
            Controls.Add(pnlLeft);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FormHoaDon";
            Text = "Hóa đơn bán hàng";
            pnlLeft.ResumeLayout(false);
            pnlLeft.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picMaVach).EndInit();
            pnlMainWrapper.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvGioHang).EndInit();
            pnlSummary.ResumeLayout(false);
            pnlSummary.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlLeft;
        private System.Windows.Forms.Label lblTitleInfo;
        private System.Windows.Forms.Label lblQuetMa;
        private System.Windows.Forms.Button btnThemManual;
        private System.Windows.Forms.TextBox txtIMEI;
        private System.Windows.Forms.PictureBox picMaVach;
        private System.Windows.Forms.Button btnChonAnh;
        private System.Windows.Forms.Button btnQuetAnh;
        private System.Windows.Forms.Label lblThongBao;
        private System.Windows.Forms.DataGridView dgvGioHang;
        private System.Windows.Forms.TextBox txtDiaChiKH;
        private System.Windows.Forms.Label lblDiaChiKH;
        private System.Windows.Forms.TextBox txtHoTenKH;
        private System.Windows.Forms.Label lblHoTenKH;
        private System.Windows.Forms.TextBox txtSDTKH;
        private System.Windows.Forms.Label lblSDTKH;
        private System.Windows.Forms.Label lblThongTinKH;
        private System.Windows.Forms.Button btnThanhToan;
        private System.Windows.Forms.Label lblTongTien;
        private System.Windows.Forms.Panel pnlMainWrapper;
        private System.Windows.Forms.Panel pnlSummary;
        private System.Windows.Forms.Label lblLabelTong;
        private Button btnHuyHoaDon;
    }
}