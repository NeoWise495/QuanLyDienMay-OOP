using Domain.Entities;
using Domain.Enums;
using Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Application
{
    public class TaoHoaDonUseCase
    {
        private readonly ThietBiRepository _thietBiRepo = new ThietBiRepository();
        private readonly HoaDonRepository _hoaDonRepo = new HoaDonRepository();
        private readonly KhachHangRepository _khachHangRepo = new KhachHangRepository();
        private readonly SanPhamRepository _sanPhamRepo = new SanPhamRepository();
        private readonly QuanLyDoiTacUseCase _khachHangUC = new QuanLyDoiTacUseCase();

        private List<ThietBi> _danhSachQuet = new List<ThietBi>();
        private string? _sdtKhach;
        private string? _hoTenKhach;
        private string? _diaChiKhach; 
        private string? _maNDHienTai;

        public TaoHoaDonUseCase(string maNDHienTai)
        {
            _maNDHienTai = maNDHienTai;
        }

        // LUỒNG QUÉT MÃ THIẾT BỊ
        public KhachHang? timKhachHangDaCo(string sdt)
        {
            if (string.IsNullOrWhiteSpace(sdt)) return null;
            return _khachHangRepo.TimTheoSDT(sdt);
        }

        public ThietBi? xuLyQuetMa(string maIMEI, out string thongBaoLoi)
        {
            thongBaoLoi = "ThanhCong";
            if (string.IsNullOrWhiteSpace(maIMEI)) { thongBaoLoi = "MaTrong"; return null; }
            if (_danhSachQuet.Any(t => t.maIMEI == maIMEI)) { thongBaoLoi = "DaCoTrongGio"; return null; }

            var tb = _thietBiRepo.layTheoIMEI(maIMEI);
            if (tb == null) { thongBaoLoi = "KhongTimThayIMEI"; return null; }
            if (tb.trangThai == TrangThaiThietBi.DaBan) { thongBaoLoi = "ThietBiDaBan"; return null; }
            if (tb.trangThai == TrangThaiThietBi.LoiHuHong) { thongBaoLoi = "ThietBiHuHong"; return null; }

            _danhSachQuet.Add(tb);
            return tb;
        }

        // TÍNH TỔNG TIỀN
        public decimal tinhTongTien() => _danhSachQuet.Sum(t => t.sanPham != null ? t.sanPham.giaBan : 0);

        // NHẬP THÔNG TIN KHÁCH HÀNG
        public string tiepNhanThongTinKhach(string sdt, string hoTen, string diaChi)
        {
            if (string.IsNullOrWhiteSpace(sdt)) return "SdtTrong";
            if (string.IsNullOrWhiteSpace(hoTen)) return "HoTenTrong";
            if (string.IsNullOrWhiteSpace(diaChi)) return "DiaChiTrong";
            _sdtKhach = sdt; _hoTenKhach = hoTen; _diaChiKhach = diaChi;
            return "ThanhCong";
        }

        // XÁC NHẬN THANH TOÁN
        public string hoanTatThanhToan()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(_sdtKhach)) return "SdtKhachTrong";
                if (string.IsNullOrWhiteSpace(_hoTenKhach)) return "HoTenKhachTrong";
                if (string.IsNullOrWhiteSpace(_diaChiKhach)) return "DiaChiKhachTrong";
                if (string.IsNullOrWhiteSpace(_maNDHienTai)) return "NhanVienKhongXacDinh";

                // Kiểm tra xem khách đã có trong DB chưa
                var khachCu = _khachHangRepo.TimTheoSDT(_sdtKhach);
                string maKHLuuDB = "";

                if (khachCu == null)
                {
                    // NẾU LÀ KHÁCH MỚI: Tạo mã KH / lưu xuống DB
                    maKHLuuDB = _khachHangUC.themKhachHang(_sdtKhach, _hoTenKhach, _diaChiKhach);

                }
                else
                {
                    // NẾU LÀ KHÁCH CŨ: Tái sử dụng Mã KH cũ
                    maKHLuuDB = khachCu.maKH;
                }

                // Tạo Hóa đơn
                HoaDon hd = new HoaDon
                {
                    maHD = taoMaHoaDonMoi(),
                    ngayLap = DateTime.Now,
                    maKH = maKHLuuDB,
                    maND = _maNDHienTai,
                    tongTien = tinhTongTien()
                };
                _hoaDonRepo.save(hd);

                // Set trạng thái thiết bị + cập nhật DB thiết bị
                foreach (var tb in _danhSachQuet)
                {
                    tb.SetTrangThai(TrangThaiThietBi.DaBan);
                    tb.maHD = hd.maHD;
                    _thietBiRepo.update(tb);
                }

                // Cập nhật tồn kho sản phẩm
                var nhomSanPham = _danhSachQuet.GroupBy(t => t.maSP);
                foreach (var nhom in nhomSanPham)
                {
                    if (!string.IsNullOrEmpty(nhom.Key))
                    {
                        _sanPhamRepo.updateTonKho(nhom.Key, -nhom.Count());
                    }
                }

                huyGiaoDich();
                return "ThanhCong";
            }
            catch (Exception ex)
            {
                return $"Loi_{ex.Message}";
            }
        }

        public string taoMaHoaDonMoi()
        {
            string maCuoi = _hoaDonRepo.layMaHoaDonCuoi();

            if (string.IsNullOrEmpty(maCuoi)) return "HD001";
            int soMoi = int.Parse(maCuoi.Substring(2)) + 1;
            return "HD" + soMoi.ToString("D3");
        }

        // HỦY GIAO DỊCH
        public void huyGiaoDich()
        {
            _danhSachQuet.Clear(); _sdtKhach = string.Empty; _hoTenKhach = string.Empty; _diaChiKhach = string.Empty;
        }

        public void xoaSanPhamKhoiGio(string maIMEI)
        {
            var tb = _danhSachQuet.FirstOrDefault(t => t.maIMEI == maIMEI);
            if (tb != null) _danhSachQuet.Remove(tb);
        }

        public List<ThietBi> layDanhSachGioHang() => _danhSachQuet;
        public int laySoLuongTrongGio() => _danhSachQuet.Count;
    }
}
