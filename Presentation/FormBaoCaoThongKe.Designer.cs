namespace Presentation
{
    partial class FormBaoCaoThongKe
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblTuNgay = new System.Windows.Forms.Label();
            this.dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            this.lblDenNgay = new System.Windows.Forms.Label();
            this.dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            this.btnThongKe = new System.Windows.Forms.Button();
            this.btnXuatExcel = new System.Windows.Forms.Button();
            this.lblThongBao = new System.Windows.Forms.Label();
            this.tlpCards = new System.Windows.Forms.TableLayoutPanel();
            this.pnlTongThu = new System.Windows.Forms.Panel();
            this.lblGiaTriTongThu = new System.Windows.Forms.Label();
            this.lblTitleTongThu = new System.Windows.Forms.Label();
            this.pnlTongChi = new System.Windows.Forms.Panel();
            this.lblGiaTriTongChi = new System.Windows.Forms.Label();
            this.lblTitleTongChi = new System.Windows.Forms.Label();
            this.pnlLoiNhuan = new System.Windows.Forms.Panel();
            this.lblGiaTriLoiNhuan = new System.Windows.Forms.Label();
            this.lblTitleLoiNhuan = new System.Windows.Forms.Label();
            this.tlpCharts = new System.Windows.Forms.TableLayoutPanel();
            this.chartThuChi = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartLoiNhuan = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.pnlTop.SuspendLayout();
            this.tlpCards.SuspendLayout();
            this.pnlTongThu.SuspendLayout();
            this.pnlTongChi.SuspendLayout();
            this.pnlLoiNhuan.SuspendLayout();
            this.tlpCharts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartThuChi)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartLoiNhuan)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.White;
            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Controls.Add(this.lblTuNgay);
            this.pnlTop.Controls.Add(this.dtpTuNgay);
            this.pnlTop.Controls.Add(this.lblDenNgay);
            this.pnlTop.Controls.Add(this.dtpDenNgay);
            this.pnlTop.Controls.Add(this.btnThongKe);
            this.pnlTop.Controls.Add(this.btnXuatExcel);
            this.pnlTop.Controls.Add(this.lblThongBao);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(914, 112);
            this.pnlTop.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(22, 19);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(191, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Thông tin chi tiết";
            // 
            // lblTuNgay
            // 
            this.lblTuNgay.AutoSize = true;
            this.lblTuNgay.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTuNgay.Location = new System.Drawing.Point(26, 75);
            this.lblTuNgay.Name = "lblTuNgay";
            this.lblTuNgay.Size = new System.Drawing.Size(61, 19);
            this.lblTuNgay.TabIndex = 1;
            this.lblTuNgay.Text = "Từ ngày:";
            // 
            // dtpTuNgay
            // 
            this.dtpTuNgay.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTuNgay.Location = new System.Drawing.Point(96, 70);
            this.dtpTuNgay.Name = "dtpTuNgay";
            this.dtpTuNgay.Size = new System.Drawing.Size(132, 27);
            this.dtpTuNgay.TabIndex = 2;
            // 
            // lblDenNgay
            // 
            this.lblDenNgay.AutoSize = true;
            this.lblDenNgay.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDenNgay.Location = new System.Drawing.Point(245, 75);
            this.lblDenNgay.Name = "lblDenNgay";
            this.lblDenNgay.Size = new System.Drawing.Size(71, 19);
            this.lblDenNgay.TabIndex = 3;
            this.lblDenNgay.Text = "Đến ngày:";
            // 
            // dtpDenNgay
            // 
            this.dtpDenNgay.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDenNgay.Location = new System.Drawing.Point(324, 70);
            this.dtpDenNgay.Name = "dtpDenNgay";
            this.dtpDenNgay.Size = new System.Drawing.Size(132, 27);
            this.dtpDenNgay.TabIndex = 4;
            // 
            // btnThongKe
            // 
            this.btnThongKe.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.btnThongKe.FlatAppearance.BorderSize = 0;
            this.btnThongKe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThongKe.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnThongKe.ForeColor = System.Drawing.Color.White;
            this.btnThongKe.Location = new System.Drawing.Point(472, 66);
            this.btnThongKe.Name = "btnThongKe";
            this.btnThongKe.Size = new System.Drawing.Size(122, 38);
            this.btnThongKe.TabIndex = 5;
            this.btnThongKe.Text = "LỌC DỮ LIỆU";
            this.btnThongKe.UseVisualStyleBackColor = false;
            // 
            // btnXuatExcel
            // 
            this.btnXuatExcel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnXuatExcel.BackColor = System.Drawing.Color.White;
            this.btnXuatExcel.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.btnXuatExcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXuatExcel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnXuatExcel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnXuatExcel.Location = new System.Drawing.Point(752, 66);
            this.btnXuatExcel.Name = "btnXuatExcel";
            this.btnXuatExcel.Size = new System.Drawing.Size(131, 38);
            this.btnXuatExcel.TabIndex = 7;
            this.btnXuatExcel.Text = "XUẤT EXCEL";
            this.btnXuatExcel.UseVisualStyleBackColor = false;
            // 
            // lblThongBao
            // 
            this.lblThongBao.AutoSize = true;
            this.lblThongBao.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblThongBao.ForeColor = System.Drawing.Color.Red;
            this.lblThongBao.Location = new System.Drawing.Point(604, 75);
            this.lblThongBao.Name = "lblThongBao";
            this.lblThongBao.Size = new System.Drawing.Size(0, 15);
            this.lblThongBao.TabIndex = 6;
            // 
            // tlpCards
            // 
            this.tlpCards.ColumnCount = 3;
            this.tlpCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpCards.Controls.Add(this.pnlTongThu, 0, 0);
            this.tlpCards.Controls.Add(this.pnlTongChi, 1, 0);
            this.tlpCards.Controls.Add(this.pnlLoiNhuan, 2, 0);
            this.tlpCards.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpCards.Location = new System.Drawing.Point(0, 112);
            this.tlpCards.Name = "tlpCards";
            this.tlpCards.RowCount = 1;
            this.tlpCards.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpCards.Size = new System.Drawing.Size(914, 169);
            this.tlpCards.TabIndex = 1;
            // 
            // pnlTongThu
            // 
            this.pnlTongThu.BackColor = System.Drawing.Color.White;
            this.pnlTongThu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTongThu.Controls.Add(this.lblGiaTriTongThu);
            this.pnlTongThu.Controls.Add(this.lblTitleTongThu);
            this.pnlTongThu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTongThu.Location = new System.Drawing.Point(18, 19);
            this.pnlTongThu.Margin = new System.Windows.Forms.Padding(18, 19, 9, 19);
            this.pnlTongThu.Name = "pnlTongThu";
            this.pnlTongThu.Size = new System.Drawing.Size(277, 131);
            this.pnlTongThu.TabIndex = 0;
            // 
            // lblGiaTriTongThu
            // 
            this.lblGiaTriTongThu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblGiaTriTongThu.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblGiaTriTongThu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(185)))), ((int)(((byte)(129)))));
            this.lblGiaTriTongThu.Location = new System.Drawing.Point(0, 47);
            this.lblGiaTriTongThu.Name = "lblGiaTriTongThu";
            this.lblGiaTriTongThu.Size = new System.Drawing.Size(275, 82);
            this.lblGiaTriTongThu.TabIndex = 1;
            this.lblGiaTriTongThu.Text = "0 VNĐ";
            this.lblGiaTriTongThu.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblTitleTongThu
            // 
            this.lblTitleTongThu.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitleTongThu.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblTitleTongThu.ForeColor = System.Drawing.Color.DimGray;
            this.lblTitleTongThu.Location = new System.Drawing.Point(0, 0);
            this.lblTitleTongThu.Name = "lblTitleTongThu";
            this.lblTitleTongThu.Padding = new System.Windows.Forms.Padding(0, 14, 0, 0);
            this.lblTitleTongThu.Size = new System.Drawing.Size(275, 47);
            this.lblTitleTongThu.TabIndex = 0;
            this.lblTitleTongThu.Text = "Tổng doanh thu";
            this.lblTitleTongThu.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlTongChi
            // 
            this.pnlTongChi.BackColor = System.Drawing.Color.White;
            this.pnlTongChi.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTongChi.Controls.Add(this.lblGiaTriTongChi);
            this.pnlTongChi.Controls.Add(this.lblTitleTongChi);
            this.pnlTongChi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTongChi.Location = new System.Drawing.Point(313, 19);
            this.pnlTongChi.Margin = new System.Windows.Forms.Padding(9, 19, 9, 19);
            this.pnlTongChi.Name = "pnlTongChi";
            this.pnlTongChi.Size = new System.Drawing.Size(286, 131);
            this.pnlTongChi.TabIndex = 1;
            // 
            // lblGiaTriTongChi
            // 
            this.lblGiaTriTongChi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblGiaTriTongChi.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblGiaTriTongChi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(68)))), ((int)(((byte)(81)))));
            this.lblGiaTriTongChi.Location = new System.Drawing.Point(0, 47);
            this.lblGiaTriTongChi.Name = "lblGiaTriTongChi";
            this.lblGiaTriTongChi.Size = new System.Drawing.Size(284, 82);
            this.lblGiaTriTongChi.TabIndex = 1;
            this.lblGiaTriTongChi.Text = "0 VNĐ";
            this.lblGiaTriTongChi.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblTitleTongChi
            // 
            this.lblTitleTongChi.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitleTongChi.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblTitleTongChi.ForeColor = System.Drawing.Color.DimGray;
            this.lblTitleTongChi.Location = new System.Drawing.Point(0, 0);
            this.lblTitleTongChi.Name = "lblTitleTongChi";
            this.lblTitleTongChi.Padding = new System.Windows.Forms.Padding(0, 14, 0, 0);
            this.lblTitleTongChi.Size = new System.Drawing.Size(284, 47);
            this.lblTitleTongChi.TabIndex = 0;
            this.lblTitleTongChi.Text = "Tổng chi phí (Giá vốn)";
            this.lblTitleTongChi.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlLoiNhuan
            // 
            this.pnlLoiNhuan.BackColor = System.Drawing.Color.White;
            this.pnlLoiNhuan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlLoiNhuan.Controls.Add(this.lblGiaTriLoiNhuan);
            this.pnlLoiNhuan.Controls.Add(this.lblTitleLoiNhuan);
            this.pnlLoiNhuan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLoiNhuan.Location = new System.Drawing.Point(617, 19);
            this.pnlLoiNhuan.Margin = new System.Windows.Forms.Padding(9, 19, 18, 19);
            this.pnlLoiNhuan.Name = "pnlLoiNhuan";
            this.pnlLoiNhuan.Size = new System.Drawing.Size(279, 131);
            this.pnlLoiNhuan.TabIndex = 2;
            // 
            // lblGiaTriLoiNhuan
            // 
            this.lblGiaTriLoiNhuan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblGiaTriLoiNhuan.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblGiaTriLoiNhuan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(70)))), ((int)(((byte)(229)))));
            this.lblGiaTriLoiNhuan.Location = new System.Drawing.Point(0, 47);
            this.lblGiaTriLoiNhuan.Name = "lblGiaTriLoiNhuan";
            this.lblGiaTriLoiNhuan.Size = new System.Drawing.Size(277, 82);
            this.lblGiaTriLoiNhuan.TabIndex = 1;
            this.lblGiaTriLoiNhuan.Text = "0 VNĐ";
            this.lblGiaTriLoiNhuan.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblTitleLoiNhuan
            // 
            this.lblTitleLoiNhuan.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitleLoiNhuan.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblTitleLoiNhuan.ForeColor = System.Drawing.Color.DimGray;
            this.lblTitleLoiNhuan.Location = new System.Drawing.Point(0, 0);
            this.lblTitleLoiNhuan.Name = "lblTitleLoiNhuan";
            this.lblTitleLoiNhuan.Padding = new System.Windows.Forms.Padding(0, 14, 0, 0);
            this.lblTitleLoiNhuan.Size = new System.Drawing.Size(277, 47);
            this.lblTitleLoiNhuan.TabIndex = 0;
            this.lblTitleLoiNhuan.Text = "Lợi nhuận ròng";
            this.lblTitleLoiNhuan.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tlpCharts
            // 
            this.tlpCharts.ColumnCount = 2;
            this.tlpCharts.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpCharts.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpCharts.Controls.Add(this.chartThuChi, 0, 0);
            this.tlpCharts.Controls.Add(this.chartLoiNhuan, 1, 0);
            this.tlpCharts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpCharts.Location = new System.Drawing.Point(0, 281);
            this.tlpCharts.Name = "tlpCharts";
            this.tlpCharts.Padding = new System.Windows.Forms.Padding(18, 0, 18, 18);
            this.tlpCharts.RowCount = 1;
            this.tlpCharts.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpCharts.Size = new System.Drawing.Size(914, 357);
            this.tlpCharts.TabIndex = 2;
            // 
            // chartThuChi
            // 
            chartArea1.Name = "ChartArea1";
            this.chartThuChi.ChartAreas.Add(chartArea1);
            this.chartThuChi.Dock = System.Windows.Forms.DockStyle.Fill;
            legend1.Name = "Legend1";
            this.chartThuChi.Legends.Add(legend1);
            this.chartThuChi.Location = new System.Drawing.Point(21, 3);
            this.chartThuChi.Name = "chartThuChi";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.chartThuChi.Series.Add(series1);
            this.chartThuChi.Size = new System.Drawing.Size(433, 333);
            this.chartThuChi.TabIndex = 0;
            this.chartThuChi.Text = "chart1";
            // 
            // chartLoiNhuan
            // 
            chartArea2.Name = "ChartArea1";
            this.chartLoiNhuan.ChartAreas.Add(chartArea2);
            this.chartLoiNhuan.Dock = System.Windows.Forms.DockStyle.Fill;
            legend2.Name = "Legend1";
            this.chartLoiNhuan.Legends.Add(legend2);
            this.chartLoiNhuan.Location = new System.Drawing.Point(460, 3);
            this.chartLoiNhuan.Name = "chartLoiNhuan";
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            this.chartLoiNhuan.Series.Add(series2);
            this.chartLoiNhuan.Size = new System.Drawing.Size(433, 333);
            this.chartLoiNhuan.TabIndex = 1;
            this.chartLoiNhuan.Text = "chart2";
            // 
            // FormBaoCaoThongKe
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.ClientSize = new System.Drawing.Size(914, 638);
            this.Controls.Add(this.tlpCharts);
            this.Controls.Add(this.tlpCards);
            this.Controls.Add(this.pnlTop);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FormBaoCaoThongKe";
            this.Text = "Báo cáo thống kê";
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.tlpCards.ResumeLayout(false);
            this.pnlTongThu.ResumeLayout(false);
            this.pnlTongChi.ResumeLayout(false);
            this.pnlLoiNhuan.ResumeLayout(false);
            this.tlpCharts.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartThuChi)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartLoiNhuan)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblTuNgay;
        private System.Windows.Forms.DateTimePicker dtpTuNgay;
        private System.Windows.Forms.Label lblDenNgay;
        private System.Windows.Forms.DateTimePicker dtpDenNgay;
        private System.Windows.Forms.Button btnThongKe;
        private System.Windows.Forms.Button btnXuatExcel;
        private System.Windows.Forms.Label lblThongBao;
        private System.Windows.Forms.TableLayoutPanel tlpCards;
        private System.Windows.Forms.Panel pnlTongThu;
        private System.Windows.Forms.Label lblTitleTongThu;
        private System.Windows.Forms.Label lblGiaTriTongThu;
        private System.Windows.Forms.Panel pnlTongChi;
        private System.Windows.Forms.Label lblTitleTongChi;
        private System.Windows.Forms.Label lblGiaTriTongChi;
        private System.Windows.Forms.Panel pnlLoiNhuan;
        private System.Windows.Forms.Label lblTitleLoiNhuan;
        private System.Windows.Forms.Label lblGiaTriLoiNhuan;
        private System.Windows.Forms.TableLayoutPanel tlpCharts;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartThuChi;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartLoiNhuan;
    }
}