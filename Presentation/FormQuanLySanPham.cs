using Application;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Presentation
{
    public partial class FormQuanLySanPham : Form
    {
        private readonly QuanLySanPhamUseCase _quanLyUseCase = new QuanLySanPhamUseCase();
        private SanPham _sanPhamHienTai = null;

        public FormQuanLySanPham()
        {
            InitializeComponent();

            UIHelper.FormatModernDataGrid(dgvSanPham);
            UIHelper.FormatWebTextBox(txtMaSP);
            UIHelper.FormatWebTextBox(txtTenSP);
            UIHelper.FormatWebComboBox(cboThuongHieu);
            UIHelper.FormatWebComboBox(cboDanhMuc);
            UIHelper.FormatWebComboBox(cboNhaCungCap);
            UIHelper.FormatWebTextBox(txtTonKho);
            UIHelper.FormatWebTextBox(txtTrangThai);
            UIHelper.FormatWebTextBox(txtTimKiem);

            UIHelper.FormatPrimaryButton(btnThem);
            UIHelper.FormatSuccessButton(btnSua);
            UIHelper.FormatDangerButton(btnXoa);
            UIHelper.FormatSecondaryButton(btnLamMoi);

            btnTimKiem.BackColor = Color.FromArgb(79, 70, 229);
            btnTimKiem.ForeColor = Color.White;
            btnTimKiem.FlatStyle = FlatStyle.Flat;
            btnTimKiem.FlatAppearance.BorderSize = 0;

            numGiaBan.Font = new Font("Segoe UI", 11F);

            KhoiTaoDuLieuComboBox();
            DangKySuKien();
            LoadDanhSachSanPham();

            txtMaSP.Text = _quanLyUseCase.taoMaSanPhamMoi();
        }

        private void KhoiTaoDuLieuComboBox()
        {
            cboThuongHieu.Items.AddRange(new string[] { "Sony", "Samsung", "Panasonic", "LG", "Daikin", "Toshiba", "Apple", "Dell" });
            cboDanhMuc.Items.AddRange(new string[] { "Tivi", "Máy lạnh", "Tủ lạnh", "Máy giặt", "Gia dụng", "Điện thoại", "Laptop" });

            cboThuongHieu.SelectedIndex = 0;
            cboDanhMuc.SelectedIndex = 0;

            // Đổ dữ liệu thật từ DB vào ComboBox Nhà Cung Cấp
            var danhSachNCC = _quanLyUseCase.layDanhSachNhaCungCap();
            cboNhaCungCap.DataSource = danhSachNCC;
            cboNhaCungCap.DisplayMember = "tenNCC"; 
            cboNhaCungCap.ValueMember = "maNCC";     
        }

        private void DangKySuKien()
        {
            btnThem.Click += BtnThem_Click;
            btnSua.Click += BtnSua_Click;
            btnXoa.Click += BtnXoa_Click;
            btnLamMoi.Click += BtnLamMoi_Click;
            btnTimKiem.Click += BtnTimKiem_Click;
            dgvSanPham.CellClick += DgvSanPham_CellClick;
        }

        // XỬ LÝ LƯỚI DỮ LIỆU & TÌM KIẾM
        private void LoadDanhSachSanPham(string keyword = "")
        {
            var danhSach = _quanLyUseCase.layDanhSachSanPham(keyword);

            dgvSanPham.DataSource = null;
            dgvSanPham.Rows.Clear();
            dgvSanPham.Columns.Clear();

            // Tự định nghĩa lại các cột để móc được tên Nhà Cung Cấp ra
            dgvSanPham.Columns.Add("MaSP", "Mã SP");
            dgvSanPham.Columns.Add("TenSP", "Tên Sản Phẩm");
            dgvSanPham.Columns.Add("DanhMuc", "Danh Mục");
            dgvSanPham.Columns.Add("GiaBan", "Giá Bán");
            dgvSanPham.Columns.Add("TonKho", "Tồn Kho");
            dgvSanPham.Columns.Add("TrangThai", "Trạng Thái");
            dgvSanPham.Columns.Add("NhaCungCap", "Nhà Cung Cấp");

            foreach (var sp in danhSach)
            {
                int rowIndex = dgvSanPham.Rows.Add(
                    sp.maSP,
                    sp.tenSP,
                    sp.danhMuc,
                    sp.giaBan.ToString("N0") + " đ",
                    sp.tonKho,
                    sp.trangThai.ToString(),
                    sp.nhaCungCap?.tenNCC ?? "Chưa rõ" 
                );
                // Giấu object gốc vào Tag để lát click dòng còn lấy lại được
                dgvSanPham.Rows[rowIndex].Tag = sp;
            }
        }

        private void BtnTimKiem_Click(object sender, EventArgs e)
        {
            LoadDanhSachSanPham(txtTimKiem.Text.Trim());
        }

        private void DgvSanPham_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvSanPham.Rows[e.RowIndex].Tag != null)
            {
                _sanPhamHienTai = (SanPham)dgvSanPham.Rows[e.RowIndex].Tag;

                txtMaSP.Text = _sanPhamHienTai.maSP;
                txtMaSP.ReadOnly = true;
                txtTenSP.Text = _sanPhamHienTai.tenSP;
                cboThuongHieu.Text = _sanPhamHienTai.thuongHieu;
                cboDanhMuc.Text = _sanPhamHienTai.danhMuc;
                numGiaBan.Value = _sanPhamHienTai.giaBan;
                txtTonKho.Text = _sanPhamHienTai.tonKho.ToString();
                txtTrangThai.Text = _sanPhamHienTai.trangThai.ToString();

                if (_sanPhamHienTai.maNCC != null)
                    cboNhaCungCap.SelectedValue = _sanPhamHienTai.maNCC;

                if (_sanPhamHienTai.trangThai == Domain.Enums.TrangThaiSanPham.NgungKinhDoanh)
                {
                    btnXoa.Text = "MỞ BÁN LẠI";
                    btnXoa.BackColor = Color.FromArgb(16, 185, 129);
                }
                else
                {
                    btnXoa.Text = "NGỪNG BÁN";
                    UIHelper.FormatDangerButton(btnXoa);
                }
            }
        }

        // THÊM SỬA XÓA
        private void BtnThem_Click(object sender, EventArgs e)
        {
            string maSP = txtMaSP.Text.Trim();
            string tenSP = txtTenSP.Text.Trim();
            string thuongHieu = cboThuongHieu.Text;
            string danhMuc = cboDanhMuc.Text;
            decimal giaBan = numGiaBan.Value;

            // Lấy mã NCC đang ẩn dưới ComboBox
            string maNCC = cboNhaCungCap.SelectedValue?.ToString() ?? "";

            string ketQua = _quanLyUseCase.themSanPham(maSP, tenSP, thuongHieu, danhMuc, giaBan, maNCC);
            XuatThongBaoNghiepVu(ketQua, "Thêm sản phẩm thành công!");
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            if (_sanPhamHienTai == null) return;

            string tenSP = txtTenSP.Text.Trim();
            string thuongHieu = cboThuongHieu.Text;
            string danhMuc = cboDanhMuc.Text;
            decimal giaBan = numGiaBan.Value;
            string maNCC = cboNhaCungCap.SelectedValue?.ToString() ?? "";

            string ketQua = _quanLyUseCase.capNhatSanPham(_sanPhamHienTai, tenSP, thuongHieu, danhMuc, giaBan, maNCC);
            XuatThongBaoNghiepVu(ketQua, "Cập nhật sản phẩm thành công!");
        }


        private void BtnXoa_Click(object sender, EventArgs e)
        {
            if (_sanPhamHienTai == null)
            {
                HienThiLoi("Vui lòng chọn một sản phẩm trên lưới!");
                return;
            }

            string hanhDong = _sanPhamHienTai.trangThai == Domain.Enums.TrangThaiSanPham.NgungKinhDoanh ? "MỞ BÁN LẠI" : "NGỪNG KINH DOANH";
            DialogResult dialog = MessageBox.Show($"Bạn có chắc muốn chuyển sản phẩm '{_sanPhamHienTai.tenSP}' sang trạng thái {hanhDong}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (dialog == DialogResult.Yes)
            {
                // Gọi hàm UseCase mới
                string ketQua = _quanLyUseCase.chuyenTrangThaiKinhDoanh(_sanPhamHienTai);

                if (ketQua == "NgungKinhDoanhThanhCong")
                {
                    MessageBox.Show("Đã NGỪNG KINH DOANH sản phẩm này!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (ketQua == "MoBanThanhCong")
                {
                    MessageBox.Show("Đã MỞ BÁN LẠI sản phẩm này!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                BtnLamMoi_Click(null, null); 
            }
        }

        private void BtnLamMoi_Click(object sender, EventArgs e)
        {
            _sanPhamHienTai = null;
            txtMaSP.Text = _quanLyUseCase.taoMaSanPhamMoi();
            txtTenSP.Clear();
            txtTimKiem.Clear();
            cboThuongHieu.SelectedIndex = 0;
            cboDanhMuc.SelectedIndex = 0;
            if (cboNhaCungCap.Items.Count > 0) cboNhaCungCap.SelectedIndex = 0;
            numGiaBan.Value = 0;
            txtTonKho.Clear();
            txtTrangThai.Clear();
            lblThongBao.Text = "";
            btnXoa.Text = "NGỪNG BÁN";
            UIHelper.FormatDangerButton(btnXoa);

            LoadDanhSachSanPham();
        }

        private void HienThiLoi(string msg)
        {
            lblThongBao.ForeColor = Color.Red;
            lblThongBao.Text = msg;
        }

        private void XuatThongBaoNghiepVu(string ketQua, string cauThanhCong)
        {
            switch (ketQua)
            {
                case "ThanhCong":
                    lblThongBao.ForeColor = Color.Green;
                    lblThongBao.Text = cauThanhCong;
                    BtnLamMoi_Click(null, null);
                    break;
                case "ThieuTenSanPham": HienThiLoi("Tên sản phẩm không được để trống!"); break;
                case "ThieuNhaCungCap": HienThiLoi("Vui lòng chọn Nhà Cung Cấp cho sản phẩm!"); break;
                case "TrungMaSanPham":
                    HienThiLoi("Mã sản phẩm đã tồn tại. Hệ thống đã tự động cấp lại mã mới!");
                    txtMaSP.Text = _quanLyUseCase.taoMaSanPhamMoi();
                    break;
            }
        }
    }
}