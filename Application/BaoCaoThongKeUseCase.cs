using Infrastructure;
using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Application
{
    public class DuLieuBieuDoTheoNgay
    {
        public string? Ngay { get; set; }
        public decimal Thu { get; set; }
        public decimal Chi { get; set; }
        public decimal LoiNhuan => Thu - Chi;
    }

    public class BaoCaoThongKeUseCase
    {
        private readonly HoaDonRepository _hoaDonRepo = new HoaDonRepository();

        public decimal tongThu { get; private set; }
        public decimal tongChi { get; private set; }
        public decimal loiNhuan { get; private set; }

        public List<DuLieuBieuDoTheoNgay> DuLieuBieuDo { get; private set; } = new List<DuLieuBieuDoTheoNgay>();

        public string xuLyThongKe(DateTime tuNgay, DateTime denNgay)
        {
            if (tuNgay > denNgay) return "LoiThoiGian";

            var danhSachHoaDon = _hoaDonRepo.layDanhSachTheoThoiGian(tuNgay, denNgay);

            if (!danhSachHoaDon.Any())
            {
                tongThu = 0; tongChi = 0; loiNhuan = 0;
                DuLieuBieuDo.Clear();
                return "KhongCoDuLieu";
            }

            tongThu = danhSachHoaDon.Sum(hd => hd.tongTien);
            tongChi = danhSachHoaDon.SelectMany(hd => hd.thietBis).Sum(tb => tb.giaNhap);

            loiNhuan = tongThu - tongChi;

            // XỬ LÝ NHÓM DỮ LIỆU BIỂU ĐỒ
            DuLieuBieuDo.Clear();
            var nhomTheoNgay = danhSachHoaDon.GroupBy(hd => hd.ngayLap.Date);

            foreach (var group in nhomTheoNgay)
            {
                decimal thuNgay = group.Sum(hd => hd.tongTien);
                decimal chiNgay = group.SelectMany(hd => hd.thietBis).Sum(tb => tb.giaNhap);

                DuLieuBieuDo.Add(new DuLieuBieuDoTheoNgay
                {
                    Ngay = group.Key.ToString("dd/MM"),
                    Thu = thuNgay,
                    Chi = chiNgay
                });
            }

            DuLieuBieuDo = DuLieuBieuDo.OrderBy(x => x.Ngay).ToList();

            return "ThanhCong";
        }

        // XUẤT EXCEL BÁO CÁO DOANH THU
        public string xuatBaoCaoExcel(string duongDanLuuFile, DateTime tuNgay, DateTime denNgay)
        {
            try
            {
                var danhSachHoaDon = _hoaDonRepo.layDanhSachTheoThoiGian(tuNgay, denNgay);
                if (!danhSachHoaDon.Any()) return "Loi_Không có dữ liệu để xuất.";

                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("BaoCaoDoanhThu");

                    // Tạo Tiêu đề Báo Cáo
                    worksheet.Cell(1, 1).Value = "BÁO CÁO DOANH THU & LỢI NHUẬN ĐIỆN MÁY";
                    worksheet.Range("A1:G1").Merge().Style.Font.SetBold().Font.FontSize = 16;
                    worksheet.Range("A1:G1").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                    worksheet.Cell(2, 1).Value = $"Từ ngày: {tuNgay:dd/MM/yyyy} - Đến ngày: {denNgay:dd/MM/yyyy}";
                    worksheet.Range("A2:G2").Merge().Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                    // Tạo Header Cột
                    string[] headers = { "STT", "Ngày Lập", "Mã Hóa Đơn", "Số Lượng Máy", "Giá Vốn (Chi)", "Doanh Thu (Thu)", "Lợi Nhuận" };
                    for (int i = 0; i < headers.Length; i++)
                    {
                        var cell = worksheet.Cell(4, i + 1);
                        cell.Value = headers[i];
                        cell.Style.Font.Bold = true;
                        cell.Style.Fill.BackgroundColor = XLColor.LightGray;
                        cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    }

                    // Đổ Dữ liệu
                    int row = 5;
                    int stt = 1;
                    foreach (var hd in danhSachHoaDon)
                    {
                        decimal chiPhiHD = hd.thietBis.Sum(t => t.giaNhap);
                        decimal loiNhuanHD = hd.tongTien - chiPhiHD;

                        worksheet.Cell(row, 1).Value = stt++;
                        worksheet.Cell(row, 2).Value = hd.ngayLap.ToString("dd/MM/yyyy HH:mm");
                        worksheet.Cell(row, 3).Value = hd.maHD;
                        worksheet.Cell(row, 4).Value = hd.thietBis.Count;

                        worksheet.Cell(row, 5).Value = chiPhiHD;
                        worksheet.Cell(row, 5).Style.NumberFormat.Format = "#,##0";

                        worksheet.Cell(row, 6).Value = hd.tongTien;
                        worksheet.Cell(row, 6).Style.NumberFormat.Format = "#,##0";

                        worksheet.Cell(row, 7).Value = loiNhuanHD;
                        worksheet.Cell(row, 7).Style.NumberFormat.Format = "#,##0";

                        row++;
                    }

                    // Dòng Tổng Cộng
                    worksheet.Cell(row, 3).Value = "TỔNG CỘNG:";
                    worksheet.Cell(row, 3).Style.Font.Bold = true;

                    worksheet.Cell(row, 5).FormulaA1 = $"SUM(E5:E{row - 1})";
                    worksheet.Cell(row, 5).Style.NumberFormat.Format = "#,##0";
                    worksheet.Cell(row, 5).Style.Font.Bold = true;

                    worksheet.Cell(row, 6).FormulaA1 = $"SUM(F5:F{row - 1})";
                    worksheet.Cell(row, 6).Style.NumberFormat.Format = "#,##0";
                    worksheet.Cell(row, 6).Style.Font.Bold = true;

                    worksheet.Cell(row, 7).FormulaA1 = $"SUM(G5:G{row - 1})";
                    worksheet.Cell(row, 7).Style.NumberFormat.Format = "#,##0";
                    worksheet.Cell(row, 7).Style.Font.Bold = true;

                    // Chỉnh độ rộng cột tự động
                    worksheet.Columns().AdjustToContents();

                    workbook.SaveAs(duongDanLuuFile);
                }
                return "XuatExcelThanhCong";
            }
            catch (Exception ex)
            {
                return $"Loi_Lỗi khi xuất file: {ex.Message}";
            }
        }
    }
}