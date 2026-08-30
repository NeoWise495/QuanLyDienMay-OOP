using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class KhachHang
    {
        public string maKH { get; set; } = string.Empty;
        public string hoTenKH { get; set; } = string.Empty;
        public string sdtKH { get; set; } = string.Empty;
        public string diaChiKH { get; set; } = string.Empty;

        public virtual ICollection<HoaDon> hoaDons { get; set; } = new HashSet<HoaDon>();
    }
}
