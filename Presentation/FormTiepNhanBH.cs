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
using System.Web;
using System.Windows.Forms;

namespace Presentation
{
    public partial class FormTiepNhanBH : Form
    {
        private BaoHanhUseCase _baoHanhUseCase;

        public FormTiepNhanBH()
        {
            InitializeComponent();
            _baoHanhUseCase = new BaoHanhUseCase(SessionManager.MaNDHienTai ?? "UNKNOWN");
            DangKySuKien();

            UIHelper.FormatWebTextBox(txtIMEI);
            UIHelper.FormatWebTextBox(txtTinhTrangLoi);
            UIHelper.FormatPrimaryButton(btnTiepNhan);
            UIHelper.FormatSecondaryButton(btnTuChoi);
            UIHelper.FormatWebTextBox(txtTinhTrangLoi);

            btnTraCuu.FlatStyle = FlatStyle.Flat;
            btnTraCuu.FlatAppearance.BorderSize = 0;
            btnTraCuu.BackColor = Color.FromArgb(79, 70, 229);
            btnTraCuu.ForeColor = Color.White;
            btnTraCuu.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnTraCuu.Height = txtIMEI.Height;
            btnTraCuu.Top = txtIMEI.Top;

            ResetNhan();
        }

        private void DangKySuKien()
        {
            btnTraCuu.Click += BtnTraCuu_Click;
            btnTuChoi.Click += BtnTuChoi_Click;
        }

        private void BtnTraCuu_Click(object sender, EventArgs e)
        {
            string imei = txtIMEI.Text.Trim();
            if (string.IsNullOrEmpty(imei))
            {
                HienThiLoi("Vui lòng nhập mã IMEI để tra cứu!");
                return;
            }

            traCuuThietBi(imei);
        }

        public void traCuuThietBi(string imei)
        {
            string ketQua = _baoHanhUseCase.xuLyTraCuu(imei);

            switch (ketQua)
            {
                case "KhongTonTai":
                    HienThiLoi("Lỗi E1: Mã IMEI không tồn tại!");
                    ResetNhan();
                    break;
                case "DangBaoHanh":
                    HienThiLoi("Thiết bị này ĐANG TRONG QUÁ TRÌNH BẢO HÀNH!");
                    ResetNhan();
                    break;
                case "HetHanHoacSaiTrangThai":
                    HienThiLoi("Thiết bị chưa bán hoặc sai trạng thái.");
                    ResetNhan();
                    break;
                case "HopLe":
                    ThietBi tb = _baoHanhUseCase.getThietBiHienTai();
                    lblInfoThietBi.Text = $"Mã IMEI: {tb.maIMEI}\n" +
                                          $"Sản phẩm: {tb.sanPham?.tenSP}";
                    lblThongBao.Text = "Tra cứu thành công!";
                    btnTiepNhan.Enabled = true;
                    btnTuChoi.Enabled = true;
                    UIHelper.FormatPrimaryButton(btnTiepNhan);
                    UIHelper.FormatSecondaryButton(btnTuChoi);
                    break;
            }
        }

        private void BtnTuChoi_Click(object sender, EventArgs e)
        {
            string ghiChu = txtGhiChu.Text.Trim();
            string tinhTrangLoi = txtTinhTrangLoi.Text.Trim();
            if (string.IsNullOrEmpty(ghiChu))
            {
                HienThiLoi("Vui lòng nhập Lý do từ chối ở ô ghi chú!");
                return;
            }

            tuChoiBaoHanh(tinhTrangLoi, ghiChu);
        }
        public void tuChoiBaoHanh(string tinhTrangLoi, string ghiChu)
        {
            string ketQua = _baoHanhUseCase.xuLyTuChoi(tinhTrangLoi, ghiChu);
            if (ketQua == "ThanhCong")
            {
                MessageBox.Show("Lập phiếu TỪ CHỐI bảo hành thành công."); this.Close();
            }
            else { HienThiLoi("Lỗi từ chối: " + ketQua); }
        }

        private void ResetNhan()
        {
            lblInfoThietBi.Text = "Chưa có thông tin thiết bị...";

            btnTiepNhan.BackColor = Color.FromArgb(229, 231, 235);
            btnTiepNhan.ForeColor = Color.White;
            btnTiepNhan.Enabled = false;

            btnTuChoi.BackColor = Color.FromArgb(229, 231, 235);
            btnTuChoi.ForeColor = Color.FromArgb(156, 163, 175);
            btnTuChoi.Enabled = false;
        }

        private void HienThiLoi(string msg)
        {
            lblThongBao.ForeColor = Color.Red;
            lblThongBao.Text = msg;
        }

        private void lblInfoThietBi_Click(object sender, EventArgs e)
        {

        }

        private void btnTiepNhan_Click(object sender, EventArgs e)
        {
            string tinhTrangLoi = txtTinhTrangLoi.Text.Trim();
            string ghiChu = txtGhiChu.Text.Trim();
            if (string.IsNullOrEmpty(tinhTrangLoi))
            {
                HienThiLoi("Vui lòng nhập Tình trạng lỗi của máy!");
                return;
            }

            tiepNhanBaoHanh(tinhTrangLoi, ghiChu);
        }

        public void tiepNhanBaoHanh(string tinhTrangLoi, string ghiChu)
        {
            string ketQua = _baoHanhUseCase.tiepNhanBaoHanh(tinhTrangLoi, ghiChu);
            if (ketQua == "ThanhCong")
            {
                MessageBox.Show("Tiếp nhận thành công!"); this.Close();
            }
            else { HienThiLoi("Lỗi tiếp nhận: " + ketQua); }
        }
    }
}
