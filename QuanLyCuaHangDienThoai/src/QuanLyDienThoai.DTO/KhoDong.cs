namespace QuanLyDienThoai.DTO
{
    public class KhoDong
    {
        public string LoaiHang { get; set; }
        public string LoaiHangHienThi { get { return LoaiHang == "DT" ? "Điện thoại" : "Phụ kiện"; } }
        public int MaDienThoai { get; set; }
        public int MaVT { get; set; }
        public string MaHienThi { get { return (LoaiHang == "DT" ? MaDienThoai : MaVT).ToString("D8"); } }
        public string TenVT { get; set; }
        public string DonViTinh { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }
        public decimal ThanhTien { get { return SoLuong * DonGia; } }
        public string KhoaHang { get { return LoaiHang + "-" + (LoaiHang == "DT" ? MaDienThoai : MaVT).ToString(); } }
    }
}
