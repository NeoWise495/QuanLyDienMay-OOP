using Domain.Entities;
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
    public partial class FormMain : Form
    {
        private readonly NguoiDung _nguoiDungDangNhap;
        private Form _formConHienTai = null;
        public bool IsDangXuat { get; private set; } = false;

        public FormMain(NguoiDung nguoiDung)
        {
            InitializeComponent();
            _nguoiDungDangNhap = nguoiDung;

            SessionManager.MaNDHienTai = nguoiDung.maND;

            pnlMain.BackColor = Color.FromArgb(249, 250, 251);
            pnlSidebar.BackColor = Color.FromArgb(15, 23, 42);
            pnlLogo.BackColor = Color.FromArgb(15, 23, 42);
            lblLogo.ForeColor = Color.White;
            lblTitle.ForeColor = Color.FromArgb(17, 24, 39);

            DangKySuKienClick();
            PhanQuyenGiaoDien();
        }

        private void DangKySuKienClick()
        {
            btnBanHang.Click += BtnBanHang_Click;
            btnNhapKho.Click += BtnNhapKho_Click;
            btnBaoHanh.Click += BtnBaoHanh_Click;
            btnSanPham.Click += BtnSanPham_Click;
            btnTaiKhoan.Click += BtnTaiKhoan_Click;
            btnBaoCao.Click += BtnBaoCao_Click;
            btnDangXuat.Click += BtnDangXuat_Click;
        }

        private void PhanQuyenGiaoDien()
        {
            if (_nguoiDungDangNhap == null) return;

            string chucVu = _nguoiDungDangNhap.VaiTro == Domain.Enums.VaiTroNguoiDung.Admin ? "Admin" : "Nhân viên";
            lblUserInfo.Text = $"Xin chào, {_nguoiDungDangNhap.hoTen} ({chucVu})";

            if (_nguoiDungDangNhap.VaiTro == Domain.Enums.VaiTroNguoiDung.NhanVien)
            {
                btnSanPham.Visible = false;
                btnTaiKhoan.Visible = false;
                btnBaoCao.Visible = false;
            }
        }

        private void ChuyenTrangThaiActive(Button btnActive)
        {
            // Vạch cam báo hiệu active
            pnlNavIndicator.BackColor = Color.FromArgb(250, 204, 21); // Màu vàng
            pnlNavIndicator.Height = btnActive.Height;
            pnlNavIndicator.Top = btnActive.Top;
            pnlNavIndicator.Visible = true;
            pnlNavIndicator.BringToFront();

            foreach (Control ctrl in pnlSidebar.Controls)
            {
                if (ctrl is Button btn && btn != btnDangXuat)
                {
                    btn.BackColor = Color.FromArgb(15, 23, 42);
                    btn.ForeColor = Color.FromArgb(148, 163, 184); // Xám nhạt
                    btn.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
                }
            }

            btnActive.BackColor = Color.FromArgb(30, 41, 59); // Hover
            btnActive.ForeColor = Color.White;
            btnActive.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        }

        // NẠP FORM CON
        private void napFormConVaoPanel(Form formCon, string tieuDe)
        {
            if (_formConHienTai != null)
            {
                _formConHienTai.Close();
            }

            _formConHienTai = formCon;
            lblTitle.Text = tieuDe.ToUpper();

            formCon.TopLevel = false;
            formCon.FormBorderStyle = FormBorderStyle.None;
            formCon.Dock = DockStyle.Fill;

            pnlMain.Controls.Clear();
            pnlMain.Controls.Add(formCon);
            pnlMain.Tag = formCon;
            formCon.BringToFront();
            formCon.Show();
        }

        private void BtnBanHang_Click(object sender, EventArgs e)
        {
            ChuyenTrangThaiActive(btnBanHang);
            napFormConVaoPanel(new FormHoaDon(), "Bán hàng");
        }

        private void BtnNhapKho_Click(object sender, EventArgs e)
        {
            ChuyenTrangThaiActive(btnNhapKho);
            napFormConVaoPanel(new FormNhapKho(), "Nhập kho");
        }

        private void BtnBaoHanh_Click(object sender, EventArgs e)
        {
            ChuyenTrangThaiActive(btnBaoHanh);
            napFormConVaoPanel(new FormBaoHanh(), "Bảo hành");
        }

        private void BtnSanPham_Click(object sender, EventArgs e)
        {
            ChuyenTrangThaiActive(btnSanPham);
            napFormConVaoPanel(new FormQuanLySanPham(), "Quản lý sản phẩm");
        }

        private void BtnTaiKhoan_Click(object sender, EventArgs e)
        {
            ChuyenTrangThaiActive(btnTaiKhoan);
            napFormConVaoPanel(new FormQuanLyTaiKhoan(_nguoiDungDangNhap), "Quản lý tài khoản");
        }

        private void BtnBaoCao_Click(object sender, EventArgs e)
        {
            ChuyenTrangThaiActive(btnBaoCao);
            napFormConVaoPanel(new FormBaoCaoThongKe(), "Báo cáo");
        }

        private void btnLichSu_Click(object sender, EventArgs e)
        {
            ChuyenTrangThaiActive(btnLichSu);
            napFormConVaoPanel(new FormLichSuGiaoDich(), "Lịch sử giao dịch");
        }

        private void btnDoiTac_Click(object sender, EventArgs e)
        {
            ChuyenTrangThaiActive(btnDoiTac);
            napFormConVaoPanel(new FormQuanLyDoiTac(), "Quản lý đối tác");
        }

        private void BtnDangXuat_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("Bạn có chắc chắn muốn đăng xuất khỏi hệ thống?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                this.IsDangXuat = true;
                this.Close();          
            }
        }

        private void FormMain_Shown(object sender, EventArgs e)
        {
            btnBanHang.PerformClick();
        }
    }
}
