using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class SanPham
    {
        public string maSP { get; set; } = string.Empty;
        public string tenSP { get; set; } = string.Empty;
        public string danhMuc { get; set; } = string.Empty;
        public string thuongHieu { get; set; } = string.Empty;
        public decimal giaBan { get; set; }
        public int tonKho { get; set; }
        public TrangThaiSanPham trangThai { get; set; }
        public string maNCC { get; set; }
        public virtual NhaCungCap nhaCungCap { get; set; }

        // 1 Sản phẩm có nhiều thiết bị vật lý
        public virtual ICollection<ThietBi> thietBis { get; set; } = new HashSet<ThietBi>();
    }
}
