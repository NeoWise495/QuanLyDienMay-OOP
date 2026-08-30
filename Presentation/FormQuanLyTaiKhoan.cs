using Application;
using Domain.Entities;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Presentation
{
    public partial class FormQuanLyTaiKhoan : Form
    {
        private readonly QuanLyTaiKhoanUseCase _taiKhoanUseCase = new QuanLyTaiKhoanUseCase();

        private TaiKhoan _taiKhoanHienTai = null;
        private readonly NguoiDung _adminHienTai;
        private string _maTaiKhoanAdmin;

        public FormQuanLyTaiKhoan(NguoiDung adminHienTai)
        {
            InitializeComponent();
            _adminHienTai = adminHienTai;

            DangKySuKien();
            LoadDanhSachTaiKhoan();

            cboQuyen.SelectedIndex = 1;

            UIHelper.FormatModernDataGrid(dgvTaiKhoan);
            UIHelper.FormatWebTextBox(txtTenDN);
            UIHelper.FormatWebTextBox(txtMatKhau);
            UIHelper.FormatWebTextBox(txtHoTen);
            UIHelper.FormatWebTextBox(txtSDT);
            UIHelper.FormatWebTextBox(txtEmail);
            UIHelper.FormatWebComboBox(cboQuyen);
            UIHelper.FormatPrimaryButton(btnThem);
            UIHelper.FormatSuccessButton(btnResetPass);
            UIHelper.FormatDangerButton(btnKhoa);
            UIHelper.FormatSecondaryButton(btnLamMoi);
        }

        private void DangKySuKien()
        {
            btnThem.Click += BtnThem_Click;
            btnKhoa.Click += BtnKhoa_Click;
            btnResetPass.Click += BtnResetPass_Click;
            btnLamMoi.Click += BtnLamMoi_Click;
            dgvTaiKhoan.CellClick += DgvTaiKhoan_CellClick;
        }

        private void LoadDanhSachTaiKhoan()
        {
            List<TaiKhoan> danhSach = _taiKhoanUseCase.layDanhSachTaiKhoan();

            // Tìm Mã Tài Khoản để chặn tự khóa
            var tkAdmin = danhSach.FirstOrDefault(tk => tk.maND == _adminHienTai.maND);
            if (tkAdmin != null) _maTaiKhoanAdmin = tkAdmin.maTaiKhoan;

            // Rút trích các trường cần thiết từ TaiKhoan và NguoiDung để lên lưới
            var data = danhSach.Select(tk => new
            {
                MaTK = tk.maTaiKhoan,
                TenDN = tk.tenDangNhap,
                HoTen = tk.nguoiDung?.hoTen,
                SDT = tk.nguoiDung?.sdt,
                Email = tk.nguoiDung?.email,
                Quyen = tk.nguoiDung?.VaiTro == Domain.Enums.VaiTroNguoiDung.Admin ? "Admin" : "Nhân viên",
                TrangThai = tk.trangThai == TrangThaiTaiKhoan.HoatDong ? "Hoạt động" : "Bị khóa",
                TaiKhoanGoc = tk
            }).ToList();

            dgvTaiKhoan.DataSource = data;

            // Định dạng lại tiêu đề lưới
            dgvTaiKhoan.Columns["MaTK"].HeaderText = "Mã TK";
            dgvTaiKhoan.Columns["TenDN"].HeaderText = "Tên Đăng Nhập";
            dgvTaiKhoan.Columns["HoTen"].HeaderText = "Họ Tên";
            dgvTaiKhoan.Columns["SDT"].HeaderText = "Số Điện Thoại";
            dgvTaiKhoan.Columns["Email"].HeaderText = "Email";
            dgvTaiKhoan.Columns["Quyen"].HeaderText = "Quyền";
            dgvTaiKhoan.Columns["TrangThai"].HeaderText = "Trạng Thái";
            dgvTaiKhoan.Columns["TaiKhoanGoc"].Visible = false;
        }

        private void DgvTaiKhoan_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                // Móc ngược cái object gốc từ cột ẩn lên
                _taiKhoanHienTai = (TaiKhoan)dgvTaiKhoan.Rows[e.RowIndex].Cells["TaiKhoanGoc"].Value;

                txtTenDN.Text = _taiKhoanHienTai.tenDangNhap;
                txtTenDN.ReadOnly = true;

                txtHoTen.Text = _taiKhoanHienTai.nguoiDung?.hoTen;
                txtHoTen.ReadOnly = true;

                txtSDT.Text = _taiKhoanHienTai.nguoiDung?.sdt;
                txtSDT.ReadOnly = true;

                txtEmail.Text = _taiKhoanHienTai.nguoiDung?.email;
                txtEmail.ReadOnly = true;

                cboQuyen.Text = _taiKhoanHienTai.nguoiDung?.VaiTro == Domain.Enums.VaiTroNguoiDung.Admin ? "Admin" : "Nhân viên";
                cboQuyen.Enabled = false;

                txtMatKhau.Clear();
                txtMatKhau.ReadOnly = true;

                if (_taiKhoanHienTai.trangThai == TrangThaiTaiKhoan.BiKhoa)
                {
                    btnKhoa.Text = "MỞ KHÓA";
                    btnKhoa.BackColor = Color.FromArgb(16, 185, 129); // Đổi thành màu Xanh để mở
                }
                else
                {
                    btnKhoa.Text = "KHÓA TK";
                    UIHelper.FormatDangerButton(btnKhoa); // Trả về màu Đỏ mặc định
                }
            }
        }

        // THÊM TÀI KHOẢN
        private void BtnThem_Click(object sender, EventArgs e)
        {
            string tenDN = txtTenDN.Text.Trim();
            string matKhau = txtMatKhau.Text.Trim();
            string hoTen = txtHoTen.Text.Trim();
            string sdt = txtSDT.Text.Trim();
            string email = txtEmail.Text.Trim();
            string quyen = cboQuyen.Text;

            if (string.IsNullOrEmpty(tenDN) || string.IsNullOrEmpty(matKhau) || string.IsNullOrEmpty(hoTen))
            {
                HienThiLoi("Vui lòng nhập đủ Tên đăng nhập, Mật khẩu và Họ tên!");
                return;
            }

            string ketQua = _taiKhoanUseCase.taoTaiKhoanMoi(tenDN, matKhau, hoTen, sdt, email, quyen);

            XuatThongBaoNghiepVu(ketQua, "Tạo tài khoản mới thành công!");
        }

        // KHÓA TÀI KHOẢN
        private void BtnKhoa_Click(object sender, EventArgs e)
        {
            if (_taiKhoanHienTai == null)
            {
                HienThiLoi("Vui lòng chọn một tài khoản!");
                return;
            }

            string hanhDong = _taiKhoanHienTai.trangThai == TrangThaiTaiKhoan.HoatDong ? "KHÓA" : "MỞ KHÓA";
            DialogResult dr = MessageBox.Show($"Bạn có chắc muốn {hanhDong} tài khoản {_taiKhoanHienTai.tenDangNhap}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (dr == DialogResult.Yes)
            {
                string ketQua = _taiKhoanUseCase.chuyenTrangThaiTaiKhoan(_taiKhoanHienTai, _maTaiKhoanAdmin);
                XuatThongBaoNghiepVu(ketQua, $"{hanhDong} tài khoản thành công!");
            }
        }

        // NGHIỆP VỤ RESET MẬT KHẨU
        private void BtnResetPass_Click(object sender, EventArgs e)
        {
            if (_taiKhoanHienTai == null)
            {
                HienThiLoi("Vui lòng chọn một tài khoản để reset mật khẩu!");
                return;
            }

            DialogResult dr = MessageBox.Show($"Bạn có chắc muốn đặt lại mật khẩu cho tài khoản {_taiKhoanHienTai.tenDangNhap} về mặc định không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if (dr == DialogResult.Yes)
            {
                string matKhauMoi = _taiKhoanUseCase.datLaiMatKhau(_taiKhoanHienTai);

                // Show pass mới
                MessageBox.Show($"Đặt lại mật khẩu thành công!\n\nMật khẩu mặc định mới là: {matKhauMoi}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                BtnLamMoi_Click(null, null);
            }
        }

        private void BtnLamMoi_Click(object sender, EventArgs e)
        {
            _taiKhoanHienTai = null;
            txtTenDN.Clear();
            txtTenDN.ReadOnly = false;
            txtMatKhau.Clear();
            txtMatKhau.ReadOnly = false;
            txtHoTen.Clear();
            txtHoTen.ReadOnly = false;
            txtSDT.Clear();
            txtSDT.ReadOnly = false;
            txtEmail.Clear();       
            txtEmail.ReadOnly = false;
            cboQuyen.Enabled = true;
            cboQuyen.SelectedIndex = 1;
            lblThongBao.Text = "";
            btnKhoa.Text = "KHÓA TK";
            UIHelper.FormatDangerButton(btnKhoa);

            LoadDanhSachTaiKhoan();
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
                case "KhoaThanhCong":
                case "MoKhoaThanhCong":
                    lblThongBao.ForeColor = Color.Green;
                    lblThongBao.Text = cauThanhCong;
                    BtnLamMoi_Click(null, null);
                    break;
                case "MatKhauYeu":
                    HienThiLoi("Mật khẩu quá yếu! Yêu cầu ít nhất 6 ký tự.");
                    break;
                case "TenDangNhapDaTonTai":
                    HienThiLoi("Tên đăng nhập đã tồn tại. Vui lòng chọn tên khác!");
                    break;
                case "KhongTheKhoaChinhMinh":
                    HienThiLoi("Lỗi nghiệp vụ: Bạn không thể tự khóa tài khoản của chính mình!");
                    break;
                default:
                    HienThiLoi("Có lỗi xảy ra: " + ketQua);
                    break;
            }
        }
    }
}
