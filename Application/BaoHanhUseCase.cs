using Domain.Entities;
using Domain.Enums;
using Infrastructure;
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Application
{
    public class BaoHanhUseCase
    {
        private readonly ThietBiRepository _thietBiRepo = new ThietBiRepository();
        private readonly PhieuBaoHanhRepository _pbhRepo = new PhieuBaoHanhRepository();

        private ThietBi? _thietBiHienTai;
        private PhieuBaoHanh? _phieuHienTai;
        private string? _maNDHienTai;

        public BaoHanhUseCase(string maNDHienTai)
        {
            _maNDHienTai = maNDHienTai;
        }

        // TIẾP NHẬN BẢO HÀNH
        public string xuLyTraCuu(string maIMEI)
        {
            _thietBiHienTai = _thietBiRepo.timKiemTheoIMEI(maIMEI);

            if (_thietBiHienTai == null) return "KhongTonTai";

            if (_thietBiHienTai.trangThai != TrangThaiThietBi.DaBan) return "HetHanHoacSaiTrangThai";

            bool dangBaoHanh = _pbhRepo.KiemTraMayDangBaoHanh(maIMEI);
            if (dangBaoHanh) return "DangBaoHanh";

            return "HopLe";
        }

        public ThietBi? getThietBiHienTai() => _thietBiHienTai;

        public string xuLyTuChoi(string tinhTrangLoi, string ghiChu)
        {
            try
            {
                if (_thietBiHienTai == null) return "ThietBiKhongXacDinh";
                if (string.IsNullOrWhiteSpace(tinhTrangLoi)) return "LyDoTuChoiTrong";
                if (string.IsNullOrWhiteSpace(_maNDHienTai)) return "NhanVienKhongXacDinh";

                PhieuBaoHanh pbh = new PhieuBaoHanh
                {
                    maPBH = taoMaPhieuBaoHanhMoi(),
                    ngayTiepNhan = DateTime.Now,
                    tinhTrangLoi = tinhTrangLoi,
                    ghiChu = ghiChu,
                    trangThai = TrangThaiPhieuBaoHanh.TuChoiBaoHanh, //
                    maIMEI = _thietBiHienTai.maIMEI,
                    maND = _maNDHienTai
                };

                _pbhRepo.save(pbh);
                _thietBiHienTai = null;
                return "ThanhCong";
            }
            catch (Exception ex)
            {
                return $"Loi_{ex.Message}";
            }
        }

        public string tiepNhanBaoHanh(string tinhTrangLoi, string ghiChu)
        {
            try
            {
                if (_thietBiHienTai == null) return "ThietBiKhongXacDinh";
                if (string.IsNullOrWhiteSpace(tinhTrangLoi)) return "TinhTrangLoiTrong";
                if (string.IsNullOrWhiteSpace(_maNDHienTai)) return "NhanVienKhongXacDinh";

                PhieuBaoHanh pbh = new PhieuBaoHanh
                {
                    maPBH = taoMaPhieuBaoHanhMoi(),
                    ngayTiepNhan = DateTime.Now,
                    tinhTrangLoi = tinhTrangLoi,
                    ghiChu = ghiChu,
                    trangThai = TrangThaiPhieuBaoHanh.ChoKiemTra, //
                    maIMEI = _thietBiHienTai.maIMEI,
                    maND = _maNDHienTai
                };

                _pbhRepo.save(pbh);
                _thietBiHienTai = null;
                return "ThanhCong";
            }
            catch (Exception ex)
            {
                return $"Loi_{ex.Message}";
            }
        }


        // CẬP NHẬT TIẾN ĐỘ BẢO HÀNH
        public PhieuBaoHanh? layThongTinPhieu(string maPhieu)
        {
            _phieuHienTai = _pbhRepo.timKiemPhieu(maPhieu);
            return _phieuHienTai;
        }

        public bool xuLyChuyenTrangThai(TrangThaiPhieuBaoHanh trangThaiMoi)
        {
            if (_phieuHienTai == null) return false;

            if (!kiemTraTinhHopLe(trangThaiMoi)) return false;

            _phieuHienTai.SetTrangThai(trangThaiMoi);

            _pbhRepo.update(_phieuHienTai);
            return true;
        }

        private bool kiemTraTinhHopLe(TrangThaiPhieuBaoHanh trangThaiMoi)
        {
            TrangThaiPhieuBaoHanh hienTai = _phieuHienTai!.trangThai;

            // Chuyển từ sau ra trước
            if (hienTai == TrangThaiPhieuBaoHanh.ChoKiemTra &&
               (trangThaiMoi == TrangThaiPhieuBaoHanh.DangSuaChua || trangThaiMoi == TrangThaiPhieuBaoHanh.TuChoiBaoHanh))
                return true;

            if (hienTai == TrangThaiPhieuBaoHanh.DangSuaChua && trangThaiMoi == TrangThaiPhieuBaoHanh.DaHoanThanh)
                return true;

            if (hienTai == TrangThaiPhieuBaoHanh.DaHoanThanh && trangThaiMoi == TrangThaiPhieuBaoHanh.DaTraKhach)
                return true;

            return false;
        }

        public string taoMaPhieuBaoHanhMoi()
        {
            string maCuoi = _pbhRepo.layMaPhieuBaoHanhCuoi();

            if (string.IsNullOrEmpty(maCuoi)) return "PBH001";

            int soMoi = int.Parse(maCuoi.Substring(3)) + 1;
            return "PBH" + soMoi.ToString("D3");
        }

        public List<PhieuBaoHanh> layDanhSachPhieuBaoHanh()
        {
            return _pbhRepo.layDanhSachPhieu();
        }

        public KhachHang? TimKhachHangTheoIMEI(string imei)
        {
            return _thietBiRepo.TimKhachHangTuHoaDonCu(imei);
        }
    }
}
