using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class HoaDon
    {
        public string maHD { get; set; } = string.Empty;
        public DateTime ngayLap { get; set; }
        public decimal tongTien { get; set; }

        // Khóa ngoại
        public string maKH { get; set; }
        public virtual KhachHang khachHang { get; set; }
        public string maND { get; set; }
        public virtual NguoiDung nguoiDung { get; set; }

        public virtual ICollection<ThietBi> thietBis { get; set; } = new HashSet<ThietBi>();

        public decimal TinhTongTien()
        {
            return this.tongTien;
        }
    }
}
