using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Infrastructure
{
    public class PhieuBaoHanhRepository
    {
        public PhieuBaoHanh timKiemPhieu(string maPhieu)
        {
            using (var context = new DienMayDbContext()) 
            {
                return context.PhieuBaoHanhs
                    .Include(p => p.thietBi)      
                    .ThenInclude(t => t.sanPham)     
                    .FirstOrDefault(p => p.maPBH == maPhieu);
            } 
        }

        public List<PhieuBaoHanh> layDanhSachPhieu()
        {
            using (var context = new DienMayDbContext()) 
            {
                return context.PhieuBaoHanhs
                    .Include(p => p.thietBi)
                    .ThenInclude(t => t.sanPham)
                    .OrderByDescending(p => p.ngayTiepNhan)
                    .ToList();
            }
        }

        public void save(PhieuBaoHanh pbh)
        {
            using (var context = new DienMayDbContext())
            {
                context.PhieuBaoHanhs.Add(pbh);
                context.SaveChanges();
            }
        }

        public void update(PhieuBaoHanh pbh)
        {
            using (var context = new DienMayDbContext())
            {
                context.PhieuBaoHanhs.Update(pbh);
                context.SaveChanges();
            }
        }

        // HÀM KIỂM TRA MÁY ĐANG BẢO HÀNH
        public bool KiemTraMayDangBaoHanh(string maIMEI)
        {
            using (var context = new DienMayDbContext())
            {
                return context.PhieuBaoHanhs.Any(p => p.maIMEI == maIMEI &&
                    (p.trangThai == Domain.Enums.TrangThaiPhieuBaoHanh.ChoKiemTra ||
                     p.trangThai == Domain.Enums.TrangThaiPhieuBaoHanh.DangSuaChua ||
                     p.trangThai == Domain.Enums.TrangThaiPhieuBaoHanh.DaHoanThanh));
            }
        }

        public string layMaPhieuBaoHanhCuoi()
        {
            using (var context = new DienMayDbContext())
            {
                var phieuCuoi = context.PhieuBaoHanhs.OrderByDescending(p => p.maPBH).FirstOrDefault();
                return phieuCuoi != null ? phieuCuoi.maPBH : null;
            }
        }
    }
}