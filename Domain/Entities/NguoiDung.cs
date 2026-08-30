using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class NguoiDung
    {
        public string maND { get; set; } = string.Empty;
        public string hoTen { get; set; } = string.Empty;
        public string sdt { get; set; } = string.Empty;
        public string email { get; set; } = string.Empty;

        public VaiTroNguoiDung VaiTro { get; set; }

        // Quan hệ 1-1 với Tài khoản
        public virtual TaiKhoan taiKhoan { get; set; }
    }
}
