using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class TaiKhoan
    {
        public string maTaiKhoan { get; set; } = string.Empty;
        public string tenDangNhap { get; set; } = string.Empty;
        public string matKhau { get; set; } = string.Empty;
        public TrangThaiTaiKhoan trangThai { get; set; }

        public string maND { get; set; }
        public virtual NguoiDung nguoiDung { get; set; }
    }
}
