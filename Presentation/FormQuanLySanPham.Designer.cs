namespace Presentation
{
    partial class FormQuanLySanPham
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
            this.pnlInput = new System.Windows.Forms.Panel();
            this.lblThongBao = new System.Windows.Forms.Label();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnThem = new System.Windows.Forms.Button();

            // Các TextBox và Label cũ
            this.txtTrangThai = new System.Windows.Forms.TextBox(); this.lblTrangThai = new System.Windows.Forms.Label();
            this.txtTonKho = new System.Windows.Forms.TextBox(); this.lblTonKho = new System.Windows.Forms.Label();
            this.numGiaBan = new System.Windows.Forms.NumericUpDown(); this.lblGiaBan = new System.Windows.Forms.Label();
            this.cboDanhMuc = new System.Windows.Forms.ComboBox(); this.lblDanhMuc = new System.Windows.Forms.Label();
            this.cboThuongHieu = new System.Windows.Forms.ComboBox(); this.lblThuongHieu = new System.Windows.Forms.Label();
            this.txtTenSP = new System.Windows.Forms.TextBox(); this.lblTenSP = new System.Windows.Forms.Label();
            this.txtMaSP = new System.Windows.Forms.TextBox(); this.lblMaSP = new System.Windows.Forms.Label();
            this.lblThongTin = new System.Windows.Forms.Label();

            // MỚI: ComboBox Nhà Cung Cấp
            this.cboNhaCungCap = new System.Windows.Forms.ComboBox();
            this.lblNhaCungCap = new System.Windows.Forms.Label();

            this.pnlGridWrapper = new System.Windows.Forms.Panel();
            this.pnlTopRight = new System.Windows.Forms.Panel();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.btnTimKiem = new System.Windows.Forms.Button();
            this.lblTitleGrid = new System.Windows.Forms.Label();
            this.dgvSanPham = new System.Windows.Forms.DataGridView();

            this.pnlInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numGiaBan)).BeginInit();
            this.pnlGridWrapper.SuspendLayout();
            this.pnlTopRight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSanPham)).BeginInit();
            this.SuspendLayout();

            // pnlInput
            this.pnlInput.BackColor = System.Drawing.Color.White;
            this.pnlInput.Controls.Add(this.lblThongBao);
            this.pnlInput.Controls.Add(this.btnLamMoi); this.pnlInput.Controls.Add(this.btnXoa); this.pnlInput.Controls.Add(this.btnSua); this.pnlInput.Controls.Add(this.btnThem);
            this.pnlInput.Controls.Add(this.txtTrangThai); this.pnlInput.Controls.Add(this.lblTrangThai);
            this.pnlInput.Controls.Add(this.txtTonKho); this.pnlInput.Controls.Add(this.lblTonKho);
            this.pnlInput.Controls.Add(this.numGiaBan); this.pnlInput.Controls.Add(this.lblGiaBan);
            this.pnlInput.Controls.Add(this.cboNhaCungCap); this.pnlInput.Controls.Add(this.lblNhaCungCap); // Add NCC
            this.pnlInput.Controls.Add(this.cboDanhMuc); this.pnlInput.Controls.Add(this.lblDanhMuc);
            this.pnlInput.Controls.Add(this.cboThuongHieu); this.pnlInput.Controls.Add(this.lblThuongHieu);
            this.pnlInput.Controls.Add(this.txtTenSP); this.pnlInput.Controls.Add(this.lblTenSP);
            this.pnlInput.Controls.Add(this.txtMaSP); this.pnlInput.Controls.Add(this.lblMaSP);
            this.pnlInput.Controls.Add(this.lblThongTin);
            this.pnlInput.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlInput.Location = new System.Drawing.Point(0, 0);
            this.pnlInput.Size = new System.Drawing.Size(350, 700);

            // Toạ độ các control (Tối ưu lại khoảng cách để nhét thêm NCC)
            this.lblThongTin.AutoSize = true; this.lblThongTin.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold); this.lblThongTin.Location = new System.Drawing.Point(22, 19); this.lblThongTin.Text = "Thông tin chi tiết";

            this.lblMaSP.Location = new System.Drawing.Point(23, 60); this.lblMaSP.Text = "Mã sản phẩm:";
            this.txtMaSP.Location = new System.Drawing.Point(26, 80); this.txtMaSP.Size = new System.Drawing.Size(298, 25); this.txtMaSP.ReadOnly = true;

            this.lblTenSP.Location = new System.Drawing.Point(23, 115); this.lblTenSP.Text = "Tên sản phẩm:";
            this.txtTenSP.Location = new System.Drawing.Point(26, 135); this.txtTenSP.Size = new System.Drawing.Size(298, 25);

            this.lblThuongHieu.Location = new System.Drawing.Point(23, 170); this.lblThuongHieu.Text = "Thương hiệu:";
            this.cboThuongHieu.Location = new System.Drawing.Point(26, 190); this.cboThuongHieu.Size = new System.Drawing.Size(298, 25);

            this.lblDanhMuc.Location = new System.Drawing.Point(23, 225); this.lblDanhMuc.Text = "Danh mục:";
            this.cboDanhMuc.Location = new System.Drawing.Point(26, 245); this.cboDanhMuc.Size = new System.Drawing.Size(298, 25);

            // Tọa độ MỚI cho Nhà Cung Cấp
            this.lblNhaCungCap.Location = new System.Drawing.Point(23, 280); this.lblNhaCungCap.Text = "Nhà cung cấp:"; this.lblNhaCungCap.ForeColor = System.Drawing.Color.DimGray;
            this.cboNhaCungCap.Location = new System.Drawing.Point(26, 300); this.cboNhaCungCap.Size = new System.Drawing.Size(298, 25); this.cboNhaCungCap.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.lblGiaBan.Location = new System.Drawing.Point(23, 335); this.lblGiaBan.Text = "Giá bán:";
            this.numGiaBan.Location = new System.Drawing.Point(26, 355); this.numGiaBan.Size = new System.Drawing.Size(298, 25); this.numGiaBan.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 }); this.numGiaBan.Increment = new decimal(new int[] { 100000, 0, 0, 0 });

            this.lblTonKho.Location = new System.Drawing.Point(23, 390); this.lblTonKho.Text = "Tồn kho:";
            this.txtTonKho.Location = new System.Drawing.Point(26, 410); this.txtTonKho.Size = new System.Drawing.Size(140, 25); this.txtTonKho.ReadOnly = true;

            this.lblTrangThai.Location = new System.Drawing.Point(180, 390); this.lblTrangThai.Text = "Trạng thái:";
            this.txtTrangThai.Location = new System.Drawing.Point(184, 410); this.txtTrangThai.Size = new System.Drawing.Size(140, 25); this.txtTrangThai.ReadOnly = true;

            // Buttons
            this.btnThem.Location = new System.Drawing.Point(26, 460); this.btnThem.Size = new System.Drawing.Size(140, 39); this.btnThem.Text = "THÊM MỚI";
            this.btnSua.Location = new System.Drawing.Point(184, 460); this.btnSua.Size = new System.Drawing.Size(140, 39); this.btnSua.Text = "CẬP NHẬT";
            this.btnXoa.Location = new System.Drawing.Point(26, 510); this.btnXoa.Size = new System.Drawing.Size(140, 39); this.btnXoa.Text = "XÓA / NGỪNG";
            this.btnLamMoi.Location = new System.Drawing.Point(184, 510); this.btnLamMoi.Size = new System.Drawing.Size(140, 39); this.btnLamMoi.Text = "LÀM MỚI";

            this.lblThongBao.Location = new System.Drawing.Point(26, 560); this.lblThongBao.Size = new System.Drawing.Size(298, 38); this.lblThongBao.ForeColor = System.Drawing.Color.Red;

            // pnlGridWrapper
            this.pnlGridWrapper.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.pnlGridWrapper.Controls.Add(this.dgvSanPham);
            this.pnlGridWrapper.Controls.Add(this.pnlTopRight);
            this.pnlGridWrapper.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGridWrapper.Location = new System.Drawing.Point(350, 0);
            this.pnlGridWrapper.Padding = new System.Windows.Forms.Padding(20);
            this.pnlGridWrapper.Size = new System.Drawing.Size(650, 700);

            // pnlTopRight (Thanh tìm kiếm mới)
            this.pnlTopRight.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopRight.Height = 60;
            this.lblTitleGrid.AutoSize = true; this.lblTitleGrid.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold); this.lblTitleGrid.Location = new System.Drawing.Point(0, 10); this.lblTitleGrid.Text = "Danh sách Sản phẩm";
            this.txtTimKiem.Anchor = System.Windows.Forms.AnchorStyles.Right; this.txtTimKiem.Location = new System.Drawing.Point(310, 10); this.txtTimKiem.Size = new System.Drawing.Size(200, 27);
            this.btnTimKiem.Anchor = System.Windows.Forms.AnchorStyles.Right; this.btnTimKiem.Location = new System.Drawing.Point(520, 10); this.btnTimKiem.Size = new System.Drawing.Size(90, 32); this.btnTimKiem.Text = "TÌM";
            this.pnlTopRight.Controls.Add(this.lblTitleGrid); this.pnlTopRight.Controls.Add(this.txtTimKiem); this.pnlTopRight.Controls.Add(this.btnTimKiem);

            // dgvSanPham
            this.dgvSanPham.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSanPham.Location = new System.Drawing.Point(20, 80);

            // FormQuanLySanPham
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 700);
            this.Controls.Add(this.pnlGridWrapper);
            this.Controls.Add(this.pnlInput);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;

            this.pnlInput.ResumeLayout(false); this.pnlInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numGiaBan)).EndInit();
            this.pnlGridWrapper.ResumeLayout(false);
            this.pnlTopRight.ResumeLayout(false); this.pnlTopRight.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSanPham)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlInput;
        private System.Windows.Forms.Label lblThongTin;
        private System.Windows.Forms.Label lblMaSP;
        private System.Windows.Forms.TextBox txtTenSP;
        private System.Windows.Forms.Label lblTenSP;
        private System.Windows.Forms.TextBox txtMaSP;
        private System.Windows.Forms.Label lblThuongHieu;
        private System.Windows.Forms.NumericUpDown numGiaBan;
        private System.Windows.Forms.Label lblGiaBan;
        private System.Windows.Forms.Label lblTonKho;
        private System.Windows.Forms.TextBox txtTonKho;
        private System.Windows.Forms.TextBox txtTrangThai;
        private System.Windows.Forms.Label lblTrangThai;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Label lblThongBao;
        private System.Windows.Forms.ComboBox cboThuongHieu;
        private System.Windows.Forms.ComboBox cboDanhMuc;
        private System.Windows.Forms.Label lblDanhMuc;

        // Controls mới thêm
        private System.Windows.Forms.ComboBox cboNhaCungCap;
        private System.Windows.Forms.Label lblNhaCungCap;
        private System.Windows.Forms.Panel pnlTopRight;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.Label lblTitleGrid;

        private System.Windows.Forms.Panel pnlGridWrapper;
        private System.Windows.Forms.DataGridView dgvSanPham;
    }
}