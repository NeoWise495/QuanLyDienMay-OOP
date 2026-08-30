namespace Presentation
{
    partial class FormQuanLyTaiKhoan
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
            pnlInput = new Panel();
            txtEmail = new TextBox();
            lblThongBao = new Label();
            btnLamMoi = new Button();
            btnResetPass = new Button();
            btnKhoa = new Button();
            btnThem = new Button();
            cboQuyen = new ComboBox();
            lblQuyen = new Label();
            txtSDT = new TextBox();
            lblSDT = new Label();
            txtHoTen = new TextBox();
            lblHoTen = new Label();
            txtMatKhau = new TextBox();
            lblMatKhau = new Label();
            txtTenDN = new TextBox();
            lblTenDN = new Label();
            lblThongTin = new Label();
            pnlGridWrapper = new Panel();
            dgvTaiKhoan = new DataGridView();
            lblEmail = new Label();
            pnlInput.SuspendLayout();
            pnlGridWrapper.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTaiKhoan).BeginInit();
            SuspendLayout();
            // 
            // pnlInput
            // 
            pnlInput.BackColor = Color.White;
            pnlInput.Controls.Add(lblEmail);
            pnlInput.Controls.Add(txtEmail);
            pnlInput.Controls.Add(lblThongBao);
            pnlInput.Controls.Add(btnLamMoi);
            pnlInput.Controls.Add(btnResetPass);
            pnlInput.Controls.Add(btnKhoa);
            pnlInput.Controls.Add(btnThem);
            pnlInput.Controls.Add(cboQuyen);
            pnlInput.Controls.Add(lblQuyen);
            pnlInput.Controls.Add(txtSDT);
            pnlInput.Controls.Add(lblSDT);
            pnlInput.Controls.Add(txtHoTen);
            pnlInput.Controls.Add(lblHoTen);
            pnlInput.Controls.Add(txtMatKhau);
            pnlInput.Controls.Add(lblMatKhau);
            pnlInput.Controls.Add(txtTenDN);
            pnlInput.Controls.Add(lblTenDN);
            pnlInput.Controls.Add(lblThongTin);
            pnlInput.Dock = DockStyle.Left;
            pnlInput.Location = new Point(0, 0);
            pnlInput.Name = "pnlInput";
            pnlInput.Size = new Size(350, 638);
            pnlInput.TabIndex = 0;
            // 
            // txtEmail
            // 
            txtEmail.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtEmail.Location = new Point(26, 262);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(298, 23);
            txtEmail.TabIndex = 18;
            // 
            // lblThongBao
            // 
            lblThongBao.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblThongBao.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblThongBao.ForeColor = Color.Red;
            lblThongBao.Location = new Point(26, 529);
            lblThongBao.Name = "lblThongBao";
            lblThongBao.Size = new Size(298, 38);
            lblThongBao.TabIndex = 17;
            lblThongBao.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Location = new Point(184, 483);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(140, 39);
            btnLamMoi.TabIndex = 16;
            btnLamMoi.Text = "LÀM MỚI";
            btnLamMoi.UseVisualStyleBackColor = true;
            // 
            // btnResetPass
            // 
            btnResetPass.Location = new Point(184, 431);
            btnResetPass.Name = "btnResetPass";
            btnResetPass.Size = new Size(140, 39);
            btnResetPass.TabIndex = 15;
            btnResetPass.Text = "RESET MẬT KHẨU";
            btnResetPass.UseVisualStyleBackColor = true;
            // 
            // btnKhoa
            // 
            btnKhoa.Location = new Point(26, 483);
            btnKhoa.Name = "btnKhoa";
            btnKhoa.Size = new Size(140, 39);
            btnKhoa.TabIndex = 14;
            btnKhoa.Text = "KHÓA / MỞ";
            btnKhoa.UseVisualStyleBackColor = true;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(26, 431);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(140, 39);
            btnThem.TabIndex = 13;
            btnThem.Text = "THÊM MỚI";
            btnThem.UseVisualStyleBackColor = true;
            // 
            // cboQuyen
            // 
            cboQuyen.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cboQuyen.DropDownStyle = ComboBoxStyle.DropDownList;
            cboQuyen.FormattingEnabled = true;
            cboQuyen.Items.AddRange(new object[] { "Admin", "Nhân viên" });
            cboQuyen.Location = new Point(26, 375);
            cboQuyen.Name = "cboQuyen";
            cboQuyen.Size = new Size(298, 23);
            cboQuyen.TabIndex = 10;
            // 
            // lblQuyen
            // 
            lblQuyen.AutoSize = true;
            lblQuyen.Font = new Font("Segoe UI", 9F);
            lblQuyen.ForeColor = Color.DimGray;
            lblQuyen.Location = new Point(23, 352);
            lblQuyen.Name = "lblQuyen";
            lblQuyen.Size = new Size(93, 15);
            lblQuyen.TabIndex = 9;
            lblQuyen.Text = "Cấp quyền User:";
            // 
            // txtSDT
            // 
            txtSDT.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSDT.Location = new Point(26, 319);
            txtSDT.Name = "txtSDT";
            txtSDT.Size = new Size(298, 23);
            txtSDT.TabIndex = 8;
            // 
            // lblSDT
            // 
            lblSDT.AutoSize = true;
            lblSDT.Font = new Font("Segoe UI", 9F);
            lblSDT.ForeColor = Color.DimGray;
            lblSDT.Location = new Point(23, 295);
            lblSDT.Name = "lblSDT";
            lblSDT.Size = new Size(79, 15);
            lblSDT.TabIndex = 7;
            lblSDT.Text = "Số điện thoại:";
            // 
            // txtHoTen
            // 
            txtHoTen.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtHoTen.Location = new Point(26, 206);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(298, 23);
            txtHoTen.TabIndex = 6;
            // 
            // lblHoTen
            // 
            lblHoTen.AutoSize = true;
            lblHoTen.Font = new Font("Segoe UI", 9F);
            lblHoTen.ForeColor = Color.DimGray;
            lblHoTen.Location = new Point(23, 183);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Size = new Size(46, 15);
            lblHoTen.TabIndex = 5;
            lblHoTen.Text = "Họ tên:";
            // 
            // txtMatKhau
            // 
            txtMatKhau.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtMatKhau.Location = new Point(26, 150);
            txtMatKhau.Name = "txtMatKhau";
            txtMatKhau.PasswordChar = '•';
            txtMatKhau.Size = new Size(298, 23);
            txtMatKhau.TabIndex = 4;
            // 
            // lblMatKhau
            // 
            lblMatKhau.AutoSize = true;
            lblMatKhau.Font = new Font("Segoe UI", 9F);
            lblMatKhau.ForeColor = Color.DimGray;
            lblMatKhau.Location = new Point(23, 127);
            lblMatKhau.Name = "lblMatKhau";
            lblMatKhau.Size = new Size(60, 15);
            lblMatKhau.TabIndex = 3;
            lblMatKhau.Text = "Mật khẩu:";
            // 
            // txtTenDN
            // 
            txtTenDN.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtTenDN.Location = new Point(26, 94);
            txtTenDN.Name = "txtTenDN";
            txtTenDN.Size = new Size(298, 23);
            txtTenDN.TabIndex = 2;
            // 
            // lblTenDN
            // 
            lblTenDN.AutoSize = true;
            lblTenDN.Font = new Font("Segoe UI", 9F);
            lblTenDN.ForeColor = Color.DimGray;
            lblTenDN.Location = new Point(23, 70);
            lblTenDN.Name = "lblTenDN";
            lblTenDN.Size = new Size(88, 15);
            lblTenDN.TabIndex = 1;
            lblTenDN.Text = "Tên đăng nhập:";
            // 
            // lblThongTin
            // 
            lblThongTin.AutoSize = true;
            lblThongTin.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblThongTin.Location = new Point(22, 19);
            lblThongTin.Name = "lblThongTin";
            lblThongTin.Size = new Size(187, 25);
            lblThongTin.TabIndex = 0;
            lblThongTin.Text = "Thông tin tài khoản";
            // 
            // pnlGridWrapper
            // 
            pnlGridWrapper.BackColor = Color.FromArgb(249, 250, 251);
            pnlGridWrapper.Controls.Add(dgvTaiKhoan);
            pnlGridWrapper.Dock = DockStyle.Fill;
            pnlGridWrapper.Location = new Point(350, 0);
            pnlGridWrapper.Name = "pnlGridWrapper";
            pnlGridWrapper.Padding = new Padding(18, 19, 18, 19);
            pnlGridWrapper.Size = new Size(564, 638);
            pnlGridWrapper.TabIndex = 1;
            // 
            // dgvTaiKhoan
            // 
            dgvTaiKhoan.Dock = DockStyle.Fill;
            dgvTaiKhoan.Location = new Point(18, 19);
            dgvTaiKhoan.Name = "dgvTaiKhoan";
            dgvTaiKhoan.Size = new Size(528, 600);
            dgvTaiKhoan.TabIndex = 0;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 9F);
            lblEmail.ForeColor = Color.DimGray;
            lblEmail.Location = new Point(23, 239);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(39, 15);
            lblEmail.TabIndex = 19;
            lblEmail.Text = "Email:";
            // 
            // FormQuanLyTaiKhoan
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(914, 638);
            Controls.Add(pnlGridWrapper);
            Controls.Add(pnlInput);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FormQuanLyTaiKhoan";
            Text = "Quản lý tài khoản";
            pnlInput.ResumeLayout(false);
            pnlInput.PerformLayout();
            pnlGridWrapper.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTaiKhoan).EndInit();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlInput;
        private System.Windows.Forms.Label lblThongTin;
        private System.Windows.Forms.TextBox txtTenDN;
        private System.Windows.Forms.Label lblTenDN;
        private System.Windows.Forms.TextBox txtMatKhau;
        private System.Windows.Forms.Label lblMatKhau;
        private System.Windows.Forms.TextBox txtHoTen;
        private System.Windows.Forms.Label lblHoTen;
        private System.Windows.Forms.TextBox txtSDT;
        private System.Windows.Forms.Label lblSDT;
        private System.Windows.Forms.ComboBox cboQuyen;
        private System.Windows.Forms.Label lblQuyen;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Button btnResetPass;
        private System.Windows.Forms.Button btnKhoa;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Label lblThongBao;
        private System.Windows.Forms.Panel pnlGridWrapper;
        private System.Windows.Forms.DataGridView dgvTaiKhoan;
        private TextBox txtEmail;
        private Label lblEmail;
    }
}