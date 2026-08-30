using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure
{
    public class HoaDonRepository
    {
        public void save(HoaDon hd)
        {
            using (var context = new DienMayDbContext())
            {
                context.HoaDons.Add(hd);
                context.SaveChanges();
            }
        }

        // Lấy danh sách hóa đơn bán hàng trong khoảng thời gian để tính Tổng Thu
        public List<HoaDon> layDanhSachTheoThoiGian(DateTime tuNgay, DateTime denNgay)
        {
            using (var context = new DienMayDbContext())
            {
                var endOfDay = denNgay.Date.AddDays(1).AddTicks(-1);
                return context.HoaDons
                    .Include(h => h.thietBis) // Lôi thiết bị ra để tính giá vốn
                    .Where(hd => hd.ngayLap >= tuNgay.Date && hd.ngayLap <= endOfDay)
                    .ToList();
            }
        }

        public List<HoaDon> LayDanhSachHoaDon(string keyword = "")
        {
            using (var context = new DienMayDbContext())
            {
                var query = context.HoaDons
                                .Include(h => h.khachHang)
                                .Include(h => h.nguoiDung)
                                .AsQueryable();

                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    keyword = keyword.ToLower().Trim();
                    // Tìm theo mã hóa đơn hoặc số điện thoại khách hàng
                    query = query.Where(h => h.maHD.ToLower().Contains(keyword) ||
                                             (h.khachHang != null && h.khachHang.sdtKH.Contains(keyword)));
                }

                return query.OrderByDescending(h => h.ngayLap).ToList();
            }
        }

        public string layMaHoaDonCuoi()
        {
            using (var context = new DienMayDbContext())
            {
                var hoaDonCuoi = context.HoaDons.OrderByDescending(h => h.maHD).FirstOrDefault();
                return hoaDonCuoi != null ? hoaDonCuoi.maHD : null;
            }
        }
    }
}