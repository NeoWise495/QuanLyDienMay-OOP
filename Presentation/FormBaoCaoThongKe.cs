using Application;
using System;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Presentation
{
    public partial class FormBaoCaoThongKe : Form
    {
        private BaoCaoThongKeUseCase _baoCaoUseCase;

        public FormBaoCaoThongKe()
        {
            InitializeComponent();
            _baoCaoUseCase = new BaoCaoThongKeUseCase();

            // Set ngày 
            dtpTuNgay.Value = new DateTime(2000, 1, 1);
            dtpDenNgay.Value = DateTime.Now;

            UIHelper.FormatPrimaryButton(btnThongKe);
            UIHelper.FormatSecondaryButton(btnXuatExcel);

            ThucHienThongKe();
            DangKySuKien();
        }

        private void DangKySuKien()
        {
            btnThongKe.Click += BtnThongKe_Click;
            btnXuatExcel.Click += BtnXuatExcel_Click;
        }

        private void BtnThongKe_Click(object sender, EventArgs e)
        {
            ThucHienThongKe();
        }

        private void ThucHienThongKe()
        {
            lblThongBao.Text = "";
            DateTime tuNgay = dtpTuNgay.Value.Date;
            DateTime denNgay = dtpDenNgay.Value.Date.AddDays(1).AddTicks(-1);

            string ketQua = _baoCaoUseCase.xuLyThongKe(tuNgay, denNgay);

            if (ketQua == "LoiThoiGian")
            {
                lblThongBao.Text = "Lỗi! Từ ngày không được lớn hơn Đến ngày.";
                ResetGiaoDien();
                return;
            }

            if (ketQua == "KhongCoDuLieu")
            {
                lblThongBao.Text = "Không có giao dịch nào trong khoảng thời gian này.";
                ResetGiaoDien();
                return;
            }

            // Cập nhật 3 Card Tóm tắt
            lblGiaTriTongThu.Text = _baoCaoUseCase.tongThu.ToString("N0") + " đ";
            lblGiaTriTongChi.Text = _baoCaoUseCase.tongChi.ToString("N0") + " đ";
            lblGiaTriLoiNhuan.Text = _baoCaoUseCase.loiNhuan.ToString("N0") + " đ";

            // Vẽ 2 Biểu Đồ
            VeBieuDoThuChi();
            VeBieuDoLoiNhuan();
        }

        // VẼ BIỂU ĐỒ BẰNG DATA VISUALIZATION
        private void VeBieuDoThuChi()
        {
            if (chartThuChi.ChartAreas.Count == 0) chartThuChi.ChartAreas.Add(new ChartArea());
            if (chartThuChi.Legends.Count == 0) chartThuChi.Legends.Add(new Legend());

            chartThuChi.Series.Clear();
            chartThuChi.Titles.Clear();
            chartThuChi.ChartAreas[0].AxisX.MajorGrid.LineColor = Color.LightGray;
            chartThuChi.ChartAreas[0].AxisY.MajorGrid.LineColor = Color.LightGray;

            chartThuChi.Titles.Add("Doanh thu vs Chi phí").Font = new Font("Segoe UI", 12F, FontStyle.Bold);

            // Tạo cột Doanh thu
            Series seriesThu = new Series("Doanh thu")
            {
                ChartType = SeriesChartType.Column,
                Color = Color.FromArgb(16, 185, 129),
                IsValueShownAsLabel = false
            };

            // Tạo cột Chi phí
            Series seriesChi = new Series("Chi phí")
            {
                ChartType = SeriesChartType.Column,
                Color = Color.FromArgb(239, 68, 68), // Red
                IsValueShownAsLabel = false
            };

            // Đổ dữ liệu từ UseCase vào
            foreach (var item in _baoCaoUseCase.DuLieuBieuDo)
            {
                seriesThu.Points.AddXY(item.Ngay, item.Thu);
                seriesChi.Points.AddXY(item.Ngay, item.Chi);
            }

            chartThuChi.Series.Add(seriesThu);
            chartThuChi.Series.Add(seriesChi);

            // Hiện chú thích
            chartThuChi.Legends[0].Docking = Docking.Bottom;
            chartThuChi.Legends[0].Alignment = StringAlignment.Center;
        }

        private void VeBieuDoLoiNhuan()
        {
            if (chartLoiNhuan.ChartAreas.Count == 0) chartLoiNhuan.ChartAreas.Add(new ChartArea());
            if (chartLoiNhuan.Legends.Count == 0) chartLoiNhuan.Legends.Add(new Legend());

            chartLoiNhuan.Series.Clear();
            chartLoiNhuan.Titles.Clear();
            chartLoiNhuan.ChartAreas[0].AxisX.MajorGrid.LineColor = Color.LightGray;
            chartLoiNhuan.ChartAreas[0].AxisY.MajorGrid.LineColor = Color.LightGray;

            chartLoiNhuan.Titles.Add("Biểu đồ Xu hướng Lợi nhuận").Font = new Font("Segoe UI", 12F, FontStyle.Bold);

            // Tạo Đường Cong 
            Series seriesLoiNhuan = new Series("Lợi nhuận")
            {
                ChartType = SeriesChartType.Spline, // Spline tạo đường cong mượt mà
                BorderWidth = 3,
                Color = Color.FromArgb(79, 70, 229),
                MarkerStyle = MarkerStyle.Circle,
                MarkerSize = 8,
                IsValueShownAsLabel = true, // Hiện số trên các đỉnh
                LabelForeColor = Color.DimGray
            };

            foreach (var item in _baoCaoUseCase.DuLieuBieuDo)
            {
                seriesLoiNhuan.Points.AddXY(item.Ngay, item.LoiNhuan);
            }

            chartLoiNhuan.Series.Add(seriesLoiNhuan);
            chartLoiNhuan.Legends[0].Docking = Docking.Bottom;
        }

        private void ResetGiaoDien()
        {
            lblGiaTriTongThu.Text = "0 đ";
            lblGiaTriTongChi.Text = "0 đ";
            lblGiaTriLoiNhuan.Text = "0 đ";
            chartThuChi.Series.Clear();
            chartLoiNhuan.Series.Clear();
        }

        private void BtnXuatExcel_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Excel Workbook|*.xlsx";
                sfd.FileName = $"BaoCaoKinhDoanh_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    DateTime tuNgay = dtpTuNgay.Value.Date;
                    DateTime denNgay = dtpDenNgay.Value.Date.AddDays(1).AddTicks(-1);

                    string ketQua = _baoCaoUseCase.xuatBaoCaoExcel(sfd.FileName, tuNgay, denNgay);

                    if (ketQua == "XuatExcelThanhCong")
                    {
                        MessageBox.Show("Xuất báo cáo Excel thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        lblThongBao.Text = ketQua;
                    }
                }
            }
        }
    }
}