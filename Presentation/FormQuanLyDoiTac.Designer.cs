namespace Presentation
{
    partial class FormQuanLyDoiTac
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
            lblThongBao = new Label();
            btnLamMoi = new Button();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            txtDiaChiEmail = new TextBox();
            lblDiaChiEmail = new Label();
            txtSdt = new TextBox();
            lblSdt = new Label();
            txtTen = new TextBox();
            lblTen = new Label();
            cboLoaiDoiTac = new ComboBox();
            lblLoaiDoiTac = new Label();
            lblTitleInput = new Label();
            pnlRight = new Panel();
            dgvDanhSach = new DataGridView();
            pnlTopRight = new Panel();
            lblTitleGrid = new Label();
            txtTimKiem = new TextBox();
            btnTimKiem = new Button();
            pnlLeft.SuspendLayout();
            pnlRight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDanhSach).BeginInit();
            pnlTopRight.SuspendLayout();
            SuspendLayout();
            // 
            // pnlLeft
            // 
            pnlLeft.BackColor = Color.White;
            pnlLeft.Controls.Add(lblThongBao);
            pnlLeft.Controls.Add(btnLamMoi);
            pnlLeft.Controls.Add(btnThem);
            pnlLeft.Controls.Add(btnSua);
            pnlLeft.Controls.Add(btnXoa);
            pnlLeft.Controls.Add(txtDiaChiEmail);
            pnlLeft.Controls.Add(lblDiaChiEmail);
            pnlLeft.Controls.Add(txtSdt);
            pnlLeft.Controls.Add(lblSdt);
            pnlLeft.Controls.Add(txtTen);
            pnlLeft.Controls.Add(lblTen);
            pnlLeft.Controls.Add(cboLoaiDoiTac);
            pnlLeft.Controls.Add(lblLoaiDoiTac);
            pnlLeft.Controls.Add(lblTitleInput);
            pnlLeft.Dock = DockStyle.Left;
            pnlLeft.Location = new Point(0, 0);
            pnlLeft.Margin = new Padding(3, 2, 3, 2);
            pnlLeft.Name = "pnlLeft";
            pnlLeft.Size = new Size(306, 510);
            pnlLeft.TabIndex = 0;
            // 
            // lblThongBao
            // 
            lblThongBao.ForeColor = Color.Red;
            lblThongBao.Location = new Point(22, 362);
            lblThongBao.Name = "lblThongBao";
            lblThongBao.Size = new Size(262, 22);
            lblThongBao.TabIndex = 0;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Location = new Point(162, 317);
            btnLamMoi.Margin = new Padding(3, 2, 3, 2);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(122, 32);
            btnLamMoi.TabIndex = 1;
            btnLamMoi.Text = "LÀM MỚI";
            // 
            // btnThem
            // 
            btnThem.Location = new Point(22, 270);
            btnThem.Margin = new Padding(3, 2, 3, 2);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(122, 32);
            btnThem.TabIndex = 2;
            btnThem.Text = "THÊM MỚI";
            // 
            // btnSua
            // 
            btnSua.Location = new Point(162, 270);
            btnSua.Margin = new Padding(3, 2, 3, 2);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(122, 32);
            btnSua.TabIndex = 3;
            btnSua.Text = "CẬP NHẬT";
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(22, 317);
            btnXoa.Margin = new Padding(3, 2, 3, 2);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(122, 32);
            btnXoa.TabIndex = 4;
            btnXoa.Text = "XÓA BỎ";
            // 
            // txtDiaChiEmail
            // 
            txtDiaChiEmail.Location = new Point(22, 236);
            txtDiaChiEmail.Margin = new Padding(3, 2, 3, 2);
            txtDiaChiEmail.Name = "txtDiaChiEmail";
            txtDiaChiEmail.Size = new Size(263, 23);
            txtDiaChiEmail.TabIndex = 5;
            // 
            // lblDiaChiEmail
            // 
            lblDiaChiEmail.AutoSize = true;
            lblDiaChiEmail.Location = new Point(22, 218);
            lblDiaChiEmail.Name = "lblDiaChiEmail";
            lblDiaChiEmail.Size = new Size(43, 15);
            lblDiaChiEmail.TabIndex = 6;
            lblDiaChiEmail.Text = "Địa chỉ";
            // 
            // txtSdt
            // 
            txtSdt.Location = new Point(22, 184);
            txtSdt.Margin = new Padding(3, 2, 3, 2);
            txtSdt.Name = "txtSdt";
            txtSdt.Size = new Size(263, 23);
            txtSdt.TabIndex = 7;
            // 
            // lblSdt
            // 
            lblSdt.AutoSize = true;
            lblSdt.Location = new Point(22, 165);
            lblSdt.Name = "lblSdt";
            lblSdt.Size = new Size(76, 15);
            lblSdt.TabIndex = 8;
            lblSdt.Text = "Số điện thoại";
            // 
            // txtTen
            // 
            txtTen.Location = new Point(22, 131);
            txtTen.Margin = new Padding(3, 2, 3, 2);
            txtTen.Name = "txtTen";
            txtTen.Size = new Size(263, 23);
            txtTen.TabIndex = 9;
            // 
            // lblTen
            // 
            lblTen.AutoSize = true;
            lblTen.Location = new Point(22, 112);
            lblTen.Name = "lblTen";
            lblTen.Size = new Size(58, 15);
            lblTen.TabIndex = 10;
            lblTen.Text = "Họ và tên";
            // 
            // cboLoaiDoiTac
            // 
            cboLoaiDoiTac.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoaiDoiTac.Items.AddRange(new object[] { "Khách Hàng", "Nhà Cung Cấp" });
            cboLoaiDoiTac.Location = new Point(22, 79);
            cboLoaiDoiTac.Margin = new Padding(3, 2, 3, 2);
            cboLoaiDoiTac.Name = "cboLoaiDoiTac";
            cboLoaiDoiTac.Size = new Size(263, 23);
            cboLoaiDoiTac.TabIndex = 11;
            // 
            // lblLoaiDoiTac
            // 
            lblLoaiDoiTac.AutoSize = true;
            lblLoaiDoiTac.Location = new Point(22, 60);
            lblLoaiDoiTac.Name = "lblLoaiDoiTac";
            lblLoaiDoiTac.Size = new Size(87, 15);
            lblLoaiDoiTac.TabIndex = 12;
            lblLoaiDoiTac.Text = "Quản lý đối tác";
            // 
            // lblTitleInput
            // 
            lblTitleInput.AutoSize = true;
            lblTitleInput.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitleInput.Location = new Point(19, 15);
            lblTitleInput.Name = "lblTitleInput";
            lblTitleInput.Size = new Size(163, 25);
            lblTitleInput.TabIndex = 0;
            lblTitleInput.Text = "Thông tin chi tiết";
            // 
            // pnlRight
            // 
            pnlRight.BackColor = Color.FromArgb(249, 250, 251);
            pnlRight.Controls.Add(dgvDanhSach);
            pnlRight.Controls.Add(pnlTopRight);
            pnlRight.Dock = DockStyle.Fill;
            pnlRight.Location = new Point(306, 0);
            pnlRight.Margin = new Padding(3, 2, 3, 2);
            pnlRight.Name = "pnlRight";
            pnlRight.Padding = new Padding(18, 15, 18, 15);
            pnlRight.Size = new Size(569, 510);
            pnlRight.TabIndex = 0;
            // 
            // dgvDanhSach
            // 
            dgvDanhSach.Dock = DockStyle.Fill;
            dgvDanhSach.Location = new Point(18, 60);
            dgvDanhSach.Margin = new Padding(3, 2, 3, 2);
            dgvDanhSach.Name = "dgvDanhSach";
            dgvDanhSach.Size = new Size(533, 435);
            dgvDanhSach.TabIndex = 0;
            // 
            // pnlTopRight
            // 
            pnlTopRight.Controls.Add(lblTitleGrid);
            pnlTopRight.Controls.Add(txtTimKiem);
            pnlTopRight.Controls.Add(btnTimKiem);
            pnlTopRight.Dock = DockStyle.Top;
            pnlTopRight.Location = new Point(18, 15);
            pnlTopRight.Margin = new Padding(3, 2, 3, 2);
            pnlTopRight.Name = "pnlTopRight";
            pnlTopRight.Size = new Size(533, 45);
            pnlTopRight.TabIndex = 1;
            // 
            // lblTitleGrid
            // 
            lblTitleGrid.AutoSize = true;
            lblTitleGrid.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitleGrid.Location = new Point(5, 8);
            lblTitleGrid.Name = "lblTitleGrid";
            lblTitleGrid.Size = new Size(210, 25);
            lblTitleGrid.TabIndex = 0;
            lblTitleGrid.Text = "Danh sách Khách hàng";
            // 
            // txtTimKiem
            // 
            txtTimKiem.Anchor = AnchorStyles.Right;
            txtTimKiem.Location = new Point(629, 8);
            txtTimKiem.Margin = new Padding(3, 2, 3, 2);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(176, 23);
            txtTimKiem.TabIndex = 1;
            // 
            // btnTimKiem
            // 
            btnTimKiem.Anchor = AnchorStyles.Right;
            btnTimKiem.Location = new Point(813, 8);
            btnTimKiem.Margin = new Padding(3, 2, 3, 2);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(79, 24);
            btnTimKiem.TabIndex = 2;
            btnTimKiem.Text = "TÌM";
            // 
            // FormQuanLyDoiTac
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(875, 510);
            Controls.Add(pnlRight);
            Controls.Add(pnlLeft);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(3, 2, 3, 2);
            Name = "FormQuanLyDoiTac";
            Text = "Quản lý Đối tác";
            pnlLeft.ResumeLayout(false);
            pnlLeft.PerformLayout();
            pnlRight.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDanhSach).EndInit();
            pnlTopRight.ResumeLayout(false);
            pnlTopRight.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlLeft;
        private System.Windows.Forms.Label lblTitleInput;
        private System.Windows.Forms.ComboBox cboLoaiDoiTac;
        private System.Windows.Forms.Label lblLoaiDoiTac;
        private System.Windows.Forms.Label lblTen;
        private System.Windows.Forms.TextBox txtTen;
        private System.Windows.Forms.Label lblSdt;
        private System.Windows.Forms.TextBox txtSdt;
        private System.Windows.Forms.Label lblDiaChiEmail;
        private System.Windows.Forms.TextBox txtDiaChiEmail;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Label lblThongBao;
        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.Panel pnlTopRight;
        private System.Windows.Forms.Label lblTitleGrid;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.DataGridView dgvDanhSach;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
    }
}