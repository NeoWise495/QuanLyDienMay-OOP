using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure
{
    public class TaiKhoanRepository
    {
        private readonly DienMayDbContext _context = new DienMayDbContext();

        public TaiKhoan kiemTraDangNhap(string tenDN)
        {
            return _context.TaiKhoans
                .Include(tk => tk.nguoiDung)
                .FirstOrDefault(tk => tk.tenDangNhap == tenDN);
        }

        public bool kiemTraTenDNTonTai(string tenDN)
        {
            return _context.TaiKhoans.Any(tk => tk.tenDangNhap == tenDN);
        }

        public void save(TaiKhoan tk)
        {
            _context.TaiKhoans.Add(tk);
            _context.SaveChanges();
        }

        public void update(TaiKhoan tk)
        {
            _context.TaiKhoans.Update(tk);
            _context.SaveChanges();
        }

        public List<TaiKhoan> layDanhSachTaiKhoan()
        {
            return _context.TaiKhoans.Include(tk => tk.nguoiDung).ToList();
        }

        public string layMaTaiKhoanCuoi()
        {
            using (var context = new DienMayDbContext())
            {
                var taiKhoanCuoi = context.TaiKhoans.OrderByDescending(tk => tk.maTaiKhoan).FirstOrDefault();
                return taiKhoanCuoi != null ? taiKhoanCuoi.maTaiKhoan : null;
            }
        }

        public string layMaNguoiDungCuoi()
        {
            using (var context = new DienMayDbContext())
            {
                var nguoiDungCuoi = context.NguoiDungs.OrderByDescending(nd => nd.maND).FirstOrDefault();
                return nguoiDungCuoi != null ? nguoiDungCuoi.maND : null;
            }
        }
    }
}
