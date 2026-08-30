using Domain.Entities;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Infrastructure
{
    public static class DatabaseSeeder
    {
        public static void SeedData()
        {
            using (var context = new DienMayDbContext())
            {
                // NGƯỜI DÙNG & TÀI KHOẢN
                if (!context.NguoiDungs.Any())
                {
                    var ad01 = new NguoiDung { maND = "AD01", hoTen = "Nguyễn Võ Trường Giang", sdt = "0988888888", email = "admin@dienmay.com", VaiTro = VaiTroNguoiDung.Admin };
                    var ad02 = new NguoiDung { maND = "AD02", hoTen = "Dương Hải Phong", sdt = "0984444444", email = "haiphong@dienmay.com", VaiTro = VaiTroNguoiDung.Admin };

                    var nv01 = new NguoiDung { maND = "NV01", hoTen = "Trần Chí Hướng", sdt = "0911111111", email = "nhanvien@dienmay.com", VaiTro = VaiTroNguoiDung.NhanVien };
                    var nv02 = new NguoiDung { maND = "NV02", hoTen = "Lê Trần Minh Thu", sdt = "0922222222", email = "minhthu@dienmay.com", VaiTro = VaiTroNguoiDung.NhanVien };
                    var nv03 = new NguoiDung { maND = "NV03", hoTen = "Phạm Quốc Bảo", sdt = "0933333333", email = "quocbao@dienmay.com", VaiTro = VaiTroNguoiDung.NhanVien };
                    var nv04 = new NguoiDung { maND = "NV04", hoTen = "Hoàng Ngọc Lan", sdt = "0944444444", email = "ngoclan@dienmay.com", VaiTro = VaiTroNguoiDung.NhanVien };
                    var nv05 = new NguoiDung { maND = "NV05", hoTen = "Vũ Đình Tuấn", sdt = "0955555555", email = "dinhtuan@dienmay.com", VaiTro = VaiTroNguoiDung.NhanVien };
                    var nv06 = new NguoiDung { maND = "NV06", hoTen = "Đặng Thái Sơn", sdt = "0966666666", email = "thaison@dienmay.com", VaiTro = VaiTroNguoiDung.NhanVien };
                    var nv07 = new NguoiDung { maND = "NV07", hoTen = "Bùi Thị Tuyết", sdt = "0977777777", email = "thituyet@dienmay.com", VaiTro = VaiTroNguoiDung.NhanVien };
                    var nv08 = new NguoiDung { maND = "NV08", hoTen = "Đỗ Văn Toàn", sdt = "0981111111", email = "vantoan@dienmay.com", VaiTro = VaiTroNguoiDung.NhanVien };
                    var nv09 = new NguoiDung { maND = "NV09", hoTen = "Hồ Trọng Trí", sdt = "0982222222", email = "trongtri@dienmay.com", VaiTro = VaiTroNguoiDung.NhanVien };
                    var nv10 = new NguoiDung { maND = "NV10", hoTen = "Ngô Mai Phương", sdt = "0983333333", email = "maiphuong@dienmay.com", VaiTro = VaiTroNguoiDung.NhanVien };

                    context.NguoiDungs.AddRange(ad01, ad02, nv01, nv02, nv03, nv04, nv05, nv06, nv07, nv08, nv09, nv10);

                    context.TaiKhoans.AddRange(
                        new TaiKhoan { maTaiKhoan = "TK01", tenDangNhap = "admin", matKhau = "admin123", trangThai = TrangThaiTaiKhoan.HoatDong, maND = "AD01" },
                        new TaiKhoan { maTaiKhoan = "TK02", tenDangNhap = "haiphong", matKhau = "admin123", trangThai = TrangThaiTaiKhoan.HoatDong, maND = "AD02" },
                        
                        new TaiKhoan { maTaiKhoan = "TK03", tenDangNhap = "nhanvien", matKhau = "admin123", trangThai = TrangThaiTaiKhoan.HoatDong, maND = "NV01" },
                        new TaiKhoan { maTaiKhoan = "TK04", tenDangNhap = "minhthu", matKhau = "admin123", trangThai = TrangThaiTaiKhoan.HoatDong, maND = "NV02" },
                        new TaiKhoan { maTaiKhoan = "TK05", tenDangNhap = "quocbao", matKhau = "admin123", trangThai = TrangThaiTaiKhoan.HoatDong, maND = "NV03" },
                        new TaiKhoan { maTaiKhoan = "TK06", tenDangNhap = "ngoclan", matKhau = "admin123", trangThai = TrangThaiTaiKhoan.HoatDong, maND = "NV04" },
                        new TaiKhoan { maTaiKhoan = "TK07", tenDangNhap = "dinhtuan", matKhau = "admin123", trangThai = TrangThaiTaiKhoan.HoatDong, maND = "NV05" },
                        new TaiKhoan { maTaiKhoan = "TK08", tenDangNhap = "thaison", matKhau = "admin123", trangThai = TrangThaiTaiKhoan.BiKhoa, maND = "NV06" },
                        new TaiKhoan { maTaiKhoan = "TK09", tenDangNhap = "thituyet", matKhau = "admin123", trangThai = TrangThaiTaiKhoan.HoatDong, maND = "NV07" },
                        new TaiKhoan { maTaiKhoan = "TK10", tenDangNhap = "vantoan", matKhau = "admin123", trangThai = TrangThaiTaiKhoan.HoatDong, maND = "NV08" },
                        new TaiKhoan { maTaiKhoan = "TK11", tenDangNhap = "trongtri", matKhau = "admin123", trangThai = TrangThaiTaiKhoan.HoatDong, maND = "NV09" },
                        new TaiKhoan { maTaiKhoan = "TK12", tenDangNhap = "maiphuong", matKhau = "admin123", trangThai = TrangThaiTaiKhoan.HoatDong, maND = "NV10" }
                    );
                }

                // KHÁCH HÀNG & NHÀ CUNG CẤP
                if (!context.KhachHangs.Any())
                {
                    context.KhachHangs.AddRange(
                        new KhachHang { maKH = "KH01", hoTenKH = "Lê Văn Khá", sdtKH = "0901234567", diaChiKH = "Quận 1, TP.HCM" },
                        new KhachHang { maKH = "KH02", hoTenKH = "Phạm Thị Ma", sdtKH = "0909876543", diaChiKH = "Quận 7, TP.HCM" },
                        new KhachHang { maKH = "KH03", hoTenKH = "Hoàng Đại Gia", sdtKH = "0933112233", diaChiKH = "Tân Bình, TP.HCM" },
                        new KhachHang { maKH = "KH04", hoTenKH = "Nguyễn Văn An", sdtKH = "0904444444", diaChiKH = "Quận 3, TP.HCM" },
                        new KhachHang { maKH = "KH05", hoTenKH = "Trần Thị Bích", sdtKH = "0905555555", diaChiKH = "Quận 5, TP.HCM" },
                        new KhachHang { maKH = "KH06", hoTenKH = "Lê Hoàng Cường", sdtKH = "0906666666", diaChiKH = "Quận 10, TP.HCM" },
                        new KhachHang { maKH = "KH07", hoTenKH = "Phạm Mỹ Dung", sdtKH = "0907777777", diaChiKH = "Phú Nhuận, TP.HCM" },
                        new KhachHang { maKH = "KH08", hoTenKH = "Vũ Tuấn Em", sdtKH = "0908888888", diaChiKH = "Gò Vấp, TP.HCM" },
                        new KhachHang { maKH = "KH09", hoTenKH = "Đặng Thu Phương", sdtKH = "0909999999", diaChiKH = "Bình Thạnh, TP.HCM" },
                        new KhachHang { maKH = "KH10", hoTenKH = "Bùi Anh Tuấn", sdtKH = "0910101010", diaChiKH = "Thủ Đức, TP.HCM" },
                        new KhachHang { maKH = "KH11", hoTenKH = "Ngô Thị Hoa", sdtKH = "0911222333", diaChiKH = "Quận 12, TP.HCM" },
                        new KhachHang { maKH = "KH12", hoTenKH = "Lý Minh Phát", sdtKH = "0922333444", diaChiKH = "Quận 8, TP.HCM" },
                        new KhachHang { maKH = "KH13", hoTenKH = "Hồ Vĩnh Khoa", sdtKH = "0933444555", diaChiKH = "Quận 4, TP.HCM" },
                        new KhachHang { maKH = "KH14", hoTenKH = "Đỗ Thu Quyên", sdtKH = "0944555666", diaChiKH = "Quận 6, TP.HCM" },
                        new KhachHang { maKH = "KH15", hoTenKH = "Trương Vô Kỵ", sdtKH = "0955666777", diaChiKH = "Tân Phú, TP.HCM" }

                    );
                }

                if (!context.NhaCungCaps.Any())
                {
                    context.NhaCungCaps.AddRange(
                        new NhaCungCap { maNCC = "NCC01", tenNCC = "Công ty CP Thế Giới Số Digiworld", sdtNCC = "19001122", emailNCC = "contact@digiworld.vn" },
                        new NhaCungCap { maNCC = "NCC02", tenNCC = "Samsung Electronics Việt Nam", sdtNCC = "1800588889", emailNCC = "dealer@samsung.com" },
                        new NhaCungCap { maNCC = "NCC03", tenNCC = "Tập đoàn Điện tử LG Việt Nam", sdtNCC = "18001509", emailNCC = "lg@lg.com.vn" },
                        new NhaCungCap { maNCC = "NCC04", tenNCC = "Công ty TNHH Sony Electronics VN", sdtNCC = "1800588885", emailNCC = "sev.contact@ap.sony.com" },
                        new NhaCungCap { maNCC = "NCC05", tenNCC = "Công ty TNHH Panasonic Việt Nam", sdtNCC = "18001593", emailNCC = "customer@vn.panasonic.com" }
                    );
                }
                context.SaveChanges();

                //SẢN PHẨM
                if (!context.SanPhams.Any())
                {
                    var sanPhams = new List<SanPham>
                    {
                        new SanPham { maSP = "SP001", tenSP = "Smart Tivi Samsung 4K 65 inch 65AU7700", danhMuc = "Tivi", thuongHieu = "Samsung", giaBan = 14500000, tonKho = 0, trangThai = TrangThaiSanPham.ConHang, maNCC = "NCC02" },
                        new SanPham { maSP = "SP002", tenSP = "Android Tivi Sony 4K 55 inch KD-55X75K", danhMuc = "Tivi", thuongHieu = "Sony", giaBan = 16900000, tonKho = 0, trangThai = TrangThaiSanPham.ConHang, maNCC = "NCC01" },
                        new SanPham { maSP = "SP003", tenSP = "Máy lạnh Daikin Inverter 1 HP ATKF25XVMV", danhMuc = "Máy lạnh", thuongHieu = "Daikin", giaBan = 9800000, tonKho = 0, trangThai = TrangThaiSanPham.ConHang, maNCC = "NCC01" },
                        new SanPham { maSP = "SP004", tenSP = "Tủ lạnh Panasonic Inverter 322 lít NR-BC320WKVN", danhMuc = "Tủ lạnh", thuongHieu = "Panasonic", giaBan = 12500000, tonKho = 0, trangThai = TrangThaiSanPham.ConHang, maNCC = "NCC01" },
                        new SanPham { maSP = "SP005", tenSP = "Máy giặt cửa trước LG AI DD 9kg FV1409S4W", danhMuc = "Máy giặt", thuongHieu = "LG", giaBan = 8900000, tonKho = 0, trangThai = TrangThaiSanPham.ConHang, maNCC = "NCC03" },

                        // -- Điện thoại
                        new SanPham { maSP = "SP006", tenSP = "Điện thoại iPhone 15 Pro Max 256GB Titan", danhMuc = "Điện thoại", thuongHieu = "Apple", giaBan = 32990000, tonKho = 0, trangThai = TrangThaiSanPham.ConHang, maNCC = "NCC01" },
                        new SanPham { maSP = "SP007", tenSP = "Điện thoại Samsung Galaxy S24 Ultra 512GB", danhMuc = "Điện thoại", thuongHieu = "Samsung", giaBan = 37490000, tonKho = 0, trangThai = TrangThaiSanPham.ConHang, maNCC = "NCC02" },
                        new SanPham { maSP = "SP008", tenSP = "Điện thoại OPPO Reno11 5G", danhMuc = "Điện thoại", thuongHieu = "OPPO", giaBan = 10990000, tonKho = 0, trangThai = TrangThaiSanPham.ConHang, maNCC = "NCC01" },
                        new SanPham { maSP = "SP009", tenSP = "Điện thoại Xiaomi 14 5G", danhMuc = "Điện thoại", thuongHieu = "Xiaomi", giaBan = 22990000, tonKho = 0, trangThai = TrangThaiSanPham.ConHang, maNCC = "NCC01" },
                        new SanPham { maSP = "SP010", tenSP = "Điện thoại iPhone 13 128GB", danhMuc = "Điện thoại", thuongHieu = "Apple", giaBan = 13990000, tonKho = 0, trangThai = TrangThaiSanPham.ConHang, maNCC = "NCC01" },

                        // -- Laptop
                        new SanPham { maSP = "SP011", tenSP = "Laptop Apple MacBook Air 13 inch M2 2022", danhMuc = "Laptop", thuongHieu = "Apple", giaBan = 24690000, tonKho = 0, trangThai = TrangThaiSanPham.ConHang, maNCC = "NCC01" },
                        new SanPham { maSP = "SP012", tenSP = "Laptop Dell Inspiron 15 3520 i5 1235U", danhMuc = "Laptop", thuongHieu = "Dell", giaBan = 15490000, tonKho = 0, trangThai = TrangThaiSanPham.ConHang, maNCC = "NCC01" },
                        new SanPham { maSP = "SP013", tenSP = "Laptop Asus TUF Gaming F15 FX506HF i5", danhMuc = "Laptop", thuongHieu = "Asus", giaBan = 17990000, tonKho = 0, trangThai = TrangThaiSanPham.ConHang, maNCC = "NCC01" },
                        new SanPham { maSP = "SP014", tenSP = "Laptop HP Pavilion 15 eg2056TU i5", danhMuc = "Laptop", thuongHieu = "HP", giaBan = 16290000, tonKho = 0, trangThai = TrangThaiSanPham.ConHang, maNCC = "NCC01" },
                        new SanPham { maSP = "SP015", tenSP = "Laptop Lenovo Ideapad 3 15ITL6 i5", danhMuc = "Laptop", thuongHieu = "Lenovo", giaBan = 12990000, tonKho = 0, trangThai = TrangThaiSanPham.ConHang, maNCC = "NCC01" },

                        // -- Tivi
                        new SanPham { maSP = "SP016", tenSP = "Smart Tivi LG 4K 65 inch 65UR8050PSB", danhMuc = "Tivi", thuongHieu = "LG", giaBan = 13490000, tonKho = 0, trangThai = TrangThaiSanPham.ConHang, maNCC = "NCC03" },
                        new SanPham { maSP = "SP017", tenSP = "Google Tivi QLED TCL 4K 55 inch 55Q646", danhMuc = "Tivi", thuongHieu = "TCL", giaBan = 8990000, tonKho = 0, trangThai = TrangThaiSanPham.ConHang, maNCC = "NCC01" },
                        new SanPham { maSP = "SP018", tenSP = "Smart Tivi Samsung QLED 4K 55 inch QA55Q60B", danhMuc = "Tivi", thuongHieu = "Samsung", giaBan = 12890000, tonKho = 0, trangThai = TrangThaiSanPham.ConHang, maNCC = "NCC02" },
                        new SanPham { maSP = "SP019", tenSP = "Android Tivi Casper 43 inch 43FGA610", danhMuc = "Tivi", thuongHieu = "Casper", giaBan = 4990000, tonKho = 0, trangThai = TrangThaiSanPham.ConHang, maNCC = "NCC01" },

                        // -- Tủ lạnh
                        new SanPham { maSP = "SP020", tenSP = "Tủ lạnh LG Inverter 613 lít GR-B247JDS", danhMuc = "Tủ lạnh", thuongHieu = "LG", giaBan = 15990000, tonKho = 0, trangThai = TrangThaiSanPham.ConHang, maNCC = "NCC03" },
                        new SanPham { maSP = "SP021", tenSP = "Tủ lạnh Samsung Inverter 488 lít Bespoke", danhMuc = "Tủ lạnh", thuongHieu = "Samsung", giaBan = 18490000, tonKho = 0, trangThai = TrangThaiSanPham.ConHang, maNCC = "NCC02" },
                        new SanPham { maSP = "SP022", tenSP = "Tủ lạnh Aqua Inverter 189 lít AQR-T219FA", danhMuc = "Tủ lạnh", thuongHieu = "Aqua", giaBan = 4890000, tonKho = 0, trangThai = TrangThaiSanPham.ConHang, maNCC = "NCC01" },
                        new SanPham { maSP = "SP023", tenSP = "Tủ lạnh Toshiba Inverter 509 lít GR-RF605WI", danhMuc = "Tủ lạnh", thuongHieu = "Toshiba", giaBan = 21990000, tonKho = 0, trangThai = TrangThaiSanPham.ConHang, maNCC = "NCC01" },

                        // -- Máy lạnh
                        new SanPham { maSP = "SP024", tenSP = "Máy lạnh Panasonic Inverter 1.5 HP CU/CS", danhMuc = "Máy lạnh", thuongHieu = "Panasonic", giaBan = 12490000, tonKho = 0, trangThai = TrangThaiSanPham.ConHang, maNCC = "NCC01" },
                        new SanPham { maSP = "SP025", tenSP = "Máy lạnh LG Inverter 1 HP V10ENW1", danhMuc = "Máy lạnh", thuongHieu = "LG", giaBan = 7990000, tonKho = 0, trangThai = TrangThaiSanPham.ConHang, maNCC = "NCC03" },
                        new SanPham { maSP = "SP026", tenSP = "Máy lạnh Sharp Inverter 1 HP AH-X9XEW", danhMuc = "Máy lạnh", thuongHieu = "Sharp", giaBan = 6890000, tonKho = 0, trangThai = TrangThaiSanPham.ConHang, maNCC = "NCC01" },
                        new SanPham { maSP = "SP027", tenSP = "Máy lạnh Casper Inverter 1 HP TC-09IS36", danhMuc = "Máy lạnh", thuongHieu = "Casper", giaBan = 5990000, tonKho = 0, trangThai = TrangThaiSanPham.ConHang, maNCC = "NCC01" },

                        // -- Máy giặt
                        new SanPham { maSP = "SP028", tenSP = "Máy giặt Electrolux Inverter 10 kg EWF102", danhMuc = "Máy giặt", thuongHieu = "Electrolux", giaBan = 10490000, tonKho = 0, trangThai = TrangThaiSanPham.ConHang, maNCC = "NCC01" },
                        new SanPham { maSP = "SP029", tenSP = "Máy giặt Toshiba Inverter 9 kg AW-DK1000", danhMuc = "Máy giặt", thuongHieu = "Toshiba", giaBan = 6290000, tonKho = 0, trangThai = TrangThaiSanPham.ConHang, maNCC = "NCC01" },
                        new SanPham { maSP = "SP030", tenSP = "Máy giặt Samsung AI Inverter 10 kg WW10T", danhMuc = "Máy giặt", thuongHieu = "Samsung", giaBan = 9990000, tonKho = 0, trangThai = TrangThaiSanPham.ConHang, maNCC = "NCC02" },
                        new SanPham { maSP = "SP031", tenSP = "Máy giặt Aqua Inverter 9 kg AQD-D900F", danhMuc = "Máy giặt", thuongHieu = "Aqua", giaBan = 7490000, tonKho = 0, trangThai = TrangThaiSanPham.ConHang, maNCC = "NCC01" },

                        // -- Đồ Gia dụng
                        new SanPham { maSP = "SP032", tenSP = "Quạt điều hòa Sunhouse SHD7727", danhMuc = "Gia dụng", thuongHieu = "Sunhouse", giaBan = 2990000, tonKho = 0, trangThai = TrangThaiSanPham.ConHang, maNCC = "NCC01" },
                        new SanPham { maSP = "SP033", tenSP = "Nồi chiên không dầu Philips 6.2 lít", danhMuc = "Gia dụng", thuongHieu = "Philips", giaBan = 2590000, tonKho = 0, trangThai = TrangThaiSanPham.ConHang, maNCC = "NCC01" },
                        new SanPham { maSP = "SP034", tenSP = "Lò vi sóng Sharp 20 lít AR-205VN", danhMuc = "Gia dụng", thuongHieu = "Sharp", giaBan = 1290000, tonKho = 0, trangThai = TrangThaiSanPham.ConHang, maNCC = "NCC01" },
                        new SanPham { maSP = "SP035", tenSP = "Máy lọc nước RO Kangaroo 10 lõi KG100HA", danhMuc = "Gia dụng", thuongHieu = "Kangaroo", giaBan = 4890000, tonKho = 0, trangThai = TrangThaiSanPham.ConHang, maNCC = "NCC01" },
                        new SanPham { maSP = "SP036", tenSP = "Robot hút bụi lau nhà Xiaomi Vacuum Mop 2", danhMuc = "Gia dụng", thuongHieu = "Xiaomi", giaBan = 5490000, tonKho = 0, trangThai = TrangThaiSanPham.ConHang, maNCC = "NCC01" },
                        new SanPham { maSP = "SP037", tenSP = "Bếp từ hồng ngoại đôi Sunhouse SHB9101", danhMuc = "Gia dụng", thuongHieu = "Sunhouse", giaBan = 2990000, tonKho = 0, trangThai = TrangThaiSanPham.ConHang, maNCC = "NCC01" },
                        new SanPham { maSP = "SP038", tenSP = "Nồi cơm điện tử Toshiba 1.8 lít RC-18NMF", danhMuc = "Gia dụng", thuongHieu = "Toshiba", giaBan = 1990000, tonKho = 0, trangThai = TrangThaiSanPham.ConHang, maNCC = "NCC01" },
                        new SanPham { maSP = "SP039", tenSP = "Máy xay sinh tố Panasonic MX-M200", danhMuc = "Gia dụng", thuongHieu = "Panasonic", giaBan = 950000, tonKho = 0, trangThai = TrangThaiSanPham.ConHang, maNCC = "NCC01" },
                        new SanPham { maSP = "SP040", tenSP = "Bàn ủi hơi nước đứng Philips GC482", danhMuc = "Gia dụng", thuongHieu = "Philips", giaBan = 1890000, tonKho = 0, trangThai = TrangThaiSanPham.ConHang, maNCC = "NCC01" },

                        // -- Bổ sung
                        new SanPham { maSP = "SP041", tenSP = "Smart Tivi Sony 4K 65 inch KD-65X85K", danhMuc = "Tivi", thuongHieu = "Sony", giaBan = 21900000, tonKho = 0, trangThai = TrangThaiSanPham.ConHang, maNCC = "NCC04" },
                        new SanPham { maSP = "SP042", tenSP = "Google Tivi OLED Sony 4K 55 inch XR-55A80L", danhMuc = "Tivi", thuongHieu = "Sony", giaBan = 35900000, tonKho = 0, trangThai = TrangThaiSanPham.ConHang, maNCC = "NCC04" },
                        new SanPham { maSP = "SP043", tenSP = "Loa thanh Sony HT-S20R 400W 5.1", danhMuc = "Gia dụng", thuongHieu = "Sony", giaBan = 3490000, tonKho = 0, trangThai = TrangThaiSanPham.ConHang, maNCC = "NCC04" },
                        new SanPham { maSP = "SP044", tenSP = "Tai nghe Bluetooth Chụp Tai Sony WH-1000XM5", danhMuc = "Gia dụng", thuongHieu = "Sony", giaBan = 7990000, tonKho = 0, trangThai = TrangThaiSanPham.ConHang, maNCC = "NCC04" },
                        new SanPham { maSP = "SP045", tenSP = "Máy ảnh Mirrorless Sony Alpha A6400 (Body)", danhMuc = "Gia dụng", thuongHieu = "Sony", giaBan = 21490000, tonKho = 0, trangThai = TrangThaiSanPham.ConHang, maNCC = "NCC04" },
                        new SanPham { maSP = "SP046", tenSP = "Máy chơi game Sony PlayStation 5 (PS5)", danhMuc = "Gia dụng", thuongHieu = "Sony", giaBan = 14490000, tonKho = 0, trangThai = TrangThaiSanPham.ConHang, maNCC = "NCC04" },
                        new SanPham { maSP = "SP047", tenSP = "Loa Bluetooth Sony Extra Bass SRS-XB13", danhMuc = "Gia dụng", thuongHieu = "Sony", giaBan = 1190000, tonKho = 0, trangThai = TrangThaiSanPham.ConHang, maNCC = "NCC04" },

                        new SanPham { maSP = "SP048", tenSP = "Máy lạnh Panasonic Inverter 2 HP CU/CS-PU18XKH", danhMuc = "Máy lạnh", thuongHieu = "Panasonic", giaBan = 18490000, tonKho = 0, trangThai = TrangThaiSanPham.ConHang, maNCC = "NCC05" },
                        new SanPham { maSP = "SP049", tenSP = "Tủ lạnh Panasonic Inverter 498 lít NR-BX520WKVN", danhMuc = "Tủ lạnh", thuongHieu = "Panasonic", giaBan = 23500000, tonKho = 0, trangThai = TrangThaiSanPham.ConHang, maNCC = "NCC05" },
                        new SanPham { maSP = "SP050", tenSP = "Máy giặt Panasonic Inverter 10 Kg NA-V10FX1LVT", danhMuc = "Máy giặt", thuongHieu = "Panasonic", giaBan = 11990000, tonKho = 0, trangThai = TrangThaiSanPham.ConHang, maNCC = "NCC05" },
                        new SanPham { maSP = "SP051", tenSP = "Lò vi sóng Panasonic 25 lít NN-SM33NBYUE", danhMuc = "Gia dụng", thuongHieu = "Panasonic", giaBan = 2190000, tonKho = 0, trangThai = TrangThaiSanPham.ConHang, maNCC = "NCC05" },
                        new SanPham { maSP = "SP052", tenSP = "Máy hút bụi không dây Panasonic MC-SB30JW049", danhMuc = "Gia dụng", thuongHieu = "Panasonic", giaBan = 4590000, tonKho = 0, trangThai = TrangThaiSanPham.ConHang, maNCC = "NCC05" },
                        new SanPham { maSP = "SP053", tenSP = "Quạt đứng Panasonic F-409K", danhMuc = "Gia dụng", thuongHieu = "Panasonic", giaBan = 2890000, tonKho = 0, trangThai = TrangThaiSanPham.ConHang, maNCC = "NCC05" },
                        new SanPham { maSP = "SP054", tenSP = "Máy sấy tóc Panasonic EH-ND11-A645", danhMuc = "Gia dụng", thuongHieu = "Panasonic", giaBan = 290000, tonKho = 0, trangThai = TrangThaiSanPham.ConHang, maNCC = "NCC05" },
                        new SanPham { maSP = "SP055", tenSP = "Bàn ủi khô Panasonic NI-317TVRA", danhMuc = "Gia dụng", thuongHieu = "Panasonic", giaBan = 350000, tonKho = 0, trangThai = TrangThaiSanPham.ConHang, maNCC = "NCC05" }
                    };

                    context.SanPhams.AddRange(sanPhams);
                    context.SaveChanges();
                }

                if (!context.PhieuNhapKhos.Any())
                {
                    // NHẬP KHO HÀNG HÓA
                    var sanPhams = context.SanPhams.ToList();
                    var thietBis = new List<ThietBi>();
                    int countPN = 1;

                    foreach (var sp in sanPhams)
                    {
                        decimal giaNhapThucTe = sp.giaBan * 0.75m;
                        string maPhieu = $"PN{countPN:D3}";

                        var phieuNhap = new PhieuNhapKho
                        {
                            maPN = maPhieu,
                            ngayNhap = new DateTime(2024, 4, 15),
                            tongTien = giaNhapThucTe * 5,
                            trangThai = TrangThaiPhieuNhap.DaHoanThanh,
                            maNCC = sp.maNCC ?? "NCC01",
                            maND = "AD01",
                            maSP = sp.maSP,        
                            soLuongDuKien = 5       
                        };
                        context.PhieuNhapKhos.Add(phieuNhap);

                        for (int i = 1; i <= 5; i++)
                        {
                            thietBis.Add(new ThietBi
                            {
                                maIMEI = $"IMEI-{sp.maSP}-{i:D3}",
                                giaNhap = giaNhapThucTe,
                                trangThai = TrangThaiThietBi.SanSangBan,
                                maSP = sp.maSP,
                                maPN = maPhieu
                            });
                        }
                        sp.tonKho += 5;
                        countPN++;
                    }
                    context.ThietBis.AddRange(thietBis);
                    context.SaveChanges();

                    // BÁN HÀNG
                    var cauHinhDonHangMoi = new[]
                    {
                        new { MaHD = "HD001", Ngay = new DateTime(2024, 5, 20), MaKH = "KH01", MaSPs = new[] { "SP001", "SP003" } },
                        new { MaHD = "HD002", Ngay = new DateTime(2024, 5, 22), MaKH = "KH02", MaSPs = new[] { "SP006" } }, // Mua iPhone 15 Pro Max
                        new { MaHD = "HD003", Ngay = new DateTime(2024, 5, 25), MaKH = "KH03", MaSPs = new[] { "SP011", "SP033" } }, // Mua MacBook Air + Nồi chiên không dầu
                        new { MaHD = "HD004", Ngay = new DateTime(2024, 5, 28), MaKH = "KH01", MaSPs = new[] { "SP016" } }, // Mua Tivi LG 65 inch
                        new { MaHD = "HD005", Ngay = new DateTime(2024, 6, 1),  MaKH = "KH02", MaSPs = new[] { "SP021" } }, // Mua Tủ lạnh Samsung Bespoke
                        new { MaHD = "HD006", Ngay = new DateTime(2024, 6, 3),  MaKH = "KH03", MaSPs = new[] { "SP007" } }, // Mua Samsung Galaxy S24 Ultra
                        new { MaHD = "HD007", Ngay = new DateTime(2024, 6, 5),  MaKH = "KH01", MaSPs = new[] { "SP028" } }, // Mua Máy giặt Electrolux
                        new { MaHD = "HD008", Ngay = new DateTime(2024, 6, 8),  MaKH = "KH02", MaSPs = new[] { "SP024", "SP036" } }, // Mua Máy lạnh Panasonic + Robot hút bụi Xiaomi
                        new { MaHD = "HD009", Ngay = new DateTime(2024, 6, 10), MaKH = "KH03", MaSPs = new[] { "SP012" } }, // Mua Laptop Dell Inspiron
                        new { MaHD = "HD010", Ngay = new DateTime(2024, 6, 12), MaKH = "KH01", MaSPs = new[] { "SP038" } },  // Mua Nồi cơm điện Toshiba
                        
                        new { MaHD = "HD011", Ngay = new DateTime(2025, 5, 2),  MaKH = "KH04", MaSPs = new[] { "SP041" } }, // Mua TV Sony 65 inch
                        new { MaHD = "HD012", Ngay = new DateTime(2025, 5, 10), MaKH = "KH05", MaSPs = new[] { "SP042" } }, // Mua TV Sony OLED
                        new { MaHD = "HD013", Ngay = new DateTime(2025, 5, 15), MaKH = "KH06", MaSPs = new[] { "SP043" } }, // Mua Loa thanh Sony
                        new { MaHD = "HD014", Ngay = new DateTime(2025, 5, 22), MaKH = "KH07", MaSPs = new[] { "SP048" } }, // Mua Máy lạnh Panasonic 2HP
                        new { MaHD = "HD015", Ngay = new DateTime(2025, 5, 28), MaKH = "KH08", MaSPs = new[] { "SP049" } }, // Mua Tủ lạnh Panasonic 498L
                        new { MaHD = "HD016", Ngay = new DateTime(2025, 6, 2),  MaKH = "KH09", MaSPs = new[] { "SP050" } }, // Mua Máy giặt Panasonic
                        new { MaHD = "HD017", Ngay = new DateTime(2025, 6, 8),  MaKH = "KH10", MaSPs = new[] { "SP044" } }, // Mua Tai nghe Sony WH
                        new { MaHD = "HD018", Ngay = new DateTime(2025, 6, 14), MaKH = "KH11", MaSPs = new[] { "SP045" } }, // Mua Máy ảnh Sony A6400
                        new { MaHD = "HD019", Ngay = new DateTime(2025, 6, 20), MaKH = "KH12", MaSPs = new[] { "SP051" } }, // Mua Lò vi sóng Panasonic
                        new { MaHD = "HD020", Ngay = new DateTime(2025, 6, 25), MaKH = "KH13", MaSPs = new[] { "SP052" } }, // Mua Máy hút bụi Panasonic

                        new { MaHD = "HD021", Ngay = new DateTime(2026, 5, 1),  MaKH = "KH14", MaSPs = new[] { "SP046" } }, // Mua Máy PS5
                        new { MaHD = "HD022", Ngay = new DateTime(2026, 5, 7),  MaKH = "KH15", MaSPs = new[] { "SP047" } }, // Mua Loa Bluetooth Sony
                        new { MaHD = "HD023", Ngay = new DateTime(2026, 5, 12), MaKH = "KH04", MaSPs = new[] { "SP053" } }, // Mua Quạt đứng Panasonic
                        new { MaHD = "HD024", Ngay = new DateTime(2026, 5, 18), MaKH = "KH05", MaSPs = new[] { "SP054" } }, // Mua Máy sấy tóc Panasonic
                        new { MaHD = "HD025", Ngay = new DateTime(2026, 5, 25), MaKH = "KH06", MaSPs = new[] { "SP055" } }, // Mua Bàn ủi Panasonic
                        new { MaHD = "HD026", Ngay = new DateTime(2026, 6, 3),  MaKH = "KH07", MaSPs = new[] { "SP002" } }, // Mua TV Sony 55 inch (cũ)
                        new { MaHD = "HD027", Ngay = new DateTime(2026, 6, 9),  MaKH = "KH08", MaSPs = new[] { "SP004" } }, // Mua Tủ lạnh Panasonic (cũ)
                        new { MaHD = "HD028", Ngay = new DateTime(2026, 6, 15), MaKH = "KH09", MaSPs = new[] { "SP006" } }, // Mua iPhone 15 Pro Max (cũ)
                        new { MaHD = "HD029", Ngay = new DateTime(2026, 6, 21), MaKH = "KH10", MaSPs = new[] { "SP011" } }, // Mua MacBook Air M2 (cũ)
                        new { MaHD = "HD030", Ngay = new DateTime(2026, 6, 27), MaKH = "KH11", MaSPs = new[] { "SP016" } }  // Mua TV LG 65 inch (cũ)

                    };

                    foreach (var donHang in cauHinhDonHangMoi)
                    {
                        var hdMoi = new HoaDon
                        {
                            maHD = donHang.MaHD,
                            ngayLap = donHang.Ngay,
                            tongTien = 0,
                            maKH = donHang.MaKH,
                            maND = "NV01" 
                        };
                        context.HoaDons.Add(hdMoi);

                        decimal tongTienDonHang = 0;
                        foreach (var masp in donHang.MaSPs)
                        {
                            // Tìm thiết bị
                            var tbSieuThi = context.ThietBis.First(t => t.maSP == masp && t.trangThai == TrangThaiThietBi.SanSangBan);

                            // Tìm danh mục sản phẩm gốc
                            var sanPhamGoc = context.SanPhams.First(s => s.maSP == masp);

                            // Cập nhật trạng thái vòng đời thiết bị thành ĐÃ BÁN và gán mã hóa đơn
                            tbSieuThi.trangThai = TrangThaiThietBi.DaBan;
                            tbSieuThi.maHD = donHang.MaHD;

                            // Khấu trừ 1 sản phẩm trong kho tổng của cửa hàng
                            sanPhamGoc.tonKho--;

                            // Cộng dồn tiền vào hóa đơn
                            tongTienDonHang += sanPhamGoc.giaBan;
                        }

                        hdMoi.tongTien = tongTienDonHang;
                        context.SaveChanges();
                    }


                    // BẢO HÁNH
                    var cauHinhBaoHanh = new[]
                    {
                        new { MaPBH = "PBH001", MaHD = "HD001", MaSP = "SP001", Ngay = DateTime.Now, Loi = "Màn hình bị sọc...", GhiChu = "Khách bức xúc...", TrangThai = TrangThaiPhieuBaoHanh.DangSuaChua },
                        new { MaPBH = "PBH002", MaHD = "HD002", MaSP = "SP006", Ngay = new DateTime(2024, 7, 10), Loi = "iPhone nóng máy khi sạc, sụt pin nhanh.", GhiChu = "Khách mang kèm cáp sạc", TrangThai = TrangThaiPhieuBaoHanh.ChoKiemTra },
                        new { MaPBH = "PBH003", MaHD = "HD003", MaSP = "SP011", Ngay = new DateTime(2024, 8, 5), Loi = "MacBook bị kẹt phím Space không gõ được.", GhiChu = "Máy còn mới không trầy xước", TrangThai = TrangThaiPhieuBaoHanh.DangSuaChua },
                        new { MaPBH = "PBH004", MaHD = "HD004", MaSP = "SP016", Ngay = new DateTime(2024, 8, 20), Loi = "Tivi LG không dò được sóng Wifi.", GhiChu = "Đã thay card wifi mới", TrangThai = TrangThaiPhieuBaoHanh.DaHoanThanh },
                        new { MaPBH = "PBH005", MaHD = "HD005", MaSP = "SP021", Ngay = new DateTime(2024, 9, 2), Loi = "Ngăn mát tủ lạnh Samsung không lạnh.", GhiChu = "Đã bơm gas và vệ sinh", TrangThai = TrangThaiPhieuBaoHanh.DaTraKhach },
                        new { MaPBH = "PBH006", MaHD = "HD006", MaSP = "SP007", Ngay = new DateTime(2024, 9, 15), Loi = "Samsung S24 Ultra rơi vỡ nát màn hình.", GhiChu = "Lỗi do người dùng, không thuộc diện BH miễn phí.", TrangThai = TrangThaiPhieuBaoHanh.TuChoiBaoHanh },
                        new { MaPBH = "PBH007", MaHD = "HD007", MaSP = "SP028", Ngay = new DateTime(2024, 10, 1), Loi = "Máy giặt Electrolux kêu to, rung lắc mạnh.", GhiChu = "Cần kiểm tra phuộc nhún lồng giặt", TrangThai = TrangThaiPhieuBaoHanh.ChoKiemTra },
                        new { MaPBH = "PBH008", MaHD = "HD008", MaSP = "SP024", Ngay = new DateTime(2024, 10, 20), Loi = "Máy lạnh Panasonic cục nóng không chạy.", GhiChu = "Chờ linh kiện board mạch từ hãng", TrangThai = TrangThaiPhieuBaoHanh.DangSuaChua },
                        new { MaPBH = "PBH009", MaHD = "HD009", MaSP = "SP012", Ngay = new DateTime(2024, 11, 5), Loi = "Laptop Dell bị màn hình xanh liên tục.", GhiChu = "Đã cài lại Windows và update Driver", TrangThai = TrangThaiPhieuBaoHanh.DaHoanThanh },
                        new { MaPBH = "PBH010", MaHD = "HD010", MaSP = "SP038", Ngay = new DateTime(2024, 11, 25), Loi = "Nồi cơm cắm điện không lên nguồn.", GhiChu = "Đã thay mâm nhiệt, gọi khách ra lấy", TrangThai = TrangThaiPhieuBaoHanh.DaTraKhach },
                        new { MaPBH = "PBH011", MaHD = "HD011", MaSP = "SP041", Ngay = new DateTime(2025, 7, 5),  Loi = "Tivi Sony có đốm sáng trắng góc màn hình.", GhiChu = "Khách đòi đổi mới, cần kỹ thuật kiểm tra kỹ.", TrangThai = TrangThaiPhieuBaoHanh.ChoKiemTra },
                        new { MaPBH = "PBH012", MaHD = "HD012", MaSP = "SP042", Ngay = new DateTime(2025, 7, 12), Loi = "Tivi Sony OLED mở không lên hình, có tiếng tạch tạch.", GhiChu = "Nghi lỗi bo nguồn, đã nhận máy.", TrangThai = TrangThaiPhieuBaoHanh.DangSuaChua },
                        new { MaPBH = "PBH013", MaHD = "HD013", MaSP = "SP043", Ngay = new DateTime(2025, 7, 18), Loi = "Loa thanh Sony bị rè khi mở âm lượng lớn.", GhiChu = "Đã thay màng loa mới, âm thanh đã chuẩn.", TrangThai = TrangThaiPhieuBaoHanh.DaHoanThanh },
                        new { MaPBH = "PBH014", MaHD = "HD014", MaSP = "SP048", Ngay = new DateTime(2025, 7, 25), Loi = "Máy lạnh Panasonic chạy nhưng không lạnh, báo lỗi đèn timer.", GhiChu = "Đã xử lý xì và nạp lại gas, đã bàn giao cho khách.", TrangThai = TrangThaiPhieuBaoHanh.DaTraKhach },
                        new { MaPBH = "PBH015", MaHD = "HD015", MaSP = "SP049", Ngay = new DateTime(2025, 8, 1),  Loi = "Tủ lạnh Panasonic bị bể khay kính chịu lực ngăn đá.", GhiChu = "Lỗi do khách làm rơi đồ nặng, từ chối bảo hành miễn phí.", TrangThai = TrangThaiPhieuBaoHanh.TuChoiBaoHanh },
                        new { MaPBH = "PBH016", MaHD = "HD016", MaSP = "SP050", Ngay = new DateTime(2025, 8, 10), Loi = "Máy giặt Panasonic không thoát được nước khi vắt.", GhiChu = "Đang chờ thợ kiểm tra bơm xả.", TrangThai = TrangThaiPhieuBaoHanh.ChoKiemTra },
                        new { MaPBH = "PBH017", MaHD = "HD017", MaSP = "SP044", Ngay = new DateTime(2025, 8, 15), Loi = "Tai nghe Sony WH chống ồn chủ động không hoạt động.", GhiChu = "Đã nhận máy và chuyển lên trung tâm bảo hành hãng.", TrangThai = TrangThaiPhieuBaoHanh.DangSuaChua },
                        new { MaPBH = "PBH018", MaHD = "HD018", MaSP = "SP045", Ngay = new DateTime(2025, 8, 22), Loi = "Máy ảnh Sony A6400 bị kẹt màn trập, không bấm chụp được.", GhiChu = "Đã thay cụm màn trập mới, test ok.", TrangThai = TrangThaiPhieuBaoHanh.DaHoanThanh },
                        new { MaPBH = "PBH019", MaHD = "HD019", MaSP = "SP051", Ngay = new DateTime(2025, 8, 28), Loi = "Lò vi sóng Panasonic đĩa không quay khi hâm nóng.", GhiChu = "Thay motor đĩa quay, đã trả máy cho khách.", TrangThai = TrangThaiPhieuBaoHanh.DaTraKhach },
                        new { MaPBH = "PBH020", MaHD = "HD020", MaSP = "SP052", Ngay = new DateTime(2025, 9, 3),  Loi = "Máy hút bụi Panasonic sạc không vào điện.", GhiChu = "Chờ kiểm tra pin hoặc dock sạc.", TrangThai = TrangThaiPhieuBaoHanh.ChoKiemTra }
                    };

                    foreach (var bh in cauHinhBaoHanh)
                    {
                        var tbLoi = context.ThietBis.First(t => t.maHD == bh.MaHD && t.maSP == bh.MaSP);

                        // Lập phiếu bảo hành cho máy đó
                        var phieu = new PhieuBaoHanh
                        {
                            maPBH = bh.MaPBH,
                            ngayTiepNhan = bh.Ngay,
                            tinhTrangLoi = bh.Loi,
                            ghiChu = bh.GhiChu,
                            trangThai = bh.TrangThai,
                            maIMEI = tbLoi.maIMEI,
                            maND = "NV01"
                        };

                        // Logic trạng thái thiết bị
                        // - Nếu TỪ CHỐI BẢO HÀNH hoặc ĐÃ TRẢ KHÁCH -> Máy về tay khách dùng bình thường -> Trạng thái DaBan
                        // - Nếu đang CHỜ KIỂM TRA, ĐANG SỬA, ĐÃ HOÀN THÀNH (nhưng chưa trả) -> Máy nằm lại tiệm -> Trạng thái LoiHuHong
                        if (bh.TrangThai == TrangThaiPhieuBaoHanh.TuChoiBaoHanh || bh.TrangThai == TrangThaiPhieuBaoHanh.DaTraKhach)
                        {
                            tbLoi.trangThai = TrangThaiThietBi.DaBan;
                        }
                        else
                        {
                            tbLoi.trangThai = TrangThaiThietBi.LoiHuHong;
                        }

                        context.PhieuBaoHanhs.Add(phieu);
                    }
                    context.SaveChanges();
                }
            }
        }
    }
}