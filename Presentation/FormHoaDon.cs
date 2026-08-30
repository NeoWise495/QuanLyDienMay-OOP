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
    public partial class FormHoaDon : Form
    {
        private TaoHoaDonUseCase _hoaDonUseCase;
        private string _duongDanAnhChon = "";

        public FormHoaDon()
        {
            InitializeComponent();

            _hoaDonUseCase = new TaoHoaDonUseCase(SessionManager.MaNDHienTai ?? "UNKNOWN");

            DangKySuKien();
            CapNhatHienThi();

            UIHelper.FormatModernDataGrid(dgvGioHang);
            UIHelper.FormatWebTextBox(txtIMEI);
            UIHelper.FormatWebTextBox(txtSDTKH);
            UIHelper.FormatWebTextBox(txtHoTenKH);
            UIHelper.FormatWebTextBox(txtDiaChiKH);

            UIHelper.FormatPrimaryButton(btnThanhToan);
            UIHelper.FormatPrimaryButton(btnQuetAnh);
            UIHelper.FormatSecondaryButton(btnChonAnh);
            UIHelper.FormatSecondaryButton(btnThemManual);
            UIHelper.FormatDangerButton(btnHuyHoaDon);

            KhoiTaoCotBangHang();

            txtIMEI.AutoSize = false;
            txtIMEI.Height = 34;
            btnThemManual.Height = 34;
            btnThemManual.Top = txtIMEI.Top;

        }

        private void DangKySuKien()
        {
            btnThemManual.Click += BtnThemManual_Click;
            btnChonAnh.Click += BtnChonAnh_Click;
            btnQuetAnh.Click += BtnQuetAnh_Click;
            btnThanhToan.Click += BtnThanhToan_Click;

            dgvGioHang.DoubleClick += DgvGioHang_DoubleClick;
            txtSDTKH.Leave += TxtSDTKH_Leave;
        }

        // QUÉT MÃ
        private void BtnThemManual_Click(object sender, EventArgs e)
        {
            ThaoTacThemIMEIVaoGio(txtIMEI.Text.Trim());
        }

        private void BtnChonAnh_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files(*.jpg; *.jpeg; *.png)|*.jpg; *.jpeg; *.png";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    _duongDanAnhChon = ofd.FileName;
                    picMaVach.Image = Image.FromFile(_duongDanAnhChon);
                    lblThongBao.ForeColor = Color.Blue;
                    lblThongBao.Text = "Đã tải ảnh. Hãy nhấn BẮT ĐẦU QUÉT ẢNH.";
                }
            }
        }

        private void BtnQuetAnh_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_duongDanAnhChon))
            {
                HienThiLoi("Vui lòng chọn một file ảnh mã vạch trước!");
                return;
            }

            string ketQuaGiaiMa = DocMaVachTuTenFile(_duongDanAnhChon);

            if (!string.IsNullOrEmpty(ketQuaGiaiMa))
            {
                txtIMEI.Text = ketQuaGiaiMa;
                ThaoTacThemIMEIVaoGio(ketQuaGiaiMa);
            }
            else
            {
                HienThiLoi("Ảnh sai quy cách. Không tìm thấy mã IMEI!");
            }
        }

        private string DocMaVachTuTenFile(string path)
        {
            string tenFile = Path.GetFileNameWithoutExtension(path);
            if (tenFile.Contains("IMEI-"))
            {
                int viTri = tenFile.IndexOf("IMEI-");
                return tenFile.Substring(viTri).Trim();
            }
            return "";
        }

        private void ThaoTacThemIMEIVaoGio(string imei)
        {
            string thongBaoLoi;
            // Gọi UseCase để xử lý và hứng thực thể máy nếu thành công
            ThietBi thietBiDaQuet = _hoaDonUseCase.xuLyQuetMa(imei, out thongBaoLoi);

            if (thongBaoLoi == "ThanhCong" && thietBiDaQuet != null)
            {
                lblThongBao.ForeColor = Color.Green;
                lblThongBao.Text = $"Đã thêm {thietBiDaQuet.sanPham?.tenSP} vào giỏ!";
                txtIMEI.Clear();
                picMaVach.Image = null;
                _duongDanAnhChon = "";

                CapNhatHienThi();
            }
            else
            {
                switch (thongBaoLoi)
                {
                    case "MaTrong":
                        HienThiLoi("Mã IMEI không được để trống!");
                        break;
                    case "DaCoTrongGio":
                        HienThiLoi("Thiết bị này đã có sẵn trong giỏ hàng!");
                        break;
                    case "KhongTimThayIMEI":
                        HienThiLoi("Mã IMEI này không tồn tại trên hệ thống!");
                        break;
                    case "ThietBiDaBan":
                        HienThiLoi("Lỗi! Thiết bị này đã được bán!");
                        break;
                    case "ThietBiHuHong":
                        HienThiLoi("Thiết bị này đang bị lỗi/hỏng!");
                        break;
                }
            }
        }

        // XÓA SẢN PHẨM KHỎI GIỎ
        private void DgvGioHang_DoubleClick(object sender, EventArgs e)
        {
            if (dgvGioHang.CurrentRow != null)
            {
                if (dgvGioHang.CurrentRow.Cells[0].Value != null)
                {
                    string imeiXoa = dgvGioHang.CurrentRow.Cells[0].Value.ToString();
                    DialogResult dr = MessageBox.Show($"Bạn có chắc muốn loại bỏ máy có IMEI {imeiXoa} khỏi hóa đơn?", "Hủy món", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (dr == DialogResult.Yes)
                    {
                        _hoaDonUseCase.xoaSanPhamKhoiGio(imeiXoa);
                        CapNhatHienThi();
                        lblThongBao.ForeColor = Color.Orange;
                        lblThongBao.Text = $"Đã xóa mã {imeiXoa} khỏi giỏ hàng.";
                    }
                }
            }
        }

        // THANH TOÁN
        private void BtnThanhToan_Click(object sender, EventArgs e)
        {
            xacNhanThanhToan();
        }

        public void xacNhanThanhToan()
        {
            if (_hoaDonUseCase.laySoLuongTrongGio() == 0)
            {
                HienThiLoi("Giỏ hàng đang trống! Vui lòng quét thiết bị.");
                return;
            }

            string sdt = txtSDTKH.Text.Trim();
            string hoTen = txtHoTenKH.Text.Trim();
            string diaChi = txtDiaChiKH.Text.Trim();

            // Gửi thông tin khách hàng xuống UseCase
            string ketQuaNhap = _hoaDonUseCase.tiepNhanThongTinKhach(sdt, hoTen, diaChi);
            if (ketQuaNhap != "ThanhCong")
            {
                if (ketQuaNhap == "SdtTrong") HienThiLoi("Vui lòng nhập Số điện thoại khách hàng!");
                else if (ketQuaNhap == "HoTenTrong") HienThiLoi("Vui lòng nhập Họ tên khách hàng!");
                else if (ketQuaNhap == "DiaChiTrong") HienThiLoi("Vui lòng nhập Địa chỉ khách hàng!");
                else HienThiLoi(ketQuaNhap);

                return;
            }

            // Gọi UseCase để hoàn tất thanh toán
            string ketQuaThanhToan = _hoaDonUseCase.hoanTatThanhToan();

            if (ketQuaThanhToan == "ThanhCong")
            {
                MessageBox.Show("Thanh toán thành công! Hóa đơn đã được lưu vào hệ thống.", "Giao dịch hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ResetToanBoForm();
            }
            else
            {
                HienThiLoi($"Có lỗi: {ketQuaThanhToan}");
            }
        }


        private void TxtSDTKH_Leave(object sender, EventArgs e)
        {
            string sdt = txtSDTKH.Text.Trim();
            if (sdt.Length >= 9)
            {
                var khachHang = _hoaDonUseCase.timKhachHangDaCo(sdt);

                if (khachHang != null)
                {
                    // Khách cũ
                    txtHoTenKH.Text = khachHang.hoTenKH;
                    txtDiaChiKH.Text = khachHang.diaChiKH;

                    lblThongBao.ForeColor = Color.Green;
                    lblThongBao.Text = "Hệ thống tự động điền thông tin khách hàng quen!";
                }
                else
                {
                    // Khách mới
                    if (!string.IsNullOrWhiteSpace(txtHoTenKH.Text))
                    {
                        txtHoTenKH.Clear();
                        txtDiaChiKH.Clear();
                    }

                    lblThongBao.ForeColor = Color.Blue;
                    lblThongBao.Text = "Khách hàng mới, vui lòng nhập đủ thông tin.";
                }
            }
        }

        // HÀM GIAO DIỆN
        private void KhoiTaoCotBangHang()
        {
            dgvGioHang.Columns.Clear();
            dgvGioHang.Columns.Add("MaIMEI", "Mã IMEI (S/N)");
            dgvGioHang.Columns.Add("TenSanPham", "Tên Sản Phẩm");
            dgvGioHang.Columns.Add("ThuongHieu", "Thương Hiệu");
            dgvGioHang.Columns.Add("GiaBan", "Đơn Giá");
        }

        private void CapNhatHienThi()
        {
            var danhSachGio = _hoaDonUseCase.layDanhSachGioHang();

            dgvGioHang.Rows.Clear();

            foreach (var t in danhSachGio)
            {
                dgvGioHang.Rows.Add(
                    t.maIMEI,
                    t.sanPham?.tenSP,
                    t.sanPham?.thuongHieu,
                    t.sanPham?.giaBan.ToString("N0") + " đ"
                );
            }

            decimal tongTien = _hoaDonUseCase.tinhTongTien();
            lblTongTien.Text = $"{tongTien.ToString("N0")} VNĐ";
        }

        private void ResetToanBoForm()
        {
            txtIMEI.Clear();
            txtSDTKH.Clear();
            txtHoTenKH.Clear();
            txtDiaChiKH.Clear();
            picMaVach.Image = null;
            _duongDanAnhChon = "";
            lblThongBao.Text = "";
            _hoaDonUseCase.huyGiaoDich();
            CapNhatHienThi();
        }

        private void HienThiLoi(string msg)
        {
            lblThongBao.ForeColor = Color.Red;
            lblThongBao.Text = msg;
        }

        private void lblThongBao_Click(object sender, EventArgs e)
        {

        }

        private void btnHuyHoaDon_Click(object sender, EventArgs e)
        {
            huyHoaDon();
        }

        public void huyHoaDon()
        {
            // Trống thì không hủy
            if (_hoaDonUseCase.laySoLuongTrongGio() == 0)
            {
                return;
            }

            DialogResult dr = MessageBox.Show("Bạn có chắc chắn muốn hủy bỏ toàn bộ giao dịch hiện tại không?",
                                               "Xác nhận hủy", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (dr == DialogResult.Yes)
            {
                ResetToanBoForm();

                lblThongBao.ForeColor = Color.Blue;
                lblThongBao.Text = "Đã hủy giao dịch hiện tại. Sẵn sàng tạo hóa đơn mới.";
            }
        }
    }
}
