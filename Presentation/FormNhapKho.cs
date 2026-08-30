using Application;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Presentation
{
    public partial class FormNhapKho : Form
    {
        private NhapKhoUseCase _nhapKhoUseCase;
        private string _duongDanAnhChon = "";
        private bool _isLoDaKhoiTao = false;

        public FormNhapKho()
        {
            InitializeComponent();
            
            _nhapKhoUseCase = new NhapKhoUseCase(SessionManager.MaNDHienTai ?? "UNKNOWN");

            UIHelper.FormatPrimaryButton(btnKhoiTao);
            UIHelper.FormatPrimaryButton(btnHoanTat); 
            UIHelper.FormatSuccessButton(btnQuetAnh); 
            UIHelper.FormatSecondaryButton(btnLuuNhap);
            UIHelper.FormatSecondaryButton(btnChonAnh);
            UIHelper.FormatModernDataGrid(dgvDanhSachMa);
            UIHelper.FormatWebTextBox(txtMaNCC);
            UIHelper.FormatWebTextBox(txtMaSP);
            UIHelper.FormatWebTextBox(txtIMEI);
            UIHelper.FormatModernDataGrid(dgvLichSu);
            UIHelper.FormatSecondaryButton(btnTimLichSu);
            UIHelper.FormatWebTextBox(txtSoLuong);
            UIHelper.FormatWebTextBox(txtGiaNhap);

            btnThemManual.FlatStyle = FlatStyle.Flat;
            btnThemManual.FlatAppearance.BorderSize = 0;
            btnThemManual.BackColor = Color.FromArgb(249, 115, 22);
            btnThemManual.ForeColor = Color.White;
            btnThemManual.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            txtIMEI.AutoSize = false;
            txtIMEI.Height = 34;
            btnThemManual.Height = 34;
            btnThemManual.Top = txtIMEI.Top;

            KhoiTaoCotBangMa();
            KhoiTaoCotLichSu();
            DangKySuKien();
            ResetToanBoForm();

            pnlRightTop.BringToFront(); 
            dgvLichSu.BringToFront();
            dgvLichSu.ColumnHeadersVisible = true; 
        }

        private void DangKySuKien()
        {
            btnKhoiTao.Click += BtnKhoiTao_Click;
            btnThemManual.Click += BtnThemManual_Click;
            btnChonAnh.Click += BtnChonAnh_Click;
            btnQuetAnh.Click += BtnQuetAnh_Click;
            btnHoanTat.Click += BtnHoanTat_Click;
            btnLuuNhap.Click += BtnLuuNhap_Click;
            dgvDanhSachMa.DoubleClick += DgvDanhSachMa_DoubleClick;
            btnTimLichSu.Click += BtnTimLichSu_Click;
            dgvLichSu.CellDoubleClick += DgvLichSu_CellDoubleClick;
            dgvLichSu.CellClick += DgvLichSu_CellClick;
        }

        // KHỞI TẠO LÔ HÀNG
        private void BtnKhoiTao_Click(object sender, EventArgs e)
        {
            string maNCC = txtMaNCC.Text.Trim();
            string maSP = txtMaSP.Text.Trim();
            int soLuong = 0;
            int.TryParse(txtSoLuong.Text.Trim(), out soLuong);

            decimal giaNhap = 0;
            decimal.TryParse(txtGiaNhap.Text.Trim(), out giaNhap);

            // Gọi UC
            string ketQua = _nhapKhoUseCase.luuThongTinTam(maNCC, maSP, soLuong, giaNhap);

            if (ketQua == "ThanhCong")
            {
                _isLoDaKhoiTao = true;

                // Khóa cứng các ô, cấm đổi giữa chừng
                txtMaNCC.ReadOnly = true;
                txtMaSP.ReadOnly = true;
                txtSoLuong.ReadOnly = true; 
                txtGiaNhap.ReadOnly = true;
                btnKhoiTao.Text = "ĐANG QUÉT MÃ...";
                btnKhoiTao.BackColor = Color.LightGray;
                btnKhoiTao.ForeColor = Color.DimGray;
                btnKhoiTao.Enabled = false;

                lblThongBao.ForeColor = Color.Green;
                lblThongBao.Text = "Khởi tạo thành công! Vui lòng bắt đầu quét mã IMEI thiết bị.";
                CapNhatTienDoHienThi();
            }
            else
            {
                // Dịch các mã lỗi trả về từ UseCase ra tiếng Việt cho Nhân viên hiểu
                if (ketQua == "MaNccTrong" || ketQua == "MaSpTrong") HienThiLoi("Vui lòng nhập đầy đủ Mã NCC và Mã SP!");
                else if (ketQua == "SoLuongPhaiBigThanZero") HienThiLoi("Số lượng nhập phải lớn hơn 0!");
                else if (ketQua == "GiaPhaiLonHonZero") HienThiLoi("Giá nhập phải lớn hơn 0!");
                else if (ketQua == "NccKhongTonTai") HienThiLoi("Mã Nhà Cung Cấp không có trong hệ thống!");
                else if (ketQua == "SpKhongTonTai") HienThiLoi("Mã Sản Phẩm không có trong hệ thống!");
                else HienThiLoi($"Lỗi: {ketQua}");
            }
        }

        // QUÉT MÃ/NHẬP MÃ
        private void BtnThemManual_Click(object sender, EventArgs e)
        {
            if (!_isLoDaKhoiTao)
            {
                HienThiLoi("Bạn phải bấm 'KHỞI TẠO LÔ HÀNG' trước khi quét mã!");
                return;
            }
            ThaoTacThemIMEIVaoList(txtIMEI.Text.Trim());
        }

        private void BtnChonAnh_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files(*.jpg; *.jpeg; *.png)|*.jpg; *.jpeg; *.png";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    _duongDanAnhChon = ofd.FileName;
                    picMaVach.Image = Image.FromFile(_duongDanAnhChon);
                    lblThongBao.ForeColor = Color.Blue;
                    lblThongBao.Text = "Đã tải ảnh barcode. Hãy nhấn nút BẮT ĐẦU QUÉT ẢNH.";
                }
            }
        }

        private void BtnQuetAnh_Click(object sender, EventArgs e)
        {
            if (!_isLoDaKhoiTao)
            {
                HienThiLoi("Bạn phải bấm 'KHỞI TẠO LÔ HÀNG' trước khi quét ảnh!");
                return;
            }

            if (string.IsNullOrEmpty(_duongDanAnhChon))
            {
                HienThiLoi("Vui lòng chọn một file ảnh mã vạch trước!");
                return;
            }

            string ketQuaGiaiMa = DocMaVachTuTenFile(_duongDanAnhChon);

            if (!string.IsNullOrEmpty(ketQuaGiaiMa))
            {
                txtIMEI.Text = ketQuaGiaiMa; // Đổ lên Textbox minh họa
                ThaoTacThemIMEIVaoList(ketQuaGiaiMa);
            }
            else
            {
                HienThiLoi("Ảnh mờ hoặc sai quy cách. Không tìm thấy mã IMEI hợp lệ trong ảnh!");
            }
        }

        private void BtnTimLichSu_Click(object sender, EventArgs e)
        {
            ResetToanBoForm();
            lblThongBao.ForeColor = Color.Green;
            lblThongBao.Text = "Đã làm mới dữ liệu lịch sử!";
        }

        private void DgvLichSu_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvLichSu.Rows[e.RowIndex].Cells["MaPN"].Value != null)
            {
                string maPN = dgvLichSu.Rows[e.RowIndex].Cells["MaPN"].Value.ToString();
                string trangThai = dgvLichSu.Rows[e.RowIndex].Cells["TrangThai"].Value.ToString();

                // Chặn không cho đụng vào Phiếu đã hoàn thành
                if (trangThai != "LƯU NHÁP")
                {
                    MessageBox.Show("Phiếu này đã nhập kho thành công, không thể sửa hay xóa!", "Khóa bảo vệ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Dùng MessageBox làm Menu lựa chọn (Yes = Sửa, No = Xóa, Cancel = Bỏ qua)
                DialogResult dr = MessageBox.Show(
                    $"Bạn đang chọn Phiếu Nháp {maPN}.\n\n" +
                    "Bấm [ YES ] để TIẾP TỤC quét lô hàng này.\n" +
                    "Bấm [ NO ] để XÓA BỎ hoàn toàn phiếu nháp này.\n" +
                    "Bấm [ CANCEL ] để Hủy thao tác.",
                    "Tùy chọn Phiếu Nháp",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Question);

                // TRƯỜNG HỢP 1: CHỌN TIẾP TỤC QUÉT (HỒI SINH)
                if (dr == DialogResult.Yes)
                {
                    string kq = _nhapKhoUseCase.phucHoiPhieuNhap(maPN);
                    if (kq == "ThanhCong")
                    {
                        // 1. Đổ dữ liệu ngược ra các ô nhập liệu
                        txtMaNCC.Text = _nhapKhoUseCase.layMaNCCDangXuLy();
                        txtMaSP.Text = _nhapKhoUseCase.layMaSPDangXuLy();
                        txtSoLuong.Text = _nhapKhoUseCase.laySoLuongDangXuLy().ToString();
                        txtGiaNhap.Text = _nhapKhoUseCase.layGiaNhapDangXuLy().ToString("G29");

                        // 2. Khóa UI như lúc Khởi tạo lô hàng thành công
                        txtMaNCC.ReadOnly = true;
                        txtMaSP.ReadOnly = true;
                        txtSoLuong.ReadOnly = true; 
                        txtGiaNhap.ReadOnly = true;
                        btnKhoiTao.Enabled = false;
                        _isLoDaKhoiTao = true;

                        // 3. Hiện danh sách mã đã quét lên lưới giữa
                        LamMoiGiaoDienList();

                        // 4. Thủ thuật: Xóa phiếu nháp cũ dưới DB để tránh rác, lát lưu sẽ tạo mã PN mới
                        _nhapKhoUseCase.xoaPhieuNhap(maPN);
                        LoadLichSuNhapKho();

                        lblThongBao.ForeColor = Color.Green;
                        lblThongBao.Text = $"Đã mở lại phiếu {maPN}. Hãy tiếp tục quét mã!";
                    }
                }
                // TRƯỜNG HỢP 2: CHỌN XÓA BỎ PHIẾU NHÁP
                else if (dr == DialogResult.No)
                {
                    DialogResult confirm = MessageBox.Show($"Bạn có chắc muốn xóa vĩnh viễn phiếu {maPN}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (confirm == DialogResult.Yes)
                    {
                        // HỨNG KẾT QUẢ TỪ USECASE ĐỂ BÁO LỖI CHUẨN XÁC
                        string ketQuaXoa = _nhapKhoUseCase.xoaPhieuNhap(maPN);

                        if (ketQuaXoa == "ThanhCong")
                        {
                            LoadLichSuNhapKho();
                            ResetToanBoForm();
                            MessageBox.Show("Đã xóa phiếu nháp và giải phóng mã IMEI thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else if (ketQuaXoa == "KhongTheXoaPhieuChinhThuc")
                        {
                            MessageBox.Show("BẢO VỆ DỮ LIỆU: Đây là phiếu chính thức ĐÃ HOÀN THÀNH, tuyệt đối không được xóa cứng khỏi hệ thống!", "Từ chối thao tác", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        }
                        else
                        {
                            HienThiLoi(ketQuaXoa);
                        }
                    }
                }
            }
        }

        private string DocMaVachTuTenFile(string path)
        {
            string tenFile = Path.GetFileNameWithoutExtension(path);
            if (tenFile.Contains("IMEI-"))
            {
                int viTri = tenFile.IndexOf("IMEI-");
                return tenFile.Substring(viTri).Trim(); // Cắt lấy chuỗi từ chữ IMEI- trở đi
            }
            return "";
        }

        private void ThaoTacThemIMEIVaoList(string imei)
        {
            // Chuyền mã xuống UseCase để hứng cờ lỗi kiểm tra logic E1 và Số lượng
            string ketQua = _nhapKhoUseCase.xuLyQuetMa(imei);

            switch (ketQua)
            {
                case "ThanhCong":
                    lblThongBao.ForeColor = Color.Green;
                    lblThongBao.Text = $"Quét mã {imei} thành công!";
                    txtIMEI.Clear();
                    _duongDanAnhChon = "";
                    picMaVach.Image = null;
                    LamMoiGiaoDienList();
                    break;
                case "MaTrong":
                    HienThiLoi("Mã IMEI không được để trống!");
                    break;
                case "VuotQuaSoLuong":
                    HienThiLoi("Chặn thao tác: Bạn đã quét đủ số lượng thiết bị của lô hàng này!");
                    break;
                case "TrungTrongPhieu":
                    HienThiLoi("Thiết bị này đã được quét và đang nằm trong danh sách phía dưới!");
                    break;
                case "TrungHeThong":
                    HienThiLoi("Lỗi E1: Mã IMEI này bị trùng lặp, đã tồn tại trong CSDL của cửa hàng!");
                    break;
            }
        }

        // XÓA MÃ CHỌN NHẦM, LƯU NHÁP, HOÀN TẤT
        private void DgvDanhSachMa_DoubleClick(object sender, EventArgs e)
        {
            // LẤY MÃ TỪ DATAGRIDVIEW ĐỂ XÓA MÓN
            if (dgvDanhSachMa.CurrentRow != null && dgvDanhSachMa.CurrentRow.Cells["MaIMEI"].Value != null)
            {
                string imeiXoa = dgvDanhSachMa.CurrentRow.Cells["MaIMEI"].Value.ToString();
                DialogResult dr = MessageBox.Show($"Bạn có chắc muốn loại bỏ mã {imeiXoa} khỏi danh sách quét?", "Xóa mã", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (dr == DialogResult.Yes)
                {
                    _nhapKhoUseCase.xoaMaQuet(imeiXoa);
                    LamMoiGiaoDienList();
                    lblThongBao.ForeColor = Color.Orange;
                    lblThongBao.Text = $"Đã loại bỏ thành công mã {imeiXoa}.";
                }
            }
        }

        private void BtnLuuNhap_Click(object sender, EventArgs e)
        {
            if (!_isLoDaKhoiTao) return;

            // GỌI HÀM LƯU NHÁP THAY VÌ HOÀN TẤT
            string ketQua = _nhapKhoUseCase.xuLyLuuNhap();

            if (ketQua == "ThanhCong")
            {
                MessageBox.Show("Lưu nháp thành công!\nTrạng thái: Đang Xử Lý.\nLưu ý: Số lượng quét chưa được cộng lên kệ hàng hóa.", "Ghi Nhận Tạm Thời", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ResetToanBoForm();
            }
            else if (ketQua == "ChuaQuetMaNao")
            {
                HienThiLoi("Bạn cần quét ít nhất 1 thiết bị để lưu nháp!");
            }
            else
            {
                HienThiLoi($"Lỗi: {ketQua}");
            }
        }

        private void BtnHoanTat_Click(object sender, EventArgs e)
        {
            if (!_isLoDaKhoiTao) return;

            if (!_nhapKhoUseCase.kiemTraSoLuongQuet())
            {
                HienThiLoi("Số lượng quét chưa đủ. Bạn cần quét đủ mã thiết bị!");
                return;
            }

            string ketQua = _nhapKhoUseCase.hoanTatNhapKho();

            if (ketQua == "ThanhCong")
            {
                MessageBox.Show("Nhập kho thành công!\nTrạng thái phiếu: Đã Hoàn Thành.\nHệ thống đã tự động cộng dồn số lượng vào kho tổng.", "Thành Công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ResetToanBoForm();
            }
            else
            {
                HienThiLoi($"Lỗi: {ketQua}");
            }
        }

        // HÀM GIAO DIỆN
        private void LamMoiGiaoDienList()
        {
            dgvDanhSachMa.Rows.Clear();
            var danhSach = _nhapKhoUseCase.layDanhSachMaTam();
            int stt = 1;

            foreach (var imei in danhSach)
            {
                dgvDanhSachMa.Rows.Add(stt++, imei);
            }
            CapNhatTienDoHienThi();
        }

        private void CapNhatTienDoHienThi()
        {
            string soLuongText = string.IsNullOrWhiteSpace(txtSoLuong.Text) ? "0" : txtSoLuong.Text;
            lblDaQuet.Text = $"{_nhapKhoUseCase.laySoLuongDaQuet()} / {soLuongText} MÃ";

            if (_nhapKhoUseCase.kiemTraSoLuongQuet() && _isLoDaKhoiTao)
            {
                lblDaQuet.ForeColor = Color.FromArgb(16, 185, 129); // Xanh Emerald
                lblThongBao.ForeColor = Color.FromArgb(16, 185, 129);
                lblThongBao.Text = "Đã quét đủ mã thiết bị! Hãy bấm nút HOÀN TẤT.";
            }
            else
            {
                lblDaQuet.ForeColor = Color.FromArgb(17, 24, 39); // Đen nhạt
            }
        }

        private void ResetToanBoForm()
        {
            _isLoDaKhoiTao = false;

            // Mở khóa các ô nhập
            txtMaNCC.ReadOnly = false;
            txtMaSP.ReadOnly = false;
            txtSoLuong.ReadOnly = false; 
            txtGiaNhap.ReadOnly = false; 

            UIHelper.FormatPrimaryButton(btnKhoiTao);
            btnKhoiTao.Text = "KHỞI TẠO LÔ HÀNG";
            btnKhoiTao.Enabled = true;

            // Xóa rỗng dữ liệu
            txtMaNCC.Clear(); txtMaSP.Clear(); txtIMEI.Clear();
            txtSoLuong.Text = "0"; txtGiaNhap.Text = "0"; 

            dgvDanhSachMa.Rows.Clear();
            picMaVach.Image = null; _duongDanAnhChon = ""; lblThongBao.Text = "";

            _nhapKhoUseCase.lamSachBoNho();
            lblDaQuet.Text = "0 / 0 MÃ";
            lblDaQuet.ForeColor = Color.FromArgb(17, 24, 39);
            LoadLichSuNhapKho();
        }

        private void HienThiLoi(string msg)
        {
            lblThongBao.ForeColor = Color.Red;
            lblThongBao.Text = msg;
        }

        private void KhoiTaoCotBangMa()
        {
            dgvDanhSachMa.Columns.Clear();
            dgvDanhSachMa.Columns.Add("STT", "STT");
            dgvDanhSachMa.Columns.Add("MaIMEI", "Mã IMEI (S/N)");
            dgvDanhSachMa.Columns["STT"].Width = 80;
            dgvDanhSachMa.Columns["STT"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }

        private void KhoiTaoCotLichSu()
        {
            dgvLichSu.Columns.Clear();
            dgvLichSu.Columns.Add("MaPN", "Mã Phiếu");
            dgvLichSu.Columns.Add("MaSP", "Mã SP");
            dgvLichSu.Columns.Add("Ngay", "Ngày Nhập");
            dgvLichSu.Columns.Add("NhaCungCap", "Nhà Cung Cấp");
            dgvLichSu.Columns.Add("TrangThai", "Trạng Thái");
        }

        private void LoadLichSuNhapKho()      
        {
            dgvLichSu.Rows.Clear();
            // Lấy phiếu từ năm 2000
            var dsPhieu = _nhapKhoUseCase.layDanhSachPhieuNhap(new DateTime(2000, 1, 1), DateTime.Now);

            var dsSapXep = dsPhieu.OrderBy(p => p.trangThai == Domain.Enums.TrangThaiPhieuNhap.DaHoanThanh).ToList();

            foreach (var pn in dsSapXep)
            {
                string trangThaiStr = pn.trangThai == Domain.Enums.TrangThaiPhieuNhap.DangXuLy ? "LƯU NHÁP" : "Hoàn thành";
                int rowIndex = dgvLichSu.Rows.Add(pn.maPN, pn.maSP, pn.ngayNhap.ToString("dd/MM/yyyy HH:mm"), pn.nhaCungCap?.tenNCC, trangThaiStr);

                // Tô màu cam cho dòng Lưu nháp
                if (pn.trangThai == Domain.Enums.TrangThaiPhieuNhap.DangXuLy)
                {
                    dgvLichSu.Rows[rowIndex].DefaultCellStyle.ForeColor = Color.FromArgb(234, 88, 12); // Màu cam chói
                    dgvLichSu.Rows[rowIndex].DefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                }
            }
        }

        private void DgvLichSu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvLichSu.Rows[e.RowIndex].Cells["MaPN"].Value != null)
            {
                string maPN = dgvLichSu.Rows[e.RowIndex].Cells["MaPN"].Value.ToString();

                // Dùng UseCase lôi danh sách thiết bị của phiếu đó lên
                var chiTietMay = _nhapKhoUseCase.layChiTietThietBiCuaPhieuNhap(maPN);

                // Clear bảng bên trái và đổ data vào
                dgvDanhSachMa.Rows.Clear();
                int stt = 1;
                foreach (var may in chiTietMay)
                {
                    dgvDanhSachMa.Rows.Add(stt++, may.maIMEI);
                }

                // Đổi nhãn báo hiệu đang ở chế độ xem
                lblDaQuet.Text = $"XEM: {chiTietMay.Count} MÃ";
                lblDaQuet.ForeColor = Color.DimGray;

                // Nếu là phiếu nháp, báo màu cam, nếu hoàn thành báo màu xanh lá
                string trangThai = dgvLichSu.Rows[e.RowIndex].Cells["TrangThai"].Value.ToString();
                if (trangThai == "LƯU NHÁP")
                {
                    lblThongBao.ForeColor = Color.FromArgb(234, 88, 12);
                    lblThongBao.Text = $"Đang XEM phiếu NHÁP {maPN}. KÍCH ĐÚP (Double-Click) để TIẾP TỤC QUÉT!";
                }
                else
                {
                    lblThongBao.ForeColor = Color.Green;
                    lblThongBao.Text = $"Đang XEM phiếu Đã Hoàn Thành: {maPN}";
                }
            }
        }
    }
}
