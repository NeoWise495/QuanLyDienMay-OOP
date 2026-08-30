using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class ThietBi
    {
        public string maIMEI { get; set; } = string.Empty;
        public decimal giaNhap { get; set; }
        public TrangThaiThietBi trangThai { get; set; }

        // Khóa ngoại
        public string maSP { get; set; }
        public virtual SanPham sanPham { get; set; }

        public string maHD { get; set; }
        public virtual HoaDon hoaDon { get; set; }

        public string maPN { get; set; }
        public virtual PhieuNhapKho phieuNhapKho { get; set; }

        public virtual ICollection<PhieuBaoHanh> phieuBaoHanhs { get; set; } = new HashSet<PhieuBaoHanh>();

        public void SetTrangThai(TrangThaiThietBi trangThaiMoi)
        {
            this.trangThai = trangThaiMoi;
        }
    }
}
