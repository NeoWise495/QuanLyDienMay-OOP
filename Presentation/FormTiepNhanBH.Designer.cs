namespace Presentation
{
    partial class FormTiepNhanBH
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
            lblTitle = new Label();
            lblIMEI = new Label();
            txtIMEI = new TextBox();
            btnTraCuu = new Button();
            lblInfoThietBi = new Label();
            lblTrinhTrangLoi = new Label();
            txtTinhTrangLoi = new TextBox();
            btnTuChoi = new Button();
            lblThongBao = new Label();
            btnTiepNhan = new Button();
            txtGhiChu = new TextBox();
            lblGhiChu = new Label();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(17, 24, 39);
            lblTitle.Location = new Point(22, 19);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(254, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "TẠO PHIẾU BẢO HÀNH";
            // 
            // lblIMEI
            // 
            lblIMEI.AutoSize = true;
            lblIMEI.Font = new Font("Segoe UI", 9F);
            lblIMEI.ForeColor = Color.DimGray;
            lblIMEI.Location = new Point(23, 75);
            lblIMEI.Name = "lblIMEI";
            lblIMEI.Size = new Size(122, 15);
            lblIMEI.TabIndex = 1;
            lblIMEI.Text = "Nhập mã IMEI tra cứu";
            // 
            // txtIMEI
            // 
            txtIMEI.Location = new Point(26, 98);
            txtIMEI.Name = "txtIMEI";
            txtIMEI.Size = new Size(246, 23);
            txtIMEI.TabIndex = 2;
            // 
            // btnTraCuu
            // 
            btnTraCuu.Location = new Point(280, 98);
            btnTraCuu.Name = "btnTraCuu";
            btnTraCuu.Size = new Size(88, 30);
            btnTraCuu.TabIndex = 3;
            btnTraCuu.Text = "TÌM KIẾM";
            btnTraCuu.UseVisualStyleBackColor = true;
            // 
            // lblInfoThietBi
            // 
            lblInfoThietBi.BackColor = Color.FromArgb(243, 244, 246);
            lblInfoThietBi.Font = new Font("Segoe UI", 10F);
            lblInfoThietBi.ForeColor = Color.FromArgb(55, 65, 81);
            lblInfoThietBi.Location = new Point(26, 145);
            lblInfoThietBi.Name = "lblInfoThietBi";
            lblInfoThietBi.Padding = new Padding(13, 14, 13, 14);
            lblInfoThietBi.Size = new Size(341, 94);
            lblInfoThietBi.TabIndex = 4;
            lblInfoThietBi.Text = "Chưa có thông tin thiết bị...";
            // 
            // lblTrinhTrangLoi
            // 
            lblTrinhTrangLoi.AutoSize = true;
            lblTrinhTrangLoi.Font = new Font("Segoe UI", 9F);
            lblTrinhTrangLoi.ForeColor = Color.DimGray;
            lblTrinhTrangLoi.Location = new Point(23, 258);
            lblTrinhTrangLoi.Name = "lblTrinhTrangLoi";
            lblTrinhTrangLoi.Size = new Size(77, 15);
            lblTrinhTrangLoi.TabIndex = 5;
            lblTrinhTrangLoi.Text = "Tình trạng lỗi";
            // 
            // txtTinhTrangLoi
            // 
            txtTinhTrangLoi.Location = new Point(26, 281);
            txtTinhTrangLoi.Multiline = true;
            txtTinhTrangLoi.Name = "txtTinhTrangLoi";
            txtTinhTrangLoi.Size = new Size(153, 75);
            txtTinhTrangLoi.TabIndex = 6;
            // 
            // btnTuChoi
            // 
            btnTuChoi.Location = new Point(206, 375);
            btnTuChoi.Name = "btnTuChoi";
            btnTuChoi.Size = new Size(162, 39);
            btnTuChoi.TabIndex = 8;
            btnTuChoi.Text = "TỪ CHỐI";
            btnTuChoi.UseVisualStyleBackColor = true;
            // 
            // lblThongBao
            // 
            lblThongBao.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblThongBao.ForeColor = Color.Red;
            lblThongBao.Location = new Point(26, 427);
            lblThongBao.Name = "lblThongBao";
            lblThongBao.Size = new Size(341, 23);
            lblThongBao.TabIndex = 9;
            lblThongBao.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnTiepNhan
            // 
            btnTiepNhan.Location = new Point(26, 375);
            btnTiepNhan.Name = "btnTiepNhan";
            btnTiepNhan.Size = new Size(162, 39);
            btnTiepNhan.TabIndex = 10;
            btnTiepNhan.Text = "TIẾP NHẬN MÁY";
            btnTiepNhan.UseVisualStyleBackColor = true;
            btnTiepNhan.Click += btnTiepNhan_Click;
            // 
            // txtGhiChu
            // 
            txtGhiChu.Location = new Point(206, 281);
            txtGhiChu.Multiline = true;
            txtGhiChu.Name = "txtGhiChu";
            txtGhiChu.Size = new Size(153, 75);
            txtGhiChu.TabIndex = 11;
            // 
            // lblGhiChu
            // 
            lblGhiChu.AutoSize = true;
            lblGhiChu.Font = new Font("Segoe UI", 9F);
            lblGhiChu.ForeColor = Color.DimGray;
            lblGhiChu.Location = new Point(206, 258);
            lblGhiChu.Name = "lblGhiChu";
            lblGhiChu.Size = new Size(48, 15);
            lblGhiChu.TabIndex = 12;
            lblGhiChu.Text = "Ghi chú";
            // 
            // FormTiepNhanBH
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(394, 459);
            Controls.Add(lblGhiChu);
            Controls.Add(txtGhiChu);
            Controls.Add(btnTiepNhan);
            Controls.Add(lblThongBao);
            Controls.Add(btnTuChoi);
            Controls.Add(txtTinhTrangLoi);
            Controls.Add(lblTrinhTrangLoi);
            Controls.Add(lblInfoThietBi);
            Controls.Add(btnTraCuu);
            Controls.Add(txtIMEI);
            Controls.Add(lblIMEI);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormTiepNhanBH";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Tạo phiếu bảo hành";
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblIMEI;
        private System.Windows.Forms.TextBox txtIMEI;
        private System.Windows.Forms.Button btnTraCuu;
        private System.Windows.Forms.Label lblInfoThietBi;
        private System.Windows.Forms.Label lblTrinhTrangLoi;
        private System.Windows.Forms.TextBox txtTinhTrangLoi;
        private System.Windows.Forms.Button btnTuChoi;
        private System.Windows.Forms.Label lblThongBao;
        private Button btnTiepNhan;
        private TextBox txtGhiChu;
        private Label lblGhiChu;
    }
}