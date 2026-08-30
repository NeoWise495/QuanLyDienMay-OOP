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
    public class QuanLySanPhamUseCase
    {
        private readonly SanPhamRepository _sanPhamRepo = new SanPhamRepository();
        private readonly NhaCungCapRepository _nccRepo = new NhaCungCapRepository();

        public List<NhaCungCap> layDanhSachNhaCungCap()
        {
            return _nccRepo.LayDanhSachNCC();
        }

        // Lấy danh sách Sản phẩm
        public List<SanPham> layDanhSachSanPham(string keyword = "")
        {
            return _sanPhamRepo.timKiemDanhSach(keyword, null);
        }

        public string taoMaSanPhamMoi()
        {
            string maCuoi = _sanPhamRepo.layMaSanPhamCuoi();
            if (string.IsNullOrEmpty(maCuoi)) return "SP001";

            int soMoi = int.Parse(maCuoi.Substring(2)) + 1;
            return "SP" + soMoi.ToString("D3");
        }

        public string themSanPham(string maSP, string tenSP, string thuongHieu, string danhMuc, decimal giaBan, string maNCC)
        {
            if (string.IsNullOrWhiteSpace(tenSP)) return "ThieuTenSanPham";
            if (giaBan < 0) return "GiaBanAm";
            if (string.IsNullOrWhiteSpace(maNCC)) return "ThieuNhaCungCap";

            if (_sanPhamRepo.kiemTraMaSPTonTai(maSP)) return "TrungMaSanPham";

            SanPham sp = new SanPham
            {
                maSP = maSP,
                tenSP = tenSP,
                thuongHieu = thuongHieu,
                danhMuc = danhMuc,
                giaBan = giaBan,
                tonKho = 0,
                trangThai = TrangThaiSanPham.HetHang,
                maNCC = maNCC
            };

            _sanPhamRepo.save(sp);
            return "ThanhCong";
        }

        public string capNhatSanPham(SanPham spCanSua, string tenSPMoi, string thuongHieuMoi, string danhMucMoi, decimal giaBanMoi, string maNCC)
        {
            if (string.IsNullOrWhiteSpace(tenSPMoi)) return "ThieuTenSanPham";
            if (giaBanMoi < 0) return "GiaBanAm";
            if (string.IsNullOrWhiteSpace(maNCC)) return "ThieuNhaCungCap";

            spCanSua.tenSP = tenSPMoi;
            spCanSua.thuongHieu = thuongHieuMoi;
            spCanSua.danhMuc = danhMucMoi;
            spCanSua.giaBan = giaBanMoi;
            spCanSua.maNCC = maNCC;

            _sanPhamRepo.update(spCanSua);
            return "ThanhCong";
        }

        public string chuyenTrangThaiKinhDoanh(SanPham sp)
        {
            if (sp.trangThai == TrangThaiSanPham.NgungKinhDoanh)
            {
                // Mở bán lại: Check tồn kho để set trạng thái tương ứng
                sp.trangThai = sp.tonKho > 0 ? TrangThaiSanPham.ConHang : TrangThaiSanPham.HetHang;
                _sanPhamRepo.update(sp);
                return "MoBanThanhCong";
            }
            else
            {
                // Đang bán (Còn hàng/Hết hàng) -> Chuyển thành Ngừng kinh doanh
                sp.trangThai = TrangThaiSanPham.NgungKinhDoanh;
                _sanPhamRepo.update(sp);
                return "NgungKinhDoanhThanhCong";
            }
        }
    }
}
