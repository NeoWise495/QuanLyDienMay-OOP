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
    public partial class FormBaoHanh : Form
    {
        private BaoHanhUseCase _baoHanhUseCase;

        public FormBaoHanh()
        {
            InitializeComponent();
            _baoHanhUseCase = new BaoHanhUseCase(SessionManager.MaNDHienTai ?? "UNKNOWN");
            DangKySuKien();
            LoadDanhSachPhieu();

            UIHelper.FormatModernDataGrid(dgvDanhSachPhieu);
            UIHelper.FormatPrimaryButton(btnTiepNhanMoi);
            UIHelper.FormatSecondaryButton(btnLamMoi);

        }

        private void DangKySuKien()
        {
            btnLamMoi.Click += BtnLamMoi_Click;
            btnTiepNhanMoi.Click += BtnTiepNhanMoi_Click;
            dgvDanhSachPhieu.DoubleClick += dgvDanhSachPhieu_DoubleClick;
            dgvDanhSachPhieu.CellClick += DgvDanhSachPhieu_CellClick;

        }

        private void LoadDanhSachPhieu()
        {
            _baoHanhUseCase = new BaoHanhUseCase(SessionManager.MaNDHienTai ?? "UNKNOWN");

            var danhSach = _baoHanhUseCase.layDanhSachPhieuBaoHanh();
            dgvDanhSachPhieu.DataSource = null;

            if (danhSach != null && danhSach.Count > 0)
            {
                dgvDanhSachPhieu.DataSource = danhSach.Select(p => new
                {
                    MaPBH = p.maPBH,
                    NgayNhan = p.ngayTiepNhan.ToString("dd/MM/yyyy HH:mm"),
                    MaIMEI = p.maIMEI,
                    TenMay = p.thietBi?.sanPham?.tenSP,
                    TinhTrangLoi = p.tinhTrangLoi,
                    GhiChu = p.ghiChu,
                    TrangThai = p.trangThai.ToString()
                }).ToList();

                dgvDanhSachPhieu.Columns["MaPBH"].HeaderText = "Mã Phiếu BH";
                dgvDanhSachPhieu.Columns["NgayNhan"].HeaderText = "Ngày Nhận";
                dgvDanhSachPhieu.Columns["MaIMEI"].HeaderText = "Mã IMEI";
                dgvDanhSachPhieu.Columns["TenMay"].HeaderText = "Tên Thiết Bị";
                dgvDanhSachPhieu.Columns["TinhTrangLoi"].HeaderText = "Lỗi / Lý do từ chối";
                dgvDanhSachPhieu.Columns["GhiChu"].HeaderText = "Ghi chú";
                dgvDanhSachPhieu.Columns["TrangThai"].HeaderText = "Trạng Thái";
            }
        }

        // TIẾP NHẬN MỚI
        private void BtnTiepNhanMoi_Click(object sender, EventArgs e)
        {
            FormTiepNhanBH frm = new FormTiepNhanBH();
            frm.ShowDialog();
            LoadDanhSachPhieu();
        }

        // CẬP NHẬT TIẾN ĐỘ
        private void dgvDanhSachPhieu_DoubleClick(object sender, EventArgs e)
        {
            if (dgvDanhSachPhieu.CurrentRow != null)
            {
                string maPhieu = dgvDanhSachPhieu.CurrentRow.Cells["MaPBH"].Value.ToString();
                moFormCapNhat(maPhieu);
            }
        }

        public void moFormCapNhat(string maPhieu)
        {
            FormCapNhatBH frm = new FormCapNhatBH(maPhieu);
            frm.ShowDialog();

            LoadDanhSachPhieu();
        }

        private void DgvDanhSachPhieu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvDanhSachPhieu.Rows[e.RowIndex].Cells["MaIMEI"].Value != null)
            {
                string imei = dgvDanhSachPhieu.Rows[e.RowIndex].Cells["MaIMEI"].Value.ToString();

                // Dùng UseCase truy quét lịch sử hóa đơn để lôi cổ khách hàng ra
                var khachHang = _baoHanhUseCase.TimKhachHangTheoIMEI(imei);

                if (khachHang != null)
                {
                    lblMaKH.Text = $"Mã KH: {khachHang.maKH}";
                    lblTenKH.Text = $"Tên khách hàng: {khachHang.hoTenKH}";
                    lblSdtKH.Text = $"Số điện thoại: {khachHang.sdtKH}";
                }
                else
                {
                    lblMaKH.Text = "Mã KH: (Vãng lai)";
                    lblTenKH.Text = "Tên khách hàng: Khách mua trực tiếp";
                    lblSdtKH.Text = "Số điện thoại: N/A";
                }
            }
        }

        private void BtnLamMoi_Click(object sender, EventArgs e)
        {
            LoadDanhSachPhieu();
            ClearThongTinKhachHang();
        }

        private void ClearThongTinKhachHang()
        {
            lblMaKH.Text = "Mã KH: --";
            lblTenKH.Text = "Tên khách hàng: --";
            lblSdtKH.Text = "Số điện thoại: --";
        }
    }
}
