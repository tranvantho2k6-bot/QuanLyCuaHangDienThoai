using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using QuanLyDienThoai.BLL;
using QuanLyDienThoai.DTO;

namespace QuanLyDienThoai.GUI
{
    public class MainForm : Form
    {
        private readonly DienThoaiBLL dienThoaiBLL = new DienThoaiBLL();
        private readonly KhachHangBLL khachHangBLL = new KhachHangBLL();
        private readonly HoaDonBLL hoaDonBLL = new HoaDonBLL();
        private readonly KhoBLL khoBLL = new KhoBLL();

        private DataGridView gridDienThoai, gridKhachHang, gridGioHang, gridHoaDon;
        private DataGridView gridNhaCungCap, gridVatTu, gridNhapCart, gridNhapPhieu;
        private DataGridView gridXuatCart, gridXuatPhieu, gridTonKho, gridTaiKhoan;
        private ComboBox cboLocLoaiHang;
        private Label lblThongKeKho;
        private DataTable duLieuTonKho;

        private TextBox txtTenDienThoai, txtHang, txtGiaNhapDienThoai, txtGiaBan, txtSoLuong, txtTonToiThieuDienThoai, txtBaoHanh, txtTimDienThoai, txtDuongDanAnh;
        private ComboBox cboMauSacDT, cboRAMDT, cboBoNhoDT;
        private PictureBox picAnhDienThoai;
        private Label lblCanhBaoCapSac;
        private int maDienThoaiDangChon;

        private TextBox txtHoTen, txtSoDienThoai, txtDiaChi, txtTimKhachHang;
        private int maKhachHangDangChon;

        private ComboBox cboKhachHang, cboDienThoai;
        private ComboBox cboMauSacBan, cboRAMBan, cboBoNhoBan;
        private List<DienThoai> dsDienThoaiBanHang = new List<DienThoai>();
        private bool dangTaiBoLocBanHang;
        private NumericUpDown numSoLuongMua;
        private Label lblTongTien;
        private readonly List<GioHangItem> gioHang = new List<GioHangItem>();

        private TextBox txtTenNCC, txtSDTNCC, txtEmailNCC, txtDiaChiNCC;
        private CheckBox chkNCCHoatDong;
        private int maNCCDangChon;

        private TextBox txtTenVT, txtDonViVT, txtGiaNhapVT, txtTonToiThieuVT, txtSoLuongDauVT, txtGhiChuVT;
        private CheckBox chkVTHoatDong;
        private int maVTDangChon;

        private ComboBox cboNCCNhap, cboTaiKhoanNhap, cboVatTuNhap;
        private NumericUpDown numSLNhap;
        private TextBox txtGiaNhapPhieu, txtGhiChuNhap;
        private readonly List<KhoDong> gioNhap = new List<KhoDong>();

        private ComboBox cboTaiKhoanXuat, cboVatTuXuat;
        private NumericUpDown numSLXuat;
        private TextBox txtGiaXuatPhieu, txtNguoiNhan, txtLyDoXuat, txtGhiChuXuat;
        private readonly List<KhoDong> gioXuat = new List<KhoDong>();

        public MainForm()
        {
            Text = "QUẢN LÝ CỬA HÀNG ĐIỆN THOẠI - Quản lý: Trần Văn Thọ";
            StartPosition = FormStartPosition.CenterScreen;
            Width = 1360;
            Height = 850;
            MinimumSize = new Size(1120, 700);
            Font = new Font("Segoe UI", 9F);
            BackColor = Color.White;

            TabControl tabs = new TabControl();
            tabs.Dock = DockStyle.Fill;
            tabs.TabPages.Add(TaoTabDienThoai());
            tabs.TabPages.Add(TaoTabKhachHang());
            tabs.TabPages.Add(TaoTabBanHang());
            tabs.TabPages.Add(TaoTabHoaDon());
            tabs.TabPages.Add(TaoTabNhaCungCap());
            tabs.TabPages.Add(TaoTabVatTu());
            tabs.TabPages.Add(TaoTabNhapKho());
            tabs.TabPages.Add(TaoTabXuatKho());
            tabs.TabPages.Add(TaoTabTonKho());
            tabs.TabPages.Add(TaoTabTaiKhoan());
            Controls.Add(tabs);
            Load += MainForm_Load;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            try { TaiTatCaDuLieu(); }
            catch (Exception ex) { HienThiLoi("Không thể tải dữ liệu. Hãy kiểm tra SQL Server, database và App.config.\n\n" + ex.Message); }
        }

        private void TaiTatCaDuLieu()
        {
            TaiDanhSachDienThoai();
            TaiDanhSachKhachHang();
            TaiDuLieuBanHang();
            TaiLichSuHoaDon();
            TaiNhaCungCap();
            TaiVatTu();
            TaiDuLieuKho();
            TaiPhieuNhap();
            TaiPhieuXuat();
            TaiTonKho();
            TaiTaiKhoan();
        }

        private TabPage TaoTabDienThoai()
        {
            TabPage tab = new TabPage("Điện thoại");
            FlowLayoutPanel top = TaoPanelTren(225);
            txtTenDienThoai = new TextBox();
            txtHang = new TextBox();
            cboMauSacDT = new ComboBox { DropDownStyle = ComboBoxStyle.DropDown };
            cboMauSacDT.Items.AddRange(new object[] { "Đen", "Trắng", "Bạc", "Xám", "Xanh dương", "Xanh lá", "Tím", "Hồng", "Vàng", "Titan tự nhiên" });
            cboRAMDT = new ComboBox { DropDownStyle = ComboBoxStyle.DropDown };
            cboRAMDT.Items.AddRange(new object[] { "4GB", "6GB", "8GB", "12GB", "16GB", "24GB" });
            cboBoNhoDT = new ComboBox { DropDownStyle = ComboBoxStyle.DropDown };
            cboBoNhoDT.Items.AddRange(new object[] { "64GB", "128GB", "256GB", "512GB", "1TB" });
            txtGiaNhapDienThoai = new TextBox { Text = "0" };
            txtGiaBan = new TextBox();
            txtSoLuong = new TextBox { Text = "0" };
            txtTonToiThieuDienThoai = new TextBox { Text = "0" };
            txtBaoHanh = new TextBox();
            txtTimDienThoai = new TextBox();
            txtDuongDanAnh = new TextBox { ReadOnly = true };
            picAnhDienThoai = new PictureBox
            {
                Width = 105, Height = 125, SizeMode = PictureBoxSizeMode.Zoom,
                BorderStyle = BorderStyle.FixedSingle, BackColor = Color.White, Margin = new Padding(5)
            };

            top.Controls.Add(TaoTruong("Tên điện thoại", txtTenDienThoai, 175));
            top.Controls.Add(TaoTruong("Hãng", txtHang, 110));
            top.Controls.Add(TaoTruong("Màu sắc", cboMauSacDT, 110));
            top.Controls.Add(TaoTruong("RAM", cboRAMDT, 90));
            top.Controls.Add(TaoTruong("Bộ nhớ trong", cboBoNhoDT, 105));
            top.Controls.Add(TaoTruong("Giá nhập (VNĐ)", txtGiaNhapDienThoai, 115));
            top.Controls.Add(TaoTruong("Giá bán (VNĐ)", txtGiaBan, 115));
            top.Controls.Add(TaoTruong("Số lượng tồn", txtSoLuong, 85));
            top.Controls.Add(TaoTruong("Tồn tối thiểu", txtTonToiThieuDienThoai, 90));
            top.Controls.Add(TaoTruong("Bảo hành (tháng)", txtBaoHanh, 95));
            top.Controls.Add(TaoTruong("Tìm tên/hãng/cấu hình", txtTimDienThoai, 155));
            top.Controls.Add(TaoTruong("Ảnh sản phẩm", txtDuongDanAnh, 165));
            top.Controls.Add(TaoNut("Chọn ảnh", ChonAnh_Click));
            top.Controls.Add(picAnhDienThoai);
            top.Controls.Add(TaoNut("Thêm", ThemDienThoai_Click));
            top.Controls.Add(TaoNut("Sửa", SuaDienThoai_Click));
            top.Controls.Add(TaoNut("Xóa", XoaDienThoai_Click));
            top.Controls.Add(TaoNut("Tìm kiếm", TimDienThoai_Click));
            top.Controls.Add(TaoNut("Làm mới", LamMoiDienThoai_Click));

            gridDienThoai = TaoGrid();
            gridDienThoai.SelectionChanged += GridDienThoai_SelectionChanged;
            tab.Controls.Add(gridDienThoai);
            tab.Controls.Add(top);
            return tab;
        }

        private TabPage TaoTabKhachHang()
        {
            TabPage tab = new TabPage("Khách hàng");
            FlowLayoutPanel top = TaoPanelTren(125);
            txtHoTen = new TextBox();
            txtSoDienThoai = new TextBox();
            txtDiaChi = new TextBox();
            txtTimKhachHang = new TextBox();
            top.Controls.Add(TaoTruong("Họ tên", txtHoTen, 200));
            top.Controls.Add(TaoTruong("Số điện thoại", txtSoDienThoai, 140));
            top.Controls.Add(TaoTruong("Địa chỉ", txtDiaChi, 220));
            top.Controls.Add(TaoTruong("Tìm tên/số điện thoại", txtTimKhachHang, 170));
            top.Controls.Add(TaoNut("Thêm", ThemKhachHang_Click));
            top.Controls.Add(TaoNut("Sửa", SuaKhachHang_Click));
            top.Controls.Add(TaoNut("Xóa", XoaKhachHang_Click));
            top.Controls.Add(TaoNut("Tìm kiếm", TimKhachHang_Click));
            top.Controls.Add(TaoNut("Làm mới", LamMoiKhachHang_Click));
            gridKhachHang = TaoGrid();
            gridKhachHang.SelectionChanged += GridKhachHang_SelectionChanged;
            tab.Controls.Add(gridKhachHang);
            tab.Controls.Add(top);
            return tab;
        }

        private TabPage TaoTabBanHang()
        {
            TabPage tab = new TabPage("Bán hàng");
            FlowLayoutPanel top = TaoPanelTren(160);
            cboKhachHang = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 230 };
            cboMauSacBan = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 120 };
            cboRAMBan = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 100 };
            cboBoNhoBan = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 120 };
            cboMauSacBan.SelectedIndexChanged += BoLocBanHang_Changed;
            cboRAMBan.SelectedIndexChanged += BoLocBanHang_Changed;
            cboBoNhoBan.SelectedIndexChanged += BoLocBanHang_Changed;
            cboDienThoai = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 330 };
            cboDienThoai.DisplayMember = "TenHienThi";
            numSoLuongMua = TaoSoLuong(1, int.MaxValue);
            top.Controls.Add(TaoTruong("Khách hàng", cboKhachHang, 240));
            top.Controls.Add(TaoTruong("Chọn màu", cboMauSacBan, 130));
            top.Controls.Add(TaoTruong("Chọn RAM", cboRAMBan, 110));
            top.Controls.Add(TaoTruong("Chọn bộ nhớ", cboBoNhoBan, 130));
            top.Controls.Add(TaoTruong("Sản phẩm còn hàng", cboDienThoai, 340));
            top.Controls.Add(new Label { Text = "Danh sách mặc định hiển thị điện thoại còn hàng. Có thể chọn RAM, bộ nhớ hoặc màu để lọc; không bắt buộc chọn đủ bộ lọc.", AutoSize = true, Margin = new Padding(8, 30, 8, 4) });
            top.Controls.Add(TaoTruong("Số lượng", numSoLuongMua, 90));
            top.Controls.Add(TaoNut("Thêm vào giỏ", ThemVaoGio_Click));
            top.Controls.Add(TaoNut("Xóa dòng chọn", XoaDongGio_Click));
            top.Controls.Add(TaoNut("Tạo hóa đơn", TaoHoaDon_Click));
            gridGioHang = TaoGrid();
            Panel bottom = new Panel { Dock = DockStyle.Bottom, Height = 48, Padding = new Padding(10) };
            lblTongTien = new Label { Dock = DockStyle.Right, Width = 330, TextAlign = ContentAlignment.MiddleRight, Font = new Font(Font, FontStyle.Bold), Text = "Tổng tiền: 0 VNĐ" };
            bottom.Controls.Add(lblTongTien);
            tab.Controls.Add(gridGioHang);
            tab.Controls.Add(bottom);
            tab.Controls.Add(top);
            return tab;
        }

        private TabPage TaoTabHoaDon()
        {
            TabPage tab = new TabPage("Lịch sử mua hàng");
            FlowLayoutPanel top = TaoPanelTren(50);
            Label lbl = new Label
            {
                Text = "Các lần khách hàng mua điện thoại (nhấn đúp vào hóa đơn để xem sản phẩm đã mua).",
                AutoSize = true,
                Margin = new Padding(4, 13, 12, 4)
            };
            top.Controls.Add(lbl);
            top.Controls.Add(TaoNut("Tải lại", LamMoiHoaDon_Click));
            gridHoaDon = TaoGrid();
            gridHoaDon.CellDoubleClick += GridHoaDon_CellDoubleClick;
            tab.Controls.Add(gridHoaDon);
            tab.Controls.Add(top);
            return tab;
        }

        private TabPage TaoTabNhaCungCap()
        {
            TabPage tab = new TabPage("Nhà cung cấp");
            FlowLayoutPanel top = TaoPanelTren(130);
            txtTenNCC = new TextBox(); txtSDTNCC = new TextBox(); txtEmailNCC = new TextBox(); txtDiaChiNCC = new TextBox();
            chkNCCHoatDong = new CheckBox { Text = "Đang hoạt động", Checked = true, AutoSize = true, Margin = new Padding(8, 28, 8, 5) };
            top.Controls.Add(TaoTruong("Tên nhà cung cấp", txtTenNCC, 190));
            top.Controls.Add(TaoTruong("Số điện thoại", txtSDTNCC, 135));
            top.Controls.Add(TaoTruong("Email", txtEmailNCC, 190));
            top.Controls.Add(TaoTruong("Địa chỉ", txtDiaChiNCC, 180));
            top.Controls.Add(chkNCCHoatDong);
            top.Controls.Add(TaoNut("Thêm", ThemNCC_Click));
            top.Controls.Add(TaoNut("Sửa", SuaNCC_Click));
            top.Controls.Add(TaoNut("Xóa", XoaNCC_Click));
            top.Controls.Add(TaoNut("Làm mới", LamMoiNCC_Click));
            gridNhaCungCap = TaoGrid();
            gridNhaCungCap.SelectionChanged += GridNCC_SelectionChanged;
            tab.Controls.Add(gridNhaCungCap);
            tab.Controls.Add(top);
            return tab;
        }

        private TabPage TaoTabVatTu()
        {
            TabPage tab = new TabPage("Vật tư / phụ kiện");
            FlowLayoutPanel top = TaoPanelTren(165);
            txtTenVT = new TextBox(); txtDonViVT = new TextBox(); txtGiaNhapVT = new TextBox();
            txtTonToiThieuVT = new TextBox(); txtSoLuongDauVT = new TextBox(); txtGhiChuVT = new TextBox();
            chkVTHoatDong = new CheckBox { Text = "Đang hoạt động", Checked = true, AutoSize = true, Margin = new Padding(8, 28, 8, 5) };
            top.Controls.Add(TaoTruong("Tên vật tư", txtTenVT, 175));
            top.Controls.Add(TaoTruong("Đơn vị tính", txtDonViVT, 100));
            top.Controls.Add(TaoTruong("Đơn giá nhập", txtGiaNhapVT, 120));
            top.Controls.Add(TaoTruong("Tồn tối thiểu", txtTonToiThieuVT, 95));
            top.Controls.Add(TaoTruong("Số lượng đầu", txtSoLuongDauVT, 95));
            top.Controls.Add(TaoTruong("Ghi chú", txtGhiChuVT, 170));
            top.Controls.Add(chkVTHoatDong);
            top.Controls.Add(TaoNut("Thêm", ThemVatTu_Click));
            top.Controls.Add(TaoNut("Sửa", SuaVatTu_Click));
            top.Controls.Add(TaoNut("Xóa", XoaVatTu_Click));
            top.Controls.Add(TaoNut("Làm mới", LamMoiVatTu_Click));
            gridVatTu = TaoGrid();
            gridVatTu.SelectionChanged += GridVatTu_SelectionChanged;
            tab.Controls.Add(gridVatTu);
            tab.Controls.Add(top);
            return tab;
        }

        private TabPage TaoTabNhapKho()
        {
            TabPage tab = new TabPage("Nhập kho");
            FlowLayoutPanel top = TaoPanelTren(160);
            cboNCCNhap = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 190 };
            cboTaiKhoanNhap = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 180 };
            cboVatTuNhap = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 210 };
            numSLNhap = TaoSoLuong(1, int.MaxValue);
            txtGiaNhapPhieu = new TextBox(); txtGhiChuNhap = new TextBox();
            top.Controls.Add(TaoTruong("Nhà cung cấp", cboNCCNhap, 200));
            top.Controls.Add(TaoTruong("Người lập phiếu", cboTaiKhoanNhap, 190));
            top.Controls.Add(TaoTruong("Mặt hàng", cboVatTuNhap, 240));
            top.Controls.Add(TaoTruong("Số lượng", numSLNhap, 85));
            top.Controls.Add(TaoTruong("Đơn giá nhập", txtGiaNhapPhieu, 120));
            top.Controls.Add(TaoTruong("Ghi chú", txtGhiChuNhap, 180));
            top.Controls.Add(TaoNut("Thêm vào phiếu", ThemDongNhap_Click));
            top.Controls.Add(TaoNut("Xóa dòng", XoaDongNhap_Click));
            top.Controls.Add(TaoNut("Lưu phiếu nhập", LuuPhieuNhap_Click));
            top.Controls.Add(TaoNut("Làm mới", LamMoiNhap_Click));

            gridNhapCart = TaoGrid();
            gridNhapCart.Dock = DockStyle.Top;
            gridNhapCart.Height = 170;
            gridNhapPhieu = TaoGrid();
            gridNhapPhieu.CellDoubleClick += GridNhapPhieu_CellDoubleClick;
            Label lbl = TaoTieuDe("Lịch sử nhập hàng từ nhà cung cấp (nhấn đúp vào phiếu để xem chi tiết)");
            lbl.Dock = DockStyle.Top;
            tab.Controls.Add(gridNhapPhieu);
            tab.Controls.Add(lbl);
            tab.Controls.Add(gridNhapCart);
            tab.Controls.Add(top);
            return tab;
        }

        private TabPage TaoTabXuatKho()
        {
            TabPage tab = new TabPage("Xuất kho");
            FlowLayoutPanel top = TaoPanelTren(165);
            cboTaiKhoanXuat = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 180 };
            cboVatTuXuat = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 220 };
            numSLXuat = TaoSoLuong(1, int.MaxValue);
            txtGiaXuatPhieu = new TextBox(); txtNguoiNhan = new TextBox(); txtLyDoXuat = new TextBox(); txtGhiChuXuat = new TextBox();
            top.Controls.Add(TaoTruong("Người lập phiếu", cboTaiKhoanXuat, 190));
            top.Controls.Add(TaoTruong("Mặt hàng", cboVatTuXuat, 240));
            top.Controls.Add(TaoTruong("Số lượng", numSLXuat, 85));
            top.Controls.Add(TaoTruong("Đơn giá xuất", txtGiaXuatPhieu, 115));
            top.Controls.Add(TaoTruong("Người nhận", txtNguoiNhan, 145));
            top.Controls.Add(TaoTruong("Lý do xuất", txtLyDoXuat, 145));
            top.Controls.Add(TaoTruong("Ghi chú", txtGhiChuXuat, 170));
            top.Controls.Add(TaoNut("Thêm vào phiếu", ThemDongXuat_Click));
            top.Controls.Add(TaoNut("Xóa dòng", XoaDongXuat_Click));
            top.Controls.Add(TaoNut("Lưu phiếu xuất", LuuPhieuXuat_Click));
            top.Controls.Add(TaoNut("Làm mới", LamMoiXuat_Click));
            gridXuatCart = TaoGrid(); gridXuatCart.Dock = DockStyle.Top; gridXuatCart.Height = 170;
            gridXuatPhieu = TaoGrid();
            gridXuatPhieu.CellDoubleClick += GridXuatPhieu_CellDoubleClick;
            Label lbl = TaoTieuDe("Danh sách phiếu xuất đã lập (nhấn đúp để xem chi tiết)"); lbl.Dock = DockStyle.Top;
            tab.Controls.Add(gridXuatPhieu);
            tab.Controls.Add(lbl);
            tab.Controls.Add(gridXuatCart);
            tab.Controls.Add(top);
            return tab;
        }

        private TabPage TaoTabTonKho()
        {
            TabPage tab = new TabPage("Kho hàng");
            FlowLayoutPanel top = TaoPanelTren(105);

            cboLocLoaiHang = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Width = 170
            };
            cboLocLoaiHang.Items.AddRange(new object[] { "Tất cả", "Điện thoại", "Phụ kiện" });
            cboLocLoaiHang.SelectedIndex = 0;
            cboLocLoaiHang.SelectedIndexChanged += CboLocLoaiHang_SelectedIndexChanged;

            top.Controls.Add(TaoTruong("Hiển thị mặt hàng", cboLocLoaiHang, 180));
            top.Controls.Add(TaoNut("Cập nhật kho", LamMoiTonKho_Click));

            lblThongKeKho = new Label
            {
                AutoSize = true,
                Font = new Font(Font, FontStyle.Bold),
                ForeColor = Color.DarkSlateGray,
                Margin = new Padding(12, 28, 10, 5)
            };
            top.Controls.Add(lblThongKeKho);

            lblCanhBaoCapSac = new Label
            {
                AutoSize = true,
                Font = new Font(Font, FontStyle.Bold),
                ForeColor = Color.DarkGreen,
                Margin = new Padding(12, 28, 8, 5),
                Text = "Kiểm tra số lượng cáp sạc tặng kèm."
            };
            top.Controls.Add(lblCanhBaoCapSac);

            gridTonKho = TaoGrid();
            tab.Controls.Add(gridTonKho);
            tab.Controls.Add(top);
            return tab;
        }

        private TabPage TaoTabTaiKhoan()
        {
            TabPage tab = new TabPage("Tài khoản quản lý / kho");
            Panel top = TaoPanelDon(45);
            top.Controls.Add(TaoNut("Tải lại", LamMoiTaiKhoan_Click));
            gridTaiKhoan = TaoGrid();
            tab.Controls.Add(gridTaiKhoan);
            tab.Controls.Add(top);
            return tab;
        }

        private FlowLayoutPanel TaoPanelTren(int height)
        {
            return new FlowLayoutPanel { Dock = DockStyle.Top, Height = height, Padding = new Padding(8), AutoScroll = true, WrapContents = true, BackColor = Color.WhiteSmoke };
        }

        private Panel TaoPanelDon(int height)
        {
            return new Panel { Dock = DockStyle.Top, Height = height, Padding = new Padding(8), BackColor = Color.WhiteSmoke };
        }

        private Control TaoTruong(string ten, Control control, int width)
        {
            Panel panel = new Panel { Width = width, Height = 58, Margin = new Padding(3, 3, 3, 3) };
            Label label = new Label { Text = ten, Dock = DockStyle.Top, Height = 22 };
            control.Dock = DockStyle.Bottom;
            control.Width = width - 8;
            panel.Controls.Add(control);
            panel.Controls.Add(label);
            return panel;
        }

        private Button TaoNut(string ten, EventHandler click)
        {
            Button btn = new Button { Text = ten, Width = 112, Height = 29, Margin = new Padding(4, 24, 4, 4) };
            btn.Click += click;
            return btn;
        }

        private NumericUpDown TaoSoLuong(int min, int max)
        {
            return new NumericUpDown { Minimum = min, Maximum = max, Value = min, Width = 80, ThousandsSeparator = true };
        }

        private Label TaoTieuDe(string text)
        {
            return new Label { Text = text, Height = 26, Padding = new Padding(8, 5, 0, 0), Font = new Font(Font, FontStyle.Bold), BackColor = Color.WhiteSmoke };
        }

        private DataGridView TaoGrid()
        {
            return new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoGenerateColumns = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                RowHeadersVisible = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.Fixed3D
            };
        }

        private void DatTenCot(DataGridView grid, Dictionary<string, string> tenCot, params string[] cotAn)
        {
            foreach (string ten in cotAn)
                if (grid.Columns.Contains(ten)) grid.Columns[ten].Visible = false;
            foreach (KeyValuePair<string, string> pair in tenCot)
                if (grid.Columns.Contains(pair.Key)) grid.Columns[pair.Key].HeaderText = pair.Value;
        }

        private void TaiDanhSachDienThoai()
        {
            gridDienThoai.DataSource = dienThoaiBLL.LayTatCa(txtTimDienThoai.Text.Trim());
            DatTenCot(gridDienThoai, new Dictionary<string, string>
            {
                { "MaHienThi", "Mã điện thoại" }, { "TenDienThoai", "Tên điện thoại" }, { "Hang", "Hãng" },
                { "MauSac", "Màu sắc" }, { "RAM", "RAM" }, { "BoNhoTrong", "Bộ nhớ trong" },
                { "GiaNhap", "Giá nhập" }, { "GiaBan", "Giá bán" }, { "SoLuong", "Tồn hiện tại" },
                { "TonToiThieu", "Tồn tối thiểu" }, { "TinhTrang", "Tình trạng" }, { "BaoHanhThang", "Bảo hành (tháng)" }
            }, "MaDienThoai", "DuongDanAnh", "TenHienThi");
        }

        private void TaiDanhSachKhachHang()
        {
            gridKhachHang.DataSource = khachHangBLL.LayTatCa(txtTimKhachHang.Text.Trim());
            DatTenCot(gridKhachHang, new Dictionary<string, string>
            {
                { "MaHienThi", "Mã khách hàng" }, { "HoTen", "Họ tên" }, { "SoDienThoai", "Số điện thoại" }, { "DiaChi", "Địa chỉ" }
            }, "MaKhachHang");
        }

        private void TaiDuLieuBanHang()
        {
            List<KhachHang> dsKH = khachHangBLL.LayTatCa("");
            dsDienThoaiBanHang = dienThoaiBLL.LayTatCa("").Where(x => x.SoLuong > 0).ToList();
            cboKhachHang.DataSource = dsKH;
            cboKhachHang.DisplayMember = "TenHienThi";
            cboKhachHang.ValueMember = "MaKhachHang";

            dangTaiBoLocBanHang = true;
            NapComboLocBanHang(cboMauSacBan, "Tất cả màu", dsDienThoaiBanHang.Select(x => x.MauSac));
            NapComboLocBanHang(cboRAMBan, "Tất cả RAM", dsDienThoaiBanHang.Select(x => x.RAM));
            NapComboLocBanHang(cboBoNhoBan, "Tất cả bộ nhớ", dsDienThoaiBanHang.Select(x => x.BoNhoTrong));
            dangTaiBoLocBanHang = false;
            LocDienThoaiBanHang();
        }

        private void NapComboLocBanHang(ComboBox combo, string macDinh, IEnumerable<string> giaTri)
        {
            combo.Items.Clear();
            combo.Items.Add(macDinh);
            foreach (string value in giaTri.Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().OrderBy(x => x))
                combo.Items.Add(value);
            combo.SelectedIndex = 0;
        }

        private void BoLocBanHang_Changed(object sender, EventArgs e)
        {
            if (!dangTaiBoLocBanHang) LocDienThoaiBanHang();
        }

        private void LocDienThoaiBanHang()
        {
            // Mặc định hiển thị tất cả phiên bản còn hàng.
            // Mỗi bộ lọc là tùy chọn và có thể dùng riêng lẻ hoặc kết hợp với nhau.
            List<DienThoai> ketQua = dsDienThoaiBanHang.ToList();

            if (cboMauSacBan.SelectedIndex > 0)
            {
                string mau = cboMauSacBan.SelectedItem.ToString();
                ketQua = ketQua.Where(x => string.Equals(x.MauSac, mau, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            if (cboRAMBan.SelectedIndex > 0)
            {
                string ram = cboRAMBan.SelectedItem.ToString();
                ketQua = ketQua.Where(x => string.Equals(x.RAM, ram, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            if (cboBoNhoBan.SelectedIndex > 0)
            {
                string boNho = cboBoNhoBan.SelectedItem.ToString();
                ketQua = ketQua.Where(x => string.Equals(x.BoNhoTrong, boNho, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            cboDienThoai.DataSource = null;
            cboDienThoai.DisplayMember = "TenHienThi";
            cboDienThoai.ValueMember = "MaDienThoai";
            cboDienThoai.DataSource = ketQua;
        }

        private void TaiLichSuHoaDon()
        {
            gridHoaDon.DataSource = hoaDonBLL.LayTatCa();
            DatTenCot(gridHoaDon, new Dictionary<string, string>
            {
                { "MaHienThi", "Mã hóa đơn" }, { "NgayLap", "Ngày mua" }, { "TenKhachHang", "Khách hàng" },
                { "SoDienThoai", "Số điện thoại" }, { "TongTien", "Tổng tiền" }
            }, "MaHoaDon", "MaKhachHang");
            if (gridHoaDon.Columns.Contains("TongTien")) gridHoaDon.Columns["TongTien"].DefaultCellStyle.Format = "N0";
        }

        private void TaiNhaCungCap()
        {
            gridNhaCungCap.DataSource = khoBLL.LayNhaCungCap();
            DatTenCot(gridNhaCungCap, new Dictionary<string, string>
            {
                { "MaHienThi", "Mã NCC" }, { "TenNCC", "Tên nhà cung cấp" }, { "SDT", "Số điện thoại" },
                { "Email", "Email" }, { "DiaChi", "Địa chỉ" }, { "TrangThai", "Trạng thái" }
            }, "MaNCC");
        }

        private void TaiVatTu()
        {
            gridVatTu.DataSource = khoBLL.LayVatTu();
            DatTenCot(gridVatTu, new Dictionary<string, string>
            {
                { "MaHienThi", "Mã vật tư" }, { "TenVT", "Tên vật tư" }, { "DonViTinh", "Đơn vị" },
                { "DonGiaNhap", "Đơn giá nhập" }, { "TonToiThieu", "Tồn tối thiểu" },
                { "SoLuongDau", "Số lượng đầu" }, { "TrangThai", "Hoạt động" }, { "GhiChu", "Ghi chú" }
            }, "MaVT");
        }

        private void TaiDuLieuKho()
        {
            DataTable ncc = khoBLL.LayNhaCungCap();
            cboNCCNhap.DataSource = ncc.Copy();
            cboNCCNhap.DisplayMember = "TenNCC";
            cboNCCNhap.ValueMember = "MaNCC";

            DataTable tk = khoBLL.LayTaiKhoan();
            cboTaiKhoanNhap.DataSource = tk.Copy();
            cboTaiKhoanNhap.DisplayMember = "HoTen";
            cboTaiKhoanNhap.ValueMember = "TenDangNhap";
            cboTaiKhoanXuat.DataSource = tk.Copy();
            cboTaiKhoanXuat.DisplayMember = "HoTen";
            cboTaiKhoanXuat.ValueMember = "TenDangNhap";

            DataTable hangHoa = khoBLL.LayHangHoaNhapXuat();
            if (!hangHoa.Columns.Contains("TenHienThi"))
                hangHoa.Columns.Add("TenHienThi", typeof(string));
            foreach (DataRow row in hangHoa.Rows)
            {
                string nhan = row["LoaiHang"].ToString() == "DT" ? "[Điện thoại] " : "[Phụ kiện] ";
                row["TenHienThi"] = nhan + row["TenHang"].ToString();
            }
            cboVatTuNhap.DataSource = hangHoa.Copy();
            cboVatTuNhap.DisplayMember = "TenHienThi";
            cboVatTuNhap.ValueMember = "TenHienThi";
            cboVatTuXuat.DataSource = hangHoa.Copy();
            cboVatTuXuat.DisplayMember = "TenHienThi";
            cboVatTuXuat.ValueMember = "TenHienThi";
        }

        private void TaiTonKho()
        {
            duLieuTonKho = khoBLL.LayTonKho();
            int soMauDienThoai = 0;
            int tongDienThoai = 0;
            int soLoaiPhuKien = 0;
            int tongPhuKien = 0;

            foreach (DataRow row in duLieuTonKho.Rows)
            {
                int ton = Convert.ToInt32(row["SoLuongTon"]);
                if (row["LoaiHang"].ToString() == "Điện thoại")
                {
                    soMauDienThoai++;
                    tongDienThoai += ton;
                }
                else
                {
                    soLoaiPhuKien++;
                    tongPhuKien += ton;
                }
            }

            if (lblThongKeKho != null)
                lblThongKeKho.Text = "Điện thoại: " + soMauDienThoai + " phiên bản / " + tongDienThoai +
                    " chiếc     |     Phụ kiện: " + soLoaiPhuKien + " loại / " + tongPhuKien + " sản phẩm";

            ApDungLocTonKho();

            int tongCapSac = khoBLL.LaySoLuongCapSac();
            if (tongCapSac < tongDienThoai)
            {
                lblCanhBaoCapSac.Text = "CẢNH BÁO: Còn " + tongCapSac + " cáp, cần " + tongDienThoai +
                    " cáp để tặng mỗi điện thoại. Khi bán sẽ hỏi xác nhận nếu không đủ cáp.";
                lblCanhBaoCapSac.ForeColor = Color.DarkRed;
            }
            else
            {
                lblCanhBaoCapSac.Text = "Đủ cáp sạc tặng kèm: " + tongCapSac + " cáp / " + tongDienThoai + " điện thoại trong kho.";
                lblCanhBaoCapSac.ForeColor = Color.DarkGreen;
            }
        }

        private void CboLocLoaiHang_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApDungLocTonKho();
        }

        private void ApDungLocTonKho()
        {
            if (duLieuTonKho == null || gridTonKho == null) return;

            DataView view = new DataView(duLieuTonKho);
            string loai = cboLocLoaiHang == null || cboLocLoaiHang.SelectedItem == null
                ? "Tất cả" : cboLocLoaiHang.SelectedItem.ToString();
            if (loai != "Tất cả")
                view.RowFilter = "LoaiHang = '" + loai.Replace("'", "''") + "'";

            gridTonKho.DataSource = view;
            DatTenCot(gridTonKho, new Dictionary<string, string>
            {
                { "LoaiHang", "Loại hàng" }, { "MaHienThi", "Mã hàng" }, { "TenHang", "Tên hàng" },
                { "MauSac", "Màu sắc" }, { "RAM", "RAM" }, { "BoNhoTrong", "Bộ nhớ trong" }, { "DonViTinh", "Đơn vị" },
                { "SoLuongDau", "Tồn đầu" }, { "TongNhap", "Tổng nhập" }, { "TongXuat", "Tổng xuất / đã bán" },
                { "SoLuongTon", "Tồn kho hiện tại" }, { "TonToiThieu", "Tồn tối thiểu" }, { "TinhTrang", "Tình trạng" }
            }, "MaDienThoai", "MaVT", "DonGiaNhap", "TrangThai");
        }

        private string LayLuuYCapSac()
        {
            int tongDienThoai = khoBLL.LayTongDienThoaiTonKho();
            int tongCapSac = khoBLL.LaySoLuongCapSac();
            if (tongCapSac < tongDienThoai)
                return "\n\nLưu ý: Kho có " + tongDienThoai + " điện thoại nhưng chỉ có " + tongCapSac +
                    " cáp sạc. Chưa đủ cáp để tặng kèm cho tất cả điện thoại.";
            return "";
        }

        private void TaiPhieuNhap()
        {
            gridNhapPhieu.DataSource = khoBLL.LayPhieuNhap();
            DatTenCot(gridNhapPhieu, new Dictionary<string, string>
            {
                { "MaHienThi", "Mã phiếu nhập" }, { "NgayNhap", "Ngày nhập" }, { "TenNCC", "Nhà cung cấp" },
                { "NguoiLap", "Người lập" }, { "TongTien", "Tổng tiền" }, { "GhiChu", "Ghi chú" }
            }, "MaPN");
        }

        private void TaiPhieuXuat()
        {
            gridXuatPhieu.DataSource = khoBLL.LayPhieuXuat();
            DatTenCot(gridXuatPhieu, new Dictionary<string, string>
            {
                { "MaHienThi", "Mã phiếu xuất" }, { "NgayXuat", "Ngày xuất" }, { "NguoiLap", "Người lập" },
                { "NguoiNhan", "Người nhận" }, { "LyDo", "Lý do" }, { "GhiChu", "Ghi chú" }
            }, "MaPX");
        }

        private void TaiTaiKhoan()
        {
            gridTaiKhoan.DataSource = khoBLL.LayTaiKhoan();
            DatTenCot(gridTaiKhoan, new Dictionary<string, string>
            {
                { "TenDangNhap", "Tên đăng nhập" }, { "HoTen", "Họ tên" }, { "VaiTro", "Vai trò" }
            });
        }

        private void ChonAnh_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Title = "Chọn ảnh điện thoại";
                dlg.Filter = "Tệp ảnh|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
                if (dlg.ShowDialog() != DialogResult.OK) return;
                try
                {
                    string folder = Path.Combine(Application.StartupPath, "Images");
                    Directory.CreateDirectory(folder);
                    string ext = Path.GetExtension(dlg.FileName);
                    string fileName = "SP_" + DateTime.Now.ToString("yyyyMMddHHmmssfff") + ext;
                    string dest = Path.Combine(folder, fileName);
                    File.Copy(dlg.FileName, dest, false);
                    txtDuongDanAnh.Text = Path.Combine("Images", fileName);
                    HienThiAnhDienThoai(txtDuongDanAnh.Text);
                }
                catch (Exception ex) { HienThiLoi("Không thể sao chép ảnh: " + ex.Message); }
            }
        }

        private void HienThiAnhDienThoai(string path)
        {
            if (picAnhDienThoai.Image != null) { picAnhDienThoai.Image.Dispose(); picAnhDienThoai.Image = null; }
            if (string.IsNullOrWhiteSpace(path)) return;
            string full = Path.IsPathRooted(path) ? path : Path.Combine(Application.StartupPath, path);
            if (!File.Exists(full)) return;
            try
            {
                using (Image img = Image.FromFile(full)) picAnhDienThoai.Image = new Bitmap(img);
            }
            catch { picAnhDienThoai.Image = null; }
        }

        private DienThoai LayDienThoaiTuForm()
        {
            decimal giaNhap, giaBan;
            int sl, tonMin, bh;
            if (!decimal.TryParse(txtGiaNhapDienThoai.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out giaNhap))
                throw new Exception("Giá nhập phải là số hợp lệ.");
            if (!decimal.TryParse(txtGiaBan.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out giaBan))
                throw new Exception("Giá bán phải là số hợp lệ. Ví dụ: 17990000.");
            if (!int.TryParse(txtSoLuong.Text.Trim(), out sl)) throw new Exception("Số lượng tồn phải là số nguyên.");
            if (!int.TryParse(txtTonToiThieuDienThoai.Text.Trim(), out tonMin)) throw new Exception("Tồn tối thiểu phải là số nguyên.");
            if (!int.TryParse(txtBaoHanh.Text.Trim(), out bh)) throw new Exception("Bảo hành phải là số nguyên.");
            return new DienThoai
            {
                TenDienThoai = txtTenDienThoai.Text.Trim(), Hang = txtHang.Text.Trim(),
                MauSac = cboMauSacDT.Text.Trim(), RAM = cboRAMDT.Text.Trim(), BoNhoTrong = cboBoNhoDT.Text.Trim(),
                GiaNhap = giaNhap, GiaBan = giaBan, SoLuong = sl, TonToiThieu = tonMin,
                BaoHanhThang = bh, DuongDanAnh = txtDuongDanAnh.Text.Trim()
            };
        }

        private void ThemDienThoai_Click(object sender, EventArgs e)
        {
            try
            {
                dienThoaiBLL.Them(LayDienThoaiTuForm());
                TaiDanhSachDienThoai(); TaiDuLieuBanHang(); TaiDuLieuKho(); TaiTonKho(); XoaFormDienThoai();
                ThongBao("Đã thêm điện thoại." + LayLuuYCapSac());
            }
            catch (Exception ex) { HienThiLoi(ex.Message); }
        }
        private void SuaDienThoai_Click(object sender, EventArgs e)
        {
            try
            {
                if (maDienThoaiDangChon <= 0) throw new Exception("Vui lòng chọn điện thoại trong danh sách.");
                DienThoai item = LayDienThoaiTuForm(); item.MaDienThoai = maDienThoaiDangChon;
                dienThoaiBLL.Sua(item); TaiDanhSachDienThoai(); TaiDuLieuBanHang(); TaiDuLieuKho(); TaiTonKho(); XoaFormDienThoai();
                ThongBao("Đã cập nhật điện thoại." + LayLuuYCapSac());
            }
            catch (Exception ex) { HienThiLoi(ex.Message); }
        }
        private void XoaDienThoai_Click(object sender, EventArgs e)
        {
            try
            {
                if (maDienThoaiDangChon <= 0) throw new Exception("Vui lòng chọn điện thoại trong danh sách.");
                if (MessageBox.Show("Bạn có chắc muốn xóa điện thoại này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                dienThoaiBLL.Xoa(maDienThoaiDangChon); TaiDanhSachDienThoai(); TaiDuLieuBanHang(); TaiDuLieuKho(); TaiTonKho(); XoaFormDienThoai(); ThongBao("Đã xóa điện thoại.");
            }
            catch (Exception ex) { HienThiLoi(ex.Message); }
        }
        private void TimDienThoai_Click(object sender, EventArgs e) { try { TaiDanhSachDienThoai(); } catch (Exception ex) { HienThiLoi(ex.Message); } }
        private void LamMoiDienThoai_Click(object sender, EventArgs e)
        {
            try { txtTimDienThoai.Clear(); XoaFormDienThoai(); TaiDanhSachDienThoai(); TaiDuLieuBanHang(); TaiDuLieuKho(); TaiTonKho(); }
            catch (Exception ex) { HienThiLoi(ex.Message); }
        }
        private void GridDienThoai_SelectionChanged(object sender, EventArgs e)
        {
            if (gridDienThoai.CurrentRow == null) return;
            DienThoai item = gridDienThoai.CurrentRow.DataBoundItem as DienThoai;
            if (item == null) return;
            maDienThoaiDangChon = item.MaDienThoai;
            txtTenDienThoai.Text = item.TenDienThoai; txtHang.Text = item.Hang;
            cboMauSacDT.Text = item.MauSac; cboRAMDT.Text = item.RAM; cboBoNhoDT.Text = item.BoNhoTrong;
            txtGiaNhapDienThoai.Text = item.GiaNhap.ToString("0.##", CultureInfo.CurrentCulture);
            txtGiaBan.Text = item.GiaBan.ToString("0.##", CultureInfo.CurrentCulture);
            txtSoLuong.Text = item.SoLuong.ToString(); txtTonToiThieuDienThoai.Text = item.TonToiThieu.ToString();
            txtBaoHanh.Text = item.BaoHanhThang.ToString();
            txtDuongDanAnh.Text = item.DuongDanAnh ?? ""; HienThiAnhDienThoai(item.DuongDanAnh);
        }
        private void XoaFormDienThoai()
        {
            maDienThoaiDangChon = 0;
            txtTenDienThoai.Clear(); txtHang.Clear(); cboMauSacDT.Text = ""; cboRAMDT.Text = ""; cboBoNhoDT.Text = ""; txtGiaNhapDienThoai.Text = "0"; txtGiaBan.Clear();
            txtSoLuong.Text = "0"; txtTonToiThieuDienThoai.Text = "0"; txtBaoHanh.Clear(); txtDuongDanAnh.Clear();
            HienThiAnhDienThoai(null); gridDienThoai.ClearSelection();
        }

        private KhachHang LayKhachHangTuForm()
        {
            return new KhachHang { HoTen = txtHoTen.Text.Trim(), SoDienThoai = txtSoDienThoai.Text.Trim(), DiaChi = txtDiaChi.Text.Trim() };
        }
        private void ThemKhachHang_Click(object sender, EventArgs e)
        {
            try { khachHangBLL.Them(LayKhachHangTuForm()); TaiDanhSachKhachHang(); TaiDuLieuBanHang(); XoaFormKhachHang(); ThongBao("Đã thêm khách hàng."); }
            catch (Exception ex) { HienThiLoi(ex.Message); }
        }
        private void SuaKhachHang_Click(object sender, EventArgs e)
        {
            try
            {
                if (maKhachHangDangChon <= 0) throw new Exception("Vui lòng chọn khách hàng trong danh sách.");
                KhachHang item = LayKhachHangTuForm(); item.MaKhachHang = maKhachHangDangChon;
                khachHangBLL.Sua(item); TaiDanhSachKhachHang(); TaiDuLieuBanHang(); XoaFormKhachHang(); ThongBao("Đã cập nhật khách hàng.");
            }
            catch (Exception ex) { HienThiLoi(ex.Message); }
        }
        private void XoaKhachHang_Click(object sender, EventArgs e)
        {
            try
            {
                if (maKhachHangDangChon <= 0) throw new Exception("Vui lòng chọn khách hàng trong danh sách.");
                if (MessageBox.Show("Bạn có chắc muốn xóa khách hàng này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                khachHangBLL.Xoa(maKhachHangDangChon); TaiDanhSachKhachHang(); TaiDuLieuBanHang(); XoaFormKhachHang(); ThongBao("Đã xóa khách hàng.");
            }
            catch (Exception ex) { HienThiLoi(ex.Message); }
        }
        private void TimKhachHang_Click(object sender, EventArgs e) { try { TaiDanhSachKhachHang(); } catch (Exception ex) { HienThiLoi(ex.Message); } }
        private void LamMoiKhachHang_Click(object sender, EventArgs e)
        {
            try { txtTimKhachHang.Clear(); XoaFormKhachHang(); TaiDanhSachKhachHang(); TaiDuLieuBanHang(); }
            catch (Exception ex) { HienThiLoi(ex.Message); }
        }
        private void GridKhachHang_SelectionChanged(object sender, EventArgs e)
        {
            if (gridKhachHang.CurrentRow == null) return;
            KhachHang item = gridKhachHang.CurrentRow.DataBoundItem as KhachHang;
            if (item == null) return;
            maKhachHangDangChon = item.MaKhachHang; txtHoTen.Text = item.HoTen; txtSoDienThoai.Text = item.SoDienThoai; txtDiaChi.Text = item.DiaChi;
        }
        private void XoaFormKhachHang()
        {
            maKhachHangDangChon = 0; txtHoTen.Clear(); txtSoDienThoai.Clear(); txtDiaChi.Clear(); gridKhachHang.ClearSelection();
        }

        private void ThemVaoGio_Click(object sender, EventArgs e)
        {
            try
            {
                DienThoai item = cboDienThoai.SelectedItem as DienThoai;
                if (item == null) throw new Exception("Không có điện thoại còn hàng phù hợp. Hãy bỏ bớt bộ lọc hoặc nhập thêm hàng vào kho.");
                int sl = Convert.ToInt32(numSoLuongMua.Value);
                GioHangItem daCo = gioHang.FirstOrDefault(x => x.MaDienThoai == item.MaDienThoai);
                int slCu = daCo == null ? 0 : daCo.SoLuong;
                if (slCu + sl > item.SoLuong) throw new Exception("Số lượng mua vượt quá số lượng hiện có.");
                if (daCo == null) gioHang.Add(new GioHangItem { MaDienThoai = item.MaDienThoai, TenDienThoai = item.TenDienThoai, MauSac = item.MauSac, RAM = item.RAM, BoNhoTrong = item.BoNhoTrong, SoLuong = sl, DonGia = item.GiaBan });
                else daCo.SoLuong += sl;
                CapNhatGioHang();
            }
            catch (Exception ex) { HienThiLoi(ex.Message); }
        }
        private void XoaDongGio_Click(object sender, EventArgs e)
        {
            GioHangItem item = gridGioHang.CurrentRow == null ? null : gridGioHang.CurrentRow.DataBoundItem as GioHangItem;
            if (item == null) { HienThiLoi("Vui lòng chọn dòng cần xóa."); return; }
            gioHang.RemoveAll(x => x.MaDienThoai == item.MaDienThoai); CapNhatGioHang();
        }
        private void CapNhatGioHang()
        {
            gridGioHang.DataSource = null; gridGioHang.DataSource = gioHang.ToList();
            DatTenCot(gridGioHang, new Dictionary<string, string>
            {
                { "MaHienThi", "Mã điện thoại" }, { "TenHienThi", "Điện thoại / cấu hình" },
                { "MauSac", "Màu sắc" }, { "RAM", "RAM" }, { "BoNhoTrong", "Bộ nhớ trong" }, { "SoLuong", "Số lượng" }, { "DonGia", "Đơn giá" }, { "ThanhTien", "Thành tiền" }
            }, "MaDienThoai", "TenDienThoai", "MauSac", "RAM", "BoNhoTrong");
            if (gridGioHang.Columns.Contains("DonGia")) gridGioHang.Columns["DonGia"].DefaultCellStyle.Format = "N0";
            if (gridGioHang.Columns.Contains("ThanhTien")) gridGioHang.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";
            lblTongTien.Text = "Tổng tiền: " + gioHang.Sum(x => x.ThanhTien).ToString("N0") + " VNĐ";
        }
        private void TaoHoaDon_Click(object sender, EventArgs e)
        {
            try
            {
                if (cboKhachHang.SelectedValue == null) throw new Exception("Vui lòng chọn khách hàng.");
                List<ChiTietHoaDon> ds = gioHang.Select(x => new ChiTietHoaDon { MaDienThoai = x.MaDienThoai, SoLuong = x.SoLuong }).ToList();
                if (ds.Count == 0) throw new Exception("Giỏ hàng đang trống.");
                int soDienThoaiBan = ds.Sum(x => x.SoLuong);
                int tongDienThoaiTrongKho = khoBLL.LayTongDienThoaiTonKho();
                int soCapHienCo = hoaDonBLL.LaySoLuongCapSac();
                if (soCapHienCo < tongDienThoaiTrongKho)
                {
                    string canhBao = "Kho hiện có " + tongDienThoaiTrongKho + " điện thoại nhưng chỉ còn " + soCapHienCo +
                        " cáp sạc. Để đảm bảo mỗi điện thoại còn trong kho đều có một cáp tặng kèm, hóa đơn này sẽ không xuất cáp tặng.\n\nBạn có muốn tiếp tục bán không?";
                    if (MessageBox.Show(canhBao, "Thiếu cáp sạc tặng kèm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
                }
                else if (MessageBox.Show("Xác nhận tạo hóa đơn với " + lblTongTien.Text + "? Mỗi điện thoại được tặng kèm một cáp sạc.", "Bán hàng", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                bool daTangCap;
                int ma = hoaDonBLL.TaoHoaDon(Convert.ToInt32(cboKhachHang.SelectedValue), ds, out daTangCap);
                gioHang.Clear(); CapNhatGioHang(); TaiDanhSachDienThoai(); TaiDuLieuBanHang(); TaiLichSuHoaDon(); TaiDuLieuKho(); TaiTonKho();
                string ketQua = "Tạo hóa đơn thành công. Mã hóa đơn: " + ma.ToString("D8");
                if (daTangCap) ketQua += "\nĐã xuất kho " + soDienThoaiBan + " cáp sạc để tặng kèm.";
                else ketQua += "\nLưu ý: Không đủ cáp sạc nên hóa đơn này không có cáp tặng kèm.";
                ThongBao(ketQua);
            }
            catch (Exception ex) { HienThiLoi(ex.Message); }
        }
        private void LamMoiHoaDon_Click(object sender, EventArgs e) { try { TaiLichSuHoaDon(); } catch (Exception ex) { HienThiLoi(ex.Message); } }

        private NhaCungCap LayNCCTuForm()
        {
            return new NhaCungCap { TenNCC = txtTenNCC.Text.Trim(), SDT = txtSDTNCC.Text.Trim(), Email = txtEmailNCC.Text.Trim(), DiaChi = txtDiaChiNCC.Text.Trim(), TrangThai = chkNCCHoatDong.Checked };
        }
        private void ThemNCC_Click(object sender, EventArgs e)
        {
            try { khoBLL.ThemNhaCungCap(LayNCCTuForm()); TaiNhaCungCap(); TaiDuLieuKho(); XoaFormNCC(); ThongBao("Đã thêm nhà cung cấp."); }
            catch (Exception ex) { HienThiLoi(ex.Message); }
        }
        private void SuaNCC_Click(object sender, EventArgs e)
        {
            try
            {
                if (maNCCDangChon <= 0) throw new Exception("Vui lòng chọn nhà cung cấp.");
                NhaCungCap item = LayNCCTuForm(); item.MaNCC = maNCCDangChon;
                khoBLL.SuaNhaCungCap(item); TaiNhaCungCap(); TaiDuLieuKho(); XoaFormNCC(); ThongBao("Đã cập nhật nhà cung cấp.");
            }
            catch (Exception ex) { HienThiLoi(ex.Message); }
        }
        private void XoaNCC_Click(object sender, EventArgs e)
        {
            try
            {
                if (maNCCDangChon <= 0) throw new Exception("Vui lòng chọn nhà cung cấp.");
                if (MessageBox.Show("Bạn có chắc muốn xóa nhà cung cấp này?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
                khoBLL.XoaNhaCungCap(maNCCDangChon); TaiNhaCungCap(); TaiDuLieuKho(); XoaFormNCC(); ThongBao("Đã xóa nhà cung cấp.");
            }
            catch (Exception ex) { HienThiLoi(ex.Message); }
        }
        private void LamMoiNCC_Click(object sender, EventArgs e) { try { XoaFormNCC(); TaiNhaCungCap(); TaiDuLieuKho(); } catch (Exception ex) { HienThiLoi(ex.Message); } }
        private void GridNCC_SelectionChanged(object sender, EventArgs e)
        {
            if (gridNhaCungCap.CurrentRow == null || gridNhaCungCap.CurrentRow.DataBoundItem == null) return;
            DataRowView row = gridNhaCungCap.CurrentRow.DataBoundItem as DataRowView;
            if (row == null) return;
            maNCCDangChon = Convert.ToInt32(row["MaNCC"]);
            txtTenNCC.Text = row["TenNCC"].ToString(); txtSDTNCC.Text = row["SDT"].ToString();
            txtEmailNCC.Text = row["Email"] == DBNull.Value ? "" : row["Email"].ToString();
            txtDiaChiNCC.Text = row["DiaChi"].ToString(); chkNCCHoatDong.Checked = Convert.ToBoolean(row["TrangThai"]);
        }
        private void XoaFormNCC()
        {
            maNCCDangChon = 0; txtTenNCC.Clear(); txtSDTNCC.Clear(); txtEmailNCC.Clear(); txtDiaChiNCC.Clear(); chkNCCHoatDong.Checked = true; gridNhaCungCap.ClearSelection();
        }

        private VatTu LayVatTuTuForm()
        {
            decimal gia; int tonMin, slDau;
            if (!decimal.TryParse(txtGiaNhapVT.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out gia)) throw new Exception("Đơn giá nhập không hợp lệ.");
            if (!int.TryParse(txtTonToiThieuVT.Text.Trim(), out tonMin)) throw new Exception("Tồn tối thiểu phải là số nguyên.");
            if (!int.TryParse(txtSoLuongDauVT.Text.Trim(), out slDau)) throw new Exception("Số lượng đầu phải là số nguyên.");
            return new VatTu { TenVT = txtTenVT.Text.Trim(), DonViTinh = txtDonViVT.Text.Trim(), DonGiaNhap = gia, TonToiThieu = tonMin, SoLuongDau = slDau, TrangThai = chkVTHoatDong.Checked, GhiChu = txtGhiChuVT.Text.Trim() };
        }
        private void ThemVatTu_Click(object sender, EventArgs e)
        {
            try { khoBLL.ThemVatTu(LayVatTuTuForm()); TaiVatTu(); TaiDuLieuKho(); TaiTonKho(); XoaFormVatTu(); ThongBao("Đã thêm vật tư."); }
            catch (Exception ex) { HienThiLoi(ex.Message); }
        }
        private void SuaVatTu_Click(object sender, EventArgs e)
        {
            try
            {
                if (maVTDangChon <= 0) throw new Exception("Vui lòng chọn vật tư.");
                VatTu item = LayVatTuTuForm(); item.MaVT = maVTDangChon;
                khoBLL.SuaVatTu(item); TaiVatTu(); TaiDuLieuKho(); TaiTonKho(); XoaFormVatTu(); ThongBao("Đã cập nhật vật tư.");
            }
            catch (Exception ex) { HienThiLoi(ex.Message); }
        }
        private void XoaVatTu_Click(object sender, EventArgs e)
        {
            try
            {
                if (maVTDangChon <= 0) throw new Exception("Vui lòng chọn vật tư.");
                if (MessageBox.Show("Bạn có chắc muốn xóa vật tư này?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
                khoBLL.XoaVatTu(maVTDangChon); TaiVatTu(); TaiDuLieuKho(); TaiTonKho(); XoaFormVatTu(); ThongBao("Đã xóa vật tư.");
            }
            catch (Exception ex) { HienThiLoi(ex.Message); }
        }
        private void LamMoiVatTu_Click(object sender, EventArgs e) { try { XoaFormVatTu(); TaiVatTu(); TaiDuLieuKho(); TaiTonKho(); } catch (Exception ex) { HienThiLoi(ex.Message); } }
        private void GridVatTu_SelectionChanged(object sender, EventArgs e)
        {
            if (gridVatTu.CurrentRow == null) return;
            DataRowView row = gridVatTu.CurrentRow.DataBoundItem as DataRowView;
            if (row == null) return;
            maVTDangChon = Convert.ToInt32(row["MaVT"]);
            txtTenVT.Text = row["TenVT"].ToString(); txtDonViVT.Text = row["DonViTinh"].ToString();
            txtGiaNhapVT.Text = Convert.ToDecimal(row["DonGiaNhap"]).ToString("0.##", CultureInfo.CurrentCulture);
            txtTonToiThieuVT.Text = row["TonToiThieu"].ToString(); txtSoLuongDauVT.Text = row["SoLuongDau"].ToString();
            chkVTHoatDong.Checked = Convert.ToBoolean(row["TrangThai"]); txtGhiChuVT.Text = row["GhiChu"].ToString();
        }
        private void XoaFormVatTu()
        {
            maVTDangChon = 0; txtTenVT.Clear(); txtDonViVT.Clear(); txtGiaNhapVT.Text = "0"; txtTonToiThieuVT.Text = "0"; txtSoLuongDauVT.Text = "0"; txtGhiChuVT.Clear(); chkVTHoatDong.Checked = true; gridVatTu.ClearSelection();
        }

        private DataRowView ChonVatTu(ComboBox cbo)
        {
            return cbo.SelectedItem as DataRowView;
        }
        private void ThemDongNhap_Click(object sender, EventArgs e)
        {
            try
            {
                DataRowView row = ChonVatTu(cboVatTuNhap);
                if (row == null) throw new Exception("Chưa có mặt hàng để nhập.");
                decimal gia;
                if (!decimal.TryParse(txtGiaNhapPhieu.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out gia) || gia < 0)
                    throw new Exception("Đơn giá nhập không hợp lệ.");
                string loai = row["LoaiHang"].ToString();
                int maDienThoai = row["MaDienThoai"] == DBNull.Value ? 0 : Convert.ToInt32(row["MaDienThoai"]);
                int maVT = row["MaVT"] == DBNull.Value ? 0 : Convert.ToInt32(row["MaVT"]);
                string khoa = loai + "-" + (loai == "DT" ? maDienThoai : maVT);
                KhoDong daCo = gioNhap.FirstOrDefault(x => x.KhoaHang == khoa);
                if (daCo == null)
                {
                    gioNhap.Add(new KhoDong
                    {
                        LoaiHang = loai, MaDienThoai = maDienThoai, MaVT = maVT,
                        TenVT = row["TenHang"].ToString(), DonViTinh = row["DonViTinh"].ToString(),
                        SoLuong = Convert.ToInt32(numSLNhap.Value), DonGia = gia
                    });
                }
                else { daCo.SoLuong += Convert.ToInt32(numSLNhap.Value); daCo.DonGia = gia; }
                CapNhatGridKho(gridNhapCart, gioNhap);
            }
            catch (Exception ex) { HienThiLoi(ex.Message); }
        }
        private void XoaDongNhap_Click(object sender, EventArgs e)
        {
            KhoDong item = gridNhapCart.CurrentRow == null ? null : gridNhapCart.CurrentRow.DataBoundItem as KhoDong;
            if (item == null) { HienThiLoi("Vui lòng chọn dòng cần xóa."); return; }
            gioNhap.RemoveAll(x => x.KhoaHang == item.KhoaHang); CapNhatGridKho(gridNhapCart, gioNhap);
        }
        private void LuuPhieuNhap_Click(object sender, EventArgs e)
        {
            try
            {
                if (cboNCCNhap.SelectedValue == null || cboTaiKhoanNhap.SelectedValue == null) throw new Exception("Vui lòng chọn nhà cung cấp và người lập phiếu.");
                if (MessageBox.Show("Lưu phiếu nhập gồm " + gioNhap.Count + " mặt hàng?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
                int ma = khoBLL.TaoPhieuNhap(Convert.ToInt32(cboNCCNhap.SelectedValue), cboTaiKhoanNhap.SelectedValue.ToString(), txtGhiChuNhap.Text.Trim(), new List<KhoDong>(gioNhap));
                gioNhap.Clear(); CapNhatGridKho(gridNhapCart, gioNhap); txtGhiChuNhap.Clear();
                TaiDanhSachDienThoai(); TaiDuLieuBanHang(); TaiDuLieuKho();
                TaiPhieuNhap(); TaiTonKho();
                string thongBao = "Đã lưu phiếu nhập. Mã phiếu: " + ma.ToString("D8");
                int tongDienThoai = khoBLL.LayTongDienThoaiTonKho();
                int tongCapSac = khoBLL.LaySoLuongCapSac();
                if (tongCapSac < tongDienThoai)
                    thongBao += "\nCẢNH BÁO: Kho có " + tongDienThoai + " điện thoại nhưng chỉ có " + tongCapSac + " cáp sạc. Chưa đủ cáp để tặng kèm cho tất cả điện thoại.";
                ThongBao(thongBao);
            }
            catch (Exception ex) { HienThiLoi(ex.Message); }
        }
        private void LamMoiNhap_Click(object sender, EventArgs e)
        {
            gioNhap.Clear(); CapNhatGridKho(gridNhapCart, gioNhap); txtGhiChuNhap.Clear();
            try { TaiDanhSachDienThoai(); TaiDuLieuBanHang(); TaiDuLieuKho(); TaiPhieuNhap(); TaiTonKho(); } catch (Exception ex) { HienThiLoi(ex.Message); }
        }

        private void ThemDongXuat_Click(object sender, EventArgs e)
        {
            try
            {
                DataRowView row = ChonVatTu(cboVatTuXuat);
                if (row == null) throw new Exception("Chưa có mặt hàng để xuất.");
                decimal gia;
                if (!decimal.TryParse(txtGiaXuatPhieu.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out gia) || gia < 0)
                    throw new Exception("Đơn giá xuất không hợp lệ.");
                string loai = row["LoaiHang"].ToString();
                int maDienThoai = row["MaDienThoai"] == DBNull.Value ? 0 : Convert.ToInt32(row["MaDienThoai"]);
                int maVT = row["MaVT"] == DBNull.Value ? 0 : Convert.ToInt32(row["MaVT"]);
                string khoa = loai + "-" + (loai == "DT" ? maDienThoai : maVT);
                KhoDong daCo = gioXuat.FirstOrDefault(x => x.KhoaHang == khoa);
                if (daCo == null)
                {
                    gioXuat.Add(new KhoDong
                    {
                        LoaiHang = loai, MaDienThoai = maDienThoai, MaVT = maVT,
                        TenVT = row["TenHang"].ToString(), DonViTinh = row["DonViTinh"].ToString(),
                        SoLuong = Convert.ToInt32(numSLXuat.Value), DonGia = gia
                    });
                }
                else { daCo.SoLuong += Convert.ToInt32(numSLXuat.Value); daCo.DonGia = gia; }
                CapNhatGridKho(gridXuatCart, gioXuat);
            }
            catch (Exception ex) { HienThiLoi(ex.Message); }
        }
        private void XoaDongXuat_Click(object sender, EventArgs e)
        {
            KhoDong item = gridXuatCart.CurrentRow == null ? null : gridXuatCart.CurrentRow.DataBoundItem as KhoDong;
            if (item == null) { HienThiLoi("Vui lòng chọn dòng cần xóa."); return; }
            gioXuat.RemoveAll(x => x.KhoaHang == item.KhoaHang); CapNhatGridKho(gridXuatCart, gioXuat);
        }
        private void LuuPhieuXuat_Click(object sender, EventArgs e)
        {
            try
            {
                if (cboTaiKhoanXuat.SelectedValue == null) throw new Exception("Vui lòng chọn người lập phiếu.");
                if (MessageBox.Show("Lưu phiếu xuất gồm " + gioXuat.Count + " mặt hàng?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
                int ma = khoBLL.TaoPhieuXuat(cboTaiKhoanXuat.SelectedValue.ToString(), txtNguoiNhan.Text.Trim(), txtLyDoXuat.Text.Trim(), txtGhiChuXuat.Text.Trim(), new List<KhoDong>(gioXuat));
                gioXuat.Clear(); CapNhatGridKho(gridXuatCart, gioXuat); txtNguoiNhan.Clear(); txtLyDoXuat.Clear(); txtGhiChuXuat.Clear();
                TaiDanhSachDienThoai(); TaiDuLieuBanHang(); TaiDuLieuKho();
                TaiPhieuXuat(); TaiTonKho(); ThongBao("Đã lưu phiếu xuất. Mã phiếu: " + ma.ToString("D8"));
            }
            catch (Exception ex) { HienThiLoi(ex.Message); }
        }
        private void LamMoiXuat_Click(object sender, EventArgs e)
        {
            gioXuat.Clear(); CapNhatGridKho(gridXuatCart, gioXuat); txtNguoiNhan.Clear(); txtLyDoXuat.Clear(); txtGhiChuXuat.Clear();
            try { TaiDanhSachDienThoai(); TaiDuLieuBanHang(); TaiDuLieuKho(); TaiPhieuXuat(); TaiTonKho(); } catch (Exception ex) { HienThiLoi(ex.Message); }
        }

        private void CapNhatGridKho(DataGridView grid, List<KhoDong> ds)
        {
            grid.DataSource = null; grid.DataSource = ds.ToList();
            DatTenCot(grid, new Dictionary<string, string>
            {
                { "MaHienThi", "Mã hàng" }, { "LoaiHangHienThi", "Loại hàng" }, { "TenVT", "Tên hàng" }, { "DonViTinh", "Đơn vị" },
                { "SoLuong", "Số lượng" }, { "DonGia", "Đơn giá" }, { "ThanhTien", "Thành tiền" }
            }, "MaVT", "MaDienThoai", "KhoaHang", "LoaiHang");
            if (grid.Columns.Contains("DonGia")) grid.Columns["DonGia"].DefaultCellStyle.Format = "N0";
            if (grid.Columns.Contains("ThanhTien")) grid.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";
        }
        private void LamMoiTonKho_Click(object sender, EventArgs e) { try { TaiTonKho(); } catch (Exception ex) { HienThiLoi(ex.Message); } }
        private void LamMoiTaiKhoan_Click(object sender, EventArgs e) { try { TaiTaiKhoan(); } catch (Exception ex) { HienThiLoi(ex.Message); } }

        private void GridHoaDon_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || gridHoaDon.Rows[e.RowIndex].DataBoundItem == null) return;
            HoaDon item = gridHoaDon.Rows[e.RowIndex].DataBoundItem as HoaDon;
            if (item == null) return;
            try { HienThiBangChiTiet("Chi tiết hóa đơn " + item.MaHoaDon.ToString("D8"), hoaDonBLL.LayChiTiet(item.MaHoaDon)); }
            catch (Exception ex) { HienThiLoi(ex.Message); }
        }

        private void GridNhapPhieu_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || gridNhapPhieu.Rows[e.RowIndex].DataBoundItem == null) return;
            DataRowView row = gridNhapPhieu.Rows[e.RowIndex].DataBoundItem as DataRowView;
            if (row == null) return;
            try { HienThiBangChiTiet("Chi tiết phiếu nhập " + Convert.ToInt32(row["MaPN"]).ToString("D8"), khoBLL.LayChiTietPhieuNhap(Convert.ToInt32(row["MaPN"]))); }
            catch (Exception ex) { HienThiLoi(ex.Message); }
        }

        private void GridXuatPhieu_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || gridXuatPhieu.Rows[e.RowIndex].DataBoundItem == null) return;
            DataRowView row = gridXuatPhieu.Rows[e.RowIndex].DataBoundItem as DataRowView;
            if (row == null) return;
            try { HienThiBangChiTiet("Chi tiết phiếu xuất " + Convert.ToInt32(row["MaPX"]).ToString("D8"), khoBLL.LayChiTietPhieuXuat(Convert.ToInt32(row["MaPX"]))); }
            catch (Exception ex) { HienThiLoi(ex.Message); }
        }

        private void HienThiBangChiTiet(string tieuDe, DataTable duLieu)
        {
            Form form = new Form
            {
                Text = tieuDe,
                StartPosition = FormStartPosition.CenterParent,
                Width = 820,
                Height = 420,
                MinimumSize = new Size(600, 320)
            };
            DataGridView grid = TaoGrid();
            grid.DataSource = duLieu;
            foreach (DataGridViewColumn col in grid.Columns)
            {
                if (col.Name.IndexOf("Gia", StringComparison.OrdinalIgnoreCase) >= 0 || col.Name == "ThanhTien")
                    col.DefaultCellStyle.Format = "N0";
                col.HeaderText = col.HeaderText.Replace("MaHang", "Mã hàng").Replace("LoaiHang", "Loại hàng")
                    .Replace("MaVT", "Mã vật tư").Replace("MaDienThoai", "Mã điện thoại")
                    .Replace("TenHang", "Tên hàng").Replace("TenVT", "Tên vật tư").Replace("TenDienThoai", "Điện thoại")
                    .Replace("SoLuong", "Số lượng").Replace("DonViTinh", "Đơn vị")
                    .Replace("DonGiaNhap", "Đơn giá nhập").Replace("DonGiaXuat", "Đơn giá xuất")
                    .Replace("DonGia", "Đơn giá").Replace("ThanhTien", "Thành tiền");
            }
            form.Controls.Add(grid);
            form.ShowDialog(this);
            form.Dispose();
        }

        private void ThongBao(string text) { MessageBox.Show(text, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information); }
        private void HienThiLoi(string text) { MessageBox.Show(text, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
    }
}
