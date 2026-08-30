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
    public class QuanLyTaiKhoanUseCase
    {
        private readonly TaiKhoanRepository _taiKhoanRepo = new TaiKhoanRepository();

        // THÊM TÀI KHOẢN MỚI
        public string taoTaiKhoanMoi(string tenDN, string matKhau, string hoTen, string sdt, string email, string quyen)
        {
            if (matKhau.Length < 6) return "MatKhauYeu";

            if (_taiKhoanRepo.kiemTraTenDNTonTai(tenDN)) return "TenDangNhapDaTonTai";

            // Tạo đối tượng NguoiDung dựa trên Quyền
            NguoiDung nguoiDungMoi;
            string maNguoiDung = taoMaNguoiDungMoi();

            if (quyen == "Admin")
            {
                nguoiDungMoi = new NguoiDung { maND = maNguoiDung, hoTen = hoTen, sdt = sdt, email = email, VaiTro = VaiTroNguoiDung.Admin };
            }
            else
            {
                nguoiDungMoi = new NguoiDung { maND = maNguoiDung, hoTen = hoTen, sdt = sdt, email = email, VaiTro = VaiTroNguoiDung.NhanVien };
            }

            // Tạo tài khoản liên kết với người dùng
            TaiKhoan tkMoi = new TaiKhoan
            {
                maTaiKhoan = taoMaTaiKhoanMoi(),
                tenDangNhap = tenDN,
                matKhau = matKhau,
                trangThai = TrangThaiTaiKhoan.HoatDong,
                maND = maNguoiDung,
                nguoiDung = nguoiDungMoi
            };

            _taiKhoanRepo.save(tkMoi);
            return "ThanhCong";
        }

        public string taoMaTaiKhoanMoi()
        {
            string maCuoi = _taiKhoanRepo.layMaTaiKhoanCuoi();

            if (string.IsNullOrEmpty(maCuoi)) return "TK001";   
            int soMoi = int.Parse(maCuoi.Substring(2)) + 1;
            return "TK" + soMoi.ToString("D3");
        }

        public string taoMaNguoiDungMoi()
        {
            string maCuoi = _taiKhoanRepo.layMaNguoiDungCuoi();

            if (string.IsNullOrEmpty(maCuoi)) return "ND001";
            int soMoi = int.Parse(maCuoi.Substring(2)) + 1;
            return "ND" + soMoi.ToString("D3");
        }

        // CHUYỂN TRẠNG THÁI TÀI KHOẢN
        public string chuyenTrangThaiTaiKhoan(TaiKhoan tkCanChuyen, string maTaiKhoanAdminHienTai)
        {
            if (tkCanChuyen.maTaiKhoan == maTaiKhoanAdminHienTai) return "KhongTheKhoaChinhMinh";

            if (tkCanChuyen.trangThai == TrangThaiTaiKhoan.HoatDong)
            {
                tkCanChuyen.trangThai = TrangThaiTaiKhoan.BiKhoa;
                _taiKhoanRepo.update(tkCanChuyen);
                return "KhoaThanhCong";
            }
            else
            {
                tkCanChuyen.trangThai = TrangThaiTaiKhoan.HoatDong; // Mở khóa lại
                _taiKhoanRepo.update(tkCanChuyen);
                return "MoKhoaThanhCong";
            }
        }

        // ĐẶT LẠI MẬT KHẨU
        public string datLaiMatKhau(TaiKhoan tkCanReset)
        {
            string matKhauMacDinh = "123456";
            tkCanReset.matKhau = matKhauMacDinh;

            _taiKhoanRepo.update(tkCanReset);
            return matKhauMacDinh;
        }

        public List<TaiKhoan> layDanhSachTaiKhoan()
        {
            return _taiKhoanRepo.layDanhSachTaiKhoan();
        }
    }
}
