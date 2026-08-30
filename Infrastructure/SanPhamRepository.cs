using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure
{
    public class SanPhamRepository
    {
        public void updateTonKho(string maSP, int soLuong)
        {
            using (var context = new DienMayDbContext())
            {
                var sp = context.SanPhams.FirstOrDefault(s => s.maSP == maSP);
                if (sp != null)
                {
                    sp.tonKho += soLuong;
                    // Tự động cập nhật trạng thái nếu không phải đang Ngừng Kinh Doanh
                    if (sp.trangThai != TrangThaiSanPham.NgungKinhDoanh)
                    {
                        sp.trangThai = sp.tonKho > 0 ? TrangThaiSanPham.ConHang : TrangThaiSanPham.HetHang;
                    }
                    context.SaveChanges();
                }
            }
        }

        public bool kiemTraMaSPTonTai(string maSP)
        {
            using (var context = new DienMayDbContext())
            {
                return context.SanPhams.Any(s => s.maSP == maSP);
            }
        }

        public void save(SanPham sp)
        {
            using (var context = new DienMayDbContext())
            {
                context.SanPhams.Add(sp);
                context.SaveChanges();
            }
        }

        public void update(SanPham sp)
        {
            using (var context = new DienMayDbContext())
            {
                context.SanPhams.Update(sp);
                context.SaveChanges();
            }
        }

        public bool kiemTraDaGiaoDich(string maSP)
        {
            using (var context = new DienMayDbContext())
            {
                return context.ThietBis.Any(t => t.maSP == maSP);
            }
        }

        public List<SanPham> timKiemDanhSach(string tuKhoa, TrangThaiSanPham? trangThaiLoc)
        {
            using (var context = new DienMayDbContext())
            {
                var query = context.SanPhams.Include(sp => sp.nhaCungCap).AsQueryable();

                if (!string.IsNullOrWhiteSpace(tuKhoa))
                {
                    tuKhoa = tuKhoa.ToLower().Trim();
                    query = query.Where(sp => sp.tenSP.ToLower().Contains(tuKhoa) ||
                                              sp.maSP.ToLower().Contains(tuKhoa) ||
                                              sp.thuongHieu.ToLower().Contains(tuKhoa) ||
                                              sp.danhMuc.ToLower().Contains(tuKhoa));
                }

                if (trangThaiLoc.HasValue)
                {
                    query = query.Where(sp => sp.trangThai == trangThaiLoc.Value);
                }

                return query.OrderBy(sp => sp.maSP).ToList();
            }
        }

        public string layMaSanPhamCuoi()
        {
            using (var context = new DienMayDbContext())
            {
                var spCuoi = context.SanPhams.OrderByDescending(s => s.maSP).FirstOrDefault();
                return spCuoi != null ? spCuoi.maSP : null;
            }
        }
    }
}
