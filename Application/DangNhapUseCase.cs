using Domain.Entities;
using Domain.Enums;
using Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application
{
    public class DangNhapUseCase
    {
        private readonly TaiKhoanRepository _taiKhoanRepo = new TaiKhoanRepository();

        private NguoiDung? _nguoiDungHienTai;

        public string xuLyDangNhap(string tenDN, string matKhauNhapVao)
        {
            // Tìm tài khoản trong DB
            TaiKhoan? tk = _taiKhoanRepo.kiemTraDangNhap(tenDN);

            if (tk == null) return "SaiTaiKhoan";

            if (tk.trangThai == TrangThaiTaiKhoan.BiKhoa) return "TaiKhoanBiKhoa";

            if (tk.matKhau != matKhauNhapVao) return "SaiMatKhau";

            _nguoiDungHienTai = tk.nguoiDung;

            // PHÂN QUYỀN DỰA VÀO VAITRO
            if (_nguoiDungHienTai?.VaiTro == VaiTroNguoiDung.Admin) return "LaAdmin";
            if (_nguoiDungHienTai?.VaiTro == VaiTroNguoiDung.NhanVien) return "LaNhanVien";

            return "KhongXacDinh";
        }

        public NguoiDung? layNguoiDungHienTai() => _nguoiDungHienTai;
    }
}
