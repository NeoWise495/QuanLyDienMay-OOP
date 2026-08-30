using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class PhieuBaoHanh
    {
        public string maPBH { get; set; } = string.Empty;
        public DateTime ngayTiepNhan { get; set; }
        public string tinhTrangLoi { get; set; } = string.Empty;
        public string ghiChu { get; set; } = string.Empty;
        public TrangThaiPhieuBaoHanh trangThai { get; set; }
        
        public string maIMEI { get; set; }
        public virtual ThietBi thietBi { get; set; }
        
        public string maND { get; set; }
        public virtual NguoiDung nguoiDung { get; set; }
        
        public void SetTrangThai(TrangThaiPhieuBaoHanh trangThaiMoi)
        {
            this.trangThai = trangThaiMoi;
        }
    }
}
