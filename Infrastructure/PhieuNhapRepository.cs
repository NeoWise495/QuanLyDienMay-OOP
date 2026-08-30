using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure
{
    public class PhieuNhapRepository
    {
        public void save(PhieuNhapKho pnk)
        {
            // Tự động giải phóng DbContext sau khi Save xong
            using (var context = new DienMayDbContext())
            {
                context.PhieuNhapKhos.Add(pnk);
                context.SaveChanges();
            }
        }

        public List<PhieuNhapKho> layDanhSachTheoThoiGian(DateTime tuNgay, DateTime denNgay)
        {
            using (var context = new DienMayDbContext())
            {
                var endOfDay = denNgay.Date.AddDays(1).AddTicks(-1);
                return context.PhieuNhapKhos
                               .Where(pn => pn.ngayNhap >= tuNgay.Date && pn.ngayNhap <= endOfDay)
                               .ToList();
            }
        }

        public List<PhieuNhapKho> LayDanhSachPhieuNhap(DateTime tuNgay, DateTime denNgay, string keyword = "")
        {
            using (var context = new DienMayDbContext())
            {
                var query = context.PhieuNhapKhos
                    .Include(pn => pn.nhaCungCap)
                    .Include(pn => pn.nguoiDung)
                    .Where(pn => pn.ngayNhap >= tuNgay.Date && pn.ngayNhap <= denNgay.Date.AddDays(1).AddTicks(-1));

                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    keyword = keyword.ToLower().Trim();
                    // Tìm theo Mã phiếu nhập hoặc Tên Nhà cung cấp
                    query = query.Where(pn => pn.maPN.ToLower().Contains(keyword) ||
                                             (pn.nhaCungCap != null && pn.nhaCungCap.tenNCC.ToLower().Contains(keyword)));
                }

                return query.OrderByDescending(pn => pn.ngayNhap).ToList();
            }
        }

        public PhieuNhapKho LayTheoMa(string maPN)
        {
            using (var context = new DienMayDbContext())
            {
                return context.PhieuNhapKhos.FirstOrDefault(pn => pn.maPN == maPN);
            }
        }

        public void XoaPhieuVaThietBi(string maPN)
        {
            using (var context = new DienMayDbContext())
            {
                // Xóa các thiết bị đã lỡ quét trong phiếu nháp trước
                var thietBis = context.ThietBis.Where(t => t.maPN == maPN).ToList();
                context.ThietBis.RemoveRange(thietBis);

                // Sau đó mới xóa Phiếu Nhập
                var pn = context.PhieuNhapKhos.FirstOrDefault(p => p.maPN == maPN);
                if (pn != null) context.PhieuNhapKhos.Remove(pn);

                context.SaveChanges();
            }
        }

        public string layMaPhieuNhapKhoCuoi()
        {
            using (var context = new DienMayDbContext())
            {
                var phieuCuoi = context.PhieuNhapKhos.OrderByDescending(p => p.maPN).FirstOrDefault();
                return phieuCuoi != null ? phieuCuoi.maPN : null;
            }
        }
    }
}
