using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class PhieuNhapKho
    {
        public string maPN { get; set; } = string.Empty;
        public DateTime ngayNhap { get; set; }
        public decimal tongTien { get; set; }
        public TrangThaiPhieuNhap trangThai { get; set; }
        public int soLuongDuKien { get; set; }

        public string maNCC { get; set; }
        public virtual NhaCungCap nhaCungCap { get; set; }
        public string maND { get; set; }
        public virtual NguoiDung nguoiDung { get; set; }
        public string maSP { get; set; }
        public virtual SanPham sanPham { get; set; }
   

        public virtual ICollection<ThietBi> thietBis { get; set; } = new HashSet<ThietBi>();

        public void SetTrangThai(TrangThaiPhieuNhap trangThaiMoi)
        {
            this.trangThai = trangThaiMoi;
        }
    }
}
