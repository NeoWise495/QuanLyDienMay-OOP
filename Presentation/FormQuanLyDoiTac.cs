using Application;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Presentation
{
    public partial class FormQuanLyDoiTac : Form
    {
        private readonly QuanLyDoiTacUseCase _doiTacUseCase = new QuanLyDoiTacUseCase();
        private string _maDoiTacHienTai = "";

        public FormQuanLyDoiTac()
        {
            InitializeComponent();

            UIHelper.FormatModernDataGrid(dgvDanhSach);
            UIHelper.FormatWebComboBox(cboLoaiDoiTac);
            UIHelper.FormatWebTextBox(txtTen);
            UIHelper.FormatWebTextBox(txtSdt);
            UIHelper.FormatWebTextBox(txtDiaChiEmail);
            UIHelper.FormatWebTextBox(txtTimKiem);
            UIHelper.FormatPrimaryButton(btnThem);
            UIHelper.FormatSecondaryButton(btnLamMoi);
            UIHelper.FormatSuccessButton(btnSua);
            UIHelper.FormatDangerButton(btnXoa);

            btnTimKiem.BackColor = Color.FromArgb(79, 70, 229);
            btnTimKiem.ForeColor = Color.White;
            btnTimKiem.FlatStyle = FlatStyle.Flat;
            btnTimKiem.FlatAppearance.BorderSize = 0;

            cboLoaiDoiTac.SelectedIndexChanged += CboLoaiDoiTac_SelectedIndexChanged;
            btnThem.Click += BtnThem_Click;
            btnTimKiem.Click += BtnTimKiem_Click;
            btnLamMoi.Click += BtnLamMoi_Click;
            btnSua.Click += BtnSua_Click;
            btnXoa.Click += BtnXoa_Click;
            dgvDanhSach.CellClick += DgvDanhSach_CellClick;

            cboLoaiDoiTac.SelectedIndex = 0;
            TaiDanhSach();
        }

        private void CboLoaiDoiTac_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblThongBao.Text = "";
            txtTimKiem.Clear();

            if (cboLoaiDoiTac.SelectedIndex == 0) // KHÁCH HÀNG
            {
                lblTen.Text = "Tên khách hàng";
                lblDiaChiEmail.Text = "Địa chỉ liên hệ";
                lblTitleGrid.Text = "Danh sách Khách hàng";
                ThietLapCotKhachHang();
            }
            else // NHÀ CUNG CẤP
            {
                lblTen.Text = "Tên nhà cung cấp";
                lblDiaChiEmail.Text = "Email liên hệ";
                lblTitleGrid.Text = "Danh sách Nhà cung cấp";
                ThietLapCotNhaCungCap();
            }

            TaiDanhSach();
        }

        private void ThietLapCotKhachHang()
        {
            dgvDanhSach.Columns.Clear();
            dgvDanhSach.Columns.Add("MaKH", "Mã KH");
            dgvDanhSach.Columns.Add("TenKH", "Tên Khách Hàng");
            dgvDanhSach.Columns.Add("SDT", "Số Điện Thoại");
            dgvDanhSach.Columns.Add("DiaChi", "Địa Chỉ");
        }

        private void ThietLapCotNhaCungCap()
        {
            dgvDanhSach.Columns.Clear();
            dgvDanhSach.Columns.Add("MaNCC", "Mã NCC");
            dgvDanhSach.Columns.Add("TenNCC", "Tên Nhà Cung Cấp");
            dgvDanhSach.Columns.Add("SDT", "Số Điện Thoại");
            dgvDanhSach.Columns.Add("Email", "Email");
        }

        private void TaiDanhSach(string keyword = "")
        {
            dgvDanhSach.Rows.Clear();

            if (cboLoaiDoiTac.SelectedIndex == 0) // KHÁCH HÀNG
            {
                var danhSachKH = _doiTacUseCase.layDanhSachKhachHang(keyword);
                foreach (var kh in danhSachKH)
                {
                    dgvDanhSach.Rows.Add(kh.maKH, kh.hoTenKH, kh.sdtKH, kh.diaChiKH);
                }
            }
            else // NHÀ CUNG CẤP
            {
                var danhSachNCC = _doiTacUseCase.layDanhSachNhaCungCap(keyword);
                foreach (var ncc in danhSachNCC)
                {
                    dgvDanhSach.Rows.Add(ncc.maNCC, ncc.tenNCC, ncc.sdtNCC, ncc.emailNCC);
                }
            }
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            string ten = txtTen.Text.Trim();
            string sdt = txtSdt.Text.Trim();
            string diaChi_Email = txtDiaChiEmail.Text.Trim();
            string ketQua = "";

            if (cboLoaiDoiTac.SelectedIndex == 0)
                ketQua = _doiTacUseCase.themKhachHang(ten, sdt, diaChi_Email);
            else
                ketQua = _doiTacUseCase.themNhaCungCap(ten, sdt, diaChi_Email);

            if (ketQua == "ThanhCong")
            {
                MessageBox.Show("Thêm mới đối tác thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                BtnLamMoi_Click(null, null);
            }
            else if (ketQua == "TenTrong") HienThiLoi("Vui lòng nhập tên đối tác!");
            else if (ketQua == "SdtTrong") HienThiLoi("Vui lòng nhập số điện thoại!");
            else HienThiLoi(ketQua);
        }

        private void BtnTimKiem_Click(object sender, EventArgs e)
        {
            TaiDanhSach(txtTimKiem.Text.Trim());
        }

        private void BtnLamMoi_Click(object sender, EventArgs e)
        {
            _maDoiTacHienTai = "";
            txtTen.Clear();
            txtSdt.Clear();
            txtDiaChiEmail.Clear();
            txtTimKiem.Clear();
            lblThongBao.Text = "";
            TaiDanhSach();
        }

        private void DgvDanhSach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvDanhSach.Rows[e.RowIndex];
                _maDoiTacHienTai = row.Cells[0].Value?.ToString(); 
                txtTen.Text = row.Cells[1].Value?.ToString();      
                txtSdt.Text = row.Cells[2].Value?.ToString();      
                txtDiaChiEmail.Text = row.Cells[3].Value?.ToString(); 
            }
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_maDoiTacHienTai))
            {
                HienThiLoi("Vui lòng chọn một đối tác trên lưới để cập nhật!");
                return;
            }

            string ten = txtTen.Text.Trim(); string sdt = txtSdt.Text.Trim(); string diaChiEmail = txtDiaChiEmail.Text.Trim();
            string ketQua = cboLoaiDoiTac.SelectedIndex == 0
                ? _doiTacUseCase.capNhatKhachHang(_maDoiTacHienTai, ten, sdt, diaChiEmail)
                : _doiTacUseCase.capNhatNhaCungCap(_maDoiTacHienTai, ten, sdt, diaChiEmail);

            if (ketQua == "ThanhCong") { MessageBox.Show("Cập nhật thành công!"); BtnLamMoi_Click(null, null); }
            else HienThiLoi(ketQua);
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_maDoiTacHienTai)) { HienThiLoi("Vui lòng chọn đối tác để xóa!"); return; }

            DialogResult dr = MessageBox.Show($"Bạn có chắc muốn xóa đối tác {_maDoiTacHienTai}?", "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (dr == DialogResult.Yes)
            {
                string ketQua = cboLoaiDoiTac.SelectedIndex == 0
                    ? _doiTacUseCase.xoaKhachHang(_maDoiTacHienTai)
                    : _doiTacUseCase.xoaNhaCungCap(_maDoiTacHienTai);

                if (ketQua == "ThanhCong") { MessageBox.Show("Xóa thành công!"); BtnLamMoi_Click(null, null); }
                else if (ketQua == "DaCoGiaoDich") MessageBox.Show("Đối tác này đã có giao dịch lịch sử, KHÔNG THỂ XÓA để bảo toàn dữ liệu!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void HienThiLoi(string msg)
        {
            lblThongBao.ForeColor = Color.Red;
            lblThongBao.Text = msg;
        }
    }
}