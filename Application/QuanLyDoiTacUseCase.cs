using Domain.Entities;
using Infrastructure;
using System;
using System.Collections.Generic;

namespace Application
{
    public class QuanLyDoiTacUseCase
    {
        private readonly KhachHangRepository _khachHangRepo = new KhachHangRepository();
        private readonly NhaCungCapRepository _nhaCungCapRepo = new NhaCungCapRepository();


        // XỬ LÝ NGHIỆP VỤ KHÁCH HÀNG
        public List<KhachHang> layDanhSachKhachHang(string keyword = "")
        {
            return _khachHangRepo.LayDanhSach(keyword);
        }

        public string themKhachHang(string ten, string sdt, string diaChi)
        {
            if (string.IsNullOrWhiteSpace(ten)) return "TenTrong";
            if (string.IsNullOrWhiteSpace(sdt)) return "SdtTrong";

            KhachHang kh = new KhachHang
            {
                maKH = taoMaKhachHangMoi(),
                hoTenKH = ten,
                sdtKH = sdt,
                diaChiKH = diaChi
            };
            _khachHangRepo.save(kh);
            return "ThanhCong";
        }

        public string taoMaKhachHangMoi()
        {
            string maCuoi = _khachHangRepo.layMaKhachHangCuoi();

            if (string.IsNullOrEmpty(maCuoi)) return "KH001";

            int soMoi = int.Parse(maCuoi.Substring(2)) + 1;
            return "KH" + soMoi.ToString("D2");
        }

        public string capNhatKhachHang(string maKH, string ten, string sdt, string diaChi)
        {
            if (string.IsNullOrWhiteSpace(ten)) return "TenTrong";
            if (string.IsNullOrWhiteSpace(sdt)) return "SdtTrong";

            var kh = new KhachHang { maKH = maKH, hoTenKH = ten, sdtKH = sdt, diaChiKH = diaChi };
            _khachHangRepo.update(kh);
            return "ThanhCong";
        }

        public string xoaKhachHang(string maKH)
        {
            if (_khachHangRepo.KiemTraDaMuaHang(maKH)) return "DaCoGiaoDich";
            _khachHangRepo.xoa(maKH);
            return "ThanhCong";
        }

        // XỬ LÝ NGHIỆP VỤ NHÀ CUNG CẤP
        public List<NhaCungCap> layDanhSachNhaCungCap(string keyword = "")
        {
            return _nhaCungCapRepo.TimKiem(keyword);
        }

        public string themNhaCungCap(string ten, string sdt, string email)
        {
            if (string.IsNullOrWhiteSpace(ten)) return "TenTrong";
            if (string.IsNullOrWhiteSpace(sdt)) return "SdtTrong";

            NhaCungCap ncc = new NhaCungCap
            {
                maNCC = taoMaNhaCungCapMoi(),
                tenNCC = ten,
                sdtNCC = sdt,
                emailNCC = email
            };
            _nhaCungCapRepo.save(ncc);
            return "ThanhCong";
        }

        public string taoMaNhaCungCapMoi()
        {
            string maCuoi = _nhaCungCapRepo.layMaNhaCungCapCuoi();

            if (string.IsNullOrEmpty(maCuoi)) return "NCC001";
            int soMoi = int.Parse(maCuoi.Substring(3)) + 1;
            return "NCC" + soMoi.ToString("D2");
        }


        public string capNhatNhaCungCap(string maNCC, string ten, string sdt, string email)
        {
            if (string.IsNullOrWhiteSpace(ten)) return "TenTrong";
            if (string.IsNullOrWhiteSpace(sdt)) return "SdtTrong";

            var ncc = new NhaCungCap { maNCC = maNCC, tenNCC = ten, sdtNCC = sdt, emailNCC = email };
            _nhaCungCapRepo.update(ncc);
            return "ThanhCong";
        }

        public string xoaNhaCungCap(string maNCC)
        {
            if (_nhaCungCapRepo.KiemTraDaCungCap(maNCC)) return "DaCoGiaoDich";
            _nhaCungCapRepo.xoa(maNCC);
            return "ThanhCong";
        }
    }
}