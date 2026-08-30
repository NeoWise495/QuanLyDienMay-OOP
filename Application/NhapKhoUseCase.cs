using Domain.Entities;
using Domain.Enums;
using Infrastructure;
using System;
using System.Collections.Generic;

namespace Application
{
    public class NhapKhoUseCase
    {
        private readonly ThietBiRepository _thietBiRepo = new ThietBiRepository();
        private readonly PhieuNhapRepository _phieuNhapRepo = new PhieuNhapRepository();
        private readonly SanPhamRepository _sanPhamRepo = new SanPhamRepository();
        private readonly NhaCungCapRepository _nhaCungCapRepo = new NhaCungCapRepository();

        private string? _maNCC;
        private string? _maSP;
        private int _soLuongNhap;
        private decimal _giaNhap;
        private string? _maNDHienTai; 
        private List<string> _danhSachMaQuet = new List<string>();

        public NhapKhoUseCase(string maNDHienTai)
        {
            _maNDHienTai = maNDHienTai;
        }

        // NHẬP THÔNG TIN PHIẾU
        public string luuThongTinTam(string maNCC, string maSP, int soLuong, decimal gia)
        {
            if (string.IsNullOrWhiteSpace(maNCC)) return "MaNccTrong";
            if (string.IsNullOrWhiteSpace(maSP)) return "MaSpTrong";
            if (soLuong <= 0) return "SoLuongPhaiBigThanZero";
            if (gia <= 0) return "GiaPhaiLonHonZero";

            if (!_nhaCungCapRepo.KiemTraTonTai(maNCC)) return "NccKhongTonTai"; 
            if (!_sanPhamRepo.kiemTraMaSPTonTai(maSP)) return "SpKhongTonTai";

            _maNCC = maNCC;
            _maSP = maSP;
            _soLuongNhap = soLuong;
            _giaNhap = gia;
            return "ThanhCong";
        }

        // QUÉT MÃ THIẾT BỊ
        public string xuLyQuetMa(string maIMEI)
        {
            if (string.IsNullOrWhiteSpace(maIMEI)) return "MaTrong";
            if (_danhSachMaQuet.Count >= _soLuongNhap) return "VuotQuaSoLuong";
            if (_danhSachMaQuet.Contains(maIMEI)) return "TrungTrongPhieu";
            if (_thietBiRepo.kiemTraTrungLap(maIMEI)) return "TrungHeThong";

            _danhSachMaQuet.Add(maIMEI);
            return "ThanhCong";
        }

        public void xoaMaQuet(string maIMEI)
        {
            if (_danhSachMaQuet.Contains(maIMEI)) _danhSachMaQuet.Remove(maIMEI);
        }

        public List<string> layDanhSachMaTam() => _danhSachMaQuet;
        public int laySoLuongDaQuet() => _danhSachMaQuet.Count;

        public bool kiemTraSoLuongQuet()
        {
            return _danhSachMaQuet.Count == _soLuongNhap;
        }

        public string xuLyLuuNhap()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(_maNCC)) return "MaNccTrong";
                if (string.IsNullOrWhiteSpace(_maSP)) return "MaSpTrong";
                if (string.IsNullOrWhiteSpace(_maNDHienTai)) return "NhanVienKhongXacDinh";

                // Có ít nhất 1 mã
                if (_danhSachMaQuet.Count == 0) return "ChuaQuetMaNao";

                PhieuNhapKho pn = new PhieuNhapKho
                {
                    maPN = taoMaPhieuNhapKhoMoi(),
                    ngayNhap = DateTime.Now,
                    tongTien = _danhSachMaQuet.Count * _giaNhap,
                    trangThai = TrangThaiPhieuNhap.DangXuLy,      // Trạng thái LƯU NHÁP
                    maNCC = _maNCC,
                    maND = _maNDHienTai,
                    maSP = _maSP,               
                    soLuongDuKien = _soLuongNhap
                };
                _phieuNhapRepo.save(pn);

                foreach (var imei in _danhSachMaQuet)
                {
                    ThietBi tb = new ThietBi
                    {
                        maIMEI = imei,
                        giaNhap = _giaNhap,
                        trangThai = TrangThaiThietBi.SanSangBan,
                        maSP = _maSP,
                        maPN = pn.maPN
                    };
                    _thietBiRepo.save(tb);
                }

                // Không cộng kho

                lamSachBoNho();
                return "ThanhCong";
            }
            catch (Exception ex)
            {
                return $"Loi_{ex.Message}";
            }
        }

        // HOÀN TẤT LƯU PHIẾU NHẬP KHO 
        public string hoanTatNhapKho()
        {
            try
            {
                // Validate dữ liệu
                if (!kiemTraSoLuongQuet()) return "SoLuongQuetKhongDung";
                if (string.IsNullOrWhiteSpace(_maNCC)) return "MaNccTrong";
                if (string.IsNullOrWhiteSpace(_maSP)) return "MaSpTrong";
                if (string.IsNullOrWhiteSpace(_maNDHienTai)) return "NhanVienKhongXacDinh";

                // Tạo phiếu nhập với trạng thái DaHoanThanh
                PhieuNhapKho pn = new PhieuNhapKho
                {
                    maPN = taoMaPhieuNhapKhoMoi(),
                    ngayNhap = DateTime.Now,
                    tongTien = _soLuongNhap * _giaNhap,
                    trangThai = TrangThaiPhieuNhap.DaHoanThanh, 
                    maNCC = _maNCC,
                    maND = _maNDHienTai,
                    maSP = _maSP,              
                    soLuongDuKien = _soLuongNhap
                };
                _phieuNhapRepo.save(pn);

                // Lưu từng thiết bị được quét vào Database
                foreach (var imei in _danhSachMaQuet)
                {
                    ThietBi tb = new ThietBi
                    {
                        maIMEI = imei,
                        giaNhap = _giaNhap,
                        trangThai = TrangThaiThietBi.SanSangBan,
                        maSP = _maSP,
                        maPN = pn.maPN
                    };
                    _thietBiRepo.save(tb);
                }

                // Cập nhật tồn kho sản phẩm
                if (_maSP != null)
                {
                    _sanPhamRepo.updateTonKho(_maSP, _soLuongNhap);
                }

                lamSachBoNho();
                return "ThanhCong";
            }
            catch (Exception ex)
            {
                return $"Loi_{ex.Message}";
            }
        }

        // HỒI SINH PHIẾU NHÁP LÊN GIAO DIỆN
        public string phucHoiPhieuNhap(string maPN)
        {
            var pn = _phieuNhapRepo.LayTheoMa(maPN);
            if (pn == null) return "KhongTimThayPhieu";
            if (pn.trangThai == TrangThaiPhieuNhap.DaHoanThanh) return "PhieuDaHoanThanh";

            // Bốc dữ liệu từ DB nạp ngược lại lên RAM (biến tạm)
            _maNCC = pn.maNCC;
            _maSP = pn.maSP;
            _soLuongNhap = pn.soLuongDuKien;

            // Tìm giá nhập cũ từ 1 cái máy (nếu có), không có thì mặc định 0
            var dsThietBi = _thietBiRepo.LayDanhSachTheoPhieuNhap(maPN);
            _giaNhap = dsThietBi.FirstOrDefault()?.giaNhap ?? 0;

            _danhSachMaQuet = dsThietBi.Select(t => t.maIMEI).ToList();

            return "ThanhCong";
        }

        // XÓA BỎ PHIẾU NHÁP
        public string xoaPhieuNhap(string maPN)
        {
            var pn = _phieuNhapRepo.LayTheoMa(maPN);
            if (pn == null) return "KhongTimThayPhieu";
            if (pn.trangThai == TrangThaiPhieuNhap.DaHoanThanh) return "KhongTheXoaPhieuChinhThuc";

            _phieuNhapRepo.XoaPhieuVaThietBi(maPN);
            return "ThanhCong";
        }

        // Lấy danh sách phiếu nhập kho tổng quan
        public List<PhieuNhapKho> layDanhSachPhieuNhap(DateTime tuNgay, DateTime denNgay, string keyword = "")
        {
            return _phieuNhapRepo.LayDanhSachPhieuNhap(tuNgay, denNgay, keyword);
        }

        // Lấy chi tiết các máy (IMEI) nằm trong phiếu nhập đó
        public List<ThietBi> layChiTietThietBiCuaPhieuNhap(string maPN)
        {
            return _thietBiRepo.LayDanhSachTheoPhieuNhap(maPN);
        }

        // HỦY GIAO DỊCH / LÀM SẠCH
        public void lamSachBoNho()
        {
            _maNCC = null;
            _maSP = null;
            _soLuongNhap = 0;
            _giaNhap = 0;
            _danhSachMaQuet.Clear();
        }

        public string taoMaPhieuNhapKhoMoi()
        {
            string maCuoi = _phieuNhapRepo.layMaPhieuNhapKhoCuoi();

            if (string.IsNullOrEmpty(maCuoi)) return "PN001";

            int soMoi = int.Parse(maCuoi.Substring(2)) + 1;
            return "PN" + soMoi.ToString("D3");
        }

        // Expose dữ liệu ngược ra Form
        public string layMaNCCDangXuLy() => _maNCC ?? "";
        public string layMaSPDangXuLy() => _maSP ?? "";
        public int laySoLuongDangXuLy() => _soLuongNhap;
        public decimal layGiaNhapDangXuLy() => _giaNhap;
    }
}
