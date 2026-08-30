using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class NhaCungCap
    {
        public string maNCC { get; set; } = string.Empty;
        public string tenNCC { get; set; } = string.Empty;
        public string sdtNCC { get; set; } = string.Empty;
        public string emailNCC { get; set; } = string.Empty;

        public virtual ICollection<PhieuNhapKho> phieuNhapKhos { get; set; } = new HashSet<PhieuNhapKho>();
    }
}
