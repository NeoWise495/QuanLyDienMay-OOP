using Application;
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
    public partial class FormDangNhap : Form
    {
        private readonly DangNhapUseCase _dangNhapUseCase = new DangNhapUseCase();
        public NguoiDung NguoiDungHienTai { get; private set; }

        public FormDangNhap()
        {
            InitializeComponent();

            btnDangNhap.Click += BtnDangNhap_Click;
            btnThoat.Click += BtnThoat_Click;

            lblThongBao.Text = "";
        }

        private void BtnDangNhap_Click(object sender, EventArgs e)
        {
            string tenDN = txtTenDangNhap.Text.Trim();
            string matKhau = txtMatKhau.Text.Trim();

            if (string.IsNullOrEmpty(tenDN) || string.IsNullOrEmpty(matKhau))
            {
                HienThiLoi("Vui lòng nhập đầy đủ Tên đăng nhập và Mật khẩu!");
                return;
            }

            string ketQua = _dangNhapUseCase.xuLyDangNhap(tenDN, matKhau);

            switch (ketQua)
            {
                case "SaiTaiKhoan":
                case "SaiMatKhau":
                    HienThiLoi("Tên đăng nhập hoặc mật khẩu không chính xác!");
                    break;

                case "TaiKhoanBiKhoa":
                    HienThiLoi("Tài khoản của bạn đã bị khóa. Vui lòng liên hệ Admin!");
                    break;

                case "LaAdmin":
                case "LaNhanVien":
                    DangNhapThanhCong();
                    break;

                default:
                    HienThiLoi("Có lỗi hệ thống xảy ra. Vui lòng thử lại!");
                    break;
            }
        }

        private void HienThiLoi(string thongBao)
        {
            lblThongBao.ForeColor = Color.Red;
            lblThongBao.Text = thongBao;
            txtMatKhau.Clear();
            txtMatKhau.Focus();
        }

        private void DangNhapThanhCong()
        {
            this.NguoiDungHienTai = _dangNhapUseCase.layNguoiDungHienTai();
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void BtnThoat_Click(object sender, EventArgs e)
        {
            System.Windows.Forms.Application.Exit();
        }
    }
}
