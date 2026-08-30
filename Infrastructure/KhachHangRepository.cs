using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure
{
    public class KhachHangRepository
    {
        public void save(KhachHang kh)
        {
            using (var context = new DienMayDbContext())
            {
                context.KhachHangs.Add(kh);
                context.SaveChanges();
            }
        }
        public List<KhachHang> LayDanhSach(string keyword = "")
        {
            using (var context = new DienMayDbContext()) 
            {
                if (string.IsNullOrWhiteSpace(keyword))
                    return context.KhachHangs.ToList();

                keyword = keyword.ToLower().Trim();
                return context.KhachHangs
                    .Where(kh => kh.sdtKH.Contains(keyword) || kh.hoTenKH.ToLower().Contains(keyword))
                    .ToList();
            }
        }

        public KhachHang TimTheoSDT(string sdt)
        {
            using (var context = new DienMayDbContext())
            {
                return context.KhachHangs
                    .FirstOrDefault(k => k.sdtKH == sdt);
            }
        }

        public void update(KhachHang kh)
        {
            using (var context = new DienMayDbContext())
            {
                context.KhachHangs.Update(kh);
                context.SaveChanges();
            }
        }

        public bool KiemTraDaMuaHang(string maKH)
        {
            using (var context = new DienMayDbContext())
            {
                return context.HoaDons.Any(hd => hd.maKH == maKH);
            }
        }

        public void xoa(string maKH)
        {
            using (var context = new DienMayDbContext())
            {
                var kh = context.KhachHangs.Find(maKH);
                if (kh != null) { context.KhachHangs.Remove(kh); context.SaveChanges(); }
            }
        }

        public string layMaKhachHangCuoi()
        {
            using (var context = new DienMayDbContext())
            {
                var khCuoi = context.KhachHangs.OrderByDescending(kh => kh.maKH).FirstOrDefault();
                return khCuoi != null ? khCuoi.maKH : null;
            }
        }
    }
}