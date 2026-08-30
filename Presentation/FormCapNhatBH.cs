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
    public partial class FormCapNhatBH : Form
    {
        private readonly BaoHanhUseCase _baoHanhUseCase;
        private readonly string _maPhieuXửLý;

        public FormCapNhatBH(string maPhieu)
        {
            InitializeComponent();
            _maPhieuXửLý = maPhieu;

            _baoHanhUseCase = new BaoHanhUseCase(SessionManager.MaNDHienTai ?? "UNKNOWN");

            KhoiTaoForm();
            DangKySuKien();
            HienThiThongTinPhieuBH();

            UIHelper.FormatWebComboBox(cboTrangThaiMoi);
            UIHelper.FormatPrimaryButton(btnCapNhat);
            UIHelper.FormatSecondaryButton(btnThoat);
        }

        private void KhoiTaoForm()
        {
            // Nạp dữ liệu danh sách enum trạng thái tiến độ vào ComboBox
            cboTrangThaiMoi.DataSource = Enum.GetValues(typeof(TrangThaiPhieuBaoHanh));
        }

        private void DangKySuKien()
        {
            btnCapNhat.Click += BtnCapNhat_Click;
            btnThoat.Click += (s, e) => this.Close();
        }

        private void HienThiThongTinPhieuBH()
        {
            // Gọi xuống tầng UseCase để bốc thông tin phiếu từ DB lên
            PhieuBaoHanh pbh = _baoHanhUseCase.layThongTinPhieu(_maPhieuXửLý);

            if (pbh == null)
            {
                lblInfoPhieu.Text = "Lỗi: Không tìm thấy dữ liệu phiếu bảo hành này!";
                btnCapNhat.Enabled = false;
                cboTrangThaiMoi.Enabled = false;
            }
            else
            {
                // Projection chuỗi thông tin tĩnh hiển thị lịch sử máy
                lblInfoPhieu.Text = $"Mã Phiếu: {pbh.maPBH}\n" +
                                    $"Mã IMEI Máy: {pbh.maIMEI}\n" +
                                    $"Ngày tiếp nhận: {pbh.ngayTiepNhan:dd/MM/yyyy HH:mm}\n" +
                                    $"Trạng thái hiện hành: {pbh.trangThai}\n" +
                                    $"Mô tả lỗi: {pbh.tinhTrangLoi}\n" +
                                    $"Ghi chú: {pbh.ghiChu}";

                cboTrangThaiMoi.SelectedItem = pbh.trangThai;
            }
        }

        private void BtnCapNhat_Click(object sender, EventArgs e)
        {
            TrangThaiPhieuBaoHanh trangThaiMoi = (TrangThaiPhieuBaoHanh)cboTrangThaiMoi.SelectedItem;
            chuyenTrangThaiPhieu(trangThaiMoi);
        }

        public void chuyenTrangThaiPhieu(TrangThaiPhieuBaoHanh trangThaiMoi)
        {
            lblThongBao.Text = "";
            bool ketQua = _baoHanhUseCase.xuLyChuyenTrangThai(trangThaiMoi);
            if (ketQua)
            {
                MessageBox.Show($"Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
            {
                lblThongBao.ForeColor = Color.Red;
                lblThongBao.Text = "Lỗi quy tắc: Không được chuyển nhảy cóc trạng thái!";
            }
        }
    }
}
