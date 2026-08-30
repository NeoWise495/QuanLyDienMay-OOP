using Domain.Entities;
using Infrastructure;
using System.Collections.Generic;

namespace Application
{
    public class LichSuGiaoDichUseCase
    {
        private readonly HoaDonRepository _hoaDonRepo = new HoaDonRepository();
        private readonly ThietBiRepository _thietBiRepo = new ThietBiRepository();

        // Lấy danh sách hóa đơn theo SĐT hoặc Mã HĐ
        public List<HoaDon> layDanhSachHoaDon(string keyword = "")
        {
            return _hoaDonRepo.LayDanhSachHoaDon(keyword);
        }

        // Chi tiết hóa đơn
        public List<ThietBi> layChiTietThietBiCuaHoaDon(string maHD)
        {
            return _thietBiRepo.LayDanhSachTheoHoaDon(maHD);
        }
    }
}