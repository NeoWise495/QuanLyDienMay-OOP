using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure
{
    public class NhaCungCapRepository
    {
        private readonly DienMayDbContext _context = new DienMayDbContext();

        public void save(NhaCungCap ncc)
        {
            _context.NhaCungCaps.Add(ncc);
            _context.SaveChanges();
        }

        public List<NhaCungCap> LayDanhSachNCC()
        {
            using (var context = new DienMayDbContext())
            {
                return context.NhaCungCaps.ToList();
            }
        }

        public List<NhaCungCap> TimKiem(string keyword = "")
        {
            using (var context = new DienMayDbContext())
            {
                if (string.IsNullOrWhiteSpace(keyword))
                    return context.NhaCungCaps.ToList();

                keyword = keyword.ToLower().Trim();
                return context.NhaCungCaps
                    .Where(ncc => ncc.tenNCC.ToLower().Contains(keyword) || ncc.sdtNCC.Contains(keyword))
                    .ToList();
            }
        }

        public void update(NhaCungCap ncc)
        {
            using (var context = new DienMayDbContext())
            {
                context.NhaCungCaps.Update(ncc);
                context.SaveChanges();
            }
        }

        public bool KiemTraDaCungCap(string maNCC)
        {
            return _context.PhieuNhapKhos.Any(pn => pn.maNCC == maNCC);
        }

        public void xoa(string maNCC)
        {
            var ncc = _context.NhaCungCaps.Find(maNCC);
            if (ncc != null) { _context.NhaCungCaps.Remove(ncc); _context.SaveChanges(); }
        }

        public bool KiemTraTonTai(string maNCC)
        {
            using (var context = new DienMayDbContext())
            {
                return context.NhaCungCaps.Any(ncc => ncc.maNCC == maNCC);
            }
        }

        public string layMaNhaCungCapCuoi()
        {
            using (var context = new DienMayDbContext())
            {
                var nccCuoi = context.NhaCungCaps.OrderByDescending(ncc => ncc.maNCC).FirstOrDefault();
                return nccCuoi != null ? nccCuoi.maNCC : null;
            }
        }
    }
}
