namespace Presentation
{
    partial class FormBaoHanh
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
            pnlTop = new Panel();
            btnLamMoi = new Button();
            btnTiepNhanMoi = new Button();
            lblTitle = new Label();
            pnlCustomerInfo = new Panel();
            lblMaKH = new Label();
            lblTenKH = new Label();
            lblSdtKH = new Label();
            dgvDanhSachPhieu = new DataGridView();
            lblInfoTitle = new Label();
            pnlTop.SuspendLayout();
            pnlCustomerInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDanhSachPhieu).BeginInit();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.BackColor = Color.White;
            pnlTop.Controls.Add(btnLamMoi);
            pnlTop.Controls.Add(btnTiepNhanMoi);
            pnlTop.Controls.Add(lblTitle);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(914, 65);
            pnlTop.TabIndex = 0;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLamMoi.Location = new Point(600, 15);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(120, 35);
            btnLamMoi.TabIndex = 2;
            btnLamMoi.Text = "LÀM MỚI";
            // 
            // btnTiepNhanMoi
            // 
            btnTiepNhanMoi.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnTiepNhanMoi.Location = new Point(735, 15);
            btnTiepNhanMoi.Name = "btnTiepNhanMoi";
            btnTiepNhanMoi.Size = new Size(155, 35);
            btnTiepNhanMoi.TabIndex = 1;
            btnTiepNhanMoi.Text = "+ TIẾP NHẬN MỚI";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.Location = new Point(22, 16);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(221, 30);
            lblTitle.TabIndex = 3;
            lblTitle.Text = "Danh sách bảo hành";
            // 
            // pnlCustomerInfo
            // 
            pnlCustomerInfo.BackColor = Color.FromArgb(243, 244, 246);
            pnlCustomerInfo.BorderStyle = BorderStyle.FixedSingle;
            pnlCustomerInfo.Controls.Add(lblMaKH);
            pnlCustomerInfo.Controls.Add(lblInfoTitle);
            pnlCustomerInfo.Controls.Add(lblTenKH);
            pnlCustomerInfo.Controls.Add(lblSdtKH);
            pnlCustomerInfo.Dock = DockStyle.Top;
            pnlCustomerInfo.Location = new Point(0, 65);
            pnlCustomerInfo.Name = "pnlCustomerInfo";
            pnlCustomerInfo.Size = new Size(914, 75);
            pnlCustomerInfo.TabIndex = 1;
            // 
            // lblMaKH
            // 
            lblMaKH.AutoSize = true;
            lblMaKH.Font = new Font("Segoe UI", 10F);
            lblMaKH.Location = new Point(24, 40);
            lblMaKH.Name = "lblMaKH";
            lblMaKH.Size = new Size(70, 19);
            lblMaKH.TabIndex = 1;
            lblMaKH.Text = "Mã KH: --";
            // 
            // lblTenKH
            // 
            lblTenKH.AutoSize = true;
            lblTenKH.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTenKH.Location = new Point(180, 40);
            lblTenKH.Name = "lblTenKH";
            lblTenKH.Size = new Size(132, 19);
            lblTenKH.TabIndex = 2;
            lblTenKH.Text = "Tên khách hàng: --";
            // 
            // lblSdtKH
            // 
            lblSdtKH.AutoSize = true;
            lblSdtKH.Font = new Font("Segoe UI", 10F);
            lblSdtKH.Location = new Point(520, 40);
            lblSdtKH.Name = "lblSdtKH";
            lblSdtKH.Size = new Size(108, 19);
            lblSdtKH.TabIndex = 3;
            lblSdtKH.Text = "Số điện thoại: --";
            // 
            // dgvDanhSachPhieu
            // 
            dgvDanhSachPhieu.Dock = DockStyle.Fill;
            dgvDanhSachPhieu.Location = new Point(0, 140);
            dgvDanhSachPhieu.Name = "dgvDanhSachPhieu";
            dgvDanhSachPhieu.Size = new Size(914, 498);
            dgvDanhSachPhieu.TabIndex = 2;
            // 
            // lblInfoTitle
            // 
            lblInfoTitle.AutoSize = true;
            lblInfoTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblInfoTitle.Location = new Point(24, 8);
            lblInfoTitle.Name = "lblInfoTitle";
            lblInfoTitle.Size = new Size(208, 21);
            lblInfoTitle.TabIndex = 3;
            lblInfoTitle.Text = "THÔNG TIN KHÁCH HÀNG";
            // 
            // FormBaoHanh
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(249, 250, 251);
            ClientSize = new Size(914, 638);
            Controls.Add(dgvDanhSachPhieu);
            Controls.Add(pnlCustomerInfo);
            Controls.Add(pnlTop);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FormBaoHanh";
            Text = "Quản lý bảo hành";
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            pnlCustomerInfo.ResumeLayout(false);
            pnlCustomerInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDanhSachPhieu).EndInit();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnTiepNhanMoi;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Panel pnlCustomerInfo;
        private System.Windows.Forms.Label lblMaKH;
        private System.Windows.Forms.Label lblTenKH;
        private System.Windows.Forms.Label lblSdtKH;
        private System.Windows.Forms.DataGridView dgvDanhSachPhieu;
        private Label lblInfoTitle;
    }
}