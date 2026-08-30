using Application;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Presentation
{
    public partial class FormLichSuGiaoDich : Form
    {
        private readonly LichSuGiaoDichUseCase _lichSuUseCase;
        private List<HoaDon> _danhSachHoaDonHienTai = new List<HoaDon>();

        public FormLichSuGiaoDich()
        {
            InitializeComponent();

            _lichSuUseCase = new LichSuGiaoDichUseCase();

            UIHelper.FormatModernDataGrid(dgvHoaDon);
            UIHelper.FormatModernDataGrid(dgvChiTiet);
            UIHelper.FormatWebTextBox(txtTimKiem);
            UIHelper.FormatPrimaryButton(btnTimKiem);
            UIHelper.FormatSecondaryButton(btnLamMoi);

            // Đặt ngày
            dtpTuNgay.Value = new DateTime(2000, 1, 1);
            dtpDenNgay.Value = DateTime.Now;

            txtTimKiem.AutoSize = false;
            txtTimKiem.Height = 36;
            dtpTuNgay.Font = new Font("Segoe UI", 11F);
            dtpDenNgay.Font = new Font("Segoe UI", 11F);
            btnTimKiem.Height = 36;
            btnLamMoi.Height = 36;
            btnTimKiem.Top = txtTimKiem.Top;
            btnLamMoi.Top = txtTimKiem.Top;

            KhoiTaoCotGiaoDien();
            DangKySuKien();
            HienThiDanhSachHoaDon();
        }

        private void KhoiTaoCotGiaoDien()
        {
            // Bảng bên trái: Danh sách Hóa đơn tổng quan
            dgvHoaDon.Columns.Clear();
            dgvHoaDon.Columns.Add("MaHD", "Mã HĐ");
            dgvHoaDon.Columns.Add("KhachHang", "Khách hàng");
            dgvHoaDon.Columns.Add("Ngay", "Ngày lập");
            dgvHoaDon.Columns["Ngay"].Width = 110;

            // Bảng bên phải: Chi tiết các thiết bị (máy) nằm trong Hóa đơn đó
            dgvChiTiet.Columns.Clear();
            dgvChiTiet.Columns.Add("IMEI", "Mã IMEI (S/N)");
            dgvChiTiet.Columns.Add("TenSP", "Tên Sản phẩm");
            dgvChiTiet.Columns.Add("Gia", "Đơn giá");
            dgvChiTiet.Columns["Gia"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }

        private void DangKySuKien()
        {
            btnTimKiem.Click += BtnTimKiem_Click;
            btnLamMoi.Click += BtnLamMoi_Click;
            dgvHoaDon.SelectionChanged += DgvHoaDon_SelectionChanged;
        }

        // TẢI VÀ LỌC DỮ LIỆU HÓA ĐƠN
        private void HienThiDanhSachHoaDon()
        {
            dgvHoaDon.Rows.Clear();
            ResetVungChiTietBenPhai();

            // Lấy khoảng thời gian tìm kiếm từ UI
            DateTime tuNgay = dtpTuNgay.Value.Date;
            DateTime denNgay = dtpDenNgay.Value.Date.AddDays(1).AddTicks(-1);

            // Gọi UseCase bốc dữ liệu từ SQL Server lên (Lọc theo từ khóa Mã HĐ hoặc SĐT nếu có)
            string tuKhoa = txtTimKiem.Text.Trim();
            var tatCaHoaDon = _lichSuUseCase.layDanhSachHoaDon(tuKhoa);

            // Ép thêm bộ lọc khoảng thời gian trực tiếp để đồng bộ bộ lọc ngày tháng
            _danhSachHoaDonHienTai = tatCaHoaDon
                .Where(h => h.ngayLap >= tuNgay && h.ngayLap <= denNgay)
                .ToList();

            // Đổ dữ liệu thô vào bảng bên trái
            foreach (var hd in _danhSachHoaDonHienTai)
            {
                dgvHoaDon.Rows.Add(
                    hd.maHD,
                    hd.khachHang?.hoTenKH ?? "Khách vãng lai",
                    hd.ngayLap.ToString("dd/MM/yyyy")
                );
            }
        }

        private void BtnTimKiem_Click(object sender, EventArgs e)
        {
            HienThiDanhSachHoaDon();
        }

        private void BtnLamMoi_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();
            dtpTuNgay.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dtpDenNgay.Value = DateTime.Now;
            HienThiDanhSachHoaDon();
        }

 
        // SỰ KIỆN CELL SELECTION CHANGED
        private void DgvHoaDon_SelectionChanged(object sender, EventArgs e)
        {
            // Kiểm tra xem người dùng có đang chọn dòng nào hợp lệ bên bảng Hóa đơn không
            if (dgvHoaDon.CurrentRow != null && dgvHoaDon.CurrentRow.Cells["MaHD"].Value != null)
            {
                string maHDDuocChon = dgvHoaDon.CurrentRow.Cells["MaHD"].Value.ToString();

                // Lấy đối tượng Hóa Đơn đầy đủ từ danh sách đệm
                var hoaDonGoc = _danhSachHoaDonHienTai.FirstOrDefault(x => x.maHD == maHDDuocChon);

                if (hoaDonGoc != null)
                {
                    // Thổi hồn data vào các Label thông tin tĩnh phía trên bên phải
                    lblKhachHang.Text = $"Khách hàng: {hoaDonGoc.khachHang?.hoTenKH ?? "Khách vãng lai"}";
                    lblSdt.Text = $"Điện thoại: {hoaDonGoc.khachHang?.sdtKH ?? "N/A"}";
                    lblNhanVien.Text = $"Bán bởi: {hoaDonGoc.nguoiDung?.hoTen ?? "Hệ thống"}";
                    lblNgayBan.Text = $"Ngày lập: {hoaDonGoc.ngayLap:dd/MM/yyyy HH:mm}";
                    lblTongTien.Text = $"Tổng tiền thanh toán: {hoaDonGoc.tongTien.ToString("N0")} VNĐ";

                    // Truy vấn tầng UseCase để lôi danh sách thiết bị vật lý đã bán của hóa đơn này
                    var danhSachMayDaMua = _lichSuUseCase.layChiTietThietBiCuaHoaDon(maHDDuocChon);

                    // Đổ danh sách máy vào bảng dgvChiTiet dưới cùng bên phải
                    dgvChiTiet.Rows.Clear();
                    foreach (var thietBi in danhSachMayDaMua)
                    {
                        dgvChiTiet.Rows.Add(
                            thietBi.maIMEI,
                            thietBi.sanPham?.tenSP ?? "Sản phẩm không xác định",
                            thietBi.sanPham?.giaBan.ToString("N0") + " đ"
                        );
                    }
                }
            }
            else
            {
                // Nếu không chọn dòng nào (bảng trống), xóa sạch vùng thông tin chi tiết
                ResetVungChiTietBenPhai();
            }
        }

        private void ResetVungChiTietBenPhai()
        {
            lblKhachHang.Text = "Khách hàng: -";
            lblSdt.Text = "Điện thoại: -";
            lblNhanVien.Text = "Bán bởi: -";
            lblNgayBan.Text = "Ngày: -";
            lblTongTien.Text = "Tổng tiền: 0 đ";
            dgvChiTiet.Rows.Clear();
        }
    }
}