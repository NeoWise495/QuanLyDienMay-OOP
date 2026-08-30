using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace Infrastructure
{
    public class ThietBiRepository
    {
        public ThietBi timKiemTheoIMEI(string maIMEI)
        {
            using (var context = new DienMayDbContext())
            {
                return context.ThietBis
                    .Include(t => t.sanPham)
                    .FirstOrDefault(t => t.maIMEI == maIMEI);
            }
        }

        public bool kiemTraTrungLap(string maIMEI)
        {
            using (var context = new DienMayDbContext())
            {
                return context.ThietBis.Any(t => t.maIMEI == maIMEI);
            }
        }

        public void save(ThietBi tb)
        {
            using (var context = new DienMayDbContext())
            {
                context.ThietBis.Add(tb);
                context.SaveChanges();
            }
        }

        public void update(ThietBi tb)
        {
            using (var context = new DienMayDbContext())
            {
                context.ThietBis.Update(tb);
                context.SaveChanges();
            }
        }

        public ThietBi layTheoIMEI(string imei)
        {
            using (var context = new DienMayDbContext())
            {
                return context.ThietBis
                    .Include(t => t.sanPham)
                    .FirstOrDefault(t => t.maIMEI == imei);
            }
        }

        public List<ThietBi> LayDanhSachTheoHoaDon(string maHD)
        {
            using (var context = new DienMayDbContext())
            {
                return context.ThietBis
                               .Include(t => t.sanPham)
                               .Where(t => t.maHD == maHD)
                               .ToList();
            }
        }

        public List<ThietBi> LayDanhSachTheoPhieuNhap(string maPN)
        {
            using (var context = new DienMayDbContext())
            {
                return context.ThietBis
                               .Include(t => t.sanPham)
                               .Where(t => t.maPN == maPN)
                               .ToList();
            }
        }

        public KhachHang TimKhachHangTuHoaDonCu(string imei)
        {
            using (var context = new DienMayDbContext())
            {
                // Tìm thiết bị có mã IMEI này và nạp theo cả Hóa Đơn + Khách Hàng
                var thietBi = context.ThietBis
                    .Include(t => t.hoaDon)
                    .ThenInclude(h => h.khachHang)
                    .FirstOrDefault(t => t.maIMEI == imei);

                // Trả về khách hàng nằm trong hóa đơn của thiết bị đó
                return thietBi?.hoaDon?.khachHang;
            }
        }
    }
}